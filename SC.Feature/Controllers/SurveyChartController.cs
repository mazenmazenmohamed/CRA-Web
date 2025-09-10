using SC.Common.Infrastructure;
using Sitecore.Data.Items;
using Sitecore.Express;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data;

namespace SC.Feature.Controllers
{
    public class SurveyChartController : Controller
    {
        // GET: SurveyChart
        public ActionResult ServeyCharts()
        {
            SqlConnection con = new SqlConnection();
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            List<ServeyOptions> servey = new List<ServeyOptions>();
            List<ServeyOptions> model = new List<ServeyOptions>();
            foreach (var chid in item.Children.ToList())
            {
                servey = GetSeletion(chid, servey);
            }
            string SqlConnection = Sitecore.Configuration.Settings.GetConnectionString("experienceforms").ToString();
            SqlConnection conn = new SqlConnection(SqlConnection);
            conn.Open();
            foreach (var serveyitem in servey)
            {
                ServeyOptions _servey = new ServeyOptions();
                _servey.Name = serveyitem.Name;
                _servey.Options = new Dictionary<string, int>();
                foreach (var serveyValue in serveyitem.Options)
                {
                    
                    
                    SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.FieldData LEFT OUTER JOIN FormEntry ON FieldData.FormEntryID =FormEntry.ID WHERE FormEntry.FormItemID =@FormID AND FieldName=@FormFieldName AND Value=@FormFieldValue", conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@FormID", item.ID.ToGuid().ToString());
                    cmd.Parameters.AddWithValue("@FormFieldName", serveyitem.Name);
                    cmd.Parameters.AddWithValue("@FormFieldValue",serveyValue.Key);
                    
                    DataTable dt = new DataTable();
                    //SqlDataAdapter da = new SqlDataAdapter(cmd);
                    //da.Fill(dt);
                    dt.Load(cmd.ExecuteReader());
                    //da.Dispose();
                    if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                        _servey.Options.Add(serveyValue.Key, dt.Rows.Count);
                    else
                        _servey.Options.Add(serveyValue.Key, 0);
                  

                }
                model.Add(_servey);
            }
            conn.Close();







            return View(model);
        }
       
        public List<ServeyOptions> GetSeletion(Item item, List<ServeyOptions> serveyOptions)
        {
            
            if (item.TemplateID == Templates.SitecoreForm.Fields.SectionTemplateID)
            {
                
                    ServeyOptions obj = new ServeyOptions();
                obj.Options = new Dictionary<string, int>();
                    var getoption = FilterRecodeForSurvey(item, obj);
                    serveyOptions.Add(getoption);
            }
            if(item.HasChildren) 
            {
                foreach(var mainchild in item.Children.ToList())
                {
                    GetSeletion(mainchild, serveyOptions);
                }
            }
            return serveyOptions;
        }
        public ServeyOptions FilterRecodeForSurvey(Item item, ServeyOptions options)
        {
            if (item.TemplateID == Templates.SitecoreForm.Fields.RadioButtonListTemplateID)
            {
                options.Name = item.Name;
            }
            if (item.TemplateID == Templates.SitecoreForm.Fields.ExtendedListItemTemplateID)
            {
                var filedvalue = item.Fields[Templates.SitecoreForm.Fields.ExtendedFiledValueID];
                if(filedvalue!=null && !string.IsNullOrEmpty(filedvalue.ToString()))
                options.Options.Add(filedvalue.Value.ToString(), 0);
            }
            if (item.HasChildren)
            {
                foreach (var inneritem in item.Children.ToList())
                {
                    FilterRecodeForSurvey(inneritem, options);
                }
            }
            return options;
        }
        public class ServeyOptions
        {
            public string Name { get; set; }
            public Dictionary<string,int> Options { get; set; }
        }
    }
}