using Sitecore.Data;
using Sitecore.Web.UI.HtmlControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Common.Infrastructure
{
    public class Templates
    {
        public struct Identity
        {
            public static readonly ID ID = new ID("{A38B9AA8-9E7C-444E-B7B6-5C57DC479039}");

            public struct Fields
            {
                public static readonly ID Logo = new ID("{266557FD-B5F0-41FD-9101-79395ABFA682}");
                public static readonly ID LogoTagLine = new ID("{70F5EDC1-9776-4A7B-B896-7DE07DB44D02}");
                public static readonly ID Copyright = new ID("{1EB83D5F-D4E2-436A-9DCF-015D068B001D}");
                public static readonly ID GoogleAPIKey = new ID("{1CD94187-C8A4-4A9F-9D2D-5C1C60322C42}");
                public static readonly ID SMTPServer = new ID("{5E8B2D3E-764A-4A08-9E88-74762A0D761C}");
                public static readonly ID SMTPPort = new ID("{25095E70-C53F-4F14-86F4-40745333C100}");
                public static readonly ID SMTPIsSSL = new ID("{35EAB72A-4EAD-408A-B534-2B40D3C66685}");
                public static readonly ID SMTPUser = new ID("{F7AB9801-5785-4861-AFBC-EAAC35BF341A}");
                public static readonly ID SMTPPassword = new ID("{48ECB717-8020-49D7-80DF-9481E41A423E}");
                public static readonly ID SendCareerEmail = new ID("{D07760DA-9A91-4734-9ACB-BA250F6DB978}");
                public static readonly ID AdminEmail = new ID("{E5191075-33E7-422B-A142-E2628F952D2A}");
                public static readonly ID ContactUsContent = new ID("{F0B85C03-CEF6-4C21-B097-432F3BDA9CAB}");
                public static readonly ID SocialMediaContent = new ID("{40DCFE53-B72A-4CBC-8136-82168F1C9EA7}");
                public static readonly ID DownloadApp = new ID("{BA92624C-902F-4211-A3E2-BACD68C821BB}");
            }
        }
        public struct Navigation
        {
            public static readonly ID ID = new ID("{A16D191E-27D8-42CD-BE42-0FD07090C9A3}");
            public struct Fields
            {
                public static readonly ID NavigationTitle = new ID("{5D95447E-3B70-4371-9FAC-DB9EEE53C84B}");
                public static readonly ID ShowInHeaderNavigation = new ID("{69BFE8BD-5FDB-4B91-B474-2F454B1604A5}");
                public static readonly ID ShowChildren = new ID("{DBECE642-E61B-4D78-BABC-B24C5CF8A951}");
                public static readonly ID ShowInSiteMap = new ID("{15D7FCC7-D533-4947-B053-7FFF0FB7490A}");
                public static readonly ID RemovePageLinkFromHeaderNav = new ID("{8CCC0F28-B1DC-49C2-B2BB-D3D0493F83CD}");
                public static readonly ID ShowInFooterNavigation = new ID("{962E5F96-980D-4BA9-86C6-9204968B7D1F}");
                public static readonly ID MenuLandingBackgroundColor = new ID("{30449071-B747-4A29-A373-6E9D774FE98C}");

            }
        }
        public struct PageData
        {
            public static readonly ID ID = new ID("{33784800-45B4-4F01-8605-46DE698C2A76}");
            public static readonly ID HomePage = new ID("{A1EA7369-1350-42E7-8A66-6839D8E63086}");

            public struct Fields
            {
                public static readonly ID PageTitle = new ID("{90083B24-D59C-4E9A-A0C7-A04D59993A7C}");
                public static readonly ID PageSubTitle = new ID("{2CAC2581-5F10-47B9-ABF8-6B3CB965DA93}");

            }
        }
        public struct PageContent
        {
            public static readonly ID ID = new ID("{02E67E51-9CB0-42D2-B568-1F4E102D4870}");
            public struct Fields
            {
                public static readonly ID HeaderTitle = new ID("{F74673C6-2B44-4453-92C6-FFC1E8C70B19}");
                public static readonly ID PageContent = new ID("{50E831BC-DB94-481F-99DB-1DF01FA9DE14}");
                public static readonly ID PageIFrameURL = new ID("{5CD4032F-EA45-413C-9DD9-5BE6BC454285}");
                public static readonly ID BreadcrumbsImage = new ID("{81BF2FBF-D795-4399-AFE6-085BDBA8384E}");
                public static readonly ID PageShortDescription = new ID("{173BB06A-E5FA-4FCC-BD57-84C1F659CB7C}");
            }
        }
        public struct SocialMediaLink
        {
            public static readonly ID ID = new ID("{EB68CD76-66A6-4DA6-9B18-9EC21E878608}");
            public struct Fields
            {
                public static readonly ID Link = new ID("{0EBBDF60-B3EF-4589-BAE5-6D3D32EAFA30}");
                public static readonly ID FontClass = new ID("{D7C9AF2B-7F6A-44BD-A851-2FF14AEC4D6B}");
                public static readonly ID Icon = new ID("{65B114CC-FF57-47A6-821C-2EFA580AA074}");

            }
        }

        public struct MetaData
        {
            public static readonly ID ID = new ID("{ED631468-7624-44B0-AD4E-3BB13AA8CB3B}");
            public struct Fields
            {
                public static readonly ID MetaKeywords = new ID("{94633D9F-F00B-4953-87FB-B23FF58FFB4B}");
                public static readonly ID MetaDescription = new ID("{2AA622C8-3C41-464F-A63F-74593230B034}");

            }
        }
        public struct SliderItem
        {
            public static readonly ID ID = new ID("{2C140C5F-2EE2-4EB4-9E06-ACEBFDC5ACDC}");
            public struct Fields
            {
                public static readonly ID Sliderimage = new ID("{BDD8F4E4-8C31-49B4-9E8F-34D38CC97892}");
                public static readonly ID SliderTitle = new ID("{AEC0B2C7-4EA0-4CD8-9D07-66C2A86AA597}");
                public static readonly ID SliderDescription = new ID("{8C036014-1049-42BC-BA3F-0259937566F5}");
                public static readonly ID RedirectUrl = new ID("{6B2BE0B3-0B05-49A5-A229-5F3D316979D4}");

            }
        }
        public struct DataSourceSelector
        {
            public static readonly ID ID = new ID("{C746446E-23E1-48ED-AFB6-653D07762948}");
            public struct Fields
            {
                public static readonly ID SelectItem = new ID("{0C00FC33-548E-4DD9-AEC8-5B0D2023FE03}");
            }
        }
        public struct NewsPage
        {
            public static readonly ID ID = new ID("{46AF4510-BFAB-4C2C-80B4-83FAB4282911}");
            public struct Fields
            {
                public static readonly ID PublishedDate = new ID("{5824D4FA-3226-4E49-83F9-AB4C69F72D29}");
                public static readonly ID NewsTitle = new ID("{E3674567-3DA6-44D8-A7C1-7BDE432D8B0F}");
                public static readonly ID NewsShortDescription = new ID("{E8B10408-F0EE-44B1-8211-0ADD4FBF9401}");
                public static readonly ID NewsFullDescription = new ID("{0690E7E3-5550-4114-B4EB-3284710E7400}");
                public static readonly ID NewsImage = new ID("{8CC73288-48CB-4A82-94D4-EF2BC1990B7B}");
                public static readonly ID ShowInHome = new ID("{26FBC261-6A2D-4056-8007-AAA6EABEC351}");
                public static readonly ID RelatedNews = new ID("{C05FE3D5-9A98-46AF-A54B-4F0B8F4939F1}");
                public static readonly ID CategoryList = new ID("{BBCA1DB7-F0AF-4B8F-9D93-16E4A71F2798}");



            }
        }
        public struct WorkshopsSession
        {

            public static readonly ID ID = new ID("{952773F6-255D-45B7-8134-CDD283D6189C}");
            public struct Fields
            {
                public static readonly ID WorkshopFromDate = new ID("{CEF5517D-6FE1-4D9F-A1CD-76A5C8C4A868}");
                public static readonly ID WorkshopToDate = new ID("{5FA99B63-E87B-4F15-92F2-93E8407A840F}");
                public static readonly ID WorkshopFees = new ID("{66345796-0C65-408F-BEAE-8EB3DBA5C8A7}");
                public static readonly ID WorkshopTitle = new ID("{06EF63F0-4706-4FDD-8BF7-42206BA0FB72}");
                public static readonly ID WorkshopShortDescription = new ID("{7A6C5C98-74D7-4D78-962A-A99063AEB88D}");
                public static readonly ID WorkshopFullDescription = new ID("{778FD9C3-D944-40F5-8CA8-72566FAE151D}");
                public static readonly ID Workshopimage = new ID("{5A1748D1-5C3C-425F-A390-F198549C36AA}");
                public static readonly ID ShowInHome = new ID("{0BDD400B-A7A4-4EE9-9A6D-1FBFF97B71DD}");
                public static readonly ID RegistrationDeadline = new ID("{B066DCF9-715E-4C33-AD15-E70ACE288519}");
            }
        }

        public struct Category
        {

            public static readonly ID ID = new ID("{128F818D-A24A-40AD-80CA-04686D814673}");
            public struct Fields
            {
                public static readonly ID CategoryName = new ID("{97E1481E-5989-42E4-B845-798AFCB8806B}");
                public static readonly ID Icon = new ID("{2CB7BB8F-69B1-43BC-8FC5-F85D4D386258}");
                public static readonly ID HideInSearch = new ID("{AF866B01-E492-4C09-A3DC-3848374CAC32}");

            }
        }

        public struct WorkshopsSessionProgramme
        {

            public static readonly ID ID = new ID("{3F8F3C51-7F22-47B9-A566-055ECA3924DF}");
            public struct Fields
            {
                public static readonly ID ProgrammeName = new ID("{D5CBE960-9113-48A0-B0BA-E648953FE7C8}");
                public static readonly ID ProgrammeStartDate = new ID("{7B7A02D9-D9B8-43E9-B2FB-9B00B9D9786F}");
                public static readonly ID ProgrammeEndDate = new ID("{31447D22-3012-4E1E-B53F-FCFA124788A7}");
                public static readonly ID WorkshopTitle = new ID("{2859A71B-24CD-481B-AE9E-AB7D5CD4F243}");
                public static readonly ID ProgrammeCategory = new ID("{751BD4E4-5D5D-42ED-911C-47FED8A47C20}");
                public static readonly ID ProgrammeLanguage = new ID("{59426CFD-B9AA-42B5-BD99-4099878C10CD}");
            }
        }

        public struct EmailTemplate
        {
            public static readonly ID ID = new ID("{6373D79F-AE8C-4DE1-8AB2-75B92B61EB50}");
            public static readonly ID Contact_Us_TemplateId = new ID("{33473835-98D6-4538-AF43-FD06F7CCBF4C}");
            public struct Fields
            {
                public static readonly ID EmailSubject = new ID("{77884D4F-2A2E-459B-BABE-C06D947B2B2F}");
                public static readonly ID EmailBody = new ID("{839E188B-C3D0-4280-925C-35C5996E362A}");
                public static readonly ID SendEmailTo = new ID("{F395DA51-7B82-498C-85FB-4B93820B96DB}");

            }
        }

        public struct GoogleMapParameters
        {
            public static readonly ID ID = new ID("{0B111369-E5BC-4725-9BF2-32D517664575}");
            public struct Fields
            {
                public static readonly ID MapKey = new ID("{69DB2A25-08A6-408E-A0D3-263EAD8D080B}");
                public static readonly ID MapHeight = new ID("{F197C7AE-05A9-4FBC-B1E1-8140CE353858}");
                public static readonly ID MapWeight = new ID("{49D609BB-8503-451D-A9DD-7C783FFB056C}");
                public static readonly ID MapLatitude = new ID("{933EBACE-1BB5-48C1-8F6A-FF022A1370D3}");
                public static readonly ID Maplongitude = new ID("{581D8847-DE84-4ABE-88D1-CB27B6D1F4A8}");
                public static readonly ID MapContain = new ID("{8A7B0689-389F-4EFB-8F68-961F42510C39}");

            }
        }
        public struct WorkshopsSessionRegistration
        {

            public static readonly ID ID = new ID("{D1A27A0B-8DE6-451E-AD78-A41B44832CD2}");
            public struct Fields
            {
                public static readonly ID SessionID = new ID("{F6E29545-ED78-4E38-A7E6-A107B8504F40}");
                public static readonly ID SessionName = new ID("{2656070D-A9EE-480F-B53F-4EB309752F51}");
                public static readonly ID SessionAmount = new ID("{AD815270-16D3-4B60-B3A7-251BC011F7D9}");
                public static readonly ID Firstname = new ID("{57AFE3AA-84A3-4379-9F0B-E787F7B2BE46}");
                public static readonly ID Lastname = new ID("{3C30A303-0666-472F-A62C-108220E61586}");
                public static readonly ID Emailaddress = new ID("{A520E0F2-9072-4A86-8ED8-0787F2E73608}");
                public static readonly ID PaymentStatus = new ID("{C78A9370-C5F3-46BE-B1E2-B80A73FB19D0}");
                public static readonly ID RegisterDate = new ID("{F881E8E2-4040-4919-97A7-29503A5DAF5B}");
                public static readonly ID PaymentGatewayMessage = new ID("{FDC290EC-FDB9-4913-AB54-92EC30749C56}");

            }
        }

        public struct SearchSetting
        {
            public static readonly ID ID = new ID("{9D6F3CD9-AEC9-4859-B5DD-E90DCBC8C01C}");
        }

        public struct DocumentPage
        {
            public static readonly ID ID = new ID("{D54167B0-AF72-458C-B3A6-808A8E6DB241}");
            public static readonly ID FocusAreaID = new ID("{6682E389-71D4-4F7B-9506-963F1347A090}");
            public static readonly ID DocumentTypeID = new ID("{E3FDE27F-B2C4-42BC-8E17-9EB7ADBC0214}");

            public struct Fields
            {
                public static readonly ID DocumentTitle = new ID("{35948042-1436-472A-B730-092A7026BBA6}");
                public static readonly ID DocumentDate = new ID("{7E0F5A9F-9356-4F12-A7E4-B648BCF67DF0}");
                public static readonly ID DocumentType = new ID("{09DCB317-3064-49F3-B91E-93BB1987C874}");
                public static readonly ID FocusArea = new ID("{C25D502F-3705-4C34-9EDD-02E652952AAD}");
                public static readonly ID DocumentShortDescription = new ID("{E7FFA782-7F7D-4701-8442-EFBFAD3F04FC}");
                public static readonly ID DocumentFullDescription = new ID("{D1C8C29E-B1FC-42C1-8D8A-25C569DD855F}");
                public static readonly ID IsPublish = new ID("{61FF1924-E14B-4ADD-B67A-0A74642A47A2}");
                public static readonly ID Files = new ID("{D8E7A8DC-7CE2-4429-810A-598F115FD345}");


            }

        }

        public struct PageDocuments
        {
            public static readonly ID ID = new ID("{CA92A585-75FB-41A3-9B8D-BAEB0BE3A4C6}");
            public struct Fields
            {
                public static readonly ID SelectDocument = new ID("{99E1B473-F318-42B2-A53C-520D85AC71E8}");

            }
        }

        public struct Advertisement
        {

            public static readonly ID ID = new ID("{162E1D9A-FA83-4996-AB8F-F9C0260E8FD2}");
            public struct Fields
            {
                public static readonly ID StartDate = new ID("{293E413A-3333-45F9-99A3-A04C6C74C622}");
                public static readonly ID EndDate = new ID("{F6224807-9454-4D4F-A855-EA0E4C5FE505}");
                public static readonly ID Title = new ID("{8B005FA6-73AF-4C78-969B-602F719E23B7}");
                public static readonly ID Description = new ID("{F332A8FA-BC5A-44F7-8E64-2A60751989FC}");
                public static readonly ID Image = new ID("{AE6F60E7-AE3D-4144-95DD-8D739F55CA96}");
                public static readonly ID Link = new ID("{52F239C6-2D24-4459-A279-CE7B448BA95B}");

            }
        }
        public struct EventPage
        {
            public static readonly ID ID = new ID("{AE803861-EB39-4D3F-A254-401B0C28CD1D}");
            public struct Fields
            {
                public static readonly ID EventTitle = new ID("{5D9D7909-FD7B-4930-AC3C-FAFF03867A6E}");
                public static readonly ID StartDate = new ID("{FAA1EBE6-90AA-40ED-BF9A-9ABA9B6A1665}");
                public static readonly ID EndDate = new ID("{A4E0B65E-21AF-4EE1-B8E4-1F83B5994D81}");
                public static readonly ID EventType = new ID("{9D0100FE-93E9-4EC4-BB9D-B6064B8B4A24}");
                public static readonly ID EventFocusArea = new ID("{54B226B8-DC12-4671-8C44-2EF8DAD4A168}");
                public static readonly ID EventShortDescription = new ID("{7CDF1E6E-D809-4BD1-A279-A1889CAC5020}");
                public static readonly ID EventFullDescription = new ID("{38C5028D-971C-4DC6-8AB1-DE270B167D65}");
                public static readonly ID EventImage = new ID("{2AB358D9-79A4-4E38-A73B-589C26B0CE87}");
                public static readonly ID ShowInHome = new ID("{2E52A387-99DD-4680-B952-74A6D42A3C0F}");
            }
        }
        public struct PublicationsPage
        {
            public static readonly ID ID = new ID("{58ED6DAC-C6D6-4A83-AE7F-80EED66EC2CC}");
            public struct Fields
            {
                public static readonly ID PublicationTitle = new ID("{FABCC16D-AB51-403B-AEEE-6F656F23CC31}");
                public static readonly ID ShortDescription = new ID("{F41FA996-8EA7-4287-9E11-9C9170B48961}");
                public static readonly ID PublicationDate = new ID("{2A15AD16-4766-4FEB-A8C7-183FE91E2437}");
                public static readonly ID PublicationCategory = new ID("{73D3228C-FFF3-4108-A491-89DB5E8EF5CA}");
                public static readonly ID PublicationDocument = new ID("{32C1D5E2-0DE5-4053-BC73-8180A583C1A1}");
                public static readonly ID PublicationImage = new ID("{E45F490B-0779-42CA-A13F-CFDCBF82139E}");
                public static readonly ID ShowInHome = new ID("{EF5CD056-5308-4C81-A1C3-01F7C69C6284}");
                public static readonly ID FullDescription = new ID("{90175A5D-FE78-4EC1-BC26-FD0F5BDA405A}");
                public static readonly ID UploadDocument = new ID("{8BDDC972-0288-4B82-A6CB-9A9848600CC2}");

            }
        }

        public struct UsefulLinks
        {
            public static readonly ID ID = new ID("{F734AAEA-74AB-4B6C-938D-2AAE2E860432}");
            public struct Fields
            {
                public static readonly ID Link = new ID("{55DFDD2B-5D2A-44A9-875D-3395612CF707}");


            }
        }
        public struct ServicesPage
        {
            public static readonly ID ID = new ID("{B4B72C43-AF3A-4D33-AAF5-BF9822C8EB6D}");
            public struct Fields
            {
                public static readonly ID Icon = new ID("{1F75A14D-1A74-4A8B-95D2-141E6BF74E53}");
                public static readonly ID ShowInOtherServicesMenu = new ID("{9D8F7C62-8E19-49BB-B628-CA927E4F835B}");

            }

        }

        public struct PhotoGallery
        {
            public static readonly ID ID = new ID("{FF2D4C0F-81A2-4397-9D77-94B75BAA82CF}");
            public struct Fields
            {
                public static readonly ID GalleryTitle = new ID("{77631F2C-28A5-4308-943E-714B354E797E}");
                public static readonly ID PublishedDate = new ID("{374EE56B-CACC-4AFD-8EFE-952CF5442145}");
                public static readonly ID GalleryshortDescription = new ID("{55C2CA5B-0348-426F-A6B5-BCDC028691F2}");
                public static readonly ID GalleryLongDescription = new ID("{8382CD3C-C4DB-4763-8E31-D2428B4F4759}");
                public static readonly ID GalleryImages = new ID("{057D6E2C-8EB7-430B-8E01-EAF69ECC12CF}");

            }
        }

        public struct Videos
        {
            public static readonly ID ID = new ID("{4257616B-DA2C-4B7F-BE0F-455BC6415E4F}");
            public struct Fields
            {
                public static readonly ID VideoTitle = new ID("{31812183-23EF-45B3-A236-9E71BBB1758D}");
                public static readonly ID PublishedDate = new ID("{B1D1D991-0CB3-473C-9358-57189B04BC3A}");
                public static readonly ID VideoShortDescription = new ID("{BF187FB9-DA89-45F3-AD8A-F921C22A816C}");
                public static readonly ID VideoLongDescription = new ID("{2D44A928-07C4-4317-9875-2DE8E03ADBC2}");
                public static readonly ID Video = new ID("{066AB27A-CA03-4754-9EE5-E09004B3CFD9}");
                public static readonly ID VideoImage = new ID("{14D39A58-BD5A-4AB3-B819-D55208B1FC0C}");


            }
        }

        public struct PressReleases
        {
            public static readonly ID ID = new ID("{E3AFF563-4BDF-4A68-A77A-477760998F58}");
            public static readonly ID FocusAreaID = new ID("{995F1554-CF7A-4C95-B92D-CC74A0AD5E89}");
            public static readonly ID NewsOREventTypeID = new ID("{EACC83C9-3555-456D-89C9-B7823A021307}");
            public struct Fields
            {
                public static readonly ID PublishedDate = new ID("{0E35CB91-F069-45A6-9971-1B2FEBB76F85}");
                public static readonly ID PressTitle = new ID("{2ACBC6F3-7F67-46BB-9CF3-1DCC28668651}");
                public static readonly ID PressShortDescription = new ID("{59E90478-205D-430C-8073-1AD2BFB40EC5}");
                public static readonly ID PressFullDescription = new ID("{25A5C44E-DC54-48E6-ADED-2C6536BB59DC}");
                public static readonly ID PressImage = new ID("{78386898-6291-4BA5-A7F0-6FAE8CBF9DA1}");
                public static readonly ID NewsOREventType = new ID("{FE611C04-7A27-488B-9AB6-36F4F2AB470B}");
                public static readonly ID FocusArea = new ID("{FD48D7DA-C532-4D4E-A435-9C3CC2798F5C}");

            }

        }
        public struct QualifiedSignatureCreationDesign
        {
            public static readonly ID ID = new ID("{A6146E31-2D16-4921-935D-2FB8EE7B7011}");
            public struct Fields
            {
                public static readonly ID SelectSignatureItemTab = new ID("{39AB6BE8-3D29-4F7B-9A52-6B9135DD1E22}");
                public static readonly ID Name = new ID("{2A6F06F3-2BEB-472B-990F-2CDFE6C806A2}");
                public static readonly ID Applicant = new ID("{C133DA60-D369-4CDA-9CBD-D908E38CB0DA}");
                public static readonly ID DesignationReport = new ID("{FD67CB5B-35EA-4CA3-85E4-B88920847DCF}");
                public static readonly ID Issuer = new ID("{131D3231-87E5-4913-BE46-4BD48A7EB2FA}");
                public static readonly ID Reference = new ID("{B2E56B46-2590-4223-AC4A-C38C954B61AA}");
                public static readonly ID URL = new ID("{D76C9763-3486-4EF5-974C-12550D516EA3}");
                public static readonly ID ExpirationDate = new ID("{3DF86545-3F09-4D16-90CE-3696BFC5D4F3}");
               
                public static readonly ID CertificateReference = new ID("{59E150A8-929A-4470-8008-381CC340BF8B}");
                public static readonly ID CertificateIssuer = new ID("{E4CDC5B2-B7A5-4C8E-8B88-B7C38D49A53D}");
                public static readonly ID URLtoreport = new ID("{D6BC7273-A49D-4D11-82F5-144AB41B9ECD}");
                public static readonly ID Issuancedate = new ID("{F6E51EFA-9012-401D-AE14-AA68BB4AE103}");

            }
        }
        public struct ApprovedConfornityAssessmentBodies
        {
            public static readonly ID ID = new ID("{973A815B-A719-4776-8122-24A5B03B839E}");
            public struct Fields
            {
                public static readonly ID SelectCabTab = new ID("{9E0C8A20-5351-44B2-8682-17149C07BF7B}");
                public static readonly ID Title = new ID("{0298DC32-59F1-4A29-9052-2FDC785C80D4}");
                public static readonly ID Name = new ID("{46DBF2A7-A741-4432-9BE1-6E0180CA9F0B}");
                public static readonly ID LicenseNumber = new ID("{173C38B8-4CC9-4458-83FB-842D360E33E5}");
                public static readonly ID LicensingDate = new ID("{7FB01DE2-C76B-4481-A4CE-F6BD9D8C9C48}");
                public static readonly ID ExpiryDate = new ID("{85C902F2-4E83-41AF-B2E7-325F45BF1F73}");
                public static readonly ID Status = new ID("{5F9B9FC1-158A-448F-8DFF-775B02693A80}");
                public static readonly ID License = new ID("{0B864756-B8FB-4D37-BDE6-0605EBCD4B71}");
                public static readonly ID Contactdetails = new ID("{7A55D57C-FC3B-4AEB-85A6-893A257348B4}");
            }

        }
        public struct FAQ
        {
            public static readonly ID ID = new ID("{6E2F00A8-79B4-468D-BE2B-F5F3152CE29E}");
            public struct Fields
            {
                public static readonly ID SelectFAQ = new ID("{62B2A26F-7260-4B6A-A264-9DC1B431AD38}");
                public static readonly ID Question = new ID("{D3617664-0BA8-4B02-BA48-4820AF3CC27F}");
                public static readonly ID Answer = new ID("{FF018644-12C2-445D-9854-F2DAF39CE042}");

            }

        }
        public struct LQTSCountryListPage
        {
            public static readonly ID ID = new ID("{6BB4F575-9D6F-48BE-8424-294F9E7DC8D4}");
            public struct Fields
            {
                public static readonly ID Name = new ID("{4FF33E26-04A8-48DE-BF66-28018C2C75E5}");
                public static readonly ID Link = new ID("{630F9B50-43D0-4B3E-88A5-108DD33191D2}");

            }

        }

        public struct LQTSPage
        {
            public static readonly ID ID = new ID("{2E25D08B-B73C-4298-A48A-C17DE2D86A29}");
            public struct Fields
            {
                public static readonly ID Heading = new ID("{6EAF5F2E-EA59-4770-8991-7FA7FDF7497E}");
                public static readonly ID LicensedServiceProviders = new ID("{D92A68C4-1D93-4FE0-95C7-87CFFE60B963}");
                public static readonly ID ServiceProvidersLink = new ID("{B4C909AE-ADBE-4EDE-98E0-C26CACBB074A}");
                public static readonly ID StampsList = new ID("{4BA6A540-181F-4C4E-9FC4-87794F07FBFB}");
                public static readonly ID StampName = new ID("{A53F3E0F-BA8E-47F1-8547-7E2D70415801}");

                public static readonly ID Title = new ID("{282A8078-31A7-425A-9621-3CFD7F7AA66A}");
                public static readonly ID SelectInfo = new ID("{883056AD-DFD1-4C9D-A344-3BE4ED6330C1}");
                public static readonly ID FieldTitle = new ID("{3E119449-8FAA-4F88-848F-2AB828244691}");
                public static readonly ID FieldData = new ID("{6E0D52AC-EF2F-4E65-8EC7-C27B09CCA538}");

            }

        }
        public struct PageLQTSCountryList
        {
            public static readonly ID ID = new ID("{C68AC4B9-937B-4CA8-8965-16B66E85A068}");
            public struct Fields
            {
                public static readonly ID Title = new ID("{C7D175D0-C232-45FE-A4E6-2FCEB14A12E5}");
                public static readonly ID SelectLQTS = new ID("{C36904D0-BD92-448B-98C5-82AE222C8133}");

            }

        }
        public struct AnnouncementAndNews
        {
            public static readonly ID ID = new ID("{60879E83-D32D-413F-A43C-0C6596552101}");
            public static readonly ID FocusAreaID = new ID("{297CA153-6889-4440-8F37-425E07CCA52E}");
            public static readonly ID NewsOREventTypeID = new ID("{31903A20-C27A-4F4B-8D17-89486196FF6E}");
            public struct Fields
            {
                public static readonly ID PublishedDate = new ID("{32E6E310-37DF-456D-B0B2-EE5F2023C157}");
                public static readonly ID AnnouncementTitle = new ID("{283CA5D9-DCBD-4DE1-92F8-043BAF92D6F9}");
                public static readonly ID AnnouncementShortDescription = new ID("{8A665E43-7967-4B87-BC7D-55DC15CDE6DE}");
                public static readonly ID AnnouncementFullDescription = new ID("{435241A0-F893-4172-8416-6C6B44A568B8}");
                public static readonly ID AnnouncementImage = new ID("{D089A08F-BB88-4179-AB84-794B0C827C55}");
                public static readonly ID NewsOREventType = new ID("{36C121D3-4FC8-4B0A-B1A2-E7EA44772561}");
                //public static readonly ID FocusArea = new ID("{BCB92B6B-F258-4F10-A09E-D785C0B55FC3}");
                public static readonly ID CategoryList = new ID("{21DC27A4-9127-44C9-8EEC-51FFF1DDD921}");
                public static readonly ID RelatedNews = new ID("{0F28DF34-67DD-4173-BC16-F226EFF98927}");

            }

        }
        public struct LicensedQualifiedCountryList
        {
            public static readonly ID ID = new ID("{60879E83-D32D-413F-A43C-0C6596552101}");
            public static readonly ID FocusAreaID = new ID("{297CA153-6889-4440-8F37-425E07CCA52E}");
            public static readonly ID NewsOREventTypeID = new ID("{31903A20-C27A-4F4B-8D17-89486196FF6E}");
            public struct Fields
            {
                public static readonly ID PublishedDate = new ID("{32E6E310-37DF-456D-B0B2-EE5F2023C157}");
                public static readonly ID AnnouncementTitle = new ID("{283CA5D9-DCBD-4DE1-92F8-043BAF92D6F9}");
                public static readonly ID AnnouncementShortDescription = new ID("{8A665E43-7967-4B87-BC7D-55DC15CDE6DE}");
                public static readonly ID AnnouncementFullDescription = new ID("{435241A0-F893-4172-8416-6C6B44A568B8}");
                public static readonly ID AnnouncementImage = new ID("{D089A08F-BB88-4179-AB84-794B0C827C55}");
                public static readonly ID NewsOREventType = new ID("{36C121D3-4FC8-4B0A-B1A2-E7EA44772561}");
                public static readonly ID FocusArea = new ID("{BCB92B6B-F258-4F10-A09E-D785C0B55FC3}");

            }

        }
        public struct ContactUs
        {
            public static readonly ID ID = new ID("{9E17B4C7-DE83-418A-B63F-7C0F308BE191}");
            public struct Fields
            {
                public static readonly ID ContactDetails = new ID("{CADFC67D-653C-488E-A623-8D952D4FF419}");
            }

        }
        public struct OtherServicesLeftContent
        {
            public static readonly ID ID = new ID("{66BC0662-BD11-45B6-9F80-4F1C47F30E4A}");
            public struct Fields
            {
                public static readonly ID OtherServicesLeftContent = new ID("{161E33D6-79A8-4A3D-B342-44AC1CE493F8}");
            }

        }

        public struct Consumer
        {
            public static readonly ID ID = new ID("{12A3C1D9-9F21-4802-912B-D98BE4E44E9E}");
            public struct Fields
            {
                public static readonly ID Link = new ID("{0E1A5E9A-1D6A-4700-B9DA-709CC0EDF37A}");
                public static readonly ID backgroundcolor = new ID("{B3C7D525-96AF-4C5B-91E7-C155C663ED6F}");
                public static readonly ID ShowInConsumer = new ID("{27FF4842-8A1E-433C-92D5-0915619879D0}");
            }

        }

        public struct SitecoreForm
        {
            public static readonly ID SurveyParticipateForm = new ID("{7FFE919D-225C-4E3F-9565-53062E78A569}");

            public struct Fields
            {
                public static readonly ID SectionTemplateID = new ID("{8CDDB194-F456-4A75-89B7-346F8F39F95C}");
                public static readonly ID RadioButtonListTemplateID = new ID("{5B672865-55D2-413E-B699-FDFC7E732CCF}");
                public static readonly ID ExtendedListItemTemplateID = new ID("{B3BDFE59-6667-4432-B261-05D0E3F7FDF6}");
                public static readonly ID ExtendedFiledValueID = new ID("{3A07C171-9BCA-464D-8670-C5703C6D3F11}");

            }
        }

        public struct RightSideComponents
        {
            public static readonly ID ID = new ID("{A7417B87-762A-4176-B6F4-228ADA8154BB}");
            public static readonly ID HomeID = new ID("{A1EA7369-1350-42E7-8A66-6839D8E63086}");


            public struct Fields
            {
                public static readonly ID Title = new ID("{8F3544E3-182E-4AEF-A9DC-0C60F358CD1F}");
                public static readonly ID RightSidePageList = new ID("{CE6F33BA-8FA0-47A1-81AB-C4E3EEEBDCA0}");

            }
        }
        public struct _Dictionaryentry
        {
            public static readonly ID ID = new ID("{6D1CD897-1936-4A3A-A511-289A94C2A7B1}");
            public struct Fields
            {
                public static readonly ID Key = new ID("{580C75A8-C01A-4580-83CB-987776CEB3AF}");
                public static readonly ID Phrase = new ID("{2BA3454A-9A9C-4CDF-A9F8-107FD484EB6E}");

            }

        }

        public struct LicenseItem
        {
            public static readonly ID ID = new ID("{030BCEEC-3952-41EC-A4FC-79F9C16DD5BF}");
            public struct Fields
            {
                public static readonly ID SelectItem = new ID("{59E1057D-8101-4708-81CD-B7D61C57FDC2}");
                public static readonly ID Title = new ID("{E5BDB668-A6C5-412E-9107-8401769B3FC6}");
                public static readonly ID Link = new ID("{F9B3B813-1CED-4290-9850-129A1B57DD33}");

            }

        }

        public struct ICTWebinarsVideoPage
        {
            public static readonly ID ID = new ID("{89716CBA-FAE4-481A-8BC1-0D7FDC402E3F}");
            public struct Fields
            {
                public static readonly ID VideoTitle = new ID("{9716FA5A-AF33-4D92-9CBE-894E04310850}");
                public static readonly ID VideoDescription = new ID("{9429D0E6-B2E3-44F4-BA45-E896A8B6C50D}");
                public static readonly ID VideoLink = new ID("{3C2DE5E2-FE3D-4741-9892-16ADD3E4A00E}");
            }
        }
    }
}