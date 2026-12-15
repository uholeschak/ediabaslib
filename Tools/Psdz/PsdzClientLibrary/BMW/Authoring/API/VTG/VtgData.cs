using System;

namespace BMW.Authoring.API.VTG
{
    public class VtgData : IVtgData, IHideObjectMembers
    {
        private static string DefaultValueAsString = (-1).ToString();

        public IApiResult ApiResult { get; set; }

        public string VtgClass { get; set; }

        public string VtgVersion { get; set; }

        public string VtgSerialNumber { get; set; }

        public int VtgCalculatedCharacteristicCurve { get; set; }

        public VtgData(IApiResult apiResult)
        {
            VtgClass = DefaultValueAsString;
            VtgVersion = DefaultValueAsString;
            VtgSerialNumber = DefaultValueAsString;
            VtgCalculatedCharacteristicCurve = -1;
            ApiResult = apiResult;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
