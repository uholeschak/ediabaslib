using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace BMW.Rheingold.InfoProvider.SWTOnline
{
    [GeneratedCode("System.Web.Services", "4.0.30319.1")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    public class getFSCListCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        public typeError Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (typeError)results[0];
            }
        }

        public typeSchemaVersionReference schemaRef
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (typeSchemaVersionReference)results[1];
            }
        }

        public typeFSCProvided[] fscList
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (typeFSCProvided[])results[2];
            }
        }

        internal getFSCListCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
            : base(exception, cancelled, userState)
        {
            this.results = results;
        }
    }
}
