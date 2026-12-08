using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class ActionTypeResultObjectCalculatedTherapyPlan : TherapyPlanType, INotifyPropertyChanged
    {
        private int estimatedDurationField;

        private bool estimatedDurationFieldSpecified;

        public int EstimatedDuration
        {
            get
            {
                return estimatedDurationField;
            }
            set
            {
                if (!estimatedDurationField.Equals(value))
                {
                    estimatedDurationField = value;
                    OnPropertyChanged("EstimatedDuration");
                }
            }
        }

        [XmlIgnore]
        public bool EstimatedDurationSpecified
        {
            get
            {
                return estimatedDurationFieldSpecified;
            }
            set
            {
                if (!estimatedDurationFieldSpecified.Equals(value))
                {
                    estimatedDurationFieldSpecified = value;
                    OnPropertyChanged("EstimatedDurationSpecified");
                }
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        public new virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
