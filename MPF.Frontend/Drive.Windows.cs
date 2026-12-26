using System.IO;
#if NET462_OR_GREATER || NETCOREAPP
using Microsoft.Management.Infrastructure;
using Microsoft.Management.Infrastructure.Generic;
#endif

namespace MPF.Frontend
{
    public partial class Drive
    {
        /// <summary>
        /// Mark drives that Windows reports as floppy media via WMI.
        /// </summary>
        /// <param name="drives">Drives to update in place</param>
        private static void MarkWindowsFloppyDrives(Drive[] drives)
        {
#if NET462_OR_GREATER || NETCOREAPP
            try
            {
                CimSession session = CimSession.Create(null);
                var collection = session.QueryInstances("root\\CIMV2", "WQL", "SELECT * FROM Win32_LogicalDisk");

                foreach (CimInstance instance in collection)
                {
                    CimKeyedCollection<CimProperty> properties = instance.CimInstanceProperties;
                    uint? mediaType = properties["MediaType"]?.Value as uint?;
                    if (mediaType is not null && ((mediaType > 0 && mediaType < 11) || (mediaType > 12 && mediaType < 22)))
                    {
                        char devId = (properties["Caption"].Value as string ?? string.Empty)[0];
                        System.Array.ForEach(drives, d =>
                        {
                            if (d?.DevicePath is not null && d.DevicePath[0] == devId)
                                d.InternalDriveType = Frontend.InternalDriveType.Floppy;
                        });
                    }
                }
            }
            catch
            {
                // No-op
            }
#endif
        }

        /// <summary>
        /// Read the size of the disc in an optical drive on Windows
        /// </summary>
        /// <param name="letter">Letter of the drive</param>
        /// <returns>Size in bytes, 0 if it is unknown</returns>
        internal static long ReadWindowsOpticalSize(char letter)
        {
            try
            {
                // Open the drive as a raw device, even if another program has it open for writing
                // The length of a device is only supported by .NET 7 and above
                using var driveStream = new FileStream($"\\\\.\\{letter}:", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                return driveStream.Length;
            }
            catch
            {
                // Absorb the exception
                return 0;
            }
        }

        /// <summary>
        /// Read the first sector of the disc in a drive on Windows
        /// </summary>
        /// <param name="letter">Letter of the drive</param>
        /// <returns>The 2048 bytes of the sector, null if it cannot be read</returns>
        internal static byte[]? ReadWindowsFirstSector(char letter)
        {
            string drivePath = $"\\\\.\\{letter}:";
            var firstSector = new byte[2048];
            try
            {
                // Open the drive as a raw device
                using var driveStream = new FileStream(drivePath, FileMode.Open, FileAccess.Read);

                // Read the first sector
                int bytesRead = driveStream.Read(firstSector, 0, firstSector.Length);
                if (bytesRead < firstSector.Length)
                    return null;
            }
            catch
            {
                // Absorb the exception
                return null;
            }

            return firstSector;
        }
    }
}
