using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Navigation;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaOperation.Contract
{
    [DataContract]
    public class IstaNavigationDataContext : IIstaNavigationDataContext, INotifyPropertyChanged
    {
        private TabName currentTab;

        private TabName tabRequest;

        [DataMember]
        public TabName CurrentTab
        {
            get
            {
                return currentTab;
            }
            set
            {
                if (currentTab != value)
                {
                    currentTab = value;
                    OnPropertyChanged("CurrentTab");
                }
            }
        }

        [DataMember]
        public TabName TabRequest
        {
            get
            {
                return tabRequest;
            }
            set
            {
                if (tabRequest != value)
                {
                    tabRequest = value;
                    OnPropertyChanged("TabRequest");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public IstaNavigationDataContext()
        {
            CurrentTab = TabName.None;
            TabRequest = TabName.None;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
