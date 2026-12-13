using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaOperation.Contract
{
    [DataContract]
    public class SingleTreeSearchResult : INotifyPropertyChanged
    {
        [DataMember]
        private readonly ObservableCollection<InfoObject> infoObjResult = new ObservableCollection<InfoObject>();

        [DataMember]
        private string searchString;

        public readonly object SyncLock = new object();

        [DataMember]
        private InfoBrowserTreeType treeType;

        public InfoBrowserTreeType TreeType
        {
            get
            {
                return treeType;
            }
            set
            {
                treeType = value;
                OnPropertyChanged("TreeType");
            }
        }

        public IEnumerable<InfoObject> InfoObjResult => infoObjResult;

        public string SearchString
        {
            get
            {
                return searchString;
            }
            set
            {
                searchString = value;
                OnPropertyChanged("SearchString");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void Update(IEnumerable<InfoObject> newItems)
        {
            lock (SyncLock)
            {
                infoObjResult.Clear();
                if (newItems == null)
                {
                    return;
                }
                foreach (InfoObject newItem in newItems)
                {
                    infoObjResult.Add(newItem);
                }
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Add(InfoObject infoObject)
        {
            lock (SyncLock)
            {
                if (!infoObjResult.Contains(infoObject))
                {
                    infoObjResult.Add(infoObject);
                }
            }
        }

        public void Clear()
        {
            lock (SyncLock)
            {
                infoObjResult.Clear();
            }
        }
    }
}
