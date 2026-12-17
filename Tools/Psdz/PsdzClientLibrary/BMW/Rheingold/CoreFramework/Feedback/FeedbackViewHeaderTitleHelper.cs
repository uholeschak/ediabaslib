using System.Linq;
using System.Runtime.Serialization;

namespace BMW.Rheingold.CoreFramework.Feedback
{
    [DataContract]
    public class FeedbackViewHeaderTitleHelper : IFeedbackViewHeaderTitleHelper
    {
        private bool isGeneralUiTitle;

        private string title3MnimizedServiceProgram;

        [DataMember]
        public string Title1 { get; private set; }

        [DataMember]
        public string Title2 { get; private set; }

        [DataMember]
        public string Title3 { get; private set; }

        public void SetDocumentTitle(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                string[] source = title.Split('-');
                Title1 = GetDocumentTypeFromAbbreviation(source.FirstOrDefault()).Split('(').FirstOrDefault()?.TrimEnd();
                Title2 = title;
                Title3 = string.Empty;
                isGeneralUiTitle = false;
            }
        }

        public void SetDocumentSubTitle(string title, string version)
        {
            if (!isGeneralUiTitle)
            {
                Title3 = title + " - V." + version;
            }
        }

        public void SetGeneralUiTitle(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                string[] source = title.Replace("-\n", "").Replace("\n", " ").Split('-');
                Title1 = source.ElementAtOrDefault(0).TrimEnd();
                Title2 = source.ElementAtOrDefault(1).TrimEnd();
                Title3 = string.Empty;
                isGeneralUiTitle = true;
            }
        }

        public void SetGeneralUiSubTitle(string title)
        {
            if (isGeneralUiTitle)
            {
                Title3 = title;
            }
        }

        public void StoreSubTitleForMinimizedServiceProgram()
        {
            title3MnimizedServiceProgram = Title3;
        }

        public void RestoreSubTitleForMinimizedServiceProgram()
        {
            Title3 = title3MnimizedServiceProgram;
            title3MnimizedServiceProgram = string.Empty;
        }

        public override string ToString()
        {
            return Title1 + " - " + Title2 + " - " + Title3;
        }

        private string GetDocumentTypeFromAbbreviation(string abbreviation)
        {
            if (string.IsNullOrEmpty(abbreviation))
            {
                return string.Empty;
            }
            //[-] return DatabaseProviderFactory.Instance?.GetInfoTypeByAbbreviation(abbreviation.ToUpper());
            //[+] return string.Empty;
            return string.Empty;
        }
    }
}
