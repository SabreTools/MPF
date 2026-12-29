using System;
using System.Collections.Generic;
using System.IO;
using SabreTools.IO;
using SabreTools.RedumpLib.Data;
using SabreTools.Text.Compare;

namespace MPF.Frontend
{
    /// <summary>
    /// Represents information for a single drive
    /// </summary>
    /// <remarks>
    /// TODO: Can the Aaru models be used instead of the ones I've created here?
    /// </remarks>
    public partial class Drive
    {
        #region Fields

        /// <summary>
        /// Represents drive type
        /// </summary>
        public InternalDriveType? InternalDriveType { get; set; }

        /// <summary>
        /// Drive partition format
        /// </summary>
        public string? DriveFormat { get; private set; } = null;

        /// <summary>
        /// Device path/name
        /// </summary>
        /// <remarks>Examples include "D:\" on Windows and "/dev/sda" on Unix</remarks>
        public string? DevicePath { get; private set; } = null;

        /// <summary>
        /// Mounted filesystem path
        /// </summary>
        /// <remarks>Examples include "D:\" on Windows and "/media/cdrom0" on Unix</remarks>
        /// TODO: This should not have a public setter
        public string? MountedPath { get; set; } = null;

        /// <summary>
        /// Represents if the drive has been marked active
        /// </summary>
        public bool MarkedActive { get; private set; } = false;

        /// <summary>
        /// Represents the total size of the drive
        /// </summary>
        public long TotalSize { get; private set; } = default;

        /// <summary>
        /// Media label as read by Windows
        /// </summary>
        public string? VolumeLabel { get; private set; } = null;

        #endregion

        #region Derived Fields

        /// <summary>
        /// Read-only access to the drive letter
        /// </summary>
        /// <remarks>Should only be used in UI applications</remarks>
        public char? Letter => DevicePath?[0] ?? '\0';

        /// <summary>
        /// UI-friendly display name for the drive, cached after the first access
        /// </summary>
        public string DisplayName
        {
            get
            {
                if (field is not null)
                    return field;

                if (string.IsNullOrEmpty(DevicePath))
                    return field = string.Empty;

                // Deal with non-Windows drive names
                if (!SystemEnvironment.IsWindows())
                {
                    string volumePath = DevicePath!.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string volumeName = Path.GetFileName(volumePath);
                    if (!string.IsNullOrEmpty(volumeName))
                        return field = volumeName;
                }

                // Trim any trailing separators, falling back to the raw name if nothing remains
                string displayName = DevicePath!.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return field = string.IsNullOrEmpty(displayName) ? DevicePath! : displayName;
            }
        }

        #endregion

        /// <summary>
        /// Protected constructor
        /// </summary>
        protected Drive() { }

        /// <summary>
        /// Create a new Drive object from a drive type and device path
        /// </summary>
        /// <param name="driveType">InternalDriveType value representing the drive type</param>
        /// <param name="devicePath">Path to the device according to the local machine</param>
        public static Drive? Create(InternalDriveType? driveType, string devicePath)
        {
            // Create a new, empty drive object
            var drive = new Drive()
            {
                InternalDriveType = driveType,
            };

            // If we have an invalid device path, return null
            if (string.IsNullOrEmpty(devicePath))
                return null;

            // Sanitize a Windows-formatted long device path
            if (devicePath.StartsWith("\\\\.\\"))
#if NETCOREAPP || NETSTANDARD2_1_OR_GREATER
                devicePath = devicePath["\\\\.\\".Length..];
#else
                devicePath = devicePath.Substring("\\\\.\\".Length);
#endif

            // Create and validate the drive info object
            var driveInfo = new DriveInfo(devicePath);
            if (driveInfo is null || driveInfo == default)
                return null;

            // Fill in the rest of the data
            drive.PopulateFromDriveInfo(driveInfo);

            return drive;
        }

        /// <summary>
        /// Populate all fields from a DriveInfo object
        /// </summary>
        /// <param name="driveInfo">DriveInfo object to populate from</param>
        private void PopulateFromDriveInfo(DriveInfo? driveInfo)
        {
            // If we have an invalid DriveInfo, just return
            if (driveInfo is null || driveInfo == default)
                return;

            // Populate the data fields
            DevicePath = driveInfo.Name;
            MountedPath = driveInfo.Name;
            MarkedActive = driveInfo.IsReady;
            if (MarkedActive)
            {
                DriveFormat = driveInfo.DriveFormat;
                TotalSize = driveInfo.TotalSize;

                // DriveInfo.VolumeLabel is only available on Windows
                if (SystemEnvironment.IsWindows())
                    VolumeLabel = driveInfo.VolumeLabel;
                else
                    VolumeLabel = string.Empty;
            }
            else
            {
                DriveFormat = string.Empty;
                TotalSize = default;
                VolumeLabel = string.Empty;
            }

            // If on Linux, try to set the mount point and label (.NET 5 and above)
            if (SystemEnvironment.IsLinux())
            {
                SetMountPoint();
#if NET6_0_OR_GREATER
                SetLabel();
#endif
            }
        }

        #region Public Functionality

