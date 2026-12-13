using System;
using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IBaseDocumentModel : INotifyPropertyChanged
    {
        Guid Id { get; }
    }
}
