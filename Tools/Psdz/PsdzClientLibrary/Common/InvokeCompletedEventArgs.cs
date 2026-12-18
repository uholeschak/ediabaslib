using PsdzClient;
using System;
using System.ComponentModel;

namespace System.Web.Services.Protocols
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public class InvokeCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        public object[] Results => results;

        internal InvokeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
            : base(exception, cancelled, userState)
        {
            this.results = results;
        }
    }
}
