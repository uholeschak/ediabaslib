using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract
{
    public interface IHistory : INotifyPropertyChanged
    {
        bool HasItems { get; }

        bool Add(InfoObject infoObject);
    }
}
