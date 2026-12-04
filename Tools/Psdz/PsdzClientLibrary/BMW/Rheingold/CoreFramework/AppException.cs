using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.Globalization;
using System.Runtime.Serialization;

#pragma warning disable CS0672, SYSLIB0051
namespace BMW.Rheingold.CoreFramework
{
    [Serializable]
    public class AppException : Exception
    {
        private readonly FormatedData details;

        private readonly FormatedData msg;

        private readonly FormatedData title;

        public string DetailsLocalized
        {
            get
            {
                if (details == null)
                {
                    return null;
                }
                return details.Localize();
            }
        }

        public override string Message
        {
            get
            {
                string text = string.Empty;
                CultureInfo culture = new CultureInfo("en-US");
                if (details != null)
                {
                    text = " --- " + details.Localize(culture);
                }
                return title.Localize(culture) + " --- " + msg.Localize(culture) + text;
            }
        }

        public string MessageLocalized
        {
            get
            {
                string text = msg.Localize();
                if (details == null)
                {
                    return text;
                }
                return text + "\n" + details.Localize();
            }
        }

        public string TitleLocalized => title.Localize();

        public string MessageId
        {
            get
            {
                if (msg == null)
                {
                    return "msg == null";
                }
                return msg.fmtStrId;
            }
        }

        public FormatedData MessageData => msg;

        public AppException(FormatedData msg)
            : this(msg, null)
        {
        }

        public AppException(FormatedData msg, FormatedData details)
        {
            this.details = details;
            title = new FormatedData("#Error");
            this.msg = msg;
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("Title", title.fmtStrId);
            info.AddValue("Message", msg.fmtStrId);
            if (details != null)
            {
                info.AddValue("Details", details.fmtStrId);
            }
        }
    }
}
