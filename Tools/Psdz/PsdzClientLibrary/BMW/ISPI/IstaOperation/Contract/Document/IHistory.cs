using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IHistory : INotifyPropertyChanged
    {
        bool HasItems { get; }

        bool Add(InfoObject infoObject);
    }
}
