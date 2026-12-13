using System.ComponentModel;

namespace BmwFileReader.BMW.ISPI.IstaOperation.Contract.States
{
    public interface IIstaOperationState : INotifyPropertyChanged
    {
        IstaOperationStateResult Result { get; }
    }
}
