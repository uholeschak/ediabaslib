using System.Runtime.Serialization;

namespace BMW.ISPI.IstaOperation.Contract.States
{
    [DataContract]
    public class IstaOperationStateResult
    {
        [DataMember]
        public UserAction UserAction { get; private set; }

        public IstaOperationStateResult(UserAction userAction)
        {
            UserAction = userAction;
        }
    }
}
