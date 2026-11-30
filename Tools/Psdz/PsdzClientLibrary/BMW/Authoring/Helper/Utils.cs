using BMW.Rheingold.CoreFramework;
using System;
using System.ComponentModel;
using BMW.Rheingold.CoreFramework.Utility;

namespace BMW.Authoring.Helper
{
    [AuthorAPI(SelectableTypeDeclaration = false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class Utils
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static DateTime CreateDateTimeWithFallback(int? year, int? month, int? day)
        {
            try
            {
                return new DateTime(year.Value, month.Value, day.Value);
            }
            catch
            {
                string text = "null";
                string text2 = ((!year.HasValue) ? text : year.ToString());
                string text3 = ((!month.HasValue) ? text : month.ToString());
                string text4 = ((!day.HasValue) ? text : day.ToString());
                Log.Warning("Utils.CreateDateTimeWithFallback", "Cannot create DateTime object from year: " + text2 + ", month: " + text3 + ", day: " + text4 + ", reverting to DateTime.MinValue");
            }
            return DateTime.MinValue;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static string CreatePassword(int length)
        {
            return PasswordUtility.GeneratePassword(length);
        }
    }
}
