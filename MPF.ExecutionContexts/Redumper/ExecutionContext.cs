using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MPF.ExecutionContexts.Data;
using SabreTools.RedumpLib.Data;

namespace MPF.ExecutionContexts.Redumper
{
    /// <summary>
    /// Represents a generic set of Redumper parameters
    /// </summary>
    public sealed class ExecutionContext : BaseExecutionContext
    {
        #region Generic Dumping Information

        /// <inheritdoc/>
        public override string? InputPath
            => (_inputs[FlagStrings.Drive] as StringInput)?.Value?.Trim('"');

        /// <inheritdoc/>
        public override string? OutputPath => Path.Combine(
                (_inputs[FlagStrings.ImagePath] as StringInput)?.Value?.Trim('"') ?? string.Empty,
                (_inputs[FlagStrings.ImageName] as StringInput)?.Value?.Trim('"') ?? string.Empty)
            + GetDefaultExtension(PhysicalMediaType);

        /// <inheritdoc/>
        public override int? Speed
        {
            get
            {
                return (_inputs[FlagStrings.Speed] as Int32Input)?.Value;
            }
            set
            {
                if (value is not null && value > 0)
                {
                    this[FlagStrings.Speed] = true;
                    (_inputs[FlagStrings.Speed] as Int32Input)?.SetValue(value);
                }
                else
                {
                    this[FlagStrings.Speed] = false;
                    (_inputs[FlagStrings.Speed] as Int32Input)?.SetValue(null);
                }
            }
        }

        #endregion

        #region Flag Values

