using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class RueckmeldeDlgModel : ServiceDialogModelBase
    {
        [DataMember]
        private readonly ObservableCollection<RueckmeldeItem> items;

        [DataMember]
        private string prioText;

        [DataMember]
        private string postText;

        [DataMember]
        private string title;

        public string Ttile
        {
            get
            {
                return title;
            }
            set
            {
                if (!object.Equals(title, value))
                {
                    title = value;
                    OnPropertyChanged("Ttile");
                }
            }
        }

        public ObservableCollection<RueckmeldeItem> Items => items;

        public string PrioText
        {
            get
            {
                return prioText;
            }
            set
            {
                if (!object.Equals(prioText, value))
                {
                    prioText = value;
                    OnPropertyChanged("PrioText");
                }
            }
        }

        public string PostText
        {
            get
            {
                return postText;
            }
            set
            {
                if (!object.Equals(postText, value))
                {
                    postText = value;
                    OnPropertyChanged("PostText");
                }
            }
        }

        public RueckmeldeDlgModel()
        {
            items = new ObservableCollection<RueckmeldeItem>();
        }
    }
}
