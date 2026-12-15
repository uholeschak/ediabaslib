using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Local;
using BMW.Rheingold.CoreFramework.Programming.Error;

namespace BMW.Rheingold.InfoProvider;

public static class BackendStatusRequestManager
{
    private static IList<IBoolResultObject> backendStatusRequestList = new List<IBoolResultObject>();

    public static IList<IBoolResultObject> BackendStatusRequestList => backendStatusRequestList;

    public static void AddBackendStatusRequest(BackendServiceType serviceType, string backendCallsStatusCode)
    {
        AddBackendStatusRequest(serviceType, new string[1] { backendCallsStatusCode });
    }

    public static void AddBackendStatusRequest(BackendServiceType serviceType, IEnumerable<string> backendCallsStatusCodes)
    {
        foreach (string backendCallsStatusCode in backendCallsStatusCodes)
        {
            BoolResultObject boolResultObject = new BoolResultObject();
            boolResultObject.Time = DateTime.Now;
            boolResultObject.Context = serviceType.ToString();
            if (IsSuccessRequest(backendCallsStatusCode))
            {
                boolResultObject.Result = true;
            }
            else
            {
                (string, string) tuple = MappingBackendStatusToErrorCode(backendCallsStatusCode);
                boolResultObject.Result = false;
                (boolResultObject.ErrorCode, boolResultObject.ErrorMessage) = tuple;
            }
            backendStatusRequestList.Add(boolResultObject);
        }
    }

    public static bool IsSuccessRequest(string backendCallsStatusCode)
    {
        if (Enum.TryParse<HttpStatusCode>(backendCallsStatusCode, out var result))
        {
            if (result >= HttpStatusCode.OK && result <= (HttpStatusCode)299)
            {
                return true;
            }
            return false;
        }
        if (backendCallsStatusCode == "Ok")
        {
            return true;
        }
        return false;
    }

    public static (string errorCode, string errorMessage) MappingBackendStatusToErrorCode(string backendCallsStatusCode)
    {
        string item;
        string descriptionMessage;
        WebExceptionStatus result2;
        if (Enum.TryParse<HttpStatusCode>(backendCallsStatusCode, out var result))
        {
            switch (result)
            {
                case HttpStatusCode.Forbidden:
                case HttpStatusCode.InternalServerError:
                case HttpStatusCode.NotImplemented:
                case HttpStatusCode.BadGateway:
                    item = ErrorCode.AST00010.ToString();
                    descriptionMessage = GetDescriptionMessage(ErrorCode.AST00010, (int)result, HttpWorkerRequest.GetStatusDescription((int)result));
                    break;
                case HttpStatusCode.RequestTimeout:
                    item = ErrorCode.AST00016.ToString();
                    descriptionMessage = GetDescriptionMessage(ErrorCode.AST00016, (int)result);
                    break;
                case HttpStatusCode.Unauthorized:
                    item = ErrorCode.AST00011.ToString();
                    descriptionMessage = GetDescriptionMessage(ErrorCode.AST00011, (int)result, HttpWorkerRequest.GetStatusDescription((int)result));
                    break;
                default:
                    item = ErrorCode.AST00000.ToString();
                    descriptionMessage = GetDescriptionMessage(ErrorCode.AST00000, (int)result, HttpWorkerRequest.GetStatusDescription((int)result));
                    break;
            }
        }
        else if (Enum.TryParse<WebExceptionStatus>(backendCallsStatusCode, out result2))
        {
            item = ErrorCode.AST00000.ToString();
            descriptionMessage = GetDescriptionMessage(ErrorCode.AST00000, (int)result2, result2.ToString());
        }
        else
        {
            item = ErrorCode.AST00000.ToString();
            descriptionMessage = GetDescriptionMessage(ErrorCode.AST00000, 0, backendCallsStatusCode);
        }
        return (errorCode: item, errorMessage: descriptionMessage);
    }

    private static string GetDescriptionMessage(ErrorCode errorCode, int httpStatusCode, string description = null)
    {
        StringBuilder stringBuilder = new StringBuilder();
        switch (errorCode)
        {
            case ErrorCode.AST00010:
                return stringBuilder.AppendFormat("The server refuses to fulfill the request. Status:{0}, desc.:{1}", httpStatusCode, description).ToString();
            case ErrorCode.AST00011:
                return stringBuilder.AppendFormat("Need authentication. Status:{0}, desc.:{1}", httpStatusCode, description).ToString();
            case ErrorCode.AST00016:
                return stringBuilder.AppendFormat("Server not reachable. Status:{0}", httpStatusCode).ToString();
            default:
                return stringBuilder.AppendFormat("Unhandled error Status: {0}, desc.:{1}", httpStatusCode, description).ToString();
        }
    }
}
