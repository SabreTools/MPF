using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using SabreTools.IO;
using SabreTools.IO.Extensions;

namespace MPF.Frontend
{
    public partial class Drive
    {
        #region Fields

        /// <summary>
        /// Flags O_RDONLY | O_NONBLOCK | O_CLOEXEC of open() on Linux
        /// </summary>
        /// <remarks>
        /// Like the files that .NET opens, the device is not inherited by child processes
        /// </remarks>
        private const int UnixOpenReadNonBlocking = 0x0000 | 0x0800 | 0x80000;

        /// <summary>
        /// Request CDROM_DRIVE_STATUS of ioctl() on Linux
        /// </summary>
        private const uint UnixCdromDriveStatus = 0x5326;

        /// <summary>
        /// Slot CDSL_CURRENT of the request CDROM_DRIVE_STATUS, the disc in the drive
        /// </summary>
        private const int UnixCdromCurrentSlot = int.MaxValue;

        /// <summary>
        /// Result CDS_DISC_OK of the request CDROM_DRIVE_STATUS, a disc is in the drive
        /// </summary>
        private const int UnixCdromDiscOk = 4;

        /// <summary>
        /// Request CDROMREADTOCENTRY of ioctl() on Linux
        /// </summary>
        private const uint UnixCdromReadTocEntry = 0x5306;

        /// <summary>
        /// Address format CDROM_LBA of the request CDROMREADTOCENTRY
        /// </summary>
        private const byte UnixCdromLba = 0x01;

        #endregion

        #region Linux Helpers

        /// <summary>
        /// Append Linux optical devices that DriveInfo did not surface.
        /// DriveInfo.GetDrives() returns mount points and typically does not list unmounted
        /// optical drives, so they are enumerated directly to let users dump discs without
        /// mounting them first. Both the block nodes (/dev/sr*) and their generic SCSI
        /// counterparts (/dev/sg*) are surfaced, block nodes first, because dumping back ends
        /// differ in which node they expect (e.g. redumper opens the generic node).
        /// </summary>
        /// <param name="drives">Drives already discovered via DriveInfo</param>
        /// <returns>The drive array, extended with any optical devices not already present</returns>
        private static Drive[] AppendUnixOpticalDrives(Drive[] drives)
        {
            // This should only run on Linux
            if (!SystemEnvironment.IsLinux())
                return drives;

            var existingNames = new HashSet<string>();
            foreach (var drive in drives)
            {
                if (drive.DevicePath is not null)
                    existingNames.Add(drive.DevicePath);
            }

            // Block nodes first, then their generic SCSI counterparts
            List<string> devicePaths =
            [
                .. DeviceExtensions.EnumerateUnixOpticalBlockPaths(),
                .. DeviceExtensions.EnumerateUnixOpticalGenericPaths(),
            ];

            var extra = new List<Drive>();
            foreach (var devicePath in devicePaths)
            {
                // Skip paths already surfaced by DriveInfo or an earlier enumerator
                if (!existingNames.Add(devicePath))
                    continue;

                // Force marking the drive as active if it's found
                var drive = Create(Frontend.InternalDriveType.Optical, devicePath);
                if (drive is not null)
                {
                    drive.MarkedActive = true;
                    extra.Add(drive);
                }
            }

            return [.. drives, .. extra];
        }

        /// <summary>
        /// Append Linux floppy drives that DriveInfo did not surface. Two kinds are covered:
        /// legacy on-board floppy nodes (/dev/fd0, /dev/fd1, ...) and USB floppy drives, which
        /// the kernel exposes as ordinary SCSI disks (/dev/sd*). Neither is ever a mount point,
        /// so DriveInfo does not list them; they are enumerated directly so users can dump disks
        /// without mounting them first. Like optical drives, floppy drives are surfaced
        /// regardless of the fixed-drive toggle, mirroring how Windows tags floppy media
        /// (Win32_LogicalDisk.MediaType) in MarkWindowsFloppyDrives.
        /// </summary>
        /// <param name="drives">Drives already discovered via DriveInfo</param>
        /// <returns>The drive array, extended with any floppy drives not already present</returns>
        private static Drive[] AppendUnixFloppyDrives(Drive[] drives)
        {
            // This should only run on Linux
            if (!SystemEnvironment.IsLinux())
                return drives;

            var existingNames = new HashSet<string>();
            foreach (var drive in drives)
            {
                if (drive.DevicePath is not null)
                    existingNames.Add(drive.DevicePath);
            }

            // Legacy /dev/fd* nodes plus USB floppy drives exposed as SCSI disks (/dev/sd*)
            List<string>? devicePaths =
            [
                .. DeviceExtensions.EnumerateUnixFloppyBlockPaths(),
                .. DeviceExtensions.EnumerateUnixUsbFloppyBlockPaths(),
            ];

            var extra = new List<Drive>();
            foreach (var devicePath in devicePaths)
            {
                // Skip paths already surfaced by DriveInfo or an earlier enumerator
                if (!existingNames.Add(devicePath))
                    continue;

                // Force marking the drive as active if it's found
                var drive = Create(Frontend.InternalDriveType.Floppy, devicePath);
                if (drive != null)
                {
                    drive.MarkedActive = true;
                    extra.Add(drive);
                }
            }

            return [.. drives, .. extra];
        }

