using System.ComponentModel;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class RueckmeldeItem : INotifyPropertyChanged
    {
        [DataMember]
        private string buttonItem;

        [DataMember]
        private string diagnosekode;

        [DataMember]
        private string index;

        [DataMember]
        private bool selected;

        public string ButtonItem
        {
            get
            {
                return buttonItem;
            }
            set
            {
                if (value != buttonItem)
                {
                    buttonItem = value;
                    RaisePropertyChanged("ButtonItem");
                }
            }
        }

        public string Diagnosekode
        {
            get
            {
                return diagnosekode;
            }
            set
            {
                if (value != diagnosekode)
                {
                    diagnosekode = value;
                    RaisePropertyChanged("Diagnosekode");
                }
            }
        }

        public string Index
        {
            get
            {
                return index;
            }
            set
            {
                if (value != index)
                {
                    index = value;
                    RaisePropertyChanged("Index");
                }
            }
        }

        public bool IsSelected
        {
            get
            {
                return selected;
            }
            set
            {
                if (value != selected)
                {
                    selected = value;
                    RaisePropertyChanged("IsSelected");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void RaisePropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
