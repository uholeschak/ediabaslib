using BMW.Rheingold.CoreFramework.Contracts;
using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.Navigation
{
    public interface IIstaNavigationDataContext : INotifyPropertyChanged
    {
        TabName CurrentTab { get; }

        TabName TabRequest { get; }
    }
}
