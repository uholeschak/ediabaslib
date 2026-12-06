using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using System;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class DatumeingabeDlgModel : ServiceDialogModelBase
    {
        [DataMember]
        private string textPre;

        [DataMember]
        private DateTime? selectedDate;

        [DataMember]
        private int displayedMode;

        [DataMember]
        private DateTime displayedDate;

        public string TextPre
        {
            get
            {
                return textPre;
            }
            set
            {
                if (!object.Equals(textPre, value))
                {
                    textPre = value;
                    OnPropertyChanged("TextPre");
                }
            }
        }

        public DateTime? SelectedDate
        {
            get
            {
                return selectedDate;
            }
            set
            {
                if (!object.Equals(selectedDate, value))
                {
                    selectedDate = value;
                    OnPropertyChanged("SelectedDate");
                }
            }
        }

        public DateTime DisplayedDate
        {
            get
            {
                return displayedDate;
            }
            set
            {
                if (!object.Equals(displayedDate, value))
                {
                    displayedDate = value;
                    OnPropertyChanged("DisplayedDate");
                }
            }
        }

        public int DisplayedMode
        {
            get
            {
                return displayedMode;
            }
            set
            {
                if (!object.Equals(displayedMode, value))
                {
                    displayedMode = value;
                    OnPropertyChanged("DisplayedMode");
                }
            }
        }

        public DatumeingabeDlgModel()
        {
            base.Title = "DatumeingabeServiceDlg";
            DisplayedMode = 0;
            DisplayedDate = DateTime.Now;
            SelectedDate = DisplayedDate;
        }
    }
}
