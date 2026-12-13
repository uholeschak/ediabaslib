using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IBaseDocumentItem : IBaseDocumentModel, INotifyPropertyChanged
    {
        bool IsHeaderVisible { get; }

        bool IsPrimary { get; }

        string Title { get; }

        string TitleShort { get; }

        decimal InfoObjectId { get; }

        string Identifier { get; }

        string InfoType { get; }

        string Header { get; set; }

        string AwNummer { get; }
    }
}
