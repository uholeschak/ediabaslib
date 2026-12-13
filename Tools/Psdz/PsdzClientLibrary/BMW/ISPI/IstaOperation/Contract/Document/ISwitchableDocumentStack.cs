using System.ComponentModel;
using BMW.Rheingold.CoreFramework.Document;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface ISwitchableDocumentStack : IBaseDocumentModel, INotifyPropertyChanged
    {
        IBaseDocumentItem CurrentDocument { get; }

        bool HasItems { get; }

        bool HasMoreThanOneItem { get; }

        int Slot { get; }
    }
}
