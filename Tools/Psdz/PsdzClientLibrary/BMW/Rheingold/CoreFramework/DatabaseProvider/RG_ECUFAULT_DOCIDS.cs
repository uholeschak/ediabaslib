using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class RG_ECUFAULT_DOCIDS : INotifyPropertyChanged
    {
        private decimal eCUFAULT_IDField;
        private decimal? infoObjectIdField;
        private decimal? cONTENT_DEDEField;
        private decimal? cONTENT_ENGBField;
        private decimal? cONTENT_ENUSField;
        private decimal? cONTENT_FRField;
        private decimal? cONTENT_THField;
        private decimal? cONTENT_SVField;
        private decimal? cONTENT_ITField;
        private decimal? cONTENT_ESField;
        private decimal? cONTENT_IDField;
        private decimal? cONTENT_KOField;
        private decimal? cONTENT_ELField;
        private decimal? cONTENT_TRField;
        private decimal? cONTENT_ZHCNField;
        private decimal? cONTENT_RUField;
        private decimal? cONTENT_NLField;
        private decimal? cONTENT_PTField;
        private decimal? cONTENT_ZHTWField;
        private decimal? cONTENT_JAField;
        private decimal? cONTENT_CSCZField;
        private decimal? cONTENT_PLPLField;
        public decimal ECUFAULT_ID
        {
            get
            {
                return eCUFAULT_IDField;
            }

            set
            {
                _ = eCUFAULT_IDField;
                if (!eCUFAULT_IDField.Equals(value))
                {
                    eCUFAULT_IDField = value;
                    OnPropertyChanged("ECUFAULT_ID");
                }
            }
        }

        public decimal? InfoObjectId
        {
            get
            {
                return infoObjectIdField;
            }

            set
            {
                if (infoObjectIdField.HasValue)
                {
                    if (!infoObjectIdField.Equals(value))
                    {
                        infoObjectIdField = value;
                        OnPropertyChanged("InfoObjectId");
                    }
                }
                else
                {
                    infoObjectIdField = value;
                    OnPropertyChanged("InfoObjectId");
                }
            }
        }

        public decimal? CONTENT_DEDE
        {
            get
            {
                return cONTENT_DEDEField;
            }

            set
            {
                if (cONTENT_DEDEField.HasValue)
                {
                    if (!cONTENT_DEDEField.Equals(value))
                    {
                        cONTENT_DEDEField = value;
                        OnPropertyChanged("CONTENT_DEDE");
                    }
                }
                else
                {
                    cONTENT_DEDEField = value;
                    OnPropertyChanged("CONTENT_DEDE");
                }
            }
        }

        public decimal? CONTENT_ENGB
        {
            get
            {
                return cONTENT_ENGBField;
            }

            set
            {
                if (cONTENT_ENGBField.HasValue)
                {
                    if (!cONTENT_ENGBField.Equals(value))
                    {
                        cONTENT_ENGBField = value;
                        OnPropertyChanged("CONTENT_ENGB");
                    }
                }
                else
                {
                    cONTENT_ENGBField = value;
                    OnPropertyChanged("CONTENT_ENGB");
                }
            }
        }

        public decimal? CONTENT_ENUS
        {
            get
            {
                return cONTENT_ENUSField;
            }

            set
            {
                if (cONTENT_ENUSField.HasValue)
                {
                    if (!cONTENT_ENUSField.Equals(value))
                    {
                        cONTENT_ENUSField = value;
                        OnPropertyChanged("CONTENT_ENUS");
                    }
                }
                else
                {
                    cONTENT_ENUSField = value;
                    OnPropertyChanged("CONTENT_ENUS");
                }
            }
        }

        public decimal? CONTENT_FR
        {
            get
            {
                return cONTENT_FRField;
            }

            set
            {
                if (cONTENT_FRField.HasValue)
                {
                    if (!cONTENT_FRField.Equals(value))
                    {
                        cONTENT_FRField = value;
                        OnPropertyChanged("CONTENT_FR");
                    }
                }
                else
                {
                    cONTENT_FRField = value;
                    OnPropertyChanged("CONTENT_FR");
                }
            }
        }

        public decimal? CONTENT_TH
        {
            get
            {
                return cONTENT_THField;
            }

            set
            {
                if (cONTENT_THField.HasValue)
                {
                    if (!cONTENT_THField.Equals(value))
                    {
                        cONTENT_THField = value;
                        OnPropertyChanged("CONTENT_TH");
                    }
                }
                else
                {
                    cONTENT_THField = value;
                    OnPropertyChanged("CONTENT_TH");
                }
            }
        }

        public decimal? CONTENT_SV
        {
            get
            {
                return cONTENT_SVField;
            }

            set
            {
                if (cONTENT_SVField.HasValue)
                {
                    if (!cONTENT_SVField.Equals(value))
                    {
                        cONTENT_SVField = value;
                        OnPropertyChanged("CONTENT_SV");
                    }
                }
                else
                {
                    cONTENT_SVField = value;
                    OnPropertyChanged("CONTENT_SV");
                }
            }
        }

        public decimal? CONTENT_IT
        {
            get
            {
                return cONTENT_ITField;
            }

            set
            {
                if (cONTENT_ITField.HasValue)
                {
                    if (!cONTENT_ITField.Equals(value))
                    {
                        cONTENT_ITField = value;
                        OnPropertyChanged("CONTENT_IT");
                    }
                }
                else
                {
                    cONTENT_ITField = value;
                    OnPropertyChanged("CONTENT_IT");
                }
            }
        }

        public decimal? CONTENT_ES
        {
            get
            {
                return cONTENT_ESField;
            }

            set
            {
                if (cONTENT_ESField.HasValue)
                {
                    if (!cONTENT_ESField.Equals(value))
                    {
                        cONTENT_ESField = value;
                        OnPropertyChanged("CONTENT_ES");
                    }
                }
                else
                {
                    cONTENT_ESField = value;
                    OnPropertyChanged("CONTENT_ES");
                }
            }
        }

        public decimal? CONTENT_ID
        {
            get
            {
                return cONTENT_IDField;
            }

            set
            {
                if (cONTENT_IDField.HasValue)
                {
                    if (!cONTENT_IDField.Equals(value))
                    {
                        cONTENT_IDField = value;
                        OnPropertyChanged("CONTENT_ID");
                    }
                }
                else
                {
                    cONTENT_IDField = value;
                    OnPropertyChanged("CONTENT_ID");
                }
            }
        }

        public decimal? CONTENT_KO
        {
            get
            {
                return cONTENT_KOField;
            }

            set
            {
                if (cONTENT_KOField.HasValue)
                {
                    if (!cONTENT_KOField.Equals(value))
                    {
                        cONTENT_KOField = value;
                        OnPropertyChanged("CONTENT_KO");
                    }
                }
                else
                {
                    cONTENT_KOField = value;
                    OnPropertyChanged("CONTENT_KO");
                }
            }
        }

        public decimal? CONTENT_EL
        {
            get
            {
                return cONTENT_ELField;
            }

            set
            {
                if (cONTENT_ELField.HasValue)
                {
                    if (!cONTENT_ELField.Equals(value))
                    {
                        cONTENT_ELField = value;
                        OnPropertyChanged("CONTENT_EL");
                    }
                }
                else
                {
                    cONTENT_ELField = value;
                    OnPropertyChanged("CONTENT_EL");
                }
            }
        }

        public decimal? CONTENT_TR
        {
            get
            {
                return cONTENT_TRField;
            }

            set
            {
                if (cONTENT_TRField.HasValue)
                {
                    if (!cONTENT_TRField.Equals(value))
                    {
                        cONTENT_TRField = value;
                        OnPropertyChanged("CONTENT_TR");
                    }
                }
                else
                {
                    cONTENT_TRField = value;
                    OnPropertyChanged("CONTENT_TR");
                }
            }
        }

        public decimal? CONTENT_ZHCN
        {
            get
            {
                return cONTENT_ZHCNField;
            }

            set
            {
                if (cONTENT_ZHCNField.HasValue)
                {
                    if (!cONTENT_ZHCNField.Equals(value))
                    {
                        cONTENT_ZHCNField = value;
                        OnPropertyChanged("CONTENT_ZHCN");
                    }
                }
                else
                {
                    cONTENT_ZHCNField = value;
                    OnPropertyChanged("CONTENT_ZHCN");
                }
            }
        }

        public decimal? CONTENT_RU
        {
            get
            {
                return cONTENT_RUField;
            }

            set
            {
                if (cONTENT_RUField.HasValue)
                {
                    if (!cONTENT_RUField.Equals(value))
                    {
                        cONTENT_RUField = value;
                        OnPropertyChanged("CONTENT_RU");
                    }
                }
                else
                {
                    cONTENT_RUField = value;
                    OnPropertyChanged("CONTENT_RU");
                }
            }
        }

        public decimal? CONTENT_NL
        {
            get
            {
                return cONTENT_NLField;
            }

            set
            {
                if (cONTENT_NLField.HasValue)
                {
                    if (!cONTENT_NLField.Equals(value))
                    {
                        cONTENT_NLField = value;
                        OnPropertyChanged("CONTENT_NL");
                    }
                }
                else
                {
                    cONTENT_NLField = value;
                    OnPropertyChanged("CONTENT_NL");
                }
            }
        }

        public decimal? CONTENT_PT
        {
            get
            {
                return cONTENT_PTField;
            }

            set
            {
                if (cONTENT_PTField.HasValue)
                {
                    if (!cONTENT_PTField.Equals(value))
                    {
                        cONTENT_PTField = value;
                        OnPropertyChanged("CONTENT_PT");
                    }
                }
                else
                {
                    cONTENT_PTField = value;
                    OnPropertyChanged("CONTENT_PT");
                }
            }
        }

        public decimal? CONTENT_ZHTW
        {
            get
            {
                return cONTENT_ZHTWField;
            }

            set
            {
                if (cONTENT_ZHTWField.HasValue)
                {
                    if (!cONTENT_ZHTWField.Equals(value))
                    {
                        cONTENT_ZHTWField = value;
                        OnPropertyChanged("CONTENT_ZHTW");
                    }
                }
                else
                {
                    cONTENT_ZHTWField = value;
                    OnPropertyChanged("CONTENT_ZHTW");
                }
            }
        }

        public decimal? CONTENT_JA
        {
            get
            {
                return cONTENT_JAField;
            }

            set
            {
                if (cONTENT_JAField.HasValue)
                {
                    if (!cONTENT_JAField.Equals(value))
                    {
                        cONTENT_JAField = value;
                        OnPropertyChanged("CONTENT_JA");
                    }
                }
                else
                {
                    cONTENT_JAField = value;
                    OnPropertyChanged("CONTENT_JA");
                }
            }
        }

        public decimal? CONTENT_CSCZ
        {
            get
            {
                return cONTENT_CSCZField;
            }

            set
            {
                if (cONTENT_CSCZField.HasValue)
                {
                    if (!cONTENT_CSCZField.Equals(value))
                    {
                        cONTENT_CSCZField = value;
                        OnPropertyChanged("CONTENT_CSCZ");
                    }
                }
                else
                {
                    cONTENT_CSCZField = value;
                    OnPropertyChanged("CONTENT_CSCZ");
                }
            }
        }

        public decimal? CONTENT_PLPL
        {
            get
            {
                return cONTENT_PLPLField;
            }

            set
            {
                if (cONTENT_PLPLField.HasValue)
                {
                    if (!cONTENT_PLPLField.Equals(value))
                    {
                        cONTENT_PLPLField = value;
                        OnPropertyChanged("CONTENT_PLPL");
                    }
                }
                else
                {
                    cONTENT_PLPLField = value;
                    OnPropertyChanged("CONTENT_PLPL");
                }
            }
        }

        public decimal Content
        {
            get
            {
                decimal? num;
                switch (ConfigSettings.CurrentUICulture)
                {
                    case "de-DE":
                        num = CONTENT_DEDE;
                        break;
                    case "en-GB":
                        num = CONTENT_ENGB;
                        break;
                    case "en-US":
                        num = CONTENT_ENUS;
                        break;
                    case "fr-FR":
                        num = CONTENT_FR;
                        break;
                    case "es-ES":
                        num = CONTENT_ES;
                        break;
                    case "th-TH":
                        num = CONTENT_TH;
                        break;
                    case "tr-TR":
                        num = CONTENT_TR;
                        break;
                    case "el-GR":
                        num = CONTENT_EL;
                        break;
                    case "ja-JP":
                        num = CONTENT_JA;
                        break;
                    case "ru-RU":
                        num = CONTENT_RU;
                        break;
                    case "it-IT":
                        num = CONTENT_IT;
                        break;
                    case "nl-NL":
                        num = CONTENT_NL;
                        break;
                    case "pl-PL":
                        num = CONTENT_PLPL;
                        break;
                    case "cs-CZ":
                        num = CONTENT_CSCZ;
                        break;
                    case "pt-PT":
                        num = CONTENT_PT;
                        break;
                    case "sv-SE":
                        num = CONTENT_SV;
                        break;
                    case "zh-CN":
                        num = CONTENT_ZHCN;
                        break;
                    case "zh-TW":
                        num = CONTENT_ZHTW;
                        break;
                    case "ko-KR":
                        num = CONTENT_KO;
                        break;
                    default:
                        Log.Warning("RG_ECUFAULT_DOCIDS.get_Content", "CurrentUICulture {0} not available - language set to enGB", ConfigSettings.CurrentUICulture);
                        num = CONTENT_ENGB;
                        break;
                }

                if (num.HasValue)
                {
                    return num.Value;
                }

                Log.Warning("RG_ECUFAULT_DOCIDS.get_Content", "Content ID for CurrentUICulture {0} is null - returning 0", ConfigSettings.CurrentUICulture);
                return 0m;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual RG_ECUFAULT_DOCIDS Clone()
        {
            return (RG_ECUFAULT_DOCIDS)MemberwiseClone();
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (!(obj is RG_ECUFAULT_DOCIDS rG_ECUFAULT_DOCIDS))
            {
                return false;
            }

            if (ECUFAULT_ID != rG_ECUFAULT_DOCIDS.ECUFAULT_ID)
            {
                return false;
            }

            if (CONTENT_DEDE.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_DEDE.HasValue && !CONTENT_DEDE.Equals(rG_ECUFAULT_DOCIDS.CONTENT_DEDE))
            {
                return false;
            }

            if (CONTENT_ENGB.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_ENGB.HasValue && !CONTENT_ENGB.Equals(rG_ECUFAULT_DOCIDS.CONTENT_ENGB))
            {
                return false;
            }

            if (CONTENT_ENUS.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_ENUS.HasValue && !CONTENT_ENUS.Equals(rG_ECUFAULT_DOCIDS.CONTENT_ENUS))
            {
                return false;
            }

            if (CONTENT_FR.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_FR.HasValue && !CONTENT_FR.Equals(rG_ECUFAULT_DOCIDS.CONTENT_FR))
            {
                return false;
            }

            if (CONTENT_TH.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_TH.HasValue && !CONTENT_TH.Equals(rG_ECUFAULT_DOCIDS.CONTENT_TH))
            {
                return false;
            }

            if (CONTENT_SV.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_SV.HasValue && !CONTENT_SV.Equals(rG_ECUFAULT_DOCIDS.CONTENT_SV))
            {
                return false;
            }

            if (CONTENT_IT.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_IT.HasValue && !CONTENT_IT.Equals(rG_ECUFAULT_DOCIDS.CONTENT_IT))
            {
                return false;
            }

            if (CONTENT_ES.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_ES.HasValue && !CONTENT_ES.Equals(rG_ECUFAULT_DOCIDS.CONTENT_ES))
            {
                return false;
            }

            if (CONTENT_ID.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_ID.HasValue && !CONTENT_ID.Equals(rG_ECUFAULT_DOCIDS.CONTENT_ID))
            {
                return false;
            }

            if (CONTENT_KO.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_KO.HasValue && !CONTENT_KO.Equals(rG_ECUFAULT_DOCIDS.CONTENT_KO))
            {
                return false;
            }

            if (CONTENT_EL.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_EL.HasValue && !CONTENT_EL.Equals(rG_ECUFAULT_DOCIDS.CONTENT_EL))
            {
                return false;
            }

            if (CONTENT_TR.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_TR.HasValue && !CONTENT_TR.Equals(rG_ECUFAULT_DOCIDS.CONTENT_TR))
            {
                return false;
            }

            if (CONTENT_ZHCN.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_ZHCN.HasValue && !CONTENT_ZHCN.Equals(rG_ECUFAULT_DOCIDS.CONTENT_ZHCN))
            {
                return false;
            }

            if (CONTENT_RU.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_RU.HasValue && !CONTENT_RU.Equals(rG_ECUFAULT_DOCIDS.CONTENT_RU))
            {
                return false;
            }

            if (CONTENT_NL.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_NL.HasValue && !CONTENT_NL.Equals(rG_ECUFAULT_DOCIDS.CONTENT_NL))
            {
                return false;
            }

            if (CONTENT_PT.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_PT.HasValue && !CONTENT_PT.Equals(rG_ECUFAULT_DOCIDS.CONTENT_PT))
            {
                return false;
            }

            if (CONTENT_ZHTW.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_ZHTW.HasValue && !CONTENT_ZHTW.Equals(rG_ECUFAULT_DOCIDS.CONTENT_ZHTW))
            {
                return false;
            }

            if (CONTENT_JA.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_JA.HasValue && !CONTENT_JA.Equals(rG_ECUFAULT_DOCIDS.CONTENT_JA))
            {
                return false;
            }

            if (CONTENT_CSCZ.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_CSCZ.HasValue && !CONTENT_CSCZ.Equals(rG_ECUFAULT_DOCIDS.CONTENT_CSCZ))
            {
                return false;
            }

            if (CONTENT_PLPL.HasValue && rG_ECUFAULT_DOCIDS.CONTENT_PLPL.HasValue && !CONTENT_PLPL.Equals(rG_ECUFAULT_DOCIDS.CONTENT_PLPL))
            {
                return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            return ECUFAULT_ID.GetHashCode();
        }
    }
}