        /// <summary>
        /// Set of all command flags
        /// </summary>
        private readonly Dictionary<string, Input> _inputs = new()
        {
            // General
            [FlagStrings.HelpLong] = new FlagInput(FlagStrings.HelpShort, FlagStrings.HelpLong),
            [FlagStrings.Version] = new FlagInput(FlagStrings.Version),
            [FlagStrings.Verbose] = new FlagInput(FlagStrings.Verbose),
            [FlagStrings.ListRecommendedDrives] = new FlagInput(FlagStrings.ListRecommendedDrives),
            [FlagStrings.ListAllDrives] = new FlagInput(FlagStrings.ListAllDrives),
            [FlagStrings.AutoEject] = new FlagInput(FlagStrings.AutoEject),
            [FlagStrings.Skeleton] = new FlagInput(FlagStrings.Skeleton),
            [FlagStrings.Drive] = new StringInput(FlagStrings.Drive),
            [FlagStrings.Speed] = new Int32Input(FlagStrings.Speed),
            [FlagStrings.Retries] = new Int32Input(FlagStrings.Retries),
            [FlagStrings.ImagePath] = new StringInput(FlagStrings.ImagePath) { Quotes = true },
            [FlagStrings.ImageName] = new StringInput(FlagStrings.ImageName) { Quotes = true },
            [FlagStrings.Overwrite] = new FlagInput(FlagStrings.Overwrite),
            [FlagStrings.DiscType] = new StringInput(FlagStrings.DiscType),

            // Drive Configuration
            [FlagStrings.DriveType] = new StringInput(FlagStrings.DriveType),
            [FlagStrings.DriveReadOffset] = new Int32Input(FlagStrings.DriveReadOffset),
            [FlagStrings.DriveC2Shift] = new Int32Input(FlagStrings.DriveC2Shift),
            [FlagStrings.DrivePregapStart] = new Int32Input(FlagStrings.DrivePregapStart),
            [FlagStrings.DriveReadMethod] = new StringInput(FlagStrings.DriveReadMethod),
            [FlagStrings.DriveSectorOrder] = new StringInput(FlagStrings.DriveSectorOrder),
            [FlagStrings.AutoDetect] = new FlagInput(FlagStrings.AutoDetect),

            // Drive Specific
            [FlagStrings.PlextorSkipLeadin] = new FlagInput(FlagStrings.PlextorSkipLeadin),
            [FlagStrings.PlextorLeadinRetries] = new Int32Input(FlagStrings.PlextorLeadinRetries),
            [FlagStrings.PlextorLeadinForceStore] = new FlagInput(FlagStrings.PlextorLeadinForceStore),
            [FlagStrings.MediatekSkipLeadout] = new FlagInput(FlagStrings.MediatekSkipLeadout),
            [FlagStrings.MediatekLeadoutRetries] = new Int32Input(FlagStrings.MediatekLeadoutRetries),
            [FlagStrings.GenericSkipLeadin] = new FlagInput(FlagStrings.GenericSkipLeadin),
            [FlagStrings.KreonPartialSS] = new FlagInput(FlagStrings.KreonPartialSS),
            [FlagStrings.DvdRaw] = new FlagInput(FlagStrings.DvdRaw),
            [FlagStrings.BdRaw] = new FlagInput(FlagStrings.BdRaw),
            [FlagStrings.ForceOmnidrive] = new FlagInput(FlagStrings.ForceOmnidrive),
            [FlagStrings.DisableCDText] = new FlagInput(FlagStrings.DisableCDText),

            // Offset
            [FlagStrings.ForceOffset] = new Int32Input(FlagStrings.ForceOffset),
            [FlagStrings.AudioSilenceThreshold] = new Int32Input(FlagStrings.AudioSilenceThreshold),
            [FlagStrings.CorrectOffsetShift] = new FlagInput(FlagStrings.CorrectOffsetShift),
            [FlagStrings.OffsetShiftRelocate] = new FlagInput(FlagStrings.OffsetShiftRelocate),

            // Split
            [FlagStrings.ForceSplit] = new FlagInput(FlagStrings.ForceSplit),
            [FlagStrings.LeaveUnchanged] = new FlagInput(FlagStrings.LeaveUnchanged),
            [FlagStrings.ForceQTOC] = new FlagInput(FlagStrings.ForceQTOC),
            [FlagStrings.LegacySubs] = new FlagInput(FlagStrings.LegacySubs),
            [FlagStrings.SkipFill] = new UInt8Input(FlagStrings.SkipFill),
            [FlagStrings.FilesystemTrim] = new FlagInput(FlagStrings.FilesystemTrim),

            // Drive Test
            [FlagStrings.DriveTestSkipPlextorLeadin] = new FlagInput(FlagStrings.DriveTestSkipPlextorLeadin),
            [FlagStrings.DriveTestSkipCacheRead] = new FlagInput(FlagStrings.DriveTestSkipCacheRead),
            [FlagStrings.DriveTestReference] = new StringInput(FlagStrings.DriveTestReference),

            // SpiralDrive
            [FlagStrings.SpiralDriveDreamcast] = new FlagInput(FlagStrings.SpiralDriveDreamcast),
            [FlagStrings.SpiralDriveDreamcastDisable] = new FlagInput(FlagStrings.SpiralDriveDreamcastDisable),
            [FlagStrings.SpiralDriveLeadoutSectors] = new Int32Input(FlagStrings.SpiralDriveLeadoutSectors),
            [FlagStrings.SpiralDriveBatchSize] = new Int32Input(FlagStrings.SpiralDriveBatchSize),
            [FlagStrings.SpiralDriveCapture] = new StringInput(FlagStrings.SpiralDriveCapture),
            [FlagStrings.SpiralDrivePositional] = new FlagInput(FlagStrings.SpiralDrivePositional),

            // Miscellaneous
            [FlagStrings.Continue] = new StringInput(FlagStrings.Continue),
            [FlagStrings.LBAStart] = new Int32Input(FlagStrings.LBAStart),
            [FlagStrings.LBAEnd] = new Int32Input(FlagStrings.LBAEnd),
            [FlagStrings.LBAEndBySubcode] = new Int32Input(FlagStrings.LBAEndBySubcode),
            [FlagStrings.RefineSubchannel] = new FlagInput(FlagStrings.RefineSubchannel),
            [FlagStrings.RefineSectorMode] = new FlagInput(FlagStrings.RefineSectorMode),
            [FlagStrings.Skip] = new StringInput(FlagStrings.Skip),
            [FlagStrings.DumpWriteOffset] = new Int32Input(FlagStrings.DumpWriteOffset),
            [FlagStrings.DumpReadSize] = new Int32Input(FlagStrings.DumpReadSize),
            [FlagStrings.OverreadLeadout] = new FlagInput(FlagStrings.OverreadLeadout),
            [FlagStrings.ForceUnscrambled] = new FlagInput(FlagStrings.ForceUnscrambled),
            [FlagStrings.ForceRefine] = new FlagInput(FlagStrings.ForceRefine),
            //[FlagStrings.Firmware] = new StringInput(FlagStrings.Firmware) { Quotes = true },
            [FlagStrings.ForceFlash] = new FlagInput(FlagStrings.ForceFlash),
            [FlagStrings.SkipSubcodeDesync] = new FlagInput(FlagStrings.SkipSubcodeDesync),
            [FlagStrings.Rings] = new FlagInput(FlagStrings.Rings),
            [FlagStrings.CdrErrorThreshold] = new Int32Input(FlagStrings.CdrErrorThreshold),
            [FlagStrings.ScsiTimeout] = new Int32Input(FlagStrings.ScsiTimeout),

            // Undocumented
            [FlagStrings.Debug] = new FlagInput(FlagStrings.Debug),
            [FlagStrings.HostCertificate] = new StringInput(FlagStrings.HostCertificate),
            [FlagStrings.HostPrivateKey] = new StringInput(FlagStrings.HostPrivateKey),
        };

