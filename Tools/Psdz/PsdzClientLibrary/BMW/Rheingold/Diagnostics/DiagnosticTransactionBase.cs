using System;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

#pragma warning disable CS0649, SYSLIB0006
namespace BMW.Rheingold.Diagnostics
{
    public abstract class DiagnosticTransactionBase : IDiagnosticTransaction
    {
        private bool finishedExecution;

        private static List<string> trace = new List<string>();

        private Thread threadDoExecute;

        private bool traceEnabled;

        protected IEcuKom ecuKom;

        protected Vehicle vecInfo;

        protected IList<IEcuJob> fastaJobs;

        public IList<IEcuJob> FastaJobs => fastaJobs;

        protected bool FinishedExecution
        {
            get
            {
                return finishedExecution;
            }
            set
            {
                finishedExecution = value;
            }
        }

        protected DiagnosticTransactionBase()
        {
            fastaJobs = new List<IEcuJob>();
        }

        protected DiagnosticTransactionBase(Vehicle vecInfo)
            : this()
        {
            this.vecInfo = vecInfo;
        }

        protected DiagnosticTransactionBase(Vehicle vecInfo, IEcuKom ecuKom)
            : this(vecInfo)
        {
            this.ecuKom = ecuKom;
        }

        public static string BuildTrace(string cmd, string method, bool start)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("[").Append(cmd).Append("-")
                .Append(method)
                .Append("]");
            if (start)
            {
                stringBuilder.Append("->");
            }
            else
            {
                stringBuilder.Append("<-");
            }
            return stringBuilder.ToString();
        }

        public void LogStart(string method)
        {
            if (traceEnabled)
            {
                trace.Add(BuildTrace(GetType().Name, method, start: true));
                Log.Info("DiagnosticTransactionBase.LogStart()", trace[trace.Count - 1]);
            }
        }

        public void LogEnd(string method)
        {
            if (traceEnabled)
            {
                trace.Add(BuildTrace(GetType().Name, method, start: false));
                Log.Info("DiagnosticTransactionBase.LogEnd()", trace[trace.Count - 1]);
            }
        }

        public void ClearTrace()
        {
            trace.Clear();
        }

        public virtual bool CanExecute(params object[] parameter)
        {
            return true;
        }

        public virtual void Execute(params object[] parameter)
        {
            FinishedExecution = false;
            if (!CanExecute(parameter))
            {
                Log.Info("DiagnosticTransactionBase.Execute()", "no execution due to CanExecute()");
                return;
            }
            LogStart("Pre");
            bool num = PreExecute(parameter);
            LogEnd("Pre");
            if (num)
            {
                finishedExecution = true;
                return;
            }
            DoExecute(parameter);
            PostExecute(parameter);
        }

        public virtual void Abort(params object[] parameter)
        {
            Log.Info("CommandBase.Abort()", "called");
            try
            {
                if (!IsAbortable(parameter))
                {
                    Log.Warning("CommandBase.Abort()", "called for non abortable command: {0}", GetType().Name);
                    return;
                }
                Log.Info("CommandBase.Abort()", "called for abortable command: {0}", GetType().Name);
                if (threadDoExecute == null || FinishedExecution)
                {
                    Log.Warning("CommandBase.Abort()", "Command thread execution wasn't started or has finished already", GetType().Name);
                }
                else
                {
                    threadDoExecute.Abort();
                    threadDoExecute = null;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("CommandBase.Abort()", exception);
            }
        }

        public virtual bool PreExecute(params object[] parameter)
        {
            return false;
        }

        public virtual void DoExecute(params object[] parameter)
        {
        }

        public virtual void PostExecute(params object[] parameter)
        {
        }

        public virtual bool IsAbortable(params object[] parameter)
        {
            return false;
        }
    }
}
