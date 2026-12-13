using System;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaOperation.Contract
{
    [DataContract]
    public class TreeSearchResults : ITreeSearchResults, INotifyPropertyChanged
    {
        [DataMember]
        private readonly IList<SingleTreeSearchResult> singleTreeSearchResults = new ObservableCollection<SingleTreeSearchResult>();

        public IEnumerable<SingleTreeSearchResult> SingleTreeSearchResults => singleTreeSearchResults;

        public event PropertyChangedEventHandler PropertyChanged;

        public TreeSearchResults()
        {
            foreach (InfoBrowserTreeType value in Enum.GetValues(typeof(InfoBrowserTreeType)))
            {
                singleTreeSearchResults.Add(new SingleTreeSearchResult
                {
                    TreeType = value
                });
            }
        }

        public SingleTreeSearchResult GetSearchResult(InfoBrowserTreeType infoBrowserTreeType)
        {
            return singleTreeSearchResults.FirstOrDefault((SingleTreeSearchResult item) => item.TreeType == infoBrowserTreeType);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
