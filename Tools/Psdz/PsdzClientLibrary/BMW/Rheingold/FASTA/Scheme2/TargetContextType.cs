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
    public class TargetContextType : INotifyPropertyChanged
    {
        private TargetContextTypeVehicle vehicleField;

        private ObservableCollection<EcuTargetType> ecuListField;

        public TargetContextTypeVehicle Vehicle
        {
            get
            {
                return vehicleField;
            }
            set
            {
                if (vehicleField != null)
                {
                    if (!vehicleField.Equals(value))
                    {
                        vehicleField = value;
                        OnPropertyChanged("Vehicle");
                    }
                }
                else
                {
                    vehicleField = value;
                    OnPropertyChanged("Vehicle");
                }
            }
        }

        [XmlArrayItem("Ecu", IsNullable = false)]
        public ObservableCollection<EcuTargetType> EcuList
        {
            get
            {
                return ecuListField;
            }
            set
            {
                if (ecuListField != null)
                {
                    if (!ecuListField.Equals(value))
                    {
                        ecuListField = value;
                        OnPropertyChanged("EcuList");
                    }
                }
                else
                {
                    ecuListField = value;
                    OnPropertyChanged("EcuList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TargetContextType()
        {
            ecuListField = new ObservableCollection<EcuTargetType>();
            vehicleField = new TargetContextTypeVehicle();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
