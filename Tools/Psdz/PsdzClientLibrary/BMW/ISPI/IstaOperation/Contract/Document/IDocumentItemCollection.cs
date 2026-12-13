using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using BMW.Rheingold.CoreFramework.Document;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IDocumentItemCollection : IBaseDocumentModel, INotifyPropertyChanged
    {
        ObservableCollection<ISwitchableDocumentStack> DocumentStacks { get; }

        IBaseDocumentItem FirstDocument();

        ISwitchableDocumentStack GetStackFromId(Guid id);
    }
}
