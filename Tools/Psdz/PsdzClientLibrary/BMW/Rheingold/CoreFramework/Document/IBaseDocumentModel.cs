using System;
using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.Document
{
    public interface IBaseDocumentModel : INotifyPropertyChanged
    {
        Guid Id { get; }
    }
}
