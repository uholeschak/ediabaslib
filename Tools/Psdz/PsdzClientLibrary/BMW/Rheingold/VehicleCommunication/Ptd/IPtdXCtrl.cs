using System.Runtime.InteropServices;

namespace BMW.Rheingold.VehicleCommunication.Ptd
{
    [ComImport]
    [CoClass(typeof(PtdXCtrl))]
    [Guid("B5EF9FBA-BD93-4BDB-A980-047B6397ECEA")]
    public interface IPtdXCtrl : IPtdXCtrlBase
    {
    }
}
