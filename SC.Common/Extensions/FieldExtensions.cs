using SC.Common.Infrastructure;
using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Resources.Media;
using System;

namespace SC.Common.Extensions
{
    public static class FieldExtensions
    {
        public static string ImageUrl(this ImageField imageField)
        {
            if (imageField?.MediaItem == null)
            {
                throw new ArgumentNullException(nameof(imageField));
            }

            var options = MediaUrlOptions.Empty;
            int width, height;

            if (int.TryParse(imageField.Width, out width))
            {
                options.Width = width;
            }

            if (int.TryParse(imageField.Height, out height))
            {
                options.Height = height;
            }
            return imageField.ImageUrl(options);
        }

        public static string ImageUrl(this Sitecore.Data.Fields.ImageField imageField, MediaUrlOptions options)
        {
            if (imageField?.MediaItem == null)
            {
                throw new ArgumentNullException(nameof(imageField));
            }

            return options == null ? imageField.ImageUrl() : HashingUtils.ProtectAssetUrl(MediaManager.GetMediaUrl(imageField.MediaItem, options));
        }
        public static string ImageUrl(this Field Field)
        {
            Sitecore.Data.Fields.ImageField imageField = (Sitecore.Data.Fields.ImageField)Field;
            if (imageField?.MediaItem == null)
            {
                return "";
            }
            return imageField.ImageUrl();

        }
        public static bool IsChecked(this Field checkboxField)
        {
            if (checkboxField == null)
            {
                throw new ArgumentNullException(nameof(checkboxField));
            }
            return MainUtil.GetBool(checkboxField.Value, false);
        }

        public static DateTime GetDateTime(this Field DatetimeField, int addDays = 0)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            DateTime result = DateTime.MinValue;
            string sicordate = result.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out result);
            if (addDays > 0)
                result = result.AddDays(addDays);
            return result;
        }

        public static string DateInDDMMMMYYY(this Field DatetimeField)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            if (DatetimeField.Value == "")
            {
                return "";
            }
            DateTime dateresult = DateTime.MinValue;
            string sicordate = dateresult.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out dateresult);

            return dateresult.ToString("dd MMMM yyyy");
        }
        public static string DayofWeekofDate(this Field DatetimeField, int addDay = 0)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            if (DatetimeField.Value == "")
            {
                return "";
            }
            DateTime dateresult = DateTime.MinValue;
            string sicordate = dateresult.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out dateresult);
            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("dddd");

        }
        public static string DayofWeekofDate(this DateTime Datetime, int addDay = 0)
        {
            if (Datetime == null)
            {
                return "";
            }
            DateTime dateresult = Datetime;

            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("dddd");

        }
        public static string MonthofDate(this Field DatetimeField, int addDay = 0)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            if (DatetimeField.Value == "")
            {
                return "";
            }
            DateTime dateresult = DateTime.MinValue;
            string sicordate = dateresult.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out dateresult);
            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("MMMM");
        }

        public static string MonthofDate(this DateTime Datetime, int addDay = 0)
        {
            if (Datetime == null)
            {
                return "";
            }
            DateTime dateresult = Datetime;
            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("MMMM");
        }

        public static string DateofDate(this Field DatetimeField, int addDay = 0)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            if (DatetimeField.Value == "")
            {
                return "";
            }
            DateTime dateresult = DateTime.MinValue;
            string sicordate = dateresult.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out dateresult);
            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("dd");
        }
        public static string DateofDate(this DateTime Datetime, int addDay = 0)
        {
            if (Datetime == null)
            {
                return "";
            }
            DateTime dateresult = Datetime;
            //if (addDay > 0)
            //    dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("dd");
        }
        public static string YearofDate(this Field DatetimeField, int addDay = 0)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            if (DatetimeField.Value == "")
            {
                return "";
            }
            DateTime dateresult = DateTime.MinValue;
            string sicordate = dateresult.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out dateresult);
            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("yyyy");
        }
        public static string YearofDate(this DateTime Datetime, int addDay = 0)
        {
            if (Datetime == null)
            {
                return "";
            }
            DateTime dateresult = Datetime;
            if (addDay > 0)
                dateresult = dateresult.AddDays(addDay);
            return dateresult.ToString("yyyy");
        }
        public static string DateInDDMMMM(this Field DatetimeField)
        {
            if (DatetimeField == null)
            {
                throw new ArgumentNullException(nameof(DatetimeField));
            }
            if (DatetimeField.Value == "")
            {
                return "";
            }
            DateTime dateresult = DateTime.MinValue;
            string sicordate = dateresult.ToString();
            if (DatetimeField != null && !string.IsNullOrEmpty(DatetimeField.Value))
                sicordate = Sitecore.DateUtil.FormatIsoDate(DatetimeField.Value);
            DateTime.TryParse(sicordate, out dateresult);

            return dateresult.ToString("dd MMMM");
        }

        public static string CategoryName(this Field CategoryField)
        {
            string result = string.Empty;

            var Category = Sitecore.Context.Database.GetItem(new Sitecore.Data.ID(CategoryField.Value), Sitecore.Globalization.Language.Current);
            if (Category != null)
            {
                result = Category.Fields[Templates.Category.Fields.CategoryName] != null ? Category.Fields[Templates.Category.Fields.CategoryName].Value : "";
            }
            return result;
        }
    }
}