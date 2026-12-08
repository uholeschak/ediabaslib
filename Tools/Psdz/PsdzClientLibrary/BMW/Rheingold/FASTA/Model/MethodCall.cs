using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System;
using BMW.Rheingold.FASTA.Scheme2;
using static PsdzClient.ProgrammingJobs;

namespace BMW.Rheingold.FASTA.Model
{
    internal class MethodCall : IMethodCall
    {
        private readonly MethodCallType method;

        private readonly ActionType methodCall;

        public DateTime EndTime
        {
            set
            {
                methodCall.EndTime = value;
            }
        }

        public string ReturnValue
        {
            set
            {
                method.Return = value;
            }
        }

        public MethodCall(ActionType methodCall)
        {
            this.methodCall = methodCall;
            method = this.methodCall.Item as MethodCallType;
            if (method == null)
            {
                throw new ArgumentNullException("methodCall", "The Item property of the methodCall paramerer is null.");
            }
        }
    }
}
