using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.ComponentModel;
using System.Globalization;

namespace BMW.Rheingold.RheingoldSessionController
{
    public class MultidimensionalApplicationState : IApplicationState, INotifyPropertyChanged
    {
        private IApplicationState diagnosisState;

        private IApplicationState programmingstate;

        public ApplicationStateType Type
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public MultidimensionalApplicationState(ILogic logic)
        {
            diagnosisState = new UniversalDiagnosisState(logic);
        }

        public virtual void OnStateChanged()
        {
            throw new NotSupportedException("Has to be implemented within sub classes.");
        }

        public virtual bool CanExecuteTransition(ApplicationStateTransition transition)
        {
            if (diagnosisState.CanExecuteTransition(transition))
            {
                if (programmingstate != null)
                {
                    return programmingstate.CanExecuteTransition(transition);
                }
                return false;
            }
            return false;
        }

        public void ExecuteTransition(ApplicationStateType type, ApplicationStateTransition transition)
        {
            if (!CanExecuteTransition(transition))
            {
                Log.Warning("MultidimensionalApplicationState.ExecuteTransition()", "CanExecuteTransition() returns false. State \"{0}\", type \"{1}\", transition \"{2}\")", this, type, transition);
                return;
            }
            IApplicationState applicationState;
            switch (type)
            {
                case ApplicationStateType.Diagnosis:
                    applicationState = diagnosisState;
                    break;
                case ApplicationStateType.Programming:
                    applicationState = programmingstate;
                    break;
                default:
                    throw new ArgumentException($"Unsupported type \"{type}\" (transition \"{transition}\", state \"{this}\").");
            }
            applicationState.ExecuteTransition(type, transition);
        }

        public void DisposeProgramming()
        {
            programmingstate = null;
        }

        public void SetState(IApplicationState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }
            string text;
            switch (state.Type)
            {
                case ApplicationStateType.Diagnosis:
                    text = Format(diagnosisState);
                    diagnosisState = state;
                    diagnosisState.OnStateChanged();
                    programmingstate?.OnStateChanged();
                    break;
                case ApplicationStateType.Programming:
                    text = Format(programmingstate);
                    programmingstate = state;
                    programmingstate?.OnStateChanged();
                    diagnosisState.OnStateChanged();
                    break;
                default:
                    throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Application state of type \"{0}\" is not supported. (State: \"{1}\")", state.Type, this));
            }
            Log.Info("MultidimensionalApplicationState.SetState()", "Change application state to \"{0}\" (from \"{1}\").", this, text);
            CanExecuteTransition(ApplicationStateTransition.AbortCalculatingTherapyPlan);
        }

        private void OnPropertyChanged(string property)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(property));
            }
        }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}, {1}", Format(diagnosisState), Format(programmingstate));
        }

        public static string Format(IApplicationState state)
        {
            if (state == null)
            {
                return null;
            }
            return string.Format(CultureInfo.InvariantCulture, "{0}-{1}", state.Type, state.GetType().Name);
        }
    }
}
