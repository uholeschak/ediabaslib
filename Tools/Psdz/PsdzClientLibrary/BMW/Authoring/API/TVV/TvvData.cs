using System;

namespace BMW.Authoring.API.TVV
{
    public class TvvData : ITvvData, IHideObjectMembers
    {
        public IApiResult ApiResult { get; set; }

        public string TvvType { get; set; }

        public string TvvVersion { get; set; }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
