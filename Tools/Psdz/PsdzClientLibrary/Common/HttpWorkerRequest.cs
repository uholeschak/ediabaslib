using PsdzClient;

namespace System.Web.Local
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public class HttpWorkerRequest
    {
        public static string GetStatusDescription(int code)
        {
            return string.Empty;
        }
    }
}