        /// <summary>
        /// Create a list of active drives matched to their volume labels
        /// </summary>
        /// <param name="ignoreFixedDrives">True to ignore fixed drives from population, false otherwise</param>
        /// <returns>Active drives, matched to labels, if possible</returns>
        public static List<Drive> CreateListOfDrives(bool ignoreFixedDrives)
        {
            var drives = GetDriveList(ignoreFixedDrives);
            using var comparer = new NaturalComparer();
            drives.Sort((d1, d2) => comparer.Compare(d1?.DevicePath, d2?.DevicePath));
            return [.. drives];
        }

        /// <summary>
        /// Get the current media type from drive letter
        /// </summary>
        /// <param name="system">Currently selected system</param>
        /// <returns>The detected media type, if possible</returns>
        public PhysicalMediaType? GetPhysicalMediaType(PhysicalSystem? system)
        {
#pragma warning disable IDE0010
            // Take care of the non-optical stuff first
            switch (InternalDriveType)
            {
                case Frontend.InternalDriveType.Floppy:
                    return PhysicalMediaType.FloppyDisk;
                case Frontend.InternalDriveType.HardDisk:
                    return PhysicalMediaType.HardDisk;
                case Frontend.InternalDriveType.Removable:
                    return PhysicalMediaType.FlashDrive;
            }
#pragma warning restore IDE0010

            // Some systems should default to certain media types
            if (system == PhysicalSystem.Panasonic3DOInteractiveMultiplayer
                || system == PhysicalSystem.PhilipsCDi
                || system == PhysicalSystem.SegaDreamcast
                || system == PhysicalSystem.SegaSaturn
                || system == PhysicalSystem.SonyPlayStation
                || system == PhysicalSystem.VideoCD)
            {
                return PhysicalMediaType.CDROM;
            }
            else if (system == PhysicalSystem.DVDAudio
                || system == PhysicalSystem.DVDVideo
                || system == PhysicalSystem.MicrosoftXbox
                || system == PhysicalSystem.MicrosoftXbox360)
            {
                return PhysicalMediaType.DVD;
            }
            else if (system == PhysicalSystem.HDDVDVideo)
            {
                return PhysicalMediaType.HDDVD;
            }
            else if (system == PhysicalSystem.BDVideo
                || system == PhysicalSystem.MicrosoftXboxOne
                || system == PhysicalSystem.MicrosoftXboxSeriesXS
                || system == PhysicalSystem.SonyPlayStation3
                || system == PhysicalSystem.SonyPlayStation4
                || system == PhysicalSystem.SonyPlayStation5)
            {
                return PhysicalMediaType.BluRay;
            }
            else if (system == PhysicalSystem.NintendoGameCube)
            {
                return PhysicalMediaType.NintendoGameCubeGameDisc;
            }
            else if (system == PhysicalSystem.NintendoWii)
            {
                return PhysicalMediaType.NintendoWiiOpticalDisc;
            }
            else if (system == PhysicalSystem.NintendoWiiU)
            {
                return PhysicalMediaType.NintendoWiiUOpticalDisc;
            }
            else if (system == PhysicalSystem.SonyPlayStationPortable)
            {
                return PhysicalMediaType.UMD;
            }

            // Handle optical media by size and filesystem
            long totalSize = GetDiscSize();
            if (totalSize >= 0 && totalSize <= 800_000_000 && (DriveFormat == "CDFS" || DriveFormat == "UDF"))
                return PhysicalMediaType.CDROM;
            else if (totalSize > 800_000_000 && totalSize <= 8_540_000_000 && (DriveFormat == "CDFS" || DriveFormat == "UDF"))
                return PhysicalMediaType.DVD;
            else if (totalSize > 8_540_000_000)
                return PhysicalMediaType.BluRay;

            return null;
        }

        /// <summary>
        /// Get the size of the disc in the drive
        /// </summary>
        /// <returns>Size in bytes, 0 if it is unknown</returns>
        /// <remarks>
        /// The total size is not set for the devices of optical drives on Linux. It is not filled in
        /// from sysfs, since media type and system detection expect the size of the filesystem
        /// </remarks>
        public long GetDiscSize()
        {
            long size = 0;
            if (SystemEnvironment.IsLinux() && InternalDriveType == Frontend.InternalDriveType.Optical)
                size = ReadUnixOpticalSize(DevicePath);

            return size > 0 ? size : TotalSize;
        }

        /// <summary>
        /// Get the size of the whole disc in the drive, with CDs counted in raw sectors
        /// </summary>
        /// <returns>Size in bytes, 0 if it is unknown</returns>
        /// <remarks>
        /// On Windows, the total size is not set for audio CDs, and it only covers the last session
        /// of multisession discs, so the size is read from the drive. macOS already counts CDs in
        /// raw sectors. This is not used for media type detection, since raw sectors can make a CD
        /// larger than the limit there.
        /// </remarks>
        public long GetRawDiscSize()
        {
            long size = 0;
            if (SystemEnvironment.IsWindows() && InternalDriveType == Frontend.InternalDriveType.Optical)
                size = ReadWindowsOpticalSize(Letter!.Value);

            if (size <= 0)
                size = GetDiscSize();

            if (InternalDriveType == Frontend.InternalDriveType.Optical && !SystemEnvironment.IsMacOS())
                size = GetRawCDSize(size);

            return size;
        }

