using System.Web.Mvc;
using System.IO;
using System.Net;
using SC.Feature.Models;

namespace SC.Feature.Controllers
{
    public class DomainController : Controller
    {
        // GET: Domain
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult FindDomain(DomainModel domainModel)
        {
            DomainModel DmModel = new DomainModel();
            var responseData = "";
            if (domainModel.Name != null)
            {
                string Action = "&action=Check&tab=0";
                //qry = keyur.com.qa & action = Check & tab = 0
                WebRequest req = WebRequest.Create(@"http://whois.registry.qa/whois/whois_check.jsp?qry=" + domainModel.Name + domainModel.Domain + Action);
                req.Method = "GET";

                StreamReader responseReader = new StreamReader(req.GetResponse().GetResponseStream());
                responseData = responseReader.ReadToEnd();

                if (responseData != null)
                {
                    var start = responseData.IndexOf("<tr><td class='form_ftd'>Query Result</td><td>");
                    var End = responseData.IndexOf(@"</td></tr>
				
				<tr>
					<td>&nbsp;</td>
					<td><input type='submit' value='Check' name='action'/></td>
				</tr>
			</table>
		</fieldset>");

                    var length = End - start;
                    var getstring = responseData.Substring(start, length);
                    var result = getstring.Replace("<tr><td class='form_ftd'>Query Result</td><td>", "");
                    if (result == "Available")
                    {
                        DmModel.IsSuccess = true;
                    }
                }
            }

            return View(DmModel);

        }
    }
}