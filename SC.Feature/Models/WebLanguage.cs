using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Models
{
    public class WebLanguage
    {
        public string NativeName { get; set; }
        public string Url { get; set; }
        public string DisplayName { get; set; }
        public bool currentLanguage { get; set; }
    }
}