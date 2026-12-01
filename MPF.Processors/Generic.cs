using System;
using System.Collections.Generic;
using System.IO;
using MPF.Processors.OutputFiles;
using SabreTools.Data.Models.Logiqx;
using SabreTools.Hashing;
using SabreTools.RedumpLib.Data;

namespace MPF.Processors
{
    /// <summary>
    /// Represents processing generic outputs
    /// </summary>
    /// TODO: Add tests for this, somehow
    public sealed class Generic : BaseProcessor
    {
        /// <inheritdoc/>
        public Generic(PhysicalSystem? system) : base(system) { }

        #region BaseProcessor Implementations

        /// <inheritdoc/>
        public override PhysicalMediaType? DeterminePhysicalMediaType(string? outputDirectory, string outputFilename, out bool recordable)
        {
            // Assume that all discs are non-recordable
            recordable = false;

            return null;
        }

        /// <inheritdoc/>
        public override void GenerateSubmissionInfo(SubmissionInfo info, PhysicalMediaType? mediaType, string basePath, bool redumpCompat)
        {
            // Get the dumping program and version
            info.DumpingInfo.DumpingProgram = "UNKNOWN PROGRAM";
            info.DumpingInfo.DumpingDate = GetDumpingDate(basePath);

            // Get the Datafile information
            var datafile = GetDatafile(basePath);
            if (datafile is not null)
                info.DumpMetadata.Dat = ProcessingTool.GenerateDatfile(datafile);

            // Try to read the cuesheet, if it exists
            info.DumpMetadata.Cuesheet = ProcessingTool.GetFullFile($"{basePath}.cue") ?? string.Empty;
        }

        /// <inheritdoc/>
        internal override List<OutputFile> GetOutputFiles(PhysicalMediaType? mediaType, string? outputDirectory, string outputFilename)
        {
            // Assemble the original filename
            string filePath = Path.GetFileNameWithoutExtension(outputFilename);
            if (!string.IsNullOrEmpty(outputDirectory))
                filePath = Path.Combine(outputDirectory, filePath);

            return [
                new(filePath, OutputFileFlags.Preserve)
            ];
        }

        #endregion

        #region Information Extraction Methods

        /// <summary>
        /// Attempt to get the dumping date from a base path
        /// </summary>
        private static string? GetDumpingDate(string basePath)
        {
            DateTime? fileModifiedDate;
            if (File.Exists($"{basePath}.iso"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.iso");
            else if (File.Exists($"{basePath}.cue"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.cue");
            else if (File.Exists($"{basePath}.bin"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.bin");
            else if (File.Exists($"{basePath} (Track 1).bin"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath} (Track 1).bin");
            else if (File.Exists($"{basePath} (Track 01).bin"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath} (Track 01).bin");
            else if (File.Exists($"{basePath}.ccd"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.ccd");
            else if (File.Exists($"{basePath}.img"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.img");
            else if (File.Exists($"{basePath}.mds"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.mds");
            else if (File.Exists($"{basePath}.mdf"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.mdf");
            else if (File.Exists($"{basePath}.ima"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.ima");
            else if (File.Exists($"{basePath}.wud"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.wud");
            else if (File.Exists($"{basePath}.wux"))
                fileModifiedDate = ProcessingTool.GetFileModifiedDate($"{basePath}.wux");
            else
                return null;

            return fileModifiedDate?.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// Attempt to generate a datafile from a base path
        /// </summary>
        private static Datafile? GetDatafile(string basePath)
        {
            // Single-file outputs
            if (File.Exists($"{basePath}.bin"))
            {
                var rom = GetRom($"{basePath}.bin");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }
            else if (File.Exists($"{basePath}.ima"))
            {
                var rom = GetRom($"{basePath}.ima");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }
            else if (File.Exists($"{basePath}.img"))
            {
                var rom = GetRom($"{basePath}.img");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }
            else if (File.Exists($"{basePath}.iso"))
            {
                var rom = GetRom($"{basePath}.iso");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }
            else if (File.Exists($"{basePath}.mdf"))
            {
                var rom = GetRom($"{basePath}.mdf");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }
            else if (File.Exists($"{basePath}.wud"))
            {
                var rom = GetRom($"{basePath}.wud");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }
            else if (File.Exists($"{basePath}.wux"))
            {
                var rom = GetRom($"{basePath}.wux");
                if (rom is not null)
                    return GetDatafile(basePath, rom);
            }

            // Multi-file outputs
            else if (File.Exists($"{basePath} (Track 1).bin"))
            {
                var roms = new List<Rom>();

                // Try Track 0
                var track0rom = GetRom($"{basePath} (Track 0).bin");
                if (track0rom is not null)
                    roms.Add(track0rom);

                // Hash all found tracks
                for (int i = 1; i < 10; i++)
                {
                    // Get the rom for the track
                    var rom = GetRom($"{basePath} (Track {i}).bin");
                    if (rom is null)
                        break;

                    // Add the track to the output
                    roms.Add(rom);
                }

                // Try Track A
                var trackArom = GetRom($"{basePath} (Track A).bin");
                if (trackArom is not null)
                    roms.Add(trackArom);

                // Create and return if there are any tracks
                if (roms.Count > 0)
                    return GetDatafile(basePath, roms);
            }
            else if (File.Exists($"{basePath} (Track 01).bin"))
            {
                var roms = new List<Rom>();

                // Try Track 00
                var track00rom = GetRom($"{basePath} (Track 00).bin");
                if (track00rom is not null)
                    roms.Add(track00rom);

                // Hash all found tracks
                for (int i = 1; i < 100; i++)
                {
                    // Get the rom for the track
                    var rom = GetRom($"{basePath} (Track {i:D2}).bin");
                    if (rom is null)
                        break;

                    // Add the track to the output
                    roms.Add(rom);
                }

                // Try Track AA
                var trackAArom = GetRom($"{basePath} (Track AA).bin");
                if (trackAArom is not null)
                    roms.Add(trackAArom);

                // Create and return if there are any tracks
                if (roms.Count > 0)
                    return GetDatafile(basePath, roms);
            }

            // Unrecognized file input
            return null;
        }

        /// <summary>
        /// Generate a Datafile from a base path and a Rom
        /// </summary>
        private static Datafile? GetDatafile(string basePath, Rom rom)
            => GetDatafile(basePath, [rom]);

        /// <summary>
        /// Generate a Datafile from a base path and a list of Roms
        /// </summary>
        private static Datafile? GetDatafile(string basePath, List<Rom> roms)
        {
            // Return null if no Roms exist
            if (roms.Count == 0)
                return null;

            // Format the new Datafile
            return new Datafile
            {
                Game =
                [
                    new Game
                    {
                        Name = Path.GetFileName(basePath),
                        Rom = [.. roms]
                    }
                ]
            };
        }

        /// <summary>
        /// Get a Rom object for a single file
        /// </summary>
        private static Rom? GetRom(string file)
        {
            // Skip missing or invalid files
            if (!File.Exists(file))
                return null;
            if (!HashTool.GetStandardHashes(file, out long filesize, out var crc32, out var md5, out var sha1))
                return null;

            // Format the data into a rom object
            return new Rom { Name = Path.GetFileName(file), Size = filesize, CRC = crc32, MD5 = md5, SHA1 = sha1 };
        }

        #endregion
    }
}
