using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using SabreTools.Data.Extensions;
using SabreTools.Data.Models.CDROM;
using SabreTools.IO;
using SabreTools.IO.Extensions;
using SabreTools.Numerics.Extensions;

namespace MPF.Frontend
{
    public partial class Drive
    {
        #region Fields

        /// <summary>
        /// Floppy media sizes in bytes for the standard 5.25" and 3.5" PC formats
        /// (360 KB, 720 KB, 1.2 MB, 1.44 MB, 2.88 MB). A removable disk reporting one of these
        /// exact capacities is a floppy drive with media inserted; no other removable storage
        /// uses these sizes, so this doubles as the floppy identity check.
        /// </summary>
        private static readonly HashSet<long> _macOSFloppyMediaSizes =
        [
            368640,   // 360 KB (5.25" DD)
            737280,   // 720 KB (3.5" DD)
            1228800,  // 1.2 MB (5.25" HD)
            1474560,  // 1.44 MB (3.5" HD)
            2949120,  // 2.88 MB (3.5" ED)
        ];

        /// <summary>
        /// Path of the IOKit framework on macOS
        /// </summary>
        private const string MacOSIOKit = "/System/Library/Frameworks/IOKit.framework/IOKit";

        /// <summary>
        /// Path of the CoreFoundation framework on macOS
        /// </summary>
        private const string MacOSCoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";

        /// <summary>
        /// Property kIOMediaPreferredBlockSizeKey of a media in the IORegistry of macOS, the number of
        /// bytes in a block of its raw device
        /// </summary>
        private const string MacOSPreferredBlockSizeKey = "Preferred Block Size";

        /// <summary>
        /// Encoding kCFStringEncodingASCII of a CoreFoundation string
        /// </summary>
        private const uint MacOSCFStringEncodingAscii = 0x0600;

        /// <summary>
        /// Type kCFNumberSInt32Type of a CoreFoundation number
        /// </summary>
        private const int MacOSCFNumberSInt32Type = 3;

        #endregion

        #region macOS Helpers

        /// <summary>
        /// Append macOS storage devices that DriveInfo did not surface. On macOS,
        /// DriveInfo.GetDrives() only reports mounted volumes (e.g. "/"), not the raw device
        /// nodes (/dev/disk*) needed for dumping, so whole-disk devices are enumerated directly
        /// from diskutil instead. Optical drives are surfaced regardless of the fixed-drive
        /// toggle because they are removable dump targets; floppy and fixed/removable disks are
        /// hidden unless the user opts to show fixed drives, matching Windows and the Linux
        /// enumerator. Enumeration relies only on read-only diskutil queries and does not
        /// require elevated privileges; only the later raw read during a dump does.
        /// </summary>
        /// <param name="drives">Drives already discovered via DriveInfo</param>
        /// <param name="ignoreFixedDrives">True to ignore fixed and floppy drives, false otherwise</param>
        /// <returns>The drive list, with mounted volumes replaced by the devices behind them</returns>
        private static Drive[] AppendMacOSDrives(Drive[] drives, bool ignoreFixedDrives)
        {
            // Ensure this only runs on MacOS
            if (!SystemEnvironment.IsMacOS())
                return drives;

            var kept = new List<Drive>();
            var existingPaths = new HashSet<string>();
            foreach (var drive in drives)
            {
                // Ignore MacOS mount points
                if (IsMacOSMountPoint(drive.DevicePath))
                    continue;

                kept.Add(drive);
                if (drive.DevicePath is not null)
                    existingPaths.Add(drive.DevicePath);
            }

            foreach (var device in EnumerateMacOSDevices("/dev"))
            {
                // Optical drives are always surfaced; everything else follows the toggle
                if (device.InternalDriveType != Frontend.InternalDriveType.Optical && ignoreFixedDrives)
                    continue;

                // Skip devices already surfaced by an earlier entry
                if (!existingPaths.Add(device.DevicePath!))
                    continue;

                // Force marking the drive as active if it's removable or has a non-zero size
                var d = Create(device.InternalDriveType, device.DevicePath!);
                if (d is not null)
                {
                    d.TotalSize = device.TotalSize;
                    d.MarkedActive = device.InternalDriveType != Frontend.InternalDriveType.Removable
                        || device.TotalSize > 0;
                    kept.Add(d);
                }
            }

            return [.. kept];
        }

