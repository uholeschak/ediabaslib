using System.ComponentModel;
using System.Runtime.Serialization;

namespace BMW.Rheingold.CoreFramework.Interaction.Models
{
    [DataContract]
    public class IstaOperationOwnerData : INotifyPropertyChanged
    {
        private string owner;

        private string accessToken;

        private string tokenValidDate;

        [DataMember]
        public string Owner
        {
            get
            {
                return owner;
            }
            set
            {
                owner = value;
                OnPropertyChanged("Owner");
            }
        }

        [DataMember]
        public string AccessToken
        {
            get
            {
                return accessToken;
            }
            set
            {
                accessToken = value;
                OnPropertyChanged("AccessToken");
            }
        }

        [DataMember]
        public string TokenValidDate
        {
            get
            {
                return tokenValidDate;
            }
            set
            {
                tokenValidDate = value;
                OnPropertyChanged("TokenValidDate");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public IstaOperationOwnerData(string owner, string accessToken, string tokenValidDate)
        {
            Owner = owner;
            AccessToken = accessToken;
            TokenValidDate = tokenValidDate;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
