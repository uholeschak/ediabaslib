using System.ComponentModel;

namespace BMW.ISPI.IstaOperation.Contract.States
{
    public interface IIstaOperationState : INotifyPropertyChanged
    {
        IstaOperationStateResult Result { get; }
    }
}
