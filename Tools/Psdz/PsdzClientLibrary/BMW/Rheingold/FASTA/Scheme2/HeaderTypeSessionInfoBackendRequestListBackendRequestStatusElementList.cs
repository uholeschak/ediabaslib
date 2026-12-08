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
    public class HeaderTypeSessionInfoBackendRequestListBackendRequestStatusElementList : INotifyPropertyChanged
    {
        private ObservableCollection<string> elementField;

        [XmlElement("Element")]
        public ObservableCollection<string> Element
        {
            get
            {
                return elementField;
            }
            set
            {
                if (elementField != null)
                {
                    if (!elementField.Equals(value))
                    {
                        elementField = value;
                        OnPropertyChanged("Element");
                    }
                }
                else
                {
                    elementField = value;
                    OnPropertyChanged("Element");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public HeaderTypeSessionInfoBackendRequestListBackendRequestStatusElementList()
        {
            elementField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
