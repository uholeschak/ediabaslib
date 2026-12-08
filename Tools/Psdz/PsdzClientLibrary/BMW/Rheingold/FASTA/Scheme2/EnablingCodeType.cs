using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [XmlInclude(typeof(EnablingCodeStatusType))]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class EnablingCodeType : INotifyPropertyChanged
    {
        private string[] itemsField;

        private ItemsChoiceType[] itemsElementNameField;

        private ObservableCollection<EnablingCodeTypeDescription> descriptionField;

        private string codeField;

        [XmlElement("ApplicationId", typeof(string))]
        [XmlElement("FeatureId", typeof(string))]
        [XmlElement("UpgradeIndex", typeof(string))]
        [XmlChoiceIdentifier("ItemsElementName")]
        public string[] Items
        {
            get
            {
                return itemsField;
            }
            set
            {
                if (itemsField != null)
                {
                    if (!itemsField.Equals(value))
                    {
                        itemsField = value;
                        OnPropertyChanged("Items");
                    }
                }
                else
                {
                    itemsField = value;
                    OnPropertyChanged("Items");
                }
            }
        }

        [XmlElement("ItemsElementName")]
        [XmlIgnore]
        public ItemsChoiceType[] ItemsElementName
        {
            get
            {
                return itemsElementNameField;
            }
            set
            {
                if (itemsElementNameField != null)
                {
                    if (!itemsElementNameField.Equals(value))
                    {
                        itemsElementNameField = value;
                        OnPropertyChanged("ItemsElementName");
                    }
                }
                else
                {
                    itemsElementNameField = value;
                    OnPropertyChanged("ItemsElementName");
                }
            }
        }

        [XmlElement("Description")]
        public ObservableCollection<EnablingCodeTypeDescription> Description
        {
            get
            {
                return descriptionField;
            }
            set
            {
                if (descriptionField != null)
                {
                    if (!descriptionField.Equals(value))
                    {
                        descriptionField = value;
                        OnPropertyChanged("Description");
                    }
                }
                else
                {
                    descriptionField = value;
                    OnPropertyChanged("Description");
                }
            }
        }

        public string Code
        {
            get
            {
                return codeField;
            }
            set
            {
                if (codeField != null)
                {
                    if (!codeField.Equals(value))
                    {
                        codeField = value;
                        OnPropertyChanged("Code");
                    }
                }
                else
                {
                    codeField = value;
                    OnPropertyChanged("Code");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EnablingCodeType()
        {
            descriptionField = new ObservableCollection<EnablingCodeTypeDescription>();
            itemsElementNameField = new ItemsChoiceType[0];
            itemsField = new string[0];
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
