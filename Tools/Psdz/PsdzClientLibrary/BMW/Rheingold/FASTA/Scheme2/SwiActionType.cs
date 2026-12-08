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
    public class SwiActionType : INotifyPropertyChanged
    {
        private ObservableCollection<string> linkedToField;

        private string linkField;

        private string nameField;

        private string categoryField;

        private bool visibleField;

        [XmlElement("LinkedTo")]
        public ObservableCollection<string> LinkedTo
        {
            get
            {
                return linkedToField;
            }
            set
            {
                if (linkedToField != null)
                {
                    if (!linkedToField.Equals(value))
                    {
                        linkedToField = value;
                        OnPropertyChanged("LinkedTo");
                    }
                }
                else
                {
                    linkedToField = value;
                    OnPropertyChanged("LinkedTo");
                }
            }
        }

        [XmlAttribute]
        public string Link
        {
            get
            {
                return linkField;
            }
            set
            {
                if (linkField != null)
                {
                    if (!linkField.Equals(value))
                    {
                        linkField = value;
                        OnPropertyChanged("Link");
                    }
                }
                else
                {
                    linkField = value;
                    OnPropertyChanged("Link");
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

        [XmlAttribute]
        public string Category
        {
            get
            {
                return categoryField;
            }
            set
            {
                if (categoryField != null)
                {
                    if (!categoryField.Equals(value))
                    {
                        categoryField = value;
                        OnPropertyChanged("Category");
                    }
                }
                else
                {
                    categoryField = value;
                    OnPropertyChanged("Category");
                }
            }
        }

        [XmlAttribute]
        public bool Visible
        {
            get
            {
                return visibleField;
            }
            set
            {
                if (!visibleField.Equals(value))
                {
                    visibleField = value;
                    OnPropertyChanged("Visible");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public SwiActionType()
        {
            linkedToField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
