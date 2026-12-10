using System;
using System.Collections.Generic;
using System.IO;
using MPF.Processors.OutputFiles;
using SabreTools.Data.Models.Logiqx;
using SabreTools.RedumpLib.Data;

namespace MPF.Processors
{
    /// <summary>
    /// Represents processing UMDTool outputs
    /// </summary>
    /// TODO: Add Processor tests for UMDTool
    public sealed class UMDTool : BaseProcessor
    {
        /// <inheritdoc/>
        public UMDTool(PhysicalSystem? system) : base(system) { }

        #region BaseProcessor Implementations

        /// <inheritdoc/>
        public override PhysicalMediaType? DeterminePhysicalMediaType(string? outputDirectory, string outputFilename, out bool recordable)
        {
            // Assume that all discs are non-recordable
            recordable = false;

            return PhysicalMediaType.UMD;
        }

        /// <inheritdoc/>
        public override void GenerateSubmissionInfo(SubmissionInfo info, PhysicalMediaType? mediaType, string basePath, bool redumpCompat)
        {
            string logPath = $"{basePath}.log";
            string isoPath = $"{basePath}.iso";
            var values = GetLogValues(logPath);

            // Get the dumping program and date
            if (values.TryGetValue("Program", out var program))
                info.DumpingInfo.DumpingProgram = program;
            info.DumpingInfo.DumpingDate = values.TryGetValue("Date", out var date)
                ? date
                : ProcessingTool.GetFileModifiedDate(logPath)?.ToString("yyyy-MM-dd HH:mm:ss");

            // Get the PSP and drive hardware information
            if (values.TryGetValue("PSP Model", out var pspModel))
            {
                info.DumpingInfo.Model = values.TryGetValue("Firmware", out var pspFirmware)
                    ? $"PSP {pspModel} (firmware {pspFirmware})"
                    : $"PSP {pspModel}";
            }
            if (values.TryGetValue("Drive Firmware", out var driveFirmware))
                info.DumpingInfo.Firmware = driveFirmware;

            // Get PVD from ISO
            if (GetPVD(isoPath, out string? pvd))
                info.DumpMetadata.PVD = pvd;

            // Get the internal title and category from the game PARAM.SFO
            if (values.TryGetValue("PARAM.TITLE", out var title))
                info.DumpMetadata.CommentsSpecialFields[SiteCode.InternalName] = title;
            if (values.TryGetValue("PARAM.CATEGORY", out var category))
            {
                // Game categories contain "G", video categories contain "V"
                if (category.Contains("G"))
                    info.DiscIdentity.Category = DiscCategory.Games;
                else if (category.Contains("V"))
                    info.DiscIdentity.Category = DiscCategory.Video;
            }
            if (values.TryGetValue("PARAM.DISC_ID", out var serial))
                info.DiscIdentifiers.InternalSerial = FormatSerial(serial);
            if (values.TryGetValue("PARAM.DISC_VERSION", out var version))
                info.DiscIdentifiers.Version = version;

            // Get the layerbreak for dual layer discs
            if (values.TryGetValue("DiskType", out var diskType)
                && diskType.Contains("Dual Layer")
                && ParseHex(values.TryGetValue("Layer0 Length", out var layer0) ? layer0 : null) is long layerbreak1)
            {
                info.DiscIdentifiers.Layerbreak1 = layerbreak1;
            }

            // Get the Datafile information
            var datafile = GenerateDatafile(isoPath);
            info.DumpMetadata.Dat = ProcessingTool.GenerateDatfile(datafile);

            // Validate the CRC32 in the log against the ISO hash
            string? isoCRC32 = datafile?.Game?[0].Rom?[0].CRC;
            if (values.TryGetValue("Dump CRC32", out var logCRC32)
                && isoCRC32 is not null
                && !string.Equals(logCRC32, isoCRC32, StringComparison.OrdinalIgnoreCase))
            {
                info.DumpMetadata.Comments = $"UMDTool log reports CRC32 {logCRC32}, but the image CRC32 is {isoCRC32}";
            }
        }

        /// <inheritdoc/>
        internal override List<OutputFile> GetOutputFiles(PhysicalMediaType? mediaType, string? outputDirectory, string outputFilename)
        {
            // Remove the extension by default
            outputFilename = Path.GetFileNameWithoutExtension(outputFilename);

            return [
                new($"{outputFilename}.iso", OutputFileFlags.Required),
                new($"{outputFilename}.log", OutputFileFlags.Required | OutputFileFlags.Zippable),
                new($"{outputFilename}_PFI.bin", OutputFileFlags.Zippable),
                new($"{outputFilename}_MKI.bin", OutputFileFlags.Zippable),
            ];
        }

        #endregion

        #region Information Extraction Methods

        /// <summary>
        /// Get all key-value fields from a UMDTool log
        /// </summary>
        /// <param name="log">Log file location</param>
        /// <returns>Dictionary of field values, empty if the log cannot be read</returns>
        internal static Dictionary<string, string> GetLogValues(string log)
        {
            var values = new Dictionary<string, string>();

            if (string.IsNullOrEmpty(log))
                return values;
            if (!File.Exists(log))
                return values;

            try
            {
                using var sr = File.OpenText(log);

                // Section headers are unindented paths such as "/PSP_GAME/PARAM.SFO"
                string? section = null;
                string? line;
                while ((line = sr.ReadLine()) is not null)
                {
                    line = line.Trim();
                    if (line.Length == 0)
                        continue;

                    // Sample: UMDTool v1.02
                    if (line.StartsWith("UMDTool ", StringComparison.Ordinal))
                    {
                        if (!values.ContainsKey("Program"))
                            values["Program"] = line;
                        continue;
                    }

                    // Sample: /PSP_GAME/PARAM.SFO
                    if (line.StartsWith("/", StringComparison.Ordinal))
                    {
                        section = line;
                        continue;
                    }

                    // Sample: Dump CRC32: F9E4E04D
                    int split = line.IndexOf(':');
                    if (split < 0)
                        continue;

                    string key = line.Substring(0, split).Trim();
                    string value = line.Substring(split + 1).Trim();

                    // Only the game PARAM.SFO values are needed from the PARAM sections
                    if (section is not null && section.EndsWith("PARAM.SFO", StringComparison.Ordinal))
                    {
                        if (section != "/PSP_GAME/PARAM.SFO")
                            continue;

                        key = $"PARAM.{key}";
                    }

                    if (!values.ContainsKey(key))
                        values[key] = value;
                }
            }
            catch
            {
                // Absorb the exception
            }

            return values;
        }

        /// <summary>
        /// Parse a hex value
        /// </summary>
        /// <param name="value">Hex string to parse</param>
        /// <returns>Parsed value if valid, null otherwise</returns>
        internal static long? ParseHex(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;

            string hex = value!;
            if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                hex = hex.Substring(2);

            try
            {
                return Convert.ToInt64(hex, 16);
            }
            catch
            {
                // Absorb the exception
                return null;
            }
        }

        /// <summary>
        /// Format a disc ID such as "ULJS00473" as "ULJS-00473"
        /// </summary>
        /// <param name="serial">Raw disc ID</param>
        /// <returns>Formatted serial, or the input if it is too short to split</returns>
        internal static string FormatSerial(string serial)
        {
            if (serial.Length <= 4)
                return serial;

            return $"{serial.Substring(0, 4)}-{serial.Substring(4)}";
        }

        #endregion
    }
}