        /// <summary>
        /// Append Linux fixed and removable block devices that DriveInfo did not surface.
        /// On Unix, DriveInfo.GetDrives() only reports mount points (e.g. "/"), not the raw
        /// device nodes (/dev/sda, /dev/nvme0n1, ...) needed for dumping, so whole-disk
        /// block devices are enumerated directly from sysfs instead. Enumeration relies only
        /// on world-readable sysfs and does not require elevated privileges; only the later
        /// raw read during a dump does.
        /// </summary>
        /// <param name="drives">Drives already discovered via DriveInfo</param>
        /// <returns>The drive array, extended with any block devices not already present</returns>
        private static Drive[] AppendUnixFixedDrives(Drive[] drives)
        {
            // This should only run on Linux
            if (!SystemEnvironment.IsLinux())
                return drives;

            var existingNames = new HashSet<string>();
            foreach (var drive in drives)
            {
                if (drive.DevicePath is not null)
                    existingNames.Add(drive.DevicePath);
            }

            var extra = new List<Drive>();
            foreach (var device in EnumerateUnixFixedDevices("/sys/block", "/dev"))
            {
                // Skip paths already surfaced by DriveInfo or an earlier enumerator
                if (!existingNames.Add(device.DevicePath!))
                    continue;

                // Force marking the drive as active if it's HDD or has a non-zero size
                var drive = Create(device.InternalDriveType, device.DevicePath!);
                if (drive is not null)
                {
                    drive.TotalSize = device.TotalSize;
                    drive.MarkedActive = device.InternalDriveType == Frontend.InternalDriveType.HardDisk
                        || device.TotalSize > 0;
                    extra.Add(drive);
                }
            }

            return [.. drives, .. extra];
        }

        /// <summary>
        /// Enumerate Linux fixed and removable block devices from sysfs. Each entry under
        /// <paramref name="sysBlockRoot"/> is a whole device (e.g. "sda", "nvme0n1");
        /// partitions are nested and therefore not listed here. Virtual and non-target
        /// devices (loopback, ramdisks, device-mapper, software RAID, optical, ...) are
        /// skipped, and the sysfs "removable" flag selects between a fixed hard disk and a
        /// removable drive.
        /// </summary>
        /// <param name="sysBlockRoot">sysfs block directory (typically "/sys/block")</param>
        /// <param name="devRoot">Root directory device nodes live under (typically "/dev")</param>
        /// <returns>Discovered devices, or an empty list when the directory is unreadable</returns>
        internal static List<Drive> EnumerateUnixFixedDevices(string? sysBlockRoot, string? devRoot)
        {
            var result = new List<Drive>();
            if (string.IsNullOrEmpty(sysBlockRoot) || string.IsNullOrEmpty(devRoot))
                return result;
            if (!Directory.Exists(sysBlockRoot!))
                return result;

            string[] entries = IOExtensions.SafeGetFileSystemEntries(sysBlockRoot!);
            foreach (var entry in entries)
            {
                string name = Path.GetFileName(entry);
                if (DeviceExtensions.IsExcludedUnixBlockDevice(name))
                    continue;

                var driveType = DeviceExtensions.ReadUnixRemovableFlag(entry)
                    ? Frontend.InternalDriveType.Removable
                    : Frontend.InternalDriveType.HardDisk;

                long totalSize = DeviceExtensions.ReadUnixBlockDeviceSize(entry);

                var drive = new Drive
                {
                    InternalDriveType = driveType,
                    DevicePath = Path.Combine(devRoot!, name),
                    MountedPath = Path.Combine(devRoot, name),
                    TotalSize = totalSize,
                };
                drive.SetMountPoint();
#if NET6_0_OR_GREATER
                drive.SetLabel();
#endif

                result.Add(drive);
            }

            return result;
        }

#if NET6_0_OR_GREATER
        /// <summary>
        /// Set the label as defined in /dev/disk/by-label/ or from generic SCSI
        /// </summary>
        private void SetLabel()
        {
            // Try to process the drive as generic SCSI
            string? label = DeviceExtensions.GetLabelGeneric(DevicePath);
            if (label is not null)
            {
                VolumeLabel = label;
                return;
            }

            // Try to process the drive as a block device
            label = DeviceExtensions.GetLabelLink(DevicePath);
            if (label is not null)
                VolumeLabel = label;
        }
#endif