        /// <summary>
        /// Refresh the current drive information based on path
        /// </summary>
        public void RefreshDrive()
        {
            var driveInfo = Array.Find(DriveInfo.GetDrives(), d => d?.Name == DevicePath);
            PopulateFromDriveInfo(driveInfo);
        }

        /// <inheritdoc/>
        public override string ToString() => DisplayName;

        #endregion

        #region Helpers

        /// <summary>
        /// Get all current attached Drives
        /// </summary>
        /// <param name="ignoreFixedDrives">True to ignore fixed drives from population, false otherwise</param>
        /// <returns>List of drives, null on error</returns>
        /// <remarks>
        /// https://stackoverflow.com/questions/3060796/how-to-distinguish-between-usb-and-floppy-devices?utm_medium=organic&utm_source=google_rich_qa&utm_campaign=google_rich_qa
        /// https://msdn.microsoft.com/en-us/library/aa394173(v=vs.85).aspx
        /// </remarks>
        private static List<Drive> GetDriveList(bool ignoreFixedDrives)
        {
            // On Unix, fixed and removable media are enumerated from platform-specific device
            // nodes below (sysfs on Linux, diskutil on macOS); DriveInfo only exposes mount
            // points (e.g. "/"), which are not dumpable devices, so they are deliberately left
            // out of the DriveInfo query there.
            var desiredDriveTypes = new List<DriveType>() { DriveType.CDRom };
            if (!ignoreFixedDrives && !SystemEnvironment.IsLinux())
            {
                desiredDriveTypes.Add(DriveType.Fixed);
                desiredDriveTypes.Add(DriveType.Removable);
            }

            // TODO: Reduce reliance on `DriveInfo`
            // https://github.com/aaru-dps/Aaru/blob/5164a154e2145941472f2ee0aeb2eff3338ecbb3/Aaru.Devices/Windows/ListDevices.cs#L66

            // Create an output drive array
            Drive[] drives = [];

            // Get all standard supported drive types
            try
            {
                var filteredDrives = Array.FindAll(DriveInfo.GetDrives(), d => desiredDriveTypes.Contains(d.DriveType));
                drives = Array.ConvertAll(filteredDrives, d => Create(ToInternalDriveType(d.DriveType), d.Name) ?? new Drive());
            }
            catch
            {
                return [.. drives];
            }

            // Apply OS-specific drive adjustments
            if (SystemEnvironment.IsWindows())
            {
                MarkWindowsFloppyDrives(drives);
            }
            else if (SystemEnvironment.IsMacOS())
            {
                // macOS exposes every storage device through the diskutil command-line tool
                // rather than the per-category sysfs trees Linux uses, so a single sweep
                // surfaces optical, floppy, and fixed/removable devices. See Drive.MacOS.cs.
                drives = AppendMacOSDrives(drives, ignoreFixedDrives);
            }
            else if (SystemEnvironment.IsLinux())
            {
                // Optical drives are removable dump targets, so surface them regardless of the
                // fixed-drive toggle. Floppy drives are hidden unless the user opts to show
                // fixed drives, matching Windows (where floppies enumerate as removable media
                // that is only queried alongside fixed drives) and because the default program,
                // Redumper, does not support them. Floppy runs before the fixed enumerator so a
                // USB floppy is tagged Floppy and then skipped there.
                drives = AppendUnixOpticalDrives(drives);
                if (!ignoreFixedDrives)
                {
                    drives = AppendUnixFloppyDrives(drives);
                    drives = AppendUnixFixedDrives(drives);
                }
            }

            return [.. drives];
        }

        /// <summary>
        /// Get the size of a CD in raw sectors, which is what dumps of CDs contain
        /// </summary>
        /// <param name="size">Size of the disc in bytes, counted in sectors of 2048 bytes</param>
        /// <returns>Size counted in sectors of 2352 bytes, the same size if the disc is too large for a CD</returns>
        internal static long GetRawCDSize(long size)
        {
            // No CD is larger than 1GiB, even if raw sectors are counted
            long rawSize = size / 2048 * SabreTools.Data.Models.CDROM.Constants.CDROMSectorSize;
            return rawSize <= 1024 * 1024 * 1024 ? rawSize : size;
        }

        /// <summary>
        /// Convert drive type to internal version, if possible
        /// </summary>
        /// <param name="driveType">DriveType value to check</param>
        /// <returns>InternalDriveType, if possible, null on error</returns>
        internal static InternalDriveType? ToInternalDriveType(DriveType? driveType)
        {
#pragma warning disable IDE0072
            return driveType switch
            {
                DriveType.CDRom => (InternalDriveType?)Frontend.InternalDriveType.Optical,
                DriveType.Fixed => (InternalDriveType?)Frontend.InternalDriveType.HardDisk,
                DriveType.Removable => (InternalDriveType?)Frontend.InternalDriveType.Removable,
                _ => null,
            };
#pragma warning restore IDE0072
        }

        #endregion
    }
}
