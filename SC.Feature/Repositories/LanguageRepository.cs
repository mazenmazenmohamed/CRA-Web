using SC.Common;
using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore.Collections;
using Sitecore.Data.Items;
using Sitecore.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Repositories
{
    [Service(typeof(ILanguageRepository))]
    public class LanguageRepository : ILanguageRepository
    {
        public IEnumerable<WebLanguage> GetWebsiteLaguages()
        {
            List<WebLanguage> languageList = new List<WebLanguage>();
            var currentLanguage = Sitecore.Globalization.Language.Current;
            var sitecoreCurrentUrl = Sitecore.Links.LinkManager.GetItemUrl(Sitecore.Context.Item);
            var currentUrl = HttpContext.Current.Request.Url.PathAndQuery;
            LanguageCollection languages = Sitecore.Context.Database.GetLanguages();
            if (!string.IsNullOrEmpty(currentUrl))
            {
                var currenturlSplit = currentUrl.Split('/');
                if (currenturlSplit != null && !string.IsNullOrEmpty(currenturlSplit[1]))
                {
                    var findlanguagename = languages.FirstOrDefault(x => x.Name == currenturlSplit[1]);
                    if (findlanguagename != null)
                        currentUrl = currentUrl.Replace("/" + findlanguagename.Name, "");
                }
            }
            foreach (Language language in languages)
            {


                WebLanguage webLanguage = new WebLanguage();
                Item contextLanguage = Sitecore.Context.Database.GetItem(language.Origin.ItemId);
                if (contextLanguage != null)
                {
                    webLanguage.DisplayName = contextLanguage.DisplayName.ToLower() == "en" ? "EN" : contextLanguage.DisplayName;
                }
                webLanguage.Url = "/" + language.Name + (!string.IsNullOrEmpty(currentUrl) ? currentUrl : sitecoreCurrentUrl);
                webLanguage.NativeName = language.Name;
                webLanguage.currentLanguage = (language == currentLanguage) ? true : false;
                languageList.Add(webLanguage);

            }
            return languageList;
        }
    }
}