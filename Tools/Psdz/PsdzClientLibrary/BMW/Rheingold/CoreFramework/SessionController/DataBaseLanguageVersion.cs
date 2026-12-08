namespace BMW.Rheingold.CoreFramework.SessionController
{
    public class DataBaseLanguageVersion
    {
        public string StreamData { get; private set; }

        public string XmlValue { get; private set; }

        public DataBaseLanguageVersion(string streamdata, string xmlvalue)
        {
            StreamData = streamdata;
            XmlValue = xmlvalue;
        }
    }
}
