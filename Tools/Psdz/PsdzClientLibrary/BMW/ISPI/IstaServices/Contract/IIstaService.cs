using System.ServiceModel;

namespace BMW.ISPI.IstaServices.Contract
{
    [ServiceContract]
    public interface IIstaService
    {
        [OperationContract]
        bool IsAvailable();
    }
}
