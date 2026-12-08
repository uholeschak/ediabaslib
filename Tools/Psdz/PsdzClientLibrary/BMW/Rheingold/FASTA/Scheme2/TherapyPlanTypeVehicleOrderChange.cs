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
    public class TherapyPlanTypeVehicleOrderChange : INotifyPropertyChanged
    {
        private ObservableCollection<string> addField;

        private ObservableCollection<string> deleteField;

        [XmlElement("Add")]
        public ObservableCollection<string> Add
        {
            get
            {
                return addField;
            }
            set
            {
                if (addField != null)
                {
                    if (!addField.Equals(value))
                    {
                        addField = value;
                        OnPropertyChanged("Add");
                    }
                }
                else
                {
                    addField = value;
                    OnPropertyChanged("Add");
                }
            }
        }

        [XmlElement("Delete")]
        public ObservableCollection<string> Delete
        {
            get
            {
                return deleteField;
            }
            set
            {
                if (deleteField != null)
                {
                    if (!deleteField.Equals(value))
                    {
                        deleteField = value;
                        OnPropertyChanged("Delete");
                    }
                }
                else
                {
                    deleteField = value;
                    OnPropertyChanged("Delete");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public TherapyPlanTypeVehicleOrderChange()
        {
            deleteField = new ObservableCollection<string>();
            addField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
