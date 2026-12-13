using System.ComponentModel;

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
