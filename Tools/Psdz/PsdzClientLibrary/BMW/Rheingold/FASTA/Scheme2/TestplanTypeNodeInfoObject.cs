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
    public class TestplanTypeNodeInfoObject : INotifyPropertyChanged
    {
        private ObservableCollection<TestplanTypeNodeInfoObjectTitle> titleField;

        private string identifierField;

        private string infoTypeField;

        private string stateField;

        private string nameField;

        [XmlElement("Title")]
        public ObservableCollection<TestplanTypeNodeInfoObjectTitle> Title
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

        public string Identifier
        {
            get
            {
                return identifierField;
            }
            set
            {
                if (identifierField != null)
                {
                    if (!identifierField.Equals(value))
                    {
                        identifierField = value;
                        OnPropertyChanged("Identifier");
                    }
                }
                else
                {
                    identifierField = value;
                    OnPropertyChanged("Identifier");
                }
            }
        }

        public string InfoType
        {
            get
            {
                return infoTypeField;
            }
            set
            {
                if (infoTypeField != null)
                {
                    if (!infoTypeField.Equals(value))
                    {
                        infoTypeField = value;
                        OnPropertyChanged("InfoType");
                    }
                }
                else
                {
                    infoTypeField = value;
                    OnPropertyChanged("InfoType");
                }
            }
        }

        public string State
        {
            get
            {
                return stateField;
            }
            set
            {
                if (stateField != null)
                {
                    if (!stateField.Equals(value))
                    {
                        stateField = value;
                        OnPropertyChanged("State");
                    }
                }
                else
                {
                    stateField = value;
                    OnPropertyChanged("State");
                }
            }
        }

        [XmlAttribute]
        public string Name
        {
            get
            {
                return nameField;
            }
            set
            {
                if (nameField != null)
                {
                    if (!nameField.Equals(value))
                    {
                        nameField = value;
                        OnPropertyChanged("Name");
                    }
                }
                else
                {
                    nameField = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TestplanTypeNodeInfoObject()
        {
            titleField = new ObservableCollection<TestplanTypeNodeInfoObjectTitle>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
