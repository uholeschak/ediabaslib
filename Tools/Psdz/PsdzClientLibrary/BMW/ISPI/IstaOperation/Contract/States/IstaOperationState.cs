using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaOperation.Contract.States
{
    [DataContract]
    public abstract class IstaOperationState : IIstaOperationState, INotifyPropertyChanged
    {
        public IstaOperationStateResult Result { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
