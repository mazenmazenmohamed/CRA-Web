using ClosedXML.Excel;
using Sitecore.ContentSearch;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sitecore.Data.Items;
using System.Text.RegularExpressions;
using Sitecore;

namespace CRA.Web.sitecore.admin.CRAAPP
{
    public partial class Default : System.Web.UI.Page
    {
        protected readonly Sitecore.Data.Database DB;
        public Default()
        {
            DB = Sitecore.Configuration.Factory.GetDatabase("master");
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnUploadFile_Click(object sender, EventArgs e)
        {
            if (fuExcelselection.HasFile)
            {
                String savefilepath = Server.MapPath("temp/Import/" + fuExcelselection.FileName);
                fuExcelselection.SaveAs(savefilepath);
                using (XLWorkbook workBook = new XLWorkbook(savefilepath))
                {
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    DataTable dt = new DataTable();
                    bool firstRow = true;
                    foreach (IXLRow row in workSheet.Rows())
                    {
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dt.Columns.Add(cell.Value.ToString());
                            }
                            firstRow = false;
                        }
                        else
                        {
                            //Add rows to DataTable.
                            dt.Rows.Add();
                            int i = 0;
                            foreach (IXLCell cell in row.Cells())
                            {
                                dt.Rows[dt.Rows.Count - 1][i] = cell.Value.ToString();
                                i++;
                            }
                        }
                    }

                    if (dt != null && dt.Rows.Count > 0)
                    {

                        insertDocumentIntoSitecore(dt);

                    }
                }
            }
        }

        protected void insertDocumentIntoSitecore(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                string documentTypeName = row["Type"] != null ? row["Type"].ToString() : "";
                string documentName = row["Title of the Instrument"] != null ? row["Title of the Instrument"].ToString() : "";
                string dtDate = row["Date issued"] != null ? row["Date issued"].ToString() : "";
                string documentShortDescription = row["To be quoted as (alternatively/short form)"] != null ? row["To be quoted as (alternatively/short form)"].ToString().Trim() : "";
                string documetnFullDescription = row["Content/Description"] != null ? row["Content/Description"].ToString() : "";
                string documentPublish = row["Key Regulatory Instrument"] != null ? row["Key Regulatory Instrument"].ToString() : "";
                if (!string.IsNullOrEmpty(documentShortDescription) && documentShortDescription != "N/A")
                {
                    Item DocumenType = null;
                    if (!string.IsNullOrEmpty(documentTypeName) && documentTypeName != "N/A")
                    {
                        //  documentTypeName= documentTypeName.Replace("–", "").Replace("–", "").Replace(":", "").Replace(".", "").Trim();
                        DocumenType = InsertDocumentType(documentTypeName);
                    }
                    string documentItemName = Regex.Replace(documentShortDescription, @"[\[\]\\\^\$\.\|\?\*\+\(\)\{\}%,’'\/;><!@#&\-\+]", "");
                    documentItemName = documentItemName.Replace("–", "").Replace(":", "").Replace(".", "").Replace("—","").Replace("Nº", "");
                    if (documentItemName.Length > 100)
                    {
                        documentItemName = documentItemName.Substring(0, 100);
                        documentItemName = documentItemName.Trim();
                    }
                    Sitecore.Data.Items.Item CodumentTypeFolder = DB.GetItem("/sitecore/content/CRA/Home/Document");
                    Sitecore.Data.Items.TemplateItem FolderTemplate = DB.GetTemplate(SC.Common.Infrastructure.Templates.DocumentPage.ID);
                    using (new Sitecore.SecurityModel.SecurityDisabler())
                    {
                        DateTime DocumentDate = DateTime.Now;

                        try
                        {
                            Sitecore.Data.Items.Item newItem = null;
                            var alllist = DB.SelectItems("fast:/sitecore/content/CRA/Home/Document//*[@@templateid = '{D54167B0-AF72-458C-B3A6-808A8E6DB241}']");
                            var finditem = alllist.FirstOrDefault(x => x.Name == documentItemName);
                            if (finditem == null)
                                newItem = CodumentTypeFolder.Add(documentItemName, FolderTemplate);
                            else
                                newItem = finditem;
                            try
                            {


                                newItem.Editing.BeginEdit();
                                if (DocumenType != null)
                                    newItem[SC.Common.Infrastructure.Templates.DocumentPage.Fields.DocumentType] = DocumenType.ID.ToString();
                                newItem[SC.Common.Infrastructure.Templates.DocumentPage.Fields.DocumentTitle] = documentShortDescription;
                                if (DateTime.TryParse(dtDate, out DocumentDate))
                                    newItem[SC.Common.Infrastructure.Templates.DocumentPage.Fields.DocumentDate] = DateUtil.ToIsoDate(DocumentDate);
                                newItem[SC.Common.Infrastructure.Templates.DocumentPage.Fields.DocumentShortDescription] = documentName;
                                newItem[SC.Common.Infrastructure.Templates.DocumentPage.Fields.DocumentFullDescription] = documetnFullDescription;
                                if (!string.IsNullOrEmpty(documentPublish) && documentPublish.Trim().ToUpper() == "Y")
                                    newItem[SC.Common.Infrastructure.Templates.DocumentPage.Fields.IsPublish] = "1";
                                newItem.Editing.EndEdit();
                            }
                            catch (Exception ex)
                            { newItem.Editing.CancelEdit(); }

                        }
                        catch (Exception ex)
                        {

                        }

                    }
                }
            }
        }
        protected Item InsertDocumentType(string documentType)
        {

            Item result = null;
            string ItemName = Regex.Replace(documentType, @"[\[\]\\\^\$\.\|\?\*\+\(\)\{\}%,’'\/;><!@#&\-\+]", "");
            ItemName = ItemName.Replace("–", "").Replace(":", "").Replace(".", "").Trim();
            if (ItemName.Length > 100)
            {
                ItemName = ItemName.Substring(0, 100);
                ItemName = ItemName.Trim();
            }
            var alllist = DB.SelectItems("fast:/sitecore/content/CRA/Feature Global/Document/Document Type//*[@@templateid = '{128F818D-A24A-40AD-80CA-04686D814673}']");
            var finditem = alllist.FirstOrDefault(x => x.Name == ItemName);
            if (finditem == null)
            {
                Sitecore.Data.Items.Item CodumentTypeFolder = DB.GetItem("/sitecore/content/CRA/Feature Global/Document/Document Type");
                Sitecore.Data.Items.TemplateItem FolderTemplate = DB.GetTemplate("{128F818D-A24A-40AD-80CA-04686D814673}");
                using (new Sitecore.SecurityModel.SecurityDisabler())
                {

                    Sitecore.Data.Items.Item newItem = CodumentTypeFolder.Add(ItemName, FolderTemplate);
                    newItem.Editing.BeginEdit();
                    newItem[SC.Common.Infrastructure.Templates.Category.Fields.CategoryName] = documentType;
                    newItem.Editing.EndEdit();
                    result = newItem;
                }
            }
            else
                result = finditem;
            return result;

        }

    }
}