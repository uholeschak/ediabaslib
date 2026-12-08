namespace BMW.Rheingold.CoreFramework
{
    public static class LanguageEnumConverter
    {
        public static string ConvertFromCultureLanguageCodeToDBLanguageExtension(string cultureLangCode)
        {
            string result = "ENGB";
            switch (cultureLangCode)
            {
                case "de-DE":
                    result = "DEDE";
                    break;
                case "en-GB":
                    result = "ENGB";
                    break;
                case "en-US":
                    result = "ENUS";
                    break;
                case "fr-FR":
                    result = "FR";
                    break;
                case "es-ES":
                    result = "ES";
                    break;
                case "th-TH":
                    result = "TH";
                    break;
                case "tr-TR":
                    result = "TR";
                    break;
                case "el-GR":
                    result = "EL";
                    break;
                case "ja-JP":
                    result = "JA";
                    break;
                case "ru-RU":
                    result = "RU";
                    break;
                case "it-IT":
                    result = "IT";
                    break;
                case "nl-NL":
                    result = "NL";
                    break;
                case "pt-PT":
                    result = "PT";
                    break;
                case "sv-SE":
                    result = "SV";
                    break;
                case "zh-CN":
                    result = "ZHCN";
                    break;
                case "zh-TW":
                    result = "ZHTW";
                    break;
                case "ko-KR":
                    result = "KO";
                    break;
                case "cs-CZ":
                    result = "CSCZ";
                    break;
                case "pl-PL":
                    result = "PLPL";
                    break;
                case "id-ID":
                    result = "ID";
                    break;
                default:
                    Log.Error("EnumConfigTypes.ConvertFromCultureLanguageCodeToDBLanguageExtension()", "Unknown culture string '{0}'!", cultureLangCode);
                    break;
            }
            return result;
        }

        public static EnumConfigTypes getEnumConfigType(string cultureStr)
        {
            switch (cultureStr)
            {
                case "en-GB":
                    return EnumConfigTypes.en_GB;
                case "en-US":
                    return EnumConfigTypes.en_US;
                case "de-DE":
                    return EnumConfigTypes.de_DE;
                case "el-GR":
                    return EnumConfigTypes.el_GR;
                case "es-ES":
                    return EnumConfigTypes.es_ES;
                case "fr-FR":
                    return EnumConfigTypes.fr_FR;
                case "id-ID":
                    return EnumConfigTypes.id_ID;
                case "it-IT":
                    return EnumConfigTypes.it_IT;
                case "ja-JP":
                    return EnumConfigTypes.ja_JP;
                case "ko-KR":
                    return EnumConfigTypes.ko_KR;
                case "nl-NL":
                    return EnumConfigTypes.nl_NL;
                case "pl-PL":
                    return EnumConfigTypes.pl_PL;
                case "pt-PT":
                    return EnumConfigTypes.pt_PT;
                case "ru-RU":
                    return EnumConfigTypes.ru_RU;
                case "sv-SE":
                    return EnumConfigTypes.sv_SE;
                case "th-TH":
                    return EnumConfigTypes.th_TH;
                case "tr-TR":
                    return EnumConfigTypes.tr_TR;
                case "zh-CN":
                    return EnumConfigTypes.zh_CN;
                case "zh-TW":
                    return EnumConfigTypes.zh_TW;
                case "cs-CZ":
                    return EnumConfigTypes.cs_CZ;
                default:
                    return EnumConfigTypes.en_GB;
            }
        }
    }
}
