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
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class TestplanType : INotifyPropertyChanged
    {
        private ObservableCollection<TestplanTypeNode> nodeField;

        private TestplanTypeSelectedSymptom selectedSymptomField;

        private ObservableCollection<TestplanTypeFaultgroup> faultgroupFilterListField;

        private TestplanTypeTypeOfTestplan typeOfTestplanField;

        [XmlElement("Node")]
        public ObservableCollection<TestplanTypeNode> Node
        {
            get
            {
                return nodeField;
            }
            set
            {
                if (nodeField != null)
                {
                    if (!nodeField.Equals(value))
                    {
                        nodeField = value;
                        OnPropertyChanged("Node");
                    }
                }
                else
                {
                    nodeField = value;
                    OnPropertyChanged("Node");
                }
            }
        }

        public TestplanTypeSelectedSymptom SelectedSymptom
        {
            get
            {
                return selectedSymptomField;
            }
            set
            {
                if (selectedSymptomField != null)
                {
                    if (!selectedSymptomField.Equals(value))
                    {
                        selectedSymptomField = value;
                        OnPropertyChanged("SelectedSymptom");
                    }
                }
                else
                {
                    selectedSymptomField = value;
                    OnPropertyChanged("SelectedSymptom");
                }
            }
        }

        [XmlArrayItem("Faultgroup", IsNullable = false)]
        public ObservableCollection<TestplanTypeFaultgroup> FaultgroupFilterList
        {
            get
            {
                return faultgroupFilterListField;
            }
            set
            {
                if (faultgroupFilterListField != null)
                {
                    if (!faultgroupFilterListField.Equals(value))
                    {
                        faultgroupFilterListField = value;
                        OnPropertyChanged("FaultgroupFilterList");
                    }
                }
                else
                {
                    faultgroupFilterListField = value;
                    OnPropertyChanged("FaultgroupFilterList");
                }
            }
        }

        [XmlAttribute]
        public TestplanTypeTypeOfTestplan TypeOfTestplan
        {
            get
            {
                return typeOfTestplanField;
            }
            set
            {
                if (!typeOfTestplanField.Equals(value))
                {
                    typeOfTestplanField = value;
                    OnPropertyChanged("TypeOfTestplan");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TestplanType()
        {
            faultgroupFilterListField = new ObservableCollection<TestplanTypeFaultgroup>();
            selectedSymptomField = new TestplanTypeSelectedSymptom();
            nodeField = new ObservableCollection<TestplanTypeNode>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
