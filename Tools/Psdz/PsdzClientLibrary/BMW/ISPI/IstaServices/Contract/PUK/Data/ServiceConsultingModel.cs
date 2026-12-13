using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class ServiceConsultingModel
    {
        [DataMember]
        private string overallMemo;

        [DataMember]
        private string orderDate;

        [DataMember]
        private string orderNumber;

        [DataMember]
        private string jobTitle;

        [DataMember]
        private string customerErrorDescription;

        [DataMember]
        private string customerVoiceTranscript;

        [DataMember]
        private string customerApprovalRepairCosts;

        [DataMember]
        private string customerEstimationOfCosts;

        [DataMember]
        private string jobComment;

        [DataMember]
        private string pumaSIBNo;

        [DataMember]
        private string labourValue;

        [DataMember]
        private string parts;

        [DataMember]
        private string istaDiagnosis;

        [DataMember]
        private string maintenance;

        [DataMember]
        private bool pukHeaderVisible;

        public string OverallMemo
        {
            get
            {
                return overallMemo;
            }
            set
            {
                char[] trimChars = new char[4] { '\n', '\v', '\r', '\f' };
                overallMemo = value?.TrimEnd(trimChars);
            }
        }

        public string OverallMemoShort => ShortTheTextIfThatBreaks(overallMemo);

        public string OrderDate
        {
            get
            {
                return orderDate;
            }
            set
            {
                orderDate = value;
            }
        }

        public string OrderNumber
        {
            get
            {
                return orderNumber;
            }
            set
            {
                orderNumber = value;
            }
        }

        public string JobTitle
        {
            get
            {
                return jobTitle;
            }
            set
            {
                jobTitle = value;
            }
        }

        public string CustomerErrorDescription
        {
            get
            {
                return customerErrorDescription;
            }
            set
            {
                customerErrorDescription = value;
            }
        }

        public string CustomerVoiceTranscript
        {
            get
            {
                return customerVoiceTranscript;
            }
            set
            {
                customerVoiceTranscript = value;
            }
        }

        public string CustomerApprovalRepairCosts
        {
            get
            {
                return customerApprovalRepairCosts;
            }
            set
            {
                customerApprovalRepairCosts = value;
            }
        }

        public string CustomerEstimationOfCosts
        {
            get
            {
                return customerEstimationOfCosts;
            }
            set
            {
                customerEstimationOfCosts = value;
            }
        }

        public string JobComment
        {
            get
            {
                return jobComment;
            }
            set
            {
                jobComment = value;
            }
        }

        public string PumaSibNo
        {
            get
            {
                return pumaSIBNo;
            }
            set
            {
                pumaSIBNo = value;
            }
        }

        public string LabourValue
        {
            get
            {
                return labourValue;
            }
            set
            {
                labourValue = value;
            }
        }

        public string Parts
        {
            get
            {
                return parts;
            }
            set
            {
                parts = value;
            }
        }

        public string ISTADiagnosis
        {
            get
            {
                return istaDiagnosis;
            }
            set
            {
                istaDiagnosis = value;
            }
        }

        public string Maintenance
        {
            get
            {
                return maintenance;
            }
            set
            {
                maintenance = value;
            }
        }

        public bool PUKHeaderVisible
        {
            get
            {
                return pukHeaderVisible;
            }
            set
            {
                pukHeaderVisible = value;
            }
        }

        private string ShortTheTextIfThatBreaks(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                int item = text.IndexOf("\\m", StringComparison.Ordinal);
                int item2 = text.IndexOf("\n", StringComparison.Ordinal);
                int item3 = text.IndexOf("\v", StringComparison.Ordinal);
                int item4 = text.IndexOf("\r", StringComparison.Ordinal);
                int item5 = text.IndexOf("\f", StringComparison.Ordinal);
                List<int> source = new List<int> { item, item2, item3, item4, item5 }.FindAll((int e) => e != -1);
                if (source.Any())
                {
                    int length = source.Min();
                    return text.Substring(0, length) + "...";
                }
            }
            return text;
        }
    }
}
