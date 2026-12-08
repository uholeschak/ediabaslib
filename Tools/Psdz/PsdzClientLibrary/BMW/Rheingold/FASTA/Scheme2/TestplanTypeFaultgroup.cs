using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class TestplanTypeFaultgroup : INotifyPropertyChanged
    {
        private ObservableCollection<TestplanTypeFaultgroupFaultGroupDescription> faultGroupDescriptionField;

        private bool isActiveField;

        [XmlElement("FaultGroupDescription")]
        public ObservableCollection<TestplanTypeFaultgroupFaultGroupDescription> FaultGroupDescription
        {
            get
            {
                return faultGroupDescriptionField;
            }
            set
            {
                if (faultGroupDescriptionField != null)
                {
                    if (!faultGroupDescriptionField.Equals(value))
                    {
                        faultGroupDescriptionField = value;
                        OnPropertyChanged("FaultGroupDescription");
                    }
                }
                else
                {
                    faultGroupDescriptionField = value;
                    OnPropertyChanged("FaultGroupDescription");
                }
            }
        }

        [XmlAttribute]
        public bool IsActive
        {
            get
            {
                return isActiveField;
            }
            set
            {
                if (!isActiveField.Equals(value))
                {
                    isActiveField = value;
                    OnPropertyChanged("IsActive");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TestplanTypeFaultgroup()
        {
            faultGroupDescriptionField = new ObservableCollection<TestplanTypeFaultgroupFaultGroupDescription>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
