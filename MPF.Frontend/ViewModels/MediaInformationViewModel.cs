using System;
using System.Collections.Generic;
using MPF.Frontend.ComboBoxItems;
using SabreTools.RedumpLib.Data;

namespace MPF.Frontend.ViewModels
{
    public class MediaInformationViewModel
    {
        #region Fields

        #region Common Info Tab

        #region Common Media Information

        public string? FullyMatchedIDs
        {
            get
            {
                if (SubmissionInfo.FullyMatchedIDs is null)
                    return null;

                return string.Join(", ", [.. SubmissionInfo.FullyMatchedIDs.ConvertAll(i => i.ToString())]);
            }
        }

        public bool FullyMatchedIDsVisible => FullyMatchedIDs is not null && FullyMatchedIDs.Length > 0;

        public string? Title
        {
            get => SubmissionInfo.DiscIdentity.Title;
            set => SubmissionInfo.DiscIdentity.Title = value;
        }

        public string? AlternativeTitle
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.AlternativeTitle, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.AlternativeTitle] = value ?? string.Empty;
        }

        public string? ForeignTitle
        {
            get => SubmissionInfo.DiscIdentity.ForeignTitle;
            set => SubmissionInfo.DiscIdentity.ForeignTitle = value;
        }

        public string? AlternativeForeignTitle
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.AlternativeForeignTitle, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.AlternativeForeignTitle] = value ?? string.Empty;
        }

        public string? DiscNumber
        {
            get => SubmissionInfo.DiscIdentity.DiscNumber;
            set => SubmissionInfo.DiscIdentity.DiscNumber = value;
        }

        public string? DiscTitle
        {
            get => SubmissionInfo.DiscIdentity.DiscTitle;
            set => SubmissionInfo.DiscIdentity.DiscTitle = value;
        }

        public string? DiscTitleNonLatin
        {
            get => SubmissionInfo.DiscIdentity.ForeignDiscTitle;
            set => SubmissionInfo.DiscIdentity.ForeignDiscTitle = value;
        }

        public DiscCategory? Category
        {
            get => SubmissionInfo.DiscIdentity.Category;
            set => SubmissionInfo.DiscIdentity.Category = value;
        }

        #endregion

        #region Versions and Editions

        public string? DiscSerials
        {
            get => SubmissionInfo.DiscIdentifiers.DiscSerials;
            set => SubmissionInfo.DiscIdentifiers.DiscSerials = value;
        }

        public string? Version
        {
            get => SubmissionInfo.DiscIdentifiers.Version;
            set => SubmissionInfo.DiscIdentifiers.Version = value;
        }

        public string? Editions
        {
            get => SubmissionInfo.DiscIdentifiers.Editions;
            set => SubmissionInfo.DiscIdentifiers.Editions = value;
        }

        public string? EditionNonLatin
        {
            get => SubmissionInfo.DiscIdentifiers.ForeignEditions;
            set => SubmissionInfo.DiscIdentifiers.ForeignEditions = value;
        }

        #endregion

        #region Extras

        public string? Comments
        {
            get => SubmissionInfo.DumpMetadata.Comments;
            set => SubmissionInfo.DumpMetadata.Comments = value;
        }

        #endregion

        #endregion

        #region Contents Tab

        public string? Protection
        {
            get => SubmissionInfo.DumpMetadata.Protection;
            set => SubmissionInfo.DumpMetadata.Protection = value;
        }

        public string? GeneralContent
        {
            get => SubmissionInfo.DumpMetadata.Contents;
            set => SubmissionInfo.DumpMetadata.Contents = value;
        }

        public string? Applications
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.Applications, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.Applications] = value ?? string.Empty;
        }

        public string? Games
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.Games, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.Games] = value ?? string.Empty;
        }

        public string? NetYarozeGames
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.NetYarozeGames, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.NetYarozeGames] = value ?? string.Empty;
        }

        public bool NetYarozeGamesVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation;

        public string? PlayableDemos
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.PlayableDemos, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.PlayableDemos] = value ?? string.Empty;
        }

        public string? RollingDemos
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.RollingDemos, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.RollingDemos] = value ?? string.Empty;
        }

        public string? TechDemos
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.TechDemos, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.TechDemos] = value ?? string.Empty;
        }

        public string? GameFootage
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.GameFootage, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.GameFootage] = value ?? string.Empty;
        }

        public string? Videos
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.Videos, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.Videos] = value ?? string.Empty;
        }

        public string? Patches
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.Patches, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.Patches] = value ?? string.Empty;
        }

        public string? Savegames
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.Savegames, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.Savegames] = value ?? string.Empty;
        }

        public string? Extras
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.ContentsSpecialFields.TryGetValue(SiteCode.Extras, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.ContentsSpecialFields[SiteCode.Extras] = value ?? string.Empty;
        }

        #endregion

        #region Identifiers Tab

        #region Physical Identifiers

        public string? Barcodes
        {
            get => SubmissionInfo.DiscIdentifiers.Barcodes;
            set => SubmissionInfo.DiscIdentifiers.Barcodes = value;
        }

        public string? DiscHologramIDASP
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.DiscHologramID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.DiscHologramID] = value ?? string.Empty;
        }

        public bool DiscHologramIDASPVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.AudioCD
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.DVDVideo
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.IBMPCcompatible
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.MicrosoftXbox
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.MicrosoftXbox360
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.MicrosoftXboxOne
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.MicrosoftXboxSeriesXS;

        public string? DNASDiscID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.DNASDiscID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.DNASDiscID] = value ?? string.Empty;
        }

        public bool DNASDiscIDVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation2;

        public string? ISBN
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.ISBN, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.ISBN] = value ?? string.Empty;
        }

        public string? ISSN
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.ISSN, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.ISSN] = value ?? string.Empty;
        }

        public string? NintendoCoverID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.CoverID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.CoverID] = value ?? string.Empty;
        }

        public bool NintendoCoverIDVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.NintendoGameCube
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.NintendoWii;

        public string? SonyDiscID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.DiscID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.DiscID] = value ?? string.Empty;
        }

        public bool SonyDiscIDVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation2
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation3
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation4
            || SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation5;

        public string? BBFCRegistrationNumber
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.BBFCRegistrationNumber, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.BBFCRegistrationNumber] = value ?? string.Empty;
        }

        public string? PEGIID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.PEGIID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.PEGIID] = value ?? string.Empty;
        }

        public string? VETSFBID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.VETSFBID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.VETSFBID] = value ?? string.Empty;
        }

        #endregion

        #region Publisher Identifiers

        public string? TwoKGamesID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.TwoKGamesID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.TwoKGamesID] = value ?? string.Empty;
        }

        public string? AcclaimID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.AcclaimID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.AcclaimID] = value ?? string.Empty;
        }

        public string? AccoladeID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.AccoladeID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.AccoladeID] = value ?? string.Empty;
        }

        public string? ActivisionID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.ActivisionID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.ActivisionID] = value ?? string.Empty;
        }

        public string? BandaiID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.BandaiID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.BandaiID] = value ?? string.Empty;
        }

        public string? BethesdaID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.BethesdaID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.BethesdaID] = value ?? string.Empty;
        }

        public string? CDProjektID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.CDProjektID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.CDProjektID] = value ?? string.Empty;
        }

        public string? DisneyInteractiveID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.DisneyInteractiveID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.DisneyInteractiveID] = value ?? string.Empty;
        }

        public string? EidosID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.EidosID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.EidosID] = value ?? string.Empty;
        }

        public string? ElectronicArtsID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.ElectronicArtsID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.ElectronicArtsID] = value ?? string.Empty;
        }

        public string? FoxInteractiveID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.FoxInteractiveID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.FoxInteractiveID] = value ?? string.Empty;
        }

        public string? GTInteractiveID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.GTInteractiveID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.GTInteractiveID] = value ?? string.Empty;
        }

        public string? InterplayID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.InterplayID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.InterplayID] = value ?? string.Empty;
        }

        public string? JASRACID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.JASRACID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.JASRACID] = value ?? string.Empty;
        }

        public string? KingRecordsID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.KingRecordsID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.KingRecordsID] = value ?? string.Empty;
        }

        public string? KoeiID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.KoeiID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.KoeiID] = value ?? string.Empty;
        }

        public string? KonamiID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.KonamiID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.KonamiID] = value ?? string.Empty;
        }

        public string? LucasArtsID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.LucasArtsID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.LucasArtsID] = value ?? string.Empty;
        }

        public string? MicrosoftID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.MicrosoftID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.MicrosoftID] = value ?? string.Empty;
        }

        public string? NaganoID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.NaganoID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.NaganoID] = value ?? string.Empty;
        }

        public string? NamcoID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.NamcoID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.NamcoID] = value ?? string.Empty;
        }

        public string? NipponIchiSoftwareID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.NipponIchiSoftwareID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.NipponIchiSoftwareID] = value ?? string.Empty;
        }

        public string? OriginID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.OriginID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.OriginID] = value ?? string.Empty;
        }

        public string? PonyCanyonID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.PonyCanyonID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.PonyCanyonID] = value ?? string.Empty;
        }

        public string? SegaID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.SegaID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.SegaID] = value ?? string.Empty;
        }

        public string? SelenID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.SelenID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.SelenID] = value ?? string.Empty;
        }

        public string? SierraID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.SierraID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.SierraID] = value ?? string.Empty;
        }

        public string? TaitoID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.TaitoID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.TaitoID] = value ?? string.Empty;
        }

        public string? UbisoftID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.UbisoftID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.UbisoftID] = value ?? string.Empty;
        }

        public string? ValveID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.ValveID, out var value))
                    return value;

                return null;
            }
            set => SubmissionInfo.DumpMetadata.CommentsSpecialFields[SiteCode.ValveID] = value ?? string.Empty;
        }

        #endregion

        #endregion

        #region Ringcodes

        public bool EnableRingcodeTabs
        {
            get => _options.Processing.MediaInformation.EnableTabsInInputFields;
        }

        #region Layer 0

        public bool Layer0InfoPanelVisible
        {
            get
            {
#pragma warning disable IDE0010
                switch (SubmissionInfo?.DiscIdentity?.Media)
                {
                    case MediaType.CD:
                    case MediaType.GDROM:
                        return true;

                    case MediaType.DVD5:
                    case MediaType.DVD9:
                    case MediaType.HDDVDSL:
                    case MediaType.HDDVDDL:
                    case MediaType.BD25:
                    case MediaType.BD33:
                    case MediaType.BD50:
                    case MediaType.BD66:
                    case MediaType.BD100:
                    case MediaType.BD128:
                    case MediaType.NintendoGameCubeGameDisc:
                    case MediaType.NintendoWiiOpticalDiscSL:
                    case MediaType.NintendoWiiOpticalDiscDL:
                    case MediaType.NintendoWiiUOpticalDiscSL:
                        return true;

                    case MediaType.UMDSL:
                    case MediaType.UMDDL:
                        return true;

                    // Allow all possible fields for unknown media types
                    case MediaType.NONE:
                        return true;

                    // Nothing else shows this layer
                    default:
                        return false;
                }
#pragma warning restore IDE0010
            }
        }

        public string? Layer0MasteringCode
        {
            get => SubmissionInfo.RingCodes.Layer0MasteringCode;
            set => SubmissionInfo.RingCodes.Layer0MasteringCode = value;
        }

        public string? Layer0MasteringSID
        {
            get => SubmissionInfo.RingCodes.Layer0MasteringSID;
            set => SubmissionInfo.RingCodes.Layer0MasteringSID = value;
        }

        public string? Layer0Toolstamps
        {
            get => SubmissionInfo.RingCodes.Layer0Toolstamps;
            set => SubmissionInfo.RingCodes.Layer0Toolstamps = value;
        }

        public string? Layer0MouldSIDs
        {
            get => SubmissionInfo.RingCodes.Layer0MouldSIDs;
            set => SubmissionInfo.RingCodes.Layer0MouldSIDs = value;
        }

        public string? Layer0AdditionalMoulds
        {
            get => SubmissionInfo.RingCodes.Layer0AdditionalMoulds;
            set => SubmissionInfo.RingCodes.Layer0AdditionalMoulds = value;
        }

        #endregion

        #region Layer 1

        public bool Layer1InfoPanelVisible
        {
            get
            {
#pragma warning disable IDE0010
                switch (SubmissionInfo?.DiscIdentity?.Media)
                {
                    case MediaType.CD:
                    case MediaType.GDROM:
                        return false;

                    case MediaType.DVD5:
                    case MediaType.DVD9:
                    case MediaType.HDDVDSL:
                    case MediaType.HDDVDDL:
                    case MediaType.BD25:
                    case MediaType.BD33:
                    case MediaType.BD50:
                    case MediaType.BD66:
                    case MediaType.BD100:
                    case MediaType.BD128:
                    case MediaType.NintendoGameCubeGameDisc:
                    case MediaType.NintendoWiiOpticalDiscSL:
                    case MediaType.NintendoWiiOpticalDiscDL:
                    case MediaType.NintendoWiiUOpticalDiscSL:
                        // Quad-layer discs
                        if (SubmissionInfo?.DiscIdentifiers.Layerbreak3 != default(long))
                            return true;

                        // Triple-layer discs
                        else if (SubmissionInfo?.DiscIdentifiers.Layerbreak2 != default(long))
                            return true;

                        // Double-layer discs
                        else if (SubmissionInfo?.DiscIdentifiers.Layerbreak1 != default(long))
                            return true;

                        // Single-layer discs
                        else
                            return false;

                    case MediaType.UMDSL:
                    case MediaType.UMDDL:
                        return true;

                    // Allow all possible fields for unknown media types
                    case MediaType.NONE:
                        return true;

                    // Nothing else shows this layer
                    default:
                        return false;
                }
#pragma warning restore IDE0010
            }
        }

        public string? Layer1MasteringCode
        {
            get => SubmissionInfo.RingCodes.Layer1MasteringCode;
            set => SubmissionInfo.RingCodes.Layer1MasteringCode = value;
        }

        public string? Layer1MasteringSID
        {
            get => SubmissionInfo.RingCodes.Layer1MasteringSID;
            set => SubmissionInfo.RingCodes.Layer1MasteringSID = value;
        }

        public string? Layer1Toolstamps
        {
            get => SubmissionInfo.RingCodes.Layer1Toolstamps;
            set => SubmissionInfo.RingCodes.Layer1Toolstamps = value;
        }

        #endregion

        #region Layer 2

        public bool Layer2InfoPanelVisible
        {
            get
            {
#pragma warning disable IDE0010
                switch (SubmissionInfo?.DiscIdentity?.Media)
                {
                    case MediaType.CD:
                    case MediaType.GDROM:
                        return false;

                    case MediaType.DVD5:
                    case MediaType.DVD9:
                    case MediaType.HDDVDSL:
                    case MediaType.HDDVDDL:
                    case MediaType.BD25:
                    case MediaType.BD33:
                    case MediaType.BD50:
                    case MediaType.BD66:
                    case MediaType.BD100:
                    case MediaType.BD128:
                    case MediaType.NintendoGameCubeGameDisc:
                    case MediaType.NintendoWiiOpticalDiscSL:
                    case MediaType.NintendoWiiOpticalDiscDL:
                    case MediaType.NintendoWiiUOpticalDiscSL:
                        // Quad-layer discs
                        if (SubmissionInfo?.DiscIdentifiers.Layerbreak3 != default(long))
                            return true;

                        // Triple-layer discs
                        else if (SubmissionInfo?.DiscIdentifiers.Layerbreak2 != default(long))
                            return true;

                        // Double-layer discs
                        else if (SubmissionInfo?.DiscIdentifiers.Layerbreak1 != default(long))
                            return false;

                        // Single-layer discs
                        else
                            return false;

                    case MediaType.UMDSL:
                    case MediaType.UMDDL:
                        return false;

                    // Allow all possible fields for unknown media types
                    case MediaType.NONE:
                        return true;

                    // Nothing else shows this layer
                    default:
                        return false;
                }
#pragma warning restore IDE0010
            }
        }

        public string? Layer2MasteringCode
        {
            get => SubmissionInfo.RingCodes.Layer2MasteringCode;
            set => SubmissionInfo.RingCodes.Layer2MasteringCode = value;
        }

        public string? Layer2MasteringSID
        {
            get => SubmissionInfo.RingCodes.Layer2MasteringSID;
            set => SubmissionInfo.RingCodes.Layer2MasteringSID = value;
        }

        public string? Layer2Toolstamps
        {
            get => SubmissionInfo.RingCodes.Layer2Toolstamps;
            set => SubmissionInfo.RingCodes.Layer2Toolstamps = value;
        }

        #endregion

        #region Layer 3

        public bool Layer3InfoPanelVisible
        {
            get
            {
#pragma warning disable IDE0010
                switch (SubmissionInfo?.DiscIdentity?.Media)
                {
                    case MediaType.CD:
                    case MediaType.GDROM:
                        return false;

                    case MediaType.DVD5:
                    case MediaType.DVD9:
                    case MediaType.HDDVDSL:
                    case MediaType.HDDVDDL:
                    case MediaType.BD25:
                    case MediaType.BD33:
                    case MediaType.BD50:
                    case MediaType.BD66:
                    case MediaType.BD100:
                    case MediaType.BD128:
                    case MediaType.NintendoGameCubeGameDisc:
                    case MediaType.NintendoWiiOpticalDiscSL:
                    case MediaType.NintendoWiiOpticalDiscDL:
                    case MediaType.NintendoWiiUOpticalDiscSL:
                        // Quad-layer discs
                        if (SubmissionInfo?.DiscIdentifiers.Layerbreak3 != default(long))
                            return true;

                        // Triple-layer discs
                        else if (SubmissionInfo?.DiscIdentifiers.Layerbreak2 != default(long))
                            return false;

                        // Double-layer discs
                        else if (SubmissionInfo?.DiscIdentifiers.Layerbreak1 != default(long))
                            return false;

                        // Single-layer discs
                        else
                            return false;

                    case MediaType.UMDSL:
                    case MediaType.UMDDL:
                        return false;

                    // Allow all possible fields for unknown media types
                    case MediaType.NONE:
                        return true;

                    // Nothing else shows this layer
                    default:
                        return false;
                }
#pragma warning restore IDE0010
            }
        }

        public string? Layer3MasteringCode
        {
            get => SubmissionInfo.RingCodes.Layer3MasteringCode;
            set => SubmissionInfo.RingCodes.Layer3MasteringCode = value;
        }

        public string? Layer3MasteringSID
        {
            get => SubmissionInfo.RingCodes.Layer3MasteringSID;
            set => SubmissionInfo.RingCodes.Layer3MasteringSID = value;
        }

        public string? Layer3Toolstamps
        {
            get => SubmissionInfo.RingCodes.Layer3Toolstamps;
            set => SubmissionInfo.RingCodes.Layer3Toolstamps = value;
        }

        #endregion

        #region Label Side

        public bool LabelSideInfoPanelVisible
        {
            get
            {
#pragma warning disable IDE0010
                switch (SubmissionInfo?.DiscIdentity?.Media)
                {
                    case MediaType.CD:
                    case MediaType.GDROM:
                        return true;

                    case MediaType.DVD5:
                    case MediaType.DVD9:
                    case MediaType.HDDVDSL:
                    case MediaType.HDDVDDL:
                    case MediaType.BD25:
                    case MediaType.BD33:
                    case MediaType.BD50:
                    case MediaType.BD66:
                    case MediaType.BD100:
                    case MediaType.BD128:
                    case MediaType.NintendoGameCubeGameDisc:
                    case MediaType.NintendoWiiOpticalDiscSL:
                    case MediaType.NintendoWiiOpticalDiscDL:
                    case MediaType.NintendoWiiUOpticalDiscSL:
                        return true;

                    case MediaType.UMDSL:
                    case MediaType.UMDDL:
                        return true;

                    // Allow all possible fields for unknown media types
                    case MediaType.NONE:
                        return true;

                    // Nothing else shows this layer
                    default:
                        return false;
                }
#pragma warning restore IDE0010
            }
        }

        public string? LabelSideMasteringCode
        {
            get => SubmissionInfo.RingCodes.LabelSideMasteringCode;
            set => SubmissionInfo.RingCodes.LabelSideMasteringCode = value;
        }

        public string? LabelSideMasteringSID
        {
            get => SubmissionInfo.RingCodes.LabelSideMasteringSID;
            set => SubmissionInfo.RingCodes.LabelSideMasteringSID = value;
        }

        public string? LabelSideToolstamps
        {
            get => SubmissionInfo.RingCodes.LabelSideToolstamps;
            set => SubmissionInfo.RingCodes.LabelSideToolstamps = value;
        }

        public string? LabelSideMouldSIDs
        {
            get => SubmissionInfo.RingCodes.LabelSideMouldSIDs;
            set => SubmissionInfo.RingCodes.LabelSideMouldSIDs = value;
        }

        public string? LabelSideAdditionalMoulds
        {
            get => SubmissionInfo.RingCodes.LabelSideAdditionalMoulds;
            set => SubmissionInfo.RingCodes.LabelSideAdditionalMoulds = value;
        }

        #endregion

        #endregion

        #region Read-Only Info

        public string? PartiallyMatchedIDs
        {
            get
            {
                if (SubmissionInfo.PartiallyMatchedIDs is null)
                    return null;

                return string.Join(", ", [.. SubmissionInfo.PartiallyMatchedIDs.ConvertAll(i => i.ToString())]);
            }
        }

        public bool PartiallyMatchedIDsVisible => PartiallyMatchedIDs is not null && PartiallyMatchedIDs.Length > 0;

        public string? Dat
        {
            get => SubmissionInfo.DumpMetadata.Dat;
        }

        public bool DatVisible => !string.IsNullOrEmpty(Dat);

        public string? Layerbreak
        {
            get
            {
                if (SubmissionInfo.DiscIdentifiers.Layerbreak1 == default)
                    return null;

                return SubmissionInfo.DiscIdentifiers.Layerbreak1.ToString();
            }
        }

        public bool LayerbreakVisible => !string.IsNullOrEmpty(Layerbreak);

        public string? Layerbreak2
        {
            get
            {
                if (SubmissionInfo.DiscIdentifiers.Layerbreak2 == default)
                    return null;

                return SubmissionInfo.DiscIdentifiers.Layerbreak2.ToString();
            }
        }

        public bool Layerbreak2Visible => !string.IsNullOrEmpty(Layerbreak2);

        public string? Layerbreak3
        {
            get
            {
                if (SubmissionInfo.DiscIdentifiers.Layerbreak3 == default)
                    return null;

                return SubmissionInfo.DiscIdentifiers.Layerbreak3.ToString();
            }
        }

        public bool Layerbreak3Visible => !string.IsNullOrEmpty(Layerbreak3);

        public string? WriteOffset
        {
            get => SubmissionInfo.RingCodes.WriteOffset;
        }

        public bool WriteOffsetVisible => WriteOffset is not null;

        public string? DiscKey
        {
            get => SubmissionInfo.DiscIdentifiers.DiscKey;
            set => SubmissionInfo.DiscIdentifiers.DiscKey = value;
        }

        public bool DiscKeyVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.NintendoWiiU
           || SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation3;

        public string? EDC
        {
            get => SubmissionInfo.DiscIdentifiers.EDC is null || SubmissionInfo.DiscIdentifiers.EDC == YesNo.NULL
                ? null
                : SubmissionInfo.DiscIdentifiers.EDC.LongName();
        }

        public bool EDCVisible => EDC is not null;

        public string? ErrorCount
        {
            get => SubmissionInfo.DiscIdentifiers.ErrorCount;
        }

        public bool ErrorCountVisible => ErrorCount is not null;

        public string? EXEDate
        {
            get => SubmissionInfo.DiscIdentifiers.EXEDate;
        }

        public bool EXEDateVisible => EXEDate is not null;

        public string? ExtrasDat
        {
            get => SubmissionInfo.DumpMetadata.ExtrasDat;
        }

        public bool ExtrasDatVisible => !string.IsNullOrEmpty(ExtrasDat);

        public string? Filename
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.Filename, out var value))
                    return value;

                return null;
            }
        }

        public bool FilenameVisible => Filename is not null;

        public string? Header
        {
            get => SubmissionInfo.DumpMetadata.Header;
        }

        public bool HeaderVisible => Header is not null;

        public string? InternalDiscID
        {
            get => SubmissionInfo.DiscIdentifiers.DiscID;
            set => SubmissionInfo.DiscIdentifiers.DiscID = value;
        }

        public bool InternalDiscIDVisible => SubmissionInfo.DiscIdentity.System == PhysicalSystem.SonyPlayStation3;

        public string? InternalName
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.InternalName, out var value))
                    return value;

                return null;
            }
        }

        public bool InternalNameVisible => InternalName is not null;

        public string? InternalSerialName
        {
            get => SubmissionInfo.DiscIdentifiers.InternalSerial;
        }

        public bool InternalSerialNameVisible => InternalSerialName is not null;

        public string? Multisession
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.Multisession, out var value))
                    return value;

                return null;
            }
        }

        public bool MultisessionVisible => Multisession is not null;

        public string? PIC
        {
            get => SubmissionInfo.DumpMetadata.PIC;
        }

        public bool PICVisible => PIC is not null;

        public string? PVD
        {
            get => SubmissionInfo.DumpMetadata.PVD;
        }

        public bool PVDVisible => PVD is not null;

        public string? RingPerfectAudioOffset
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.RingPerfectAudioOffset, out var value))
                    return value;

                return null;
            }
        }

        public bool RingPerfectAudioOffsetVisible => RingPerfectAudioOffset is not null;

        public string? SampleStart
        {
            get => SubmissionInfo.RingCodes.SampleStart;
        }

        public bool SampleStartVisible => SampleStart is not null;

        public string? SBI
        {
            get => SubmissionInfo.DumpMetadata.SBI;
        }

        public bool SBIVisible => !string.IsNullOrEmpty(SBI);

        public string? SectorRanges
        {
            get => SubmissionInfo.DumpMetadata.SectorRanges;
        }

        public bool SectorRangesVisible => SectorRanges is not null;

        public string? SSVersion
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.SSVersion, out var value))
                    return value;

                return null;
            }
        }

        public bool SSVersionVisible => SSVersion is not null;

        public string? UniversalHash
        {
            get => SubmissionInfo.DiscIdentifiers.UniversalHash;
        }

        public bool UniversalHashVisible => UniversalHash is not null;

        public string? VolumeLabel
        {
            get => SubmissionInfo.DiscIdentifiers.VolumeLabel;
        }

        public bool VolumeLabelVisible => VolumeLabel is not null;

        public string? XeMID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.XeMID, out var value))
                    return value;

                return null;
            }
        }

        public bool XeMIDVisible => XeMID is not null;

        public string? XMID
        {
            get
            {
                if (SubmissionInfo.DumpMetadata.CommentsSpecialFields.TryGetValue(SiteCode.XMID, out var value))
                    return value;

                return null;
            }
        }

        public bool XMIDVisible => XMID is not null;

        #endregion

        #region Dumping Info (Moderation-only)

        public string? FrontendVersion
        {
            get => SubmissionInfo.DumpingInfo.FrontendVersion;
        }

        public string? DumpingProgram
        {
            get => SubmissionInfo.DumpingInfo.DumpingProgram;
        }

        public string? DumpingDate
        {
            get => SubmissionInfo.DumpingInfo.DumpingDate;
        }

        public string? DumpingParameters
        {
            get => SubmissionInfo.DumpingInfo.DumpingParameters;
        }

        public string? Manufacturer
        {
            get => SubmissionInfo.DumpingInfo.Manufacturer;
        }

        public string? Model
        {
            get => SubmissionInfo.DumpingInfo.Model;
        }

        public string? Firmware
        {
            get => SubmissionInfo.DumpingInfo.Firmware;
        }

        public string? ReportedDiscType
        {
            get => SubmissionInfo.DumpingInfo.ReportedDiscType;
        }

        public string? C2ErrorsCount
        {
            get => SubmissionInfo.DumpingInfo.C2ErrorsCount;
        }

        #endregion

        #endregion

        #region Selection Lists

        /// <summary>
        /// List of available disc categories
        /// </summary>
        public List<Element<DiscCategory>> Categories { get; }
            = Element<DiscCategory>.GenerateElements();

        /// <summary>
        /// List of available disc tags
        /// </summary>
        public List<Element<DiscTag>> DiscTags { get; }
            = Element<DiscTag>.GenerateElements();

        /// <summary>
        /// List of available regions
        /// </summary>
        public List<RegionCodeComboBoxItem> Regions { get; private set; } = [];

        /// <summary>
        /// List of available languages
        /// </summary>
        public List<LanguageCodeComboBoxItem> Languages { get; private set; } = [];

        #endregion

        #region Internal State

        /// <summary>
        /// SubmissionInfo object to fill and save
        /// </summary>
        public SubmissionInfo SubmissionInfo { get; private set; }

        /// <summary>
        /// Application-level Options object
        /// </summary>
        private readonly Options _options;

        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        public MediaInformationViewModel(Options options, SubmissionInfo? submissionInfo)
        {
            _options = options;
            SubmissionInfo = submissionInfo?.Clone() as SubmissionInfo ?? new SubmissionInfo();

            // Handle Redump compatibility mode
            Regions = RegionCodeComboBoxItem.GenerateElements(_options.Processing.MediaInformation.EnableRedumpCompatibility);
            Languages = LanguageCodeComboBoxItem.GenerateElements(_options.Processing.MediaInformation.EnableRedumpCompatibility);

            // Load multi-selection elements
            LoadMultiSelectElements();
        }

        #region Helpers

        /// <summary>
        /// Load the current contents of the base SubmissionInfo to the UI
        /// </summary>
        private void LoadMultiSelectElements()
        {
            // Ensure that all existing values are checked
            if (SubmissionInfo.DiscIdentity.Tags is not null)
                DiscTags.ForEach(cbi => cbi.IsChecked = Array.Exists(SubmissionInfo.DiscIdentity.Tags, t => cbi.Value == t));
            if (SubmissionInfo.RegionsAndLanguages.Regions is not null)
                Regions.ForEach(cbi => cbi.IsChecked = Array.Exists(SubmissionInfo.RegionsAndLanguages.Regions, r => cbi.Value == r));
            if (SubmissionInfo.RegionsAndLanguages.Languages is not null)
                Languages.ForEach(cbi => cbi.IsChecked = Array.Exists(SubmissionInfo.RegionsAndLanguages.Languages, l => cbi.Value == l));

            // Add handlers for all of the checkboxes
            DiscTags.ForEach(r => r.Checked += OnDiscTagChecked);
            Regions.ForEach(r => r.Checked += OnRegionChecked);
            Languages.ForEach(r => r.Checked += OnLanguageChecked);
        }

        /// <summary>
        /// Handle the Checked event for disc tag changes
        /// </summary>
        private void OnDiscTagChecked(object sender)
        {
            SubmissionInfo.DiscIdentity.Tags = [.. DiscTags.FindAll(t => t.IsChecked).ConvertAll(t => t.Value)];
        }

        /// <summary>
        /// Handle the Checked event for region changes
        /// </summary>
        private void OnRegionChecked(object sender)
        {
            SubmissionInfo.RegionsAndLanguages.Regions = [.. Regions.FindAll(r => r.IsChecked).ConvertAll(r => r.Value)];
        }

        /// <summary>
        /// Handle the Checked event for language changes
        /// </summary>
        private void OnLanguageChecked(object sender)
        {
            SubmissionInfo.RegionsAndLanguages.Languages = [.. Languages.FindAll(l => l.IsChecked).ConvertAll(l => l.Value)];
        }

        #endregion
    }
}
