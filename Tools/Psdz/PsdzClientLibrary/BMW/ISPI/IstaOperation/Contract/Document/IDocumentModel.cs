using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.ComponentModel;
using BMW.Rheingold.CoreFramework.Document;

namespace BMW.ISPI.IstaOperation.Contract.Document
{
    public interface IDocumentModel : INotifyPropertyChanged
    {
        IstaDocumentType DocumentType { get; }

        double PrimaryWidth { get; }

        double SecondaryWidth { get; }

        Guid Id { get; }

        DisplayMode DisplayMode { get; }

        typeDiagObjectState State { get; }

        IDocumentItemCollection PrimaryDocumentItems { get; }

        IDocumentItemCollection SecondaryDocumentItems { get; }

        ISwitchableDocumentStack SelectedDocumentStack { get; }

        bool IsIdes { get; }

        IBaseDocumentItem GetSelectedDocument();
    }
}
