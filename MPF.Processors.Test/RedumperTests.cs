using System;
using System.Collections.Generic;
using System.IO;
using SabreTools.RedumpLib.Data;
using Xunit;

namespace MPF.Processors.Test
{
    public class RedumperTests
    {
        #region DeterminePhysicalMediaType

        [Fact]
        public void DeterminePhysicalMediaType_Null_Null()
        {
            string? outputDirectory = null;
            string outputFilename = string.Empty;
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Null(actual);
        }

        [Fact]
        public void DeterminePhysicalMediaType_Invalid_Null()
        {
            string? outputDirectory = null;
            string outputFilename = "INVALID";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Null(actual);
        }

        [Fact]
        public void DeterminePhysicalMediaType_BD_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "BluRay");
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Equal(PhysicalMediaType.BluRay, actual);
        }

        [Fact]
        public void DeterminePhysicalMediaType_BDR_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "BDR");
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Equal(PhysicalMediaType.BluRay, actual);
        }

        [Fact]
        public void DeterminePhysicalMediaType_CD_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM");
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Equal(PhysicalMediaType.CDROM, actual);
        }

        [Fact]
        public void DeterminePhysicalMediaType_DVD_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "DVD");
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Equal(PhysicalMediaType.DVD, actual);
        }

        [Fact]
        public void DeterminePhysicalMediaType_HDDVD_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "HDDVD");
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.DeterminePhysicalMediaType(outputDirectory, outputFilename, out _);
            Assert.Equal(PhysicalMediaType.HDDVD, actual);
        }

        #endregion

        #region GetOutputFiles

        [Fact]
        public void GetOutputFiles_Null_Empty()
        {
            string? outputDirectory = null;
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);

            var actual = processor.GetOutputFiles(null, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        [Fact]
        public void GetOutputFiles_CDROM_Populated()
        {
            string? outputDirectory = null;
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);

            var actual = processor.GetOutputFiles(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Equal(20, actual.Count);
        }

        [Fact]
        public void GetOutputFiles_DVD_Populated()
        {
            string? outputDirectory = null;
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);

            var actual = processor.GetOutputFiles(PhysicalMediaType.DVD, outputDirectory, outputFilename);
            Assert.Equal(20, actual.Count);
        }

        [Fact]
        public void GetOutputFiles_HDDVD_Populated()
        {
            string? outputDirectory = null;
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);

            var actual = processor.GetOutputFiles(PhysicalMediaType.HDDVD, outputDirectory, outputFilename);
            Assert.Equal(14, actual.Count);
        }

        [Fact]
        public void GetOutputFiles_BluRay_Populated()
        {
            string? outputDirectory = null;
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);

            var actual = processor.GetOutputFiles(PhysicalMediaType.BluRay, outputDirectory, outputFilename);
            Assert.Equal(14, actual.Count);
        }

        [Fact]
        public void GetOutputFiles_Other_Empty()
        {
            string? outputDirectory = null;
            string outputFilename = "test";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);

            var actual = processor.GetOutputFiles(PhysicalMediaType.ApertureCard, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        #endregion

        #region FoundAllFiles

        [Fact]
        public void FoundAllFiles_Invalid_Filled()
        {
            string? outputDirectory = null;
            string outputFilename = string.Empty;
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.FoundAllFiles(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Equal(4, actual.Count);
        }

        [Fact]
        public void FoundAllFiles_Valid_Empty()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM");
            string outputFilename = "test.cue";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.FoundAllFiles(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        [Fact]
        public void FoundAllFiles_ValidZip_Empty()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM-zip");
            string outputFilename = "test.cue";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.FoundAllFiles(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        #endregion

        #region FoundAnyFiles

        [Fact]
        public void FoundAnyFiles_Invalid_Filled()
        {
            string? outputDirectory = null;
            string outputFilename = string.Empty;
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.FoundAnyFiles(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.False(actual);
        }

        [Fact]
        public void FoundAnyFiles_Valid_Empty()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM");
            string outputFilename = "test.cue";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.FoundAnyFiles(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.True(actual);
        }

        #endregion

        #region GetDeleteableFilePaths

        [Fact]
        public void GetDeleteableFilePaths_Invalid_Empty()
        {
            string? outputDirectory = null;
            string outputFilename = string.Empty;
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.GetDeleteableFilePaths(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        [Fact]
        public void GetDeleteableFilePaths_Valid_Single()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM");
            string outputFilename = "test.cue";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.GetDeleteableFilePaths(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Single(actual);
        }

        #endregion

        #region GetZippableFilePaths

        [Fact]
        public void GetZippableFilePaths_Invalid_Empty()
        {
            string? outputDirectory = null;
            string outputFilename = string.Empty;
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.GetZippableFilePaths(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        [Fact]
        public void GetZippableFilePaths_Valid_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM");
            string outputFilename = "test.cue";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.GetZippableFilePaths(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Equal(11, actual.Count);
        }

        #endregion

        #region GetPreservedFilePaths

        [Fact]
        public void GetPreservedFilePaths_Invalid_Empty()
        {
            string? outputDirectory = null;
            string outputFilename = string.Empty;
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.GetPreservedFilePaths(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Empty(actual);
        }

        [Fact]
        public void GetPreservedFilePaths_Valid_Filled()
        {
            string? outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM");
            string outputFilename = "test.cue";
            var processor = new Redumper(PhysicalSystem.IBMPCcompatible);
            var actual = processor.GetPreservedFilePaths(PhysicalMediaType.CDROM, outputDirectory, outputFilename);
            Assert.Equal(2, actual.Count);
            Assert.Contains(Path.Combine(outputDirectory, "test.cue"), actual);
            Assert.Contains(Path.Combine(outputDirectory, "test.log"), actual);
        }

        #endregion

        #region GetBCA

        [Fact]
        public void GetBCA_InvalidPath_Null()
        {
            string bcaPath = "INVALID";
            string? actual = Redumper.GetBCA(bcaPath);
            Assert.Null(actual);
        }

        [Fact]
        public void GetBCA_ValidPath_Formatted()
        {
            string expected = "0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n0001 0203 0405 0607 0809 0A0B 0C0D 0E0F\n";
            string bcaPath = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "DVD", "test.bca");

            string? actual = Redumper.GetBCA(bcaPath);
            Assert.NotNull(actual);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetBookType

        [Fact]
        public void GetBookType_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetBookType(log, out PhysicalMediaType? bookType, out bool recordable);
            Assert.False(actual);
            Assert.Null(bookType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetBookType_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetBookType(log, out PhysicalMediaType? bookType, out bool recordable);
            Assert.False(actual);
            Assert.Null(bookType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetBookType_Valid_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.DVD;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "DVD", "test.log");
            bool actual = Redumper.GetBookType(log, out PhysicalMediaType? bookType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, bookType);
            Assert.True(recordable);
        }

        #endregion

        #region GetCuesheet

        [Fact]
        public void GetCuesheet_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetCuesheet(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetCuesheet_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetCuesheet(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetCuesheet_Valid_Filled()
        {
            string? expected = "    cuesheet";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetCuesheet(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetDatfile

        [Fact]
        public void GetDatfile_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetDatfile(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetDatfile_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetDatfile(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetDatfile_Valid_Filled()
        {
            string? expected = "<rom name=\"INVALID\" size=\"12345\" crc=\"00000000\" md5=\"d41d8cd98f00b204e9800998ecf8427e\" sha1=\"da39a3ee5e6b4b0d3255bfef95601890afd80709\" />";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetDatfile(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetDiscProfile

        [Fact]
        public void GetDiscProfile_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetDiscProfile(log, out string? discProfile);
            Assert.False(actual);
            Assert.Null(discProfile);
        }

        [Fact]
        public void GetDiscProfile_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetDiscProfile(log, out string? discProfile);
            Assert.False(actual);
            Assert.Null(discProfile);
        }

        [Fact]
        public void GetDiscProfile_Valid_Filled()
        {
            string? expected = "CD-ROM";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetDiscProfile(log, out string? discProfile);
            Assert.True(actual);
            Assert.Equal(expected, discProfile);
        }

        #endregion

        #region GetDiscType

        [Fact]
        public void GetDiscType_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.False(actual);
            Assert.Null(discType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetDiscType_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.False(actual);
            Assert.Null(discType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetDiscType_BD_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.BluRay;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "BluRay", "test.log");
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, discType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetDiscType_BD_FromArguments_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.BluRay;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "BluRay-args", "test.log");
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, discType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetDiscType_BDR_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.BluRay;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "BDR", "test.log");
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, discType);
            Assert.True(recordable);
        }

        [Fact]
        public void GetDiscType_CD_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.CDROM;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, discType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetDiscType_DVD_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.DVD;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "DVD", "test.log");
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, discType);
            Assert.False(recordable);
        }

        [Fact]
        public void GetDiscType_HDDVD_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.HDDVD;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "HDDVD", "test.log");
            bool actual = Redumper.GetDiscType(log, out PhysicalMediaType? discType, out bool recordable);
            Assert.True(actual);
            Assert.Equal(expected, discType);
            Assert.False(recordable);
        }

        #endregion

        #region GetDiscTypeFromOmniDrive

        [Fact]
        public void GetDiscTypeFromOmniDrive_Empty_Null()
        {
            string log = string.Empty;
            PhysicalMediaType? actual = Redumper.GetDiscTypeFromOmniDrive(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetDiscTypeFromOmniDrive_Invalid_Null()
        {
            string log = "INVALID";
            PhysicalMediaType? actual = Redumper.GetDiscTypeFromOmniDrive(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetDiscTypeFromOmniDrive_XGD_Filled()
        {
            PhysicalMediaType? expected = PhysicalMediaType.XGD;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "XGD", "test.log");
            PhysicalMediaType? actual = Redumper.GetDiscTypeFromOmniDrive(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetDiscTypeFromProfile

        [Theory]
        [MemberData(nameof(GenerateGetDiscTypeFromProfileTestData))]
        public void GetDiscTypeFromProfileTest(string? profile, PhysicalMediaType? expectedType, bool expectedRecordable)
        {
            var actualType = Redumper.GetDiscTypeFromProfile(profile, out bool actualRecordable);
            Assert.Equal(expectedType, actualType);
            Assert.Equal(expectedRecordable, actualRecordable);
        }

        /// <summary>
        /// Generate a test set for GetDiscTypeFromStringsTest
        /// </summary>
        public static TheoryData<string?, PhysicalMediaType?, bool> GenerateGetDiscTypeFromProfileTestData()
        {
            return new TheoryData<string?, PhysicalMediaType?, bool>
            {
                { null, null, false },
                { "", null, false },
                { "INVALID", null, false },
                { "reserved", null, false },
                { "non removable disk", null, false },
                { "removable disk", null, false },
                { "MO erasable", null, true },
                { "MO write once", null, false },
                { "AS MO", null, false },
                { "CD-ROM", PhysicalMediaType.CDROM, false },
                { "CD-R", PhysicalMediaType.CDROM, true },
                { "CD-RW", PhysicalMediaType.CDROM, true },
                { "DVD-ROM", PhysicalMediaType.DVD, false },
                { "DVD-R", PhysicalMediaType.DVD, true },
                { "DVD-RAM", PhysicalMediaType.DVD, true },
                { "DVD-RW RO", PhysicalMediaType.DVD, true },
                { "DVD-RW", PhysicalMediaType.DVD, true },
                { "DVD-R DL", PhysicalMediaType.DVD, true },
                { "DVD-R DL LJR", PhysicalMediaType.DVD, true },
                { "DVD+RW", PhysicalMediaType.DVD, true },
                { "DVD+R", PhysicalMediaType.DVD, true },
                { "DDCD-ROM", PhysicalMediaType.CDROM, false },
                { "DDCD-R", PhysicalMediaType.CDROM, true },
                { "DDCD-RW", PhysicalMediaType.CDROM, true },
                { "DVD+RW DL", PhysicalMediaType.DVD, true },
                { "DVD+R DL", PhysicalMediaType.DVD, true },
                { "BD-ROM", PhysicalMediaType.BluRay, false },
                { "BD-R", PhysicalMediaType.BluRay, true },
                { "BD-R RRM", PhysicalMediaType.BluRay, true },
                { "BD-RW", PhysicalMediaType.BluRay , true},
                { "HD DVD-ROM", PhysicalMediaType.HDDVD, false },
                { "HD DVD-R", PhysicalMediaType.HDDVD, true },
                { "HD DVD-RAM", PhysicalMediaType.HDDVD, true },
                { "HD DVD-RW", PhysicalMediaType.HDDVD, true },
                { "HD DVD-R DL", PhysicalMediaType.HDDVD, true },
                { "HD DVD-RW DL", PhysicalMediaType.HDDVD, true },
                { "NINTENDO", PhysicalMediaType.NintendoWiiOpticalDisc, false },
                { "RESERVED5", PhysicalMediaType.NintendoWiiOpticalDisc, false },
                { "NON STANDARD", null, false },
            };
        }

        #endregion

        #region GetDVDProtection

        [Fact]
        public void GetDVDProtection_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetDVDProtection(log, includeAlways: true);
            Assert.Null(actual);
        }

        [Fact]
        public void GetDVDProtection_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetDVDProtection(log, includeAlways: true);
            Assert.Null(actual);
        }

        [Fact]
        public void GetDVDProtection_ValidNotAlways_Filled()
        {
            string? expected = "FILE Title Key: N/A\nDecrypted Disc Key: No Key\n";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetDVDProtection(log, includeAlways: false);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetDVDProtection_ValidAlways_Filled()
        {
            string? expected = "Region: 1 2 3 4 5 6 7 8\nCopyright Protection System Type: NONE\nFILE Title Key: N/A\nDecrypted Disc Key: No Key\n";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetDVDProtection(log, includeAlways: true);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetErrorCount

        [Fact]
        public void GetErrorCount_Empty_Null()
        {
            long expectedRedumpErrors = -1;
            long expectedC2Errors = -1;
            string log = string.Empty;
            bool actual = Redumper.GetErrorCount(log, out long redumpErrors, out long c2Errors);

            Assert.False(actual);
            Assert.Equal(expectedRedumpErrors, redumpErrors);
            Assert.Equal(expectedC2Errors, c2Errors);
        }

        [Fact]
        public void GetErrorCount_Invalid_Null()
        {
            long expectedRedumpErrors = -1;
            long expectedC2Errors = -1;
            string log = "INVALID";
            bool actual = Redumper.GetErrorCount(log, out long redumpErrors, out long c2Errors);

            Assert.False(actual);
            Assert.Equal(expectedRedumpErrors, redumpErrors);
            Assert.Equal(expectedC2Errors, c2Errors);
        }

        [Fact]
        public void GetErrorCount_Valid_Filled()
        {
            long expectedRedumpErrors = 12347;
            long expectedC2Errors = 12346;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetErrorCount(log, out long redumpErrors, out long c2Errors);

            Assert.True(actual);
            Assert.Equal(expectedRedumpErrors, redumpErrors);
            Assert.Equal(expectedC2Errors, c2Errors);
        }

        #endregion

        #region GetExtrasDatfile

        [Fact]
        public void GetExtrasDatfile_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetExtrasDatfile(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetExtrasDatfile_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetExtrasDatfile(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetExtrasDatfile_Valid_Filled()
        {
            string? expected = @"<rom name=""INVALID.dmi"" size=""12345"" crc=""00000000"" md5=""d41d8cd98f00b204e9800998ecf8427e"" sha1=""da39a3ee5e6b4b0d3255bfef95601890afd80709"" />
<rom name=""INVALID.pfi"" size=""12345"" crc=""00000000"" md5=""d41d8cd98f00b204e9800998ecf8427e"" sha1=""da39a3ee5e6b4b0d3255bfef95601890afd80709"" />
<rom name=""INVALID.ss"" size=""12345"" crc=""00000000"" md5=""d41d8cd98f00b204e9800998ecf8427e"" sha1=""da39a3ee5e6b4b0d3255bfef95601890afd80709"" />";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "DVD", "test.log");
            string? actual = Redumper.GetExtrasDatfile(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetGameCubeWiiInfo

        [Fact]
        public void GetGameCubeWiiInfo_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetGameCubeWiiInfo(log,
                out string? version,
                out string? serial,
                out string? title,
                out string? discNumber);

            Assert.False(actual);
            Assert.Null(version);
            Assert.Null(serial);
            Assert.Null(title);
            Assert.Null(discNumber);
        }

        [Fact]
        public void GetGameCubeWiiInfo_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetGameCubeWiiInfo(log,
                out string? version,
                out string? serial,
                out string? title,
                out string? discNumber);

            Assert.False(actual);
            Assert.Null(version);
            Assert.Null(serial);
            Assert.Null(title);
            Assert.Null(discNumber);
        }

        [Fact]
        public void GetGameCubeWiiInfo_Valid_Filled()
        {
            string? expectedVersion = "version";
            string? expectedSerial = "serial";
            string? expectedTitle = "title";
            string? expectedDiscNumber = "01";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetGameCubeWiiInfo(log,
                out string? version,
                out string? serial,
                out string? title,
                out string? discNumber);

            Assert.True(actual);
            Assert.Equal(expectedVersion, version);
            Assert.Equal(expectedSerial, serial);
            Assert.Equal(expectedTitle, title);
            Assert.Equal(expectedDiscNumber, discNumber);
        }

        #endregion

        #region GetGDROMHeader

        [Fact]
        public void GetGDROMHeader_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetGDROMHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region,
                out string? version);

            Assert.Null(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(region);
            Assert.Null(version);
        }

        [Fact]
        public void GetGDROMHeader_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetGDROMHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region,
                out string? version);

            Assert.Null(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(region);
            Assert.Null(version);
        }

        [Fact]
        public void GetGDROMHeader_Valid_Filled()
        {
            string? expected = "0000 TEST DATA\n0010 TEST DATA\n0020 TEST DATA\n0030 TEST DATA\n0040 TEST DATA\n0050 TEST DATA\n0060 TEST DATA\n0070 TEST DATA\n0080 TEST DATA\n0090 TEST DATA\n00A0 TEST DATA";
            string? expectedBuildDate = "date";
            string? expectedSerial = "serial";
            string? expectedRegion = "region";
            string? expectedVersion = "version";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetGDROMHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region,
                out string? version);

            Assert.Equal(expected, actual);
            Assert.Equal(expectedBuildDate, buildDate);
            Assert.Equal(expectedSerial, serial);
            Assert.Equal(expectedRegion, region);
            Assert.Equal(expectedVersion, version);
        }

        #endregion

        #region GetHardwareInfo

        [Fact]
        public void GetHardwareInfo_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetHardwareInfo(log,
                out string? manufacturer,
                out string? model,
                out string? firmware);

            Assert.False(actual);
            Assert.Null(manufacturer);
            Assert.Null(model);
            Assert.Null(firmware);
        }

        [Fact]
        public void GetHardwareInfo_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetHardwareInfo(log,
                out string? manufacturer,
                out string? model,
                out string? firmware);

            Assert.False(actual);
            Assert.Null(manufacturer);
            Assert.Null(model);
            Assert.Null(firmware);
        }

        [Fact]
        public void GetHardwareInfo_Valid_Filled()
        {
            string? expectedManufacturer = "manufacturer";
            string? expectedModel = "model";
            string? expectedFirmware = "revision (vendor), firmware";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetHardwareInfo(log,
                out string? manufacturer,
                out string? model,
                out string? firmware);

            Assert.True(actual);
            Assert.Equal(expectedManufacturer, manufacturer);
            Assert.Equal(expectedModel, model);
            Assert.Equal(expectedFirmware, firmware);
        }

        #endregion

        #region GetLayerbreaks

        [Fact]
        public void GetLayerbreaks_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetLayerbreaks(log,
                out string? layerbreak1,
                out string? layerbreak2,
                out string? layerbreak3);

            Assert.False(actual);
            Assert.Null(layerbreak1);
            Assert.Null(layerbreak2);
            Assert.Null(layerbreak3);
        }

        [Fact]
        public void GetLayerbreaks_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetLayerbreaks(log,
                out string? layerbreak1,
                out string? layerbreak2,
                out string? layerbreak3);

            Assert.False(actual);
            Assert.Null(layerbreak1);
            Assert.Null(layerbreak2);
            Assert.Null(layerbreak3);
        }

        [Fact]
        public void GetLayerbreaks_Valid_Filled()
        {
            string? expectedLayerbreak1 = "12345";
            string? expectedLayerbreak2 = "23456";
            string? expectedLayerbreak3 = "34567";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetLayerbreaks(log,
                out string? layerbreak1,
                out string? layerbreak2,
                out string? layerbreak3);

            Assert.True(actual);
            Assert.Equal(expectedLayerbreak1, layerbreak1);
            Assert.Equal(expectedLayerbreak2, layerbreak2);
            Assert.Equal(expectedLayerbreak3, layerbreak3);
        }

        #endregion

        #region GetMultisessionInformation

        [Fact]
        public void GetMultisessionInformation_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetMultisessionInformation(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetMultisessionInformation_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetMultisessionInformation(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetMultisessionInformation_Valid_Filled()
        {
            string? expected = "Session 1: 0-12344\nSession 2: 12345-23456";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetMultisessionInformation(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetPlayStationAntiModchipDetected

        [Fact]
        public void GetPlayStationAntiModchipDetected_Empty_Null()
        {
            string log = string.Empty;
            bool? actual = Redumper.GetPlayStationAntiModchipDetected(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationAntiModchipDetected_Invalid_Null()
        {
            string log = "INVALID";
            bool? actual = Redumper.GetPlayStationAntiModchipDetected(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationAntiModchipDetected_Valid_Filled()
        {
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool? actual = Redumper.GetPlayStationAntiModchipDetected(log);
            Assert.True(actual);
        }

        #endregion

        #region GetPlayStationEDCStatus

        [Fact]
        public void GetPlayStationEDCStatus_Empty_Null()
        {
            string log = string.Empty;
            bool? actual = Redumper.GetPlayStationEDCStatus(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationEDCStatus_Invalid_Null()
        {
            string log = "INVALID";
            bool? actual = Redumper.GetPlayStationEDCStatus(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationEDCStatus_Valid_Filled()
        {
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool? actual = Redumper.GetPlayStationEDCStatus(log);
            Assert.True(actual);
        }

        #endregion

        #region GetPlayStation123Info

        [Fact]
        public void GetPlayStation123Info_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetPlayStation123Info(log,
                out string? exeDate,
                out string? serial,
                out string? version);

            Assert.False(actual);
            Assert.Null(exeDate);
            Assert.Null(serial);
            Assert.Null(version);
        }

        [Fact]
        public void GetPlayStation123Info_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetPlayStation123Info(log,
                out string? exeDate,
                out string? serial,
                out string? version);

            Assert.False(actual);
            Assert.Null(exeDate);
            Assert.Null(serial);
            Assert.Null(version);
        }

        [Fact]
        public void GetPlayStation123Info_Valid_Filled()
        {
            string? expectedExeDate = "date";
            string? expectedSerial = "serial";
            string? expectedVersion = "version";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetPlayStation123Info(log,
                out string? exeDate,
                out string? serial,
                out string? version);

            Assert.True(actual);
            Assert.Equal(expectedExeDate, exeDate);
            Assert.Equal(expectedSerial, serial);
            Assert.Equal(expectedVersion, version);
        }

        #endregion

        // TODO: Write GetPlayStation45Info tests

        #region GetPlayStationLibCryptData

        [Fact]
        public void GetPlayStationLibCryptData_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetPlayStationLibCryptData(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationLibCryptData_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetPlayStationLibCryptData(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationLibCryptData_Valid_Filled()
        {
            string? expected = "MSF: 00\nMSF: 01\nMSF: 02";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetPlayStationLibCryptData(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetPlayStationLibCryptStatus

        [Fact]
        public void GetPlayStationLibCryptStatus_Empty_Null()
        {
            string log = string.Empty;
            bool? actual = Redumper.GetPlayStationLibCryptStatus(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationLibCryptStatus_Invalid_Null()
        {
            string log = "INVALID";
            bool? actual = Redumper.GetPlayStationLibCryptStatus(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStationLibCryptStatus_Valid_Filled()
        {
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool? actual = Redumper.GetPlayStationLibCryptStatus(log);
            Assert.True(actual);
        }

        #endregion

        #region GetPlayStation2Protection

        [Fact]
        public void GetPlayStation2Protection_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetPlayStation2Protection(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStation2Protection_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetPlayStation2Protection(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPlayStation2Protection_Valid_Filled()
        {
            string? expected = "PS2/Datel BIG.DAT, C2: 4361, range: 25-4385";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetPlayStation2Protection(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetPVD

        [Fact]
        public void GetPVD_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetPVD(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPVD_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetPVD(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetPVD_Valid_Filled()
        {
            string? expected = "0320 TEST DATA\n0330 TEST DATA\n0340 TEST DATA\n0350 TEST DATA\n0360 TEST DATA\n0370 TEST DATA";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetPVD(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetRingNonZeroDataStart

        [Fact]
        public void GetRingNonZeroDataStart_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetRingNonZeroDataStart(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetRingNonZeroDataStart_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetRingNonZeroDataStart(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetRingNonZeroDataStart_Valid_Filled()
        {
            string? expected = "12345";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetRingNonZeroDataStart(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetRingPerfectAudioOffset

        [Fact]
        public void GetRingPerfectAudioOffset_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetRingPerfectAudioOffset(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetRingPerfectAudioOffset_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetRingPerfectAudioOffset(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetRingPerfectAudioOffset_Valid_Filled()
        {
            string? expected = "+0";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetRingPerfectAudioOffset(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetSaturnBuildInfo

        [Fact]
        public void GetSaturnBuildInfo_Null_Null()
        {
            string? segaHeader = null;
            bool actual = Redumper.GetSaturnBuildInfo(segaHeader,
                out string? buildDate,
                out string? serial,
                out string? version);

            Assert.False(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(version);
        }

        [Fact]
        public void GetSaturnBuildInfo_Empty_Null()
        {
            string? segaHeader = string.Empty;
            bool actual = Redumper.GetSaturnBuildInfo(segaHeader,
                out string? buildDate,
                out string? serial,
                out string? version);

            Assert.False(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(version);
        }

        [Fact]
        public void GetSaturnBuildInfo_Invalid_Null()
        {
            string? segaHeader = "INVALID";
            bool actual = Redumper.GetSaturnBuildInfo(segaHeader,
                out string? buildDate,
                out string? serial,
                out string? version);

            Assert.False(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(version);
        }

        [Fact]
        public void GetSaturnBuildInfo_Valid_Filled()
        {
            string? expectedBuildDate = "1980-01-01";
            string? expectedSerial = "serial";
            string? expectedVersion = "ersio";

            string? segaHeader = "LINE0\nLINE1\nLINE2XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXserial    versio\nLINE3XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX19800101";
            bool actual = Redumper.GetSaturnBuildInfo(segaHeader,
                 out string? buildDate,
                 out string? serial,
                 out string? version);

            Assert.True(actual);
            Assert.Equal(expectedBuildDate, buildDate);
            Assert.Equal(expectedSerial, serial);
            Assert.Equal(expectedVersion, version);
        }

        #endregion

        #region GetSaturnHeader

        [Fact]
        public void GetSaturnHeader_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetSaturnHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region,
                out string? version);

            Assert.Null(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(region);
            Assert.Null(version);
        }

        [Fact]
        public void GetSaturnHeader_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetSaturnHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region,
                out string? version);

            Assert.Null(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(region);
            Assert.Null(version);
        }

        [Fact]
        public void GetSaturnHeader_Valid_Filled()
        {
            string? expected = "0000 TEST DATA\n0010 TEST DATA\n0020 TEST DATA\n0030 TEST DATA\n0040 TEST DATA\n0050 TEST DATA\n0060 TEST DATA\n0070 TEST DATA\n0080 TEST DATA\n0090 TEST DATA\n00A0 TEST DATA\n00B0 TEST DATA\n00C0 TEST DATA\n00D0 TEST DATA\n00E0 TEST DATA\n00F0 TEST DATA";
            string? expectedBuildDate = "date";
            string? expectedSerial = "serial";
            string? expectedRegion = "region";
            string? expectedVersion = "version";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetSaturnHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region,
                out string? version);

            Assert.Equal(expected, actual);
            Assert.Equal(expectedBuildDate, buildDate);
            Assert.Equal(expectedSerial, serial);
            Assert.Equal(expectedRegion, region);
            Assert.Equal(expectedVersion, version);
        }

        #endregion

        #region GetSCSIErrorCount

        [Fact]
        public void GetSCSIErrorCount_Empty_Null()
        {
            long expected = -1;
            string log = string.Empty;
            long actual = Redumper.GetSCSIErrorCount(log);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetSCSIErrorCount_Invalid_Null()
        {
            long expected = -1;
            string log = "INVALID";
            long actual = Redumper.GetSCSIErrorCount(log);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetSCSIErrorCount_Valid_Filled()
        {
            long expected = 23456;
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            long actual = Redumper.GetSCSIErrorCount(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetSecuROMData

        [Fact]
        public void GetSecuROMData_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetSecuROMData(log, out var securomScheme);
            Assert.Null(actual);
            Assert.Equal(SecuROMScheme.None, securomScheme);
        }

        [Fact]
        public void GetSecuROMData_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetSecuROMData(log, out var securomScheme);
            Assert.Null(actual);
            Assert.Equal(SecuROMScheme.None, securomScheme);
        }

        [Fact]
        public void GetSecuROMData_Valid_Filled()
        {
            string? expected = "MSF: 00\nMSF: 01\nMSF: 02";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetSecuROMData(log, out var securomScheme);
            Assert.Equal(expected, actual);
            Assert.Equal(SecuROMScheme.Unknown, securomScheme);
        }

        #endregion

        #region GetSegaCDHeader

        [Fact]
        public void GetSegaCDHeader_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetSegaCDHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region);

            Assert.Null(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(region);
        }

        [Fact]
        public void GetSegaCDHeader_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetSegaCDHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region);

            Assert.Null(actual);
            Assert.Null(buildDate);
            Assert.Null(serial);
            Assert.Null(region);
        }

        [Fact]
        public void GetSegaCDHeader_Valid_Filled()
        {
            string? expected = "0100 TEST DATA\n0110 TEST DATA\n0120 TEST DATA\n0130 TEST DATA\n0140 TEST DATA\n0150 TEST DATA\n0160 TEST DATA\n0170 TEST DATA\n0180 TEST DATA\n0190 TEST DATA\n01A0 TEST DATA";
            string? expectedBuildDate = "date";
            string? expectedSerial = "serial";
            string? expectedRegion = "region";

            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetSegaCDHeader(log,
                out string? buildDate,
                out string? serial,
                out string? region);

            Assert.Equal(expected, actual);
            Assert.Equal(expectedBuildDate, buildDate);
            Assert.Equal(expectedSerial, serial);
            Assert.Equal(expectedRegion, region);
        }

        #endregion

        #region GetUniversalHash

        [Fact]
        public void GetUniversalHash_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetUniversalHash(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetUniversalHash_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetUniversalHash(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetUniversalHash_Valid_Filled()
        {
            string? expected = "da39a3ee5e6b4b0d3255bfef95601890afd80709";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetUniversalHash(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetParameters

        [Fact]
        public void GetParameters_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetParameters(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetParameters_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetParameters(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetParameters_Valid_Filled()
        {
            string? expected = "cd --verbose";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetParameters(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetVersion

        [Fact]
        public void GetVersion_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetVersion(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetVersion_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetVersion(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetVersion_Valid_Filled()
        {
            string? expected = "v1980.01.01 build_000";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetVersion(log);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetVolumeLabels

        [Fact]
        public void GetVolumeLabels_Empty_Null()
        {
            string log = string.Empty;
            bool actual = Redumper.GetVolumeLabels(log, out Dictionary<string, List<string>> volLabels);

            Assert.False(actual);
            Assert.Empty(volLabels);
        }

        [Fact]
        public void GetVolumeLabels_Invalid_Null()
        {
            string log = "INVALID";
            bool actual = Redumper.GetVolumeLabels(log, out Dictionary<string, List<string>> volLabels);

            Assert.False(actual);
            Assert.Empty(volLabels);
        }

        [Fact]
        public void GetVolumeLabels_Valid_Filled()
        {
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            bool actual = Redumper.GetVolumeLabels(log, out Dictionary<string, List<string>> volLabels);

            Assert.True(actual);

            bool hasIso = volLabels.TryGetValue("label1", out List<string>? isoLabels);
            Assert.True(hasIso);
            Assert.NotNull(isoLabels);
            string isoLabel = Assert.Single(isoLabels);
            Assert.Equal("ISO", isoLabel);

            bool hasHfs = volLabels.TryGetValue("Label2", out List<string>? hfsLabels);
            Assert.True(hasHfs);
            Assert.NotNull(hfsLabels);
            string hfsLabel = Assert.Single(hfsLabels);
            Assert.Equal("HFS", hfsLabel);
        }

        #endregion

        #region GetWriteOffset

        [Fact]
        public void GetWriteOffset_Empty_Null()
        {
            string log = string.Empty;
            string? actual = Redumper.GetWriteOffset(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetWriteOffset_Invalid_Null()
        {
            string log = "INVALID";
            string? actual = Redumper.GetWriteOffset(log);
            Assert.Null(actual);
        }

        [Fact]
        public void GetWriteOffset_Valid_Filled()
        {
            string? expected = "+0";
            string log = Path.Combine(Environment.CurrentDirectory, "TestData", "Redumper", "CDROM", "test.log");
            string? actual = Redumper.GetWriteOffset(log);
            Assert.Equal(expected, actual);
        }

        #endregion
    }
}
