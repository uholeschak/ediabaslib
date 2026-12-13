using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IJournal : INotifyPropertyChanged
    {
        bool CanGoBack { get; }

        bool CanGoForward { get; }
    }
}
