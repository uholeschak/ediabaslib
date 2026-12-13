using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class MeasurementState : ModelBase
    {
        private bool isImibReserved;

        private CallingSource currentUser;

        private CallingSource wasCalledFrom;

        private bool isImibInitialized;

        [DataMember]
        public bool IsImibReserved
        {
            get
            {
                return isImibReserved;
            }
            set
            {
                isImibReserved = value;
                OnPropertyChanged("IsImibReserved");
            }
        }

        [DataMember]
        public CallingSource CurrentUser
        {
            get
            {
                return currentUser;
            }
            set
            {
                currentUser = value;
                OnPropertyChanged("CurrentUser");
            }
        }

        [DataMember]
        public CallingSource WasCalledFrom
        {
            get
            {
                return wasCalledFrom;
            }
            set
            {
                wasCalledFrom = value;
                OnPropertyChanged("WasCalledFrom");
            }
        }

        [DataMember]
        public bool IsImibInitialized
        {
            get
            {
                return isImibInitialized;
            }
            set
            {
                isImibInitialized = value;
                OnPropertyChanged("IsImibInitialized");
            }
        }

        public MeasurementState()
        {
            CurrentUser = CallingSource.None;
            IsImibInitialized = false;
            WasCalledFrom = CallingSource.None;
            IsImibReserved = false;
        }

        public bool SetDifferencesOnly(MeasurementState measurementState)
        {
            bool result = false;
            if (IsImibInitialized != measurementState.IsImibInitialized)
            {
                IsImibInitialized = measurementState.IsImibInitialized;
                result = true;
            }
            if (IsImibReserved != measurementState.IsImibReserved)
            {
                IsImibReserved = measurementState.IsImibReserved;
                result = true;
            }
            if (CurrentUser != measurementState.CurrentUser)
            {
                CurrentUser = measurementState.CurrentUser;
                result = true;
            }
            if (WasCalledFrom != measurementState.WasCalledFrom)
            {
                WasCalledFrom = measurementState.WasCalledFrom;
                result = true;
            }
            return result;
        }
    }
}
