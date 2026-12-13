using AngleSharp.Browser.Dom;
using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IDocumentDataContextModel : INotifyPropertyChanged
    {
        IHistory History { get; }

        IJournal Journal { get; }

        IDocumentModel CurrentDocument { get; }

        bool IsMinimizedByOtherDocument { get; }
    }
}