        /// <summary>
        /// Whether a device path is a macOS mount point rather than a dumpable device. Devices
        /// discovered here are named by their BSD name ("disk4"), which never contains a path
        /// separator, while DriveInfo reports mounted volumes as paths ("/Volumes/LABEL", "/").
        /// </summary>
        /// <param name="devicePath">Device path to check</param>
        /// <returns>True when the path is a mount point; false otherwise</returns>
        private static bool IsMacOSMountPoint(string? devicePath)
        {
            if (string.IsNullOrEmpty(devicePath))
                return false;

            return devicePath!.Contains(Path.DirectorySeparatorChar.ToString())
                || devicePath.Contains(Path.AltDirectorySeparatorChar.ToString());
        }

        /// <summary>
        /// Enumerate macOS whole-disk devices via diskutil. Each whole-disk node under
        /// <paramref name="devRoot"/> (e.g. "/dev/disk0") is queried with "diskutil info" and
        /// classified; partitions (e.g. "disk0s1") and the raw variants ("/dev/rdisk*") are not
        /// whole-device targets and are excluded by the node filter. Synthesized volumes and
        /// disk images are dropped during parsing.
        /// </summary>
        /// <param name="devRoot">Root directory device nodes live under (typically "/dev")</param>
        /// <returns>Discovered physical devices, or an empty list when none are found</returns>
        internal static List<Drive> EnumerateMacOSDevices(string devRoot)
        {
            var result = new List<Drive>();
            foreach (var node in EnumerateMacOSWholeDiskNodes(devRoot))
            {
                string info = RunDiskutilInfo(Path.GetFileName(node));
                if (string.IsNullOrEmpty(info))
                    continue;

                var device = ParseMacOSDiskutilInfo(info, node);
                if (device is not null)
                    result.Add(device);
            }

            return result;
        }

        /// <summary>
        /// Enumerate macOS whole-disk device nodes under a directory by matching the kernel
        /// convention "disk" followed by one or more digits (disk0, disk1, ...). This rejects
        /// partition nodes ("disk0s1", which contain a non-digit slice suffix) and the raw
        /// character nodes ("rdisk0", which do not start with "disk").
        /// </summary>
        /// <param name="devRoot">Root directory to scan (typically "/dev")</param>
        /// <returns>Device node paths, or an empty list when the directory is unreadable</returns>
        internal static List<string> EnumerateMacOSWholeDiskNodes(string? devRoot)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(devRoot) || !Directory.Exists(devRoot!))
                return result;

            string[] candidates = IOExtensions.SafeGetFileSystemEntries(devRoot!, "disk*");
            foreach (var path in candidates)
            {
                if (IsMacOSWholeDiskNode(Path.GetFileName(path)))
                    result.Add(path);
            }

