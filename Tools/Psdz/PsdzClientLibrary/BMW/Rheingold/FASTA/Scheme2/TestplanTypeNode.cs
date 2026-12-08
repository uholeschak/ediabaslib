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
    public class TestplanTypeNode : INotifyPropertyChanged
    {
        private ObservableCollection<TestplanTypeNodeTitle> titleField;

        private ObservableCollection<TestplanTypeNodeInfoObject> infoObjectListField;

        private ObservableCollection<object> symptomListField;

        private string idField;

        private string priorityField;

        private string sysNameField;

        [XmlElement("Title")]
        public ObservableCollection<TestplanTypeNodeTitle> Title
        {
            get
            {
                return titleField;
            }
            set
            {
                if (titleField != null)
                {
                    if (!titleField.Equals(value))
                    {
                        titleField = value;
                        OnPropertyChanged("Title");
                    }
                }
                else
                {
                    titleField = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        [XmlArrayItem("InfoObject", IsNullable = false)]
        public ObservableCollection<TestplanTypeNodeInfoObject> InfoObjectList
        {
            get
            {
                return infoObjectListField;
            }
            set
            {
                if (infoObjectListField != null)
                {
                    if (!infoObjectListField.Equals(value))
                    {
                        infoObjectListField = value;
                        OnPropertyChanged("InfoObjectList");
                    }
                }
                else
                {
                    infoObjectListField = value;
                    OnPropertyChanged("InfoObjectList");
                }
            }
        }

        [XmlArrayItem("FaultPatternList", typeof(TestplanTypeNodeFaultPatternList), IsNullable = false)]
        [XmlArrayItem("Symptom", typeof(TestplanTypeNodeSymptom), IsNullable = false)]
        public ObservableCollection<object> SymptomList
        {
            get
            {
                return symptomListField;
            }
            set
            {
                if (symptomListField != null)
                {
                    if (!symptomListField.Equals(value))
                    {
                        symptomListField = value;
                        OnPropertyChanged("SymptomList");
                    }
                }
                else
                {
                    symptomListField = value;
                    OnPropertyChanged("SymptomList");
                }
            }
        }

        [XmlAttribute]
        public string Id
        {
            get
            {
                return idField;
            }
            set
            {
                if (idField != null)
                {
                    if (!idField.Equals(value))
                    {
                        idField = value;
                        OnPropertyChanged("Id");
                    }
                }
                else
                {
                    idField = value;
                    OnPropertyChanged("Id");
                }
            }
        }

        [XmlAttribute]
        public string Priority
        {
            get
            {
                return priorityField;
            }
            set
            {
                if (priorityField != null)
                {
                    if (!priorityField.Equals(value))
                    {
                        priorityField = value;
                        OnPropertyChanged("Priority");
                    }
                }
                else
                {
                    priorityField = value;
                    OnPropertyChanged("Priority");
                }
            }
        }

        [XmlAttribute]
        public string SysName
        {
            get
            {
                return sysNameField;
            }
            set
            {
                if (sysNameField != null)
                {
                    if (!sysNameField.Equals(value))
                    {
                        sysNameField = value;
                        OnPropertyChanged("SysName");
                    }
                }
                else
                {
                    sysNameField = value;
                    OnPropertyChanged("SysName");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TestplanTypeNode()
        {
            symptomListField = new ObservableCollection<object>();
            infoObjectListField = new ObservableCollection<TestplanTypeNodeInfoObject>();
            titleField = new ObservableCollection<TestplanTypeNodeTitle>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
