namespace BMW.Rheingold.CoreFramework
{
    public class PdfFieldData
    {
        public string Name { get; set; }

        public string Value { get; set; }

        public bool NeedsTranslation { get; set; }

        public bool NeedsColon { get; set; }

        public PdfFieldData(string name, string value, bool needsColon)
        {
            if (value == null)
            {
                Log.Warning(Log.CurrentMethod(), "The value of " + name + " field is NULL.");
                value = string.Empty;
            }
            Name = name;
            Value = value;
            NeedsColon = needsColon;
            NeedsTranslation = value.StartsWith("#");
        }
    }
}