            return result;
        }

        /// <summary>
        /// Whether a device node name is a macOS whole disk: the literal "disk" followed by one
        /// or more digits and nothing else.
        /// </summary>
        /// <param name="name">Device node file name (e.g. "disk0")</param>
        /// <returns>True when the name is a whole-disk node; false otherwise</returns>
        private static bool IsMacOSWholeDiskNode(string name)
        {
            const string prefix = "disk";
            if (name.Length <= prefix.Length || !name.StartsWith(prefix, StringComparison.Ordinal))
                return false;

            for (int i = prefix.Length; i < name.Length; i++)
            {
                if (!char.IsDigit(name[i]))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Parse the output of "diskutil info &lt;device&gt;" into a classified device, or null
        /// when the entry is not a physical dump target. Synthesized volumes (APFS containers)
        /// and disk images report Virtual = Yes and are skipped. Classification order matters:
        /// optical media is checked first, then floppy media (a removable disk reporting a
        /// standard floppy capacity), then the "Removable Media" flag distinguishes a removable
        /// drive from a fixed hard disk.
        /// </summary>
        /// <param name="diskutilInfoOutput">Raw "diskutil info" output for a single device</param>
        /// <param name="devicePath">Fallback device node path when the output omits one</param>
        /// <returns>The classified device, or null when it should not be surfaced</returns>
        internal static Drive? ParseMacOSDiskutilInfo(string? diskutilInfoOutput, string devicePath)
        {
            if (string.IsNullOrEmpty(diskutilInfoOutput))
                return null;

            var fields = ParseDiskutilFields(diskutilInfoOutput!);

            // Only physical devices are dump targets; drop synthesized volumes and disk images
            if (fields.TryGetValue("Virtual", out var virtualFlag)
                && string.Equals(virtualFlag, "Yes", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (fields.TryGetValue("Protocol", out var protocol)
                && string.Equals(protocol, "Disk Image", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Prefer the node diskutil reports, falling back to the enumerated one
            string node = fields.TryGetValue("Device Node", out var deviceNode) && !string.IsNullOrEmpty(deviceNode)
                ? deviceNode
                : devicePath;

            // A macOS dumping program takes the BSD name for a drive, so that becomes the device
            // path, the same way it is a drive letter on Windows and a device node on Linux.
            // Redumper resolves it against the BSD name IOKit publishes and rejects a
            // "/dev/"-prefixed path. diskutil reports it directly; the node's file name matches.
            string bsdName = fields.TryGetValue("Device Identifier", out var identifier) && !string.IsNullOrEmpty(identifier)
                ? identifier
                : Path.GetFileName(node);

            long size = fields.TryGetValue("Disk Size", out var diskSize)
                ? ParseDiskutilByteSize(diskSize)
                : 0;

            bool removable = fields.TryGetValue("Removable Media", out var removableFlag)
                && string.Equals(removableFlag, "Removable", StringComparison.OrdinalIgnoreCase);

            // Optical drives are identified by diskutil's optical-only fields, which no other
            // device type reports. Presence of the key is the signal, not its value: a drive
            // lists the key with an empty value when it cannot describe the media, so the value
            // is deliberately not inspected. The protocol is not a usable marker on its own —
            // an optical drive behind an AHCI controller reports "SATA", not "ATAPI" — but ATAPI
            // is still accepted for the drives that do report it.
            bool optical = fields.ContainsKey("Optical Media Type")
                || fields.ContainsKey("Optical Drive Type")
                || (protocol is not null && string.Equals(protocol, "ATAPI", StringComparison.OrdinalIgnoreCase));

            InternalDriveType driveType;
            if (optical)
                driveType = Frontend.InternalDriveType.Optical;
            else if (removable && _macOSFloppyMediaSizes.Contains(size))
                driveType = Frontend.InternalDriveType.Floppy;
            else if (removable)
                driveType = Frontend.InternalDriveType.Removable;
            else
                driveType = Frontend.InternalDriveType.HardDisk;

            return new Drive()
            {
                InternalDriveType = driveType,
                DevicePath = bsdName,
                MountedPath = bsdName,
                TotalSize = size,
            };
        }

        /// <summary>
        /// Parse the exact byte count from a diskutil "Disk Size" value, which formats the size
        /// as "402.7 MB (402653184 Bytes) (exactly 786432 512-Byte-Units)". The value inside the
        /// first "(... Bytes)" group is returned.
        /// </summary>
        /// <param name="diskSizeValue">The "Disk Size" field value</param>
        /// <returns>The size in bytes, or 0 when it cannot be determined</returns>
        internal static long ParseDiskutilByteSize(string diskSizeValue)
        {
            if (string.IsNullOrEmpty(diskSizeValue))
                return 0;

            int open = diskSizeValue.IndexOf('(');
            while (open >= 0)
            {
                int close = diskSizeValue.IndexOf(')', open + 1);
                if (close < 0)
                    break;

                string inside = diskSizeValue.Substring(open + 1, close - open - 1).Trim();
                if (inside.EndsWith("Bytes", StringComparison.OrdinalIgnoreCase))
                {
                    string number = inside.Substring(0, inside.Length - "Bytes".Length).Trim();
                    if (long.TryParse(number, out long bytes) && bytes > 0)
                        return bytes;
                }

                open = diskSizeValue.IndexOf('(', close + 1);
            }

            return 0;
        }

        /// <summary>
        /// Parse "diskutil info" output into a case-insensitive map of field name to value.
        /// Each line is "Key:   Value"; the key is split on the first colon so values that
        /// themselves contain colons are preserved.
        /// </summary>
        /// <param name="diskutilInfoOutput">Raw "diskutil info" output</param>
        /// <returns>Field name to value map</returns>
        private static Dictionary<string, string> ParseDiskutilFields(string diskutilInfoOutput)
        {
            var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var rawLine in diskutilInfoOutput.Split('\n'))
            {
                int separator = rawLine.IndexOf(':');
                if (separator <= 0)
                    continue;

                string key = rawLine.Substring(0, separator).Trim();
                string value = rawLine.Substring(separator + 1).Trim();
                if (key.Length == 0)
                    continue;

                // Keep the first occurrence; diskutil lists the whole-device fields first
                if (!fields.ContainsKey(key))
                    fields[key] = value;
            }

            return fields;
        }

        /// <summary>
        /// Run "diskutil info &lt;deviceName&gt;" and return its standard output, or an empty
        /// string on any failure. The device name comes from the internal node enumeration, so
        /// it is a trusted "diskN" token rather than external input.
        /// </summary>
        /// <param name="deviceName">Whole-disk identifier (e.g. "disk0")</param>
        /// <returns>The command's standard output, or an empty string on failure</returns>
        /// TODO: Figure out if invoking diskutil is the only way of listing all drives
        private static string RunDiskutilInfo(string deviceName)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "diskutil",
                    Arguments = $"info {deviceName}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };

                using var process = Process.Start(startInfo);
                if (process is null)
                    return string.Empty;

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                return output;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Read the user data of the first sector of the disc in a drive on macOS
        /// </summary>
        /// <param name="devicePath">BSD name of the drive (e.g. "disk4")</param>
        /// <returns>The first 2048 bytes of user data of the disc, null if they cannot be read</returns>
        internal static byte[]? ReadMacOSFirstSector(string devicePath)
        {
            try
            {
                int blockSize = GetMacOSBlockSize(devicePath);

                // Without a buffer of its own, every read of the file stream is one read of whole blocks
                using var device = new FileStream($"/dev/r{devicePath}", FileMode.Open, FileAccess.Read, FileShare.Read, 1);
                return ReadMacOSFirstSector(device, blockSize);
            }
            catch
            {
                // Absorb the exception, the drive cannot be read
                return null;
            }
        }

        /// <summary>
        /// Read the user data of the first sector from the raw device of a disc on macOS
        /// </summary>
        /// <param name="device">Raw device of the disc</param>
        /// <param name="blockSize">Number of bytes in a block of the raw device</param>
        /// <returns>The first 2048 bytes of user data of the disc, null if it has none</returns>
        /// <remarks>
        /// The raw device can only be read in whole blocks. Reading a part of a block fails and
        /// writes an error to the kernel log. On a CD, a block is a raw sector of 2352 bytes,
        /// which holds the user data after the sync pattern and the header
        /// </remarks>
        internal static byte[]? ReadMacOSFirstSector(Stream device, int blockSize)
        {
            // A blank disc has no blocks to read
            var block = new byte[Math.Max(blockSize, 2048)];
            if (device.Read(block, 0, block.Length) < block.Length)
                return null;

            if (blockSize == Constants.CDROMSectorSize)
            {
                // A sector of an audio track has no sync pattern and no user data
                if (!HasSyncPattern(block))
                    return null;

                using var stream = new CDROMExtensions.UserDataStream(new MemoryStream(block));
                return stream.ReadBytes(2048);
            }

            Array.Resize(ref block, 2048);
            return block;
        }

        /// <summary>
        /// Get the number of bytes in a block of the raw device of a drive on macOS
        /// </summary>
        /// <param name="devicePath">BSD name of the drive (e.g. "disk4")</param>
        /// <returns>The number of bytes in a block, 0 if the drive has no disc</returns>
        /// <remarks>
        /// The block size is a property of the media in the IORegistry, which IOKit looks up by its
        /// BSD name. The lookup of the media releases the matching dictionary
        /// </remarks>
        private static int GetMacOSBlockSize(string devicePath)
        {
            uint media = IOServiceGetMatchingService(0, IOBSDNameMatching(0, 0, devicePath));
            IntPtr key = CFStringCreateWithCString(IntPtr.Zero, MacOSPreferredBlockSizeKey, MacOSCFStringEncodingAscii);
            IntPtr value = IORegistryEntryCreateCFProperty(media, key, IntPtr.Zero, 0);
            CFRelease(key);
            IOObjectRelease(media);

            // A drive without a disc has no media to look up
            if (value == IntPtr.Zero)
                return 0;

            CFNumberGetValue(value, MacOSCFNumberSInt32Type, out int blockSize);
            CFRelease(value);
            return blockSize;
        }

        /// <summary>
        /// Determine if a raw CD sector starts with the sync pattern of a data sector
        /// </summary>
        private static bool HasSyncPattern(byte[] sector)
        {
            if (sector[0] != 0x00 || sector[11] != 0x00)
                return false;

            for (int i = 1; i < 11; i++)
            {
                if (sector[i] != 0xFF)
                    return false;
            }

            return true;
        }

        #endregion

        #region Native Interop

        [DllImport(MacOSCoreFoundation)]
        private static extern IntPtr CFStringCreateWithCString(IntPtr alloc, string cStr, uint encoding);

        [DllImport(MacOSCoreFoundation)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool CFNumberGetValue(IntPtr number, int theType, out int valuePtr);

        [DllImport(MacOSCoreFoundation)]
        private static extern void CFRelease(IntPtr cf);

        [DllImport(MacOSIOKit)]
        private static extern IntPtr IOBSDNameMatching(uint mainPort, uint options, string bsdName);

        [DllImport(MacOSIOKit)]
        private static extern uint IOServiceGetMatchingService(uint mainPort, IntPtr matching);

        [DllImport(MacOSIOKit)]
        private static extern IntPtr IORegistryEntryCreateCFProperty(uint entry, IntPtr key, IntPtr allocator, uint options);

        [DllImport(MacOSIOKit)]
        private static extern int IOObjectRelease(uint @object);

        #endregion
    }
}