        #endregion

        /// <inheritdoc/>
        public ExecutionContext(string? parameters) : base(parameters) { }

        /// <inheritdoc/>
        public ExecutionContext(PhysicalSystem? system,
            PhysicalMediaType? type,
            string? drivePath,
            string filename,
            int? driveSpeed,
            BaseDumpSettings baseDumpSettings)
            : base(system, type, drivePath, filename, driveSpeed, baseDumpSettings)
        {
        }

        #region BaseExecutionContext Implementations

        /// <inheritdoc/>
        /// <remarks>Command support is irrelevant for redumper</remarks>
        public override Dictionary<string, List<string>> GetCommandSupport()
        {
            return new Dictionary<string, List<string>>()
            {
                [CommandStrings.NONE] =
                [
                    // General
                    FlagStrings.HelpLong,
                    FlagStrings.HelpShort,
                    FlagStrings.Version,
                    FlagStrings.Verbose,
                    FlagStrings.ListRecommendedDrives,
                    FlagStrings.ListAllDrives,
                    FlagStrings.AutoEject,
                    FlagStrings.Skeleton,
                    FlagStrings.Drive,
                    FlagStrings.Speed,
                    FlagStrings.Retries,
                    FlagStrings.ImagePath,
                    FlagStrings.ImageName,
                    FlagStrings.Overwrite,
                    FlagStrings.DiscType,

                    // Drive Configuration
                    FlagStrings.DriveType,
                    FlagStrings.DriveReadOffset,
                    FlagStrings.DriveC2Shift,
                    FlagStrings.DrivePregapStart,
                    FlagStrings.DriveReadMethod,
                    FlagStrings.DriveSectorOrder,
                    FlagStrings.AutoDetect,

                    // Drive Specific
                    FlagStrings.PlextorSkipLeadin,
                    FlagStrings.PlextorLeadinRetries,
                    FlagStrings.PlextorLeadinForceStore,
                    FlagStrings.MediatekSkipLeadout,
                    FlagStrings.MediatekLeadoutRetries,
                    FlagStrings.GenericSkipLeadin,
                    FlagStrings.KreonPartialSS,
                    FlagStrings.DvdRaw,
                    FlagStrings.BdRaw,
                    FlagStrings.ForceOmnidrive,
                    FlagStrings.DisableCDText,

                    // Offset
                    FlagStrings.ForceOffset,
                    FlagStrings.AudioSilenceThreshold,
                    FlagStrings.CorrectOffsetShift,
                    FlagStrings.OffsetShiftRelocate,

                    // Split
                    FlagStrings.ForceSplit,
                    FlagStrings.LeaveUnchanged,
                    FlagStrings.ForceQTOC,
                    FlagStrings.LegacySubs,
                    FlagStrings.SkipFill,
                    FlagStrings.FilesystemTrim,

                    // Drive Test
                    FlagStrings.DriveTestSkipPlextorLeadin,
                    FlagStrings.DriveTestSkipCacheRead,
                    FlagStrings.DriveTestReference,

                    // SpiralDrive
                    FlagStrings.SpiralDriveDreamcast,
                    FlagStrings.SpiralDriveDreamcastDisable,
                    FlagStrings.SpiralDriveLeadoutSectors,
                    FlagStrings.SpiralDriveBatchSize,
                    FlagStrings.SpiralDriveCapture,
                    FlagStrings.SpiralDrivePositional,

                    // Miscellaneous
                    FlagStrings.Continue,
                    FlagStrings.LBAStart,
                    FlagStrings.LBAEnd,
                    FlagStrings.LBAEndBySubcode,
                    FlagStrings.RefineSubchannel,
                    FlagStrings.RefineSectorMode,
                    FlagStrings.Skip,
                    FlagStrings.DumpWriteOffset,
                    FlagStrings.DumpReadSize,
                    FlagStrings.OverreadLeadout,
                    FlagStrings.ForceUnscrambled,
                    FlagStrings.ForceRefine,
                    //FlagStrings.Firmware,
                    FlagStrings.ForceFlash,
                    FlagStrings.SkipSubcodeDesync,
                    FlagStrings.Rings,
                    FlagStrings.CdrErrorThreshold,
                    FlagStrings.ScsiTimeout,

                    // Undocumented
                    FlagStrings.Debug,
                    FlagStrings.HostCertificate,
                    FlagStrings.HostPrivateKey,
                ],
            };
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Redumper is unique in that the base command can be multiple
        /// modes all listed together. It is also unique in that "all
        /// flags are supported for everything" and it filters out internally
        /// </remarks>
        public override string GenerateParameters()
        {
            var parameters = new StringBuilder();

            // Command Mode
            BaseCommand ??= CommandStrings.NONE;
            if (BaseCommand != CommandStrings.NONE)
                parameters.Append($"{BaseCommand} ");

            // Loop though and append all existing
            foreach (var kvp in _inputs)
            {
                // If the value doesn't exist
                string formatted = kvp.Value.Format(useEquals: true);
                if (formatted.Length == 0)
                    continue;

                // Append the parameter
                parameters.Append($"{formatted} ");
            }

            return parameters.ToString().TrimEnd();
        }

        /// <inheritdoc/>
        public override string? GetDefaultExtension(PhysicalMediaType? mediaType) => Converters.Extension(mediaType);

        /// <inheritdoc/>
        public override PhysicalMediaType? GetPhysicalMediaType() => null;

        /// <inheritdoc/>
        public override bool IsDumpingCommand()
        {
            // `dump` command does not provide hashes so will error out after dump if run via MPF
            return BaseCommand == CommandStrings.NONE
                || BaseCommand == CommandStrings.Disc;
        }

        /// <inheritdoc/>
        protected override void ResetValues()
        {
            BaseCommand = CommandStrings.NONE;

            flags = [];

            foreach (var kvp in _inputs)
                kvp.Value.ClearValue();
        }

        /// <inheritdoc/>
        protected override void SetDefaultParameters(string? drivePath,
            string filename,
            int? driveSpeed,
            BaseDumpSettings baseDumpSettings)
        {
            // Get the base settings, if possible
            var dumpSettings = baseDumpSettings as DumpSettings ?? new DumpSettings();

            BaseCommand = CommandStrings.Disc;

            if (drivePath is not null && drivePath.Length > 0)
            {
                this[FlagStrings.Drive] = true;

                // Windows requires either "D" or "D:"
                if (Environment.OSVersion.Platform != PlatformID.Unix)
                {
                    (_inputs[FlagStrings.Drive] as StringInput)?.SetValue(drivePath[0].ToString());
                }
                else
                {
                    (_inputs[FlagStrings.Drive] as StringInput)?.SetValue(drivePath);
                }
            }

            if (driveSpeed is not null && driveSpeed > 0)
            {
                this[FlagStrings.Speed] = true;
                (_inputs[FlagStrings.Speed] as Int32Input)?.SetValue(driveSpeed);
            }
            else
            {
                this[FlagStrings.Speed] = false;
                (_inputs[FlagStrings.Speed] as Int32Input)?.SetValue(null);
            }

            // Always pass in auto-detect flag to improve drive detection
            this[FlagStrings.AutoDetect] = true;

            // Set user-defined options
            if (dumpSettings.EnableVerbose)
            {
                this[FlagStrings.Verbose] = true;
                (_inputs[FlagStrings.Verbose] as FlagInput)?.SetValue(true);
            }

            // Enable skeletons for all but systems known to have significant
            // data outside the ISO9660 filesystem or are BD-based consoles
            if (dumpSettings.EnableSkeleton
                && PhysicalSystem != PhysicalSystem.MicrosoftXbox
                && PhysicalSystem != PhysicalSystem.MicrosoftXbox360
                && PhysicalSystem != PhysicalSystem.PlaymajiPolymega
                && PhysicalSystem != PhysicalSystem.MicrosoftXboxOne
                && PhysicalSystem != PhysicalSystem.MicrosoftXboxSeriesXS
                && PhysicalSystem != PhysicalSystem.SonyPlayStation3
                && PhysicalSystem != PhysicalSystem.SonyPlayStation4
                && PhysicalSystem != PhysicalSystem.SonyPlayStation5
                && PhysicalSystem != PhysicalSystem.NintendoWiiU)
            {
                // Enable skeleton for CD and DVD only, by default
                if (PhysicalMediaType == PhysicalMediaType.CDROM)
                {
                    this[FlagStrings.Skeleton] = true;
                    (_inputs[FlagStrings.Skeleton] as FlagInput)?.SetValue(true);
                }
                else if (PhysicalMediaType == PhysicalMediaType.DVD)
                {
                    this[FlagStrings.Skeleton] = true;
                    (_inputs[FlagStrings.Skeleton] as FlagInput)?.SetValue(true);
                }
                else if (PhysicalMediaType == PhysicalMediaType.XGD)
                {
                    this[FlagStrings.Skeleton] = true;
                    (_inputs[FlagStrings.Skeleton] as FlagInput)?.SetValue(true);
                }

                // If the type is unknown, also enable
                else if (PhysicalMediaType == null)
                {
                    this[FlagStrings.Skeleton] = true;
                    (_inputs[FlagStrings.Skeleton] as FlagInput)?.SetValue(true);
                }
            }

            if (dumpSettings.ReadMethod != ReadMethod.NONE)
            {
                this[FlagStrings.DriveReadMethod] = true;
                (_inputs[FlagStrings.DriveReadMethod] as StringInput)?.SetValue(dumpSettings.ReadMethod.ToString());
            }

            if (dumpSettings.DrivePregapStart != SettingConstants.DrivePregapStartDefault)
            {
                this[FlagStrings.DrivePregapStart] = true;
                (_inputs[FlagStrings.DrivePregapStart] as Int32Input)?.SetValue(dumpSettings.DrivePregapStart);
            }

            if (dumpSettings.SectorOrder != SectorOrder.NONE)
            {
                this[FlagStrings.DriveSectorOrder] = true;
                (_inputs[FlagStrings.DriveSectorOrder] as StringInput)?.SetValue(dumpSettings.SectorOrder.ToString());
            }

            if (dumpSettings.DriveType != DriveType.NONE)
            {
                this[FlagStrings.DriveType] = true;
                (_inputs[FlagStrings.DriveType] as StringInput)?.SetValue(dumpSettings.DriveType.ToString());
            }

            // Set the output paths
            if (!string.IsNullOrEmpty(filename))
            {
                var imagePath = Path.GetDirectoryName(filename);
                if (!string.IsNullOrEmpty(imagePath))
                {
                    this[FlagStrings.ImagePath] = true;
                    (_inputs[FlagStrings.ImagePath] as StringInput)?.SetValue(imagePath!);
                }

                string imageName = Path.GetFileNameWithoutExtension(filename);
                if (!string.IsNullOrEmpty(imageName))
                {
                    this[FlagStrings.ImageName] = true;
                    (_inputs[FlagStrings.ImageName] as StringInput)?.SetValue(imageName!);
                }
            }

            if (dumpSettings.RereadCount > 0)
            {
                this[FlagStrings.Retries] = true;
                (_inputs[FlagStrings.Retries] as Int32Input)?.SetValue(dumpSettings.RereadCount);
            }

            if (dumpSettings.LeadinRetryCount != SettingConstants.LeadinRetryCountDefault)
            {
                this[FlagStrings.PlextorLeadinRetries] = true;
                (_inputs[FlagStrings.PlextorLeadinRetries] as Int32Input)?.SetValue(dumpSettings.LeadinRetryCount);
            }

            if (dumpSettings.RefineSectorMode)
            {
                this[FlagStrings.RefineSectorMode] = true;
                (_inputs[FlagStrings.RefineSectorMode] as FlagInput)?.SetValue(true);
            }
        }

        /// <inheritdoc/>
        protected override bool ValidateAndSetParameters(string? parameters)
        {
            // The string has to be valid by itself first
            if (string.IsNullOrEmpty(parameters))
                return false;

            // Now split the string into parts for easier validation
            string[] parts = SplitParameterString(parameters!);

            // Setup the modes
            BaseCommand = null;

            // All modes should be cached separately
            int index = 0;
            for (; index < parts.Length; index++)
            {
                // Flag to see if we have a flag
                bool isFlag = false;

                string part = parts[index];
                switch (part)
                {
                    case CommandStrings.Disc:
                    case CommandStrings.Rings:
                    case CommandStrings.Dump:
                    case CommandStrings.SpiralDump:
                    case CommandStrings.SpiralTages:
                    case CommandStrings.SpiralTagesExtract:
                    case CommandStrings.SpiralWobble:
                    case CommandStrings.SpiralDreamcast:
                    case CommandStrings.SpiralRefine:
                    case CommandStrings.DumpExtra:
                    case CommandStrings.Refine:
                    case CommandStrings.Repair:
                    case CommandStrings.RepairReset:
                    case CommandStrings.DVDKey:
                    case CommandStrings.Eject:
                    case CommandStrings.DVDIsoKey:
                    case CommandStrings.Protection:
                    case CommandStrings.Split:
                    case CommandStrings.Hash:
                    case CommandStrings.Info:
                    case CommandStrings.Skeleton:
                    case CommandStrings.FlashMT1339:
                    case CommandStrings.FlashSD616:
                    case CommandStrings.FlashPlextor:
                    case CommandStrings.FlashMT1959:
                    case CommandStrings.Subchannel:
                    case CommandStrings.Debug:
                    case CommandStrings.ToolsFixMSF:
                    case CommandStrings.ToolsFixMSFShift:
                    case CommandStrings.ToolsTrim:
                    case CommandStrings.DebugFlip:
                    case CommandStrings.DriveTest:
                    case CommandStrings.DriveDetect:
                        // Only allow one mode per command
                        if (BaseCommand is not null)
                            continue;

                        BaseCommand = part;
                        break;

                    // Default is either a flag or an invalid mode
                    default:
#if NETCOREAPP || NETSTANDARD2_1_OR_GREATER
                        if (part.StartsWith('-'))
#else
                        if (part.StartsWith("-"))
#endif
                        {
                            isFlag = true;
                            break;
                        }
                        else
                        {
                            return false;
                        }
                }

                // If we had a flag, break out
                if (isFlag)
                    break;
            }

            // Loop through all auxiliary flags, if necessary
            for (int i = index; i < parts.Length; i++)
            {
                // Match all possible flags
                foreach (var kvp in _inputs)
                {
                    // If the value was not a match
                    if (!kvp.Value.Process(parts, ref i))
                        continue;

                    // Set the flag
                    this[kvp.Key] = true;
                }
            }

            // If the image name was not set, set it with a default value
            if (string.IsNullOrEmpty((_inputs[FlagStrings.ImageName] as StringInput)?.Value))
                (_inputs[FlagStrings.ImageName] as StringInput)?.SetValue($"track_{DateTime.Now:yyyyMMdd-HHmm}");

            // Windows requires either "D" or "D:"
            if (Environment.OSVersion.Platform != PlatformID.Unix
                && _inputs[FlagStrings.Drive] is StringInput driveInput)
            {
                if (driveInput.Value is not null && driveInput.Value.Length > 0)
                    driveInput.SetValue(driveInput.Value[0].ToString());
            }

            return true;
        }

        #endregion
    }
}
