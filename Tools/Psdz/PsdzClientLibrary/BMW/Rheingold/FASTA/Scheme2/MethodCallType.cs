using System;
using RestSharp;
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
    public class MethodCallType : INotifyPropertyChanged
    {
        private ObservableCollection<ParameterType> parameterField;

        private string returnField;

        private string nameField;

        [XmlElement("Parameter")]
        public ObservableCollection<ParameterType> Parameter
        {
            get
            {
                return parameterField;
            }
            set
            {
                if (parameterField != null)
                {
                    if (!parameterField.Equals(value))
                    {
                        parameterField = value;
                        OnPropertyChanged("Parameter");
                    }
                }
                else
                {
                    parameterField = value;
                    OnPropertyChanged("Parameter");
                }
            }
        }

        public string Return
        {
            get
            {
                return returnField;
            }
            set
            {
                if (returnField != null)
                {
                    if (!returnField.Equals(value))
                    {
                        returnField = value;
                        OnPropertyChanged("Return");
                    }
                }
                else
                {
                    returnField = value;
                    OnPropertyChanged("Return");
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

        public MethodCallType()
        {
            parameterField = new ObservableCollection<ParameterType>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