        /// <summary>
        /// Set the mount point as defined in /proc/mounts or from generic SCSI
        /// </summary>
        private void SetMountPoint()
        {
            // Try to process the drive as generic SCSI
            string? mountPoint = DeviceExtensions.GetMountPointGeneric(DevicePath);
            if (mountPoint is not null)
            {
                MountedPath = mountPoint;
                return;
            }

            // Try to process the drive as a block device
            mountPoint = DeviceExtensions.GetMountPointMounts(DevicePath);
            if (mountPoint is not null)
                MountedPath = mountPoint;
        }

        /// <summary>
        /// Read the size of the disc in an optical drive from sysfs
        /// </summary>
        /// <param name="devicePath">Block or generic SCSI device path of the drive (e.g. "/dev/sr0", "/dev/sg0")</param>
        /// <returns>Size in bytes, 0 if it is unknown</returns>
        internal static long ReadUnixOpticalSize(string? devicePath)
        {
            string sysBlockRoot = "/sys/block";
            string sysfsScsiGenericRoot = "/sys/class/scsi_generic";
            string name = Path.GetFileName(devicePath) ?? string.Empty;

            // Try to process the drive as a block device
            long size = DeviceExtensions.ReadUnixBlockDeviceSize(Path.Combine(sysBlockRoot, name));
            if (size > 0)
                return size;

            // Try to process the drive as generic SCSI, which lists its block device
#if NET20 || NET35
            string blockPath = Path.Combine(Path.Combine(Path.Combine(sysfsScsiGenericRoot, name), "device"), "block");
#else
            string blockPath = Path.Combine(sysfsScsiGenericRoot, name, "device", "block");
#endif
            string[] entries = IOExtensions.SafeGetFileSystemEntries(blockPath);
            return entries.Length > 0 ? DeviceExtensions.ReadUnixBlockDeviceSize(entries[0]) : 0;
        }

        /// <summary>
        /// Read the first sector of the disc in an optical drive on Linux
        /// </summary>
        /// <param name="devicePath">Block device path of the drive (e.g. "/dev/sr0")</param>
        /// <returns>The 2048 bytes of the sector, null if it cannot be read</returns>
        /// <remarks>
        /// Opening the device of a drive with an open tray makes the kernel close the tray.
        /// With O_NONBLOCK, the tray stays open. Reading a drive without a disc, or a disc
        /// that starts with an audio track, fails and writes errors to the kernel log, so
        /// only a disc that starts with a data track is read. The status of the drive is
        /// requested first, a request for the table of contents waits while the drive
        /// becomes ready
        /// </remarks>
        internal static byte[]? ReadLinuxFirstSector(string devicePath)
        {
            try
            {
                // The file stream rejects the invalid handle of a failed open
                int descriptor = open(devicePath, UnixOpenReadNonBlocking);
                using var device = new FileStream(new SafeFileHandle(new IntPtr(descriptor), true), FileAccess.Read, 1);

                // Only a drive with a disc is read, devices that are no optical drive reject the request
                if (ioctl(descriptor, new UIntPtr(UnixCdromDriveStatus), new IntPtr(UnixCdromCurrentSlot)) != UnixCdromDiscOk)
                    return null;

                // Only a disc that starts with a data track is read. The entry of the first track holds the
                // track number at offset 0, the address format at offset 2 and the data mode at offset 8,
                // which the kernel sets from the data bit of the track control
                var tocEntry = new byte[12];
                tocEntry[0] = 1;
                tocEntry[2] = UnixCdromLba;

                // A failed request leaves the data mode at 0
                ioctl(descriptor, new UIntPtr(UnixCdromReadTocEntry), tocEntry);
                if (tocEntry[8] == 0)
                    return null;

                var sector = new byte[2048];
                return device.Read(sector, 0, sector.Length) == sector.Length ? sector : null;
            }
            catch
            {
                // Absorb the exception, the drive cannot be read
                return null;
            }
        }

        #endregion

        #region Native Interop

        [DllImport("libc")]
        private static extern int ioctl(int fd, UIntPtr request, IntPtr arg);

        [DllImport("libc")]
        private static extern int ioctl(int fd, UIntPtr request, [In, Out] byte[] arg);

        [DllImport("libc")]
        private static extern int open(string pathname, int flags);

        #endregion
    }
}
