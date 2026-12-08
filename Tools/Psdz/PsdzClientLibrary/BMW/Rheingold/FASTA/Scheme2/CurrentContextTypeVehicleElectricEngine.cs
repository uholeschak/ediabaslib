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
    public class CurrentContextTypeVehicleElectricEngine : EngineType, INotifyPropertyChanged
    {
        private string torqueField;

        public string Torque
        {
            get
            {
                return torqueField;
            }
            set
            {
                if (torqueField != null)
                {
                    if (!torqueField.Equals(value))
                    {
                        torqueField = value;
                        OnPropertyChanged("Torque");
                    }
                }
                else
                {
                    torqueField = value;
                    OnPropertyChanged("Torque");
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
