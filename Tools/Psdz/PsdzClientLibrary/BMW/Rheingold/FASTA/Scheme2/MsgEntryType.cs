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
    public class MsgEntryType : INotifyPropertyChanged
    {
        private ObservableCollection<MsgEntryTypeContent> contentField;

        private DateTime timestampField;

        private bool timestampFieldSpecified;

        [XmlElement("Content")]
        public ObservableCollection<MsgEntryTypeContent> Content
        {
            get
            {
                return contentField;
            }
            set
            {
                if (contentField != null)
                {
                    if (!contentField.Equals(value))
                    {
                        contentField = value;
                        OnPropertyChanged("Content");
                    }
                }
                else
                {
                    contentField = value;
                    OnPropertyChanged("Content");
                }
            }
        }

        [XmlAttribute]
        public DateTime Timestamp
        {
            get
            {
                return timestampField;
            }
            set
            {
                if (!timestampField.Equals(value))
                {
                    timestampField = value;
                    OnPropertyChanged("Timestamp");
                }
            }
        }

        [XmlIgnore]
        public bool TimestampSpecified
        {
            get
            {
                return timestampFieldSpecified;
            }
            set
            {
                if (!timestampFieldSpecified.Equals(value))
                {
                    timestampFieldSpecified = value;
                    OnPropertyChanged("TimestampSpecified");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public MsgEntryType()
        {
            contentField = new ObservableCollection<MsgEntryTypeContent>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
