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
    public class ActionTypeResultObject : INotifyPropertyChanged
    {
        private object itemField;

        private DateTime startTimeField;

        [XmlElement("CalculatedTherapyPlan", typeof(ActionTypeResultObjectCalculatedTherapyPlan))]
        [XmlElement("CurrentContext", typeof(CurrentContextType))]
        [XmlElement("EcuLcSwitchList", typeof(LcSwitchResultType))]
        [XmlElement("FaultList", typeof(FaultListType))]
        [XmlElement("TargetContext", typeof(TargetContextType))]
        [XmlElement("TestPlan", typeof(TestplanType))]
        public object Item
        {
            get
            {
                return itemField;
            }
            set
            {
                if (itemField != null)
                {
                    if (!itemField.Equals(value))
                    {
                        itemField = value;
                        OnPropertyChanged("Item");
                    }
                }
                else
                {
                    itemField = value;
                    OnPropertyChanged("Item");
                }
            }
        }

        [XmlAttribute]
        public DateTime StartTime
        {
            get
            {
                return startTimeField;
            }
            set
            {
                if (!startTimeField.Equals(value))
                {
                    startTimeField = value;
                    OnPropertyChanged("StartTime");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
