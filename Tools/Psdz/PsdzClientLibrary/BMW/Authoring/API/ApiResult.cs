using BMW.Rheingold.CoreFramework.Contracts;
using System;

namespace BMW.Authoring.API
{
    public class ApiResult : IApiResult, IHideObjectMembers
    {
        public bool State { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public string Context { get; set; }

        public DateTime Time { get; set; }

        public int StatusCode { get; set; }

        public ApiResult()
        {
            Time = DateTime.Now;
        }

        public ApiResult(IBoolResultObject boolResultObject)
        {
            if (boolResultObject != null)
            {
                State = boolResultObject.Result;
                ErrorCode = boolResultObject.ErrorCode;
                ErrorMessage = boolResultObject.ErrorMessage;
                Context = boolResultObject.Context;
                Time = boolResultObject.Time;
                StatusCode = boolResultObject.StatusCode;
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
