using System.ComponentModel;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.ISPI.IstaOperation.Contract
{
    public interface ITreeSearchResults : INotifyPropertyChanged
    {
        SingleTreeSearchResult GetSearchResult(InfoBrowserTreeType infoBrowserTreeFactory);
    }
}
