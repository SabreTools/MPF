using MPF.Frontend.Tools;
using SabreTools.RedumpLib.Data;
using Xunit;

namespace MPF.Frontend.Test.Tools
{
    public class FrontendToolTests
    {
        #region GetDefaultSpeedForPhysicalMediaType

        [Theory]
        [MemberData(nameof(GenerateGetDefaultSpeedForPhysicalMediaTypeSegmentedTestData))]
        public void GetDefaultSpeedForPhysicalMediaTypeSegmentedTest(PhysicalMediaType? mediaType, int expected)
        {
            var options = new Options();
            options.Dumping.DumpSpeeds.CD = 72;
            options.Dumping.DumpSpeeds.DVD = 24;
            options.Dumping.DumpSpeeds.HDDVD = 24;
            options.Dumping.DumpSpeeds.Bluray = 16;

            int actual = FrontendTool.GetDefaultSpeedForPhysicalMediaType(mediaType, options);
            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// Generate a test set for GetDefaultSpeedForPhysicalMediaTypeSegmentedTest
        /// </summary>
        public static TheoryData<PhysicalMediaType?, int> GenerateGetDefaultSpeedForPhysicalMediaTypeSegmentedTestData()
        {
            return new TheoryData<PhysicalMediaType?, int>
            {
                { null, 72 },
                { PhysicalMediaType.CDROM, 72 },
                { PhysicalMediaType.GDROM, 72 },
                { PhysicalMediaType.DVD, 24 },
                { PhysicalMediaType.NintendoGameCubeGameDisc, 24 },
                { PhysicalMediaType.NintendoWiiOpticalDisc, 24 },
                { PhysicalMediaType.XGD, 24 },
                { PhysicalMediaType.HDDVD, 24 },
                { PhysicalMediaType.BluRay, 16 },
                { PhysicalMediaType.NintendoWiiUOpticalDisc, 16 },
            };
        }

        #endregion

        #region GetNeededSpace

        [Theory]
        // Unknown size
        [InlineData(null, 0, 1073741824)]
        [InlineData(InternalDriveType.Optical, 0, 1073741824)]
        [InlineData(InternalDriveType.HardDisk, -1, 1073741824)]
        // CDs, including an 80 minute CD in raw sectors
        [InlineData(InternalDriveType.Optical, 2899968, 1082441728)]
        [InlineData(InternalDriveType.Optical, 846720000, 3613901824)]
        [InlineData(InternalDriveType.Optical, 1073741824, 4294967296)]
        // DVDs
        [InlineData(InternalDriveType.Optical, 1073743872, 3221229568)]
        [InlineData(InternalDriveType.Optical, 8543666176, 18161074176)]
        [InlineData(InternalDriveType.Optical, 8589934592, 18253611008)]
        // Larger discs
        [InlineData(InternalDriveType.Optical, 8589936640, 9663678464)]
        [InlineData(InternalDriveType.Optical, 50050629632, 51124371456)]
        // Other drives
        [InlineData(InternalDriveType.Floppy, 1474560, 1474560)]
        [InlineData(InternalDriveType.Removable, 512110592, 512110592)]
        [InlineData(InternalDriveType.HardDisk, 500107862016, 500107862016)]
        public void GetNeededSpaceTest(InternalDriveType? driveType, long size, long expected)
        {
            long actual = FrontendTool.GetNeededSpace(driveType, size);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region GetPhysicalSystemFromVolumeLabel

        [Theory]
        [MemberData(nameof(GeneratePhysicalSystemFromVolumeLabelData))]
        public void GetPhysicalSystemFromVolumeLabelTest(string? volumeLabel, PhysicalSystem? expected)
        {
            PhysicalSystem? actual = FrontendTool.GetPhysicalSystemFromVolumeLabel(volumeLabel);
            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// Generate a test set for GetPhysicalSystemFromVolumeLabelTest
        /// </summary>
        public static TheoryData<string?, PhysicalSystem?> GeneratePhysicalSystemFromVolumeLabelData()
        {
            return new TheoryData<string?, PhysicalSystem?>
            {
                { null, null },
                { "", null },
                { "Audio CD", PhysicalSystem.AudioCD },
                { "SEP13011042", PhysicalSystem.MicrosoftXbox },
                { "SEP13011042072", PhysicalSystem.MicrosoftXbox },
                { "XBOX360", PhysicalSystem.MicrosoftXbox360 },
                { "XGD2DVD_NTSC", PhysicalSystem.MicrosoftXbox360 },
                { "Sega_CD", PhysicalSystem.SegaMegaCDSegaCD },
                { "PS3VOLUME", PhysicalSystem.SonyPlayStation3 },
                { "PS4VOLUME", PhysicalSystem.SonyPlayStation4 },
                { "PS5VOLUME", PhysicalSystem.SonyPlayStation5 },
            };
        }

        #endregion

        #region NormalizeDiscTitle

        // TODO: Write NormalizeDiscTitle(string?, LanguageCode?[]?) test
        // TODO: Write NormalizeDiscTitle(string?, LanguageCode?) test

        #endregion
    }
}
