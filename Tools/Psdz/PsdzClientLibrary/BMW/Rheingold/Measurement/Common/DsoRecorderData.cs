using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.Measurement.Common.Contract;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

#pragma warning disable CS0219
namespace BMW.Rheingold.Measurement.Common
{
    public class DsoRecorderData : INotifyPropertyChanged
    {
        private readonly IDeviceDso dsoDevice;

        private readonly DsoCursor cursor;

        private readonly DsoModel dsoModel;

        private readonly IDsoManager dsoManager;

        private int clickCount;

        private long clickTime;

        public bool IsUpEnabled
        {
            get
            {
                if (dsoModel.RecorderData != null)
                {
                    return TimePosition < TimePositionMax;
                }
                return false;
            }
        }

        public bool IsDownEnabled
        {
            get
            {
                if (dsoModel.RecorderData != null)
                {
                    return TimePosition > TimePositionMin;
                }
                return false;
            }
        }

        public int AmountOfChannelData
        {
            get
            {
                return dsoModel.RecorderData.AmountOfChannelData;
            }
            private set
            {
                dsoModel.RecorderData.AmountOfChannelData = value;
            }
        }

        public bool CalcCompressed
        {
            get
            {
                return dsoModel.RecorderData.CalcCompressed;
            }
            private set
            {
                dsoModel.RecorderData.CalcCompressed = value;
            }
        }

        public bool IsRecordingEnabled
        {
            get
            {
                return dsoModel.RecorderData.IsRecordingEnabled;
            }
            private set
            {
                dsoModel.RecorderData.IsRecordingEnabled = value;
            }
        }

        public int ReadCount
        {
            get
            {
                int result = AmountOfChannelData;
                long sampleCount = SampleCount;
                if ((CalcCompressed || TimeSpan >= RecordedTime) && sampleCount < AmountOfChannelData)
                {
                    result = (int)sampleCount;
                }
                return result;
            }
        }

        public int ReadLength
        {
            get
            {
                int num = -1;
                if (CalcCompressed || TimeSpan >= RecordedTime)
                {
                    num = -1;
                }
                else
                {
                    long sampleCount = SampleCount;
                    num = (int)((float)sampleCount * PercentageOfRecordTime);
                    if (ReadStart + num >= sampleCount)
                    {
                        num = (int)sampleCount - ReadStart;
                    }
                    Log.Info("DsoRecoder.ReadLength_get()", "SampleCount: {0}, PercentageOfRecordTime: {1}, SampleRate: {2}, RecordedTime: {3}", sampleCount, PercentageOfRecordTime, SamplingRate, RecordedTime);
                }
                return num;
            }
        }

        public int ReadStart
        {
            get
            {
                int num = 0;
                if (CalcCompressed || TimeSpan >= RecordedTime)
                {
                    return 0;
                }
                long sampleCount = SampleCount;
                int num2 = (int)((float)sampleCount * PercentageOfRecordTime);
                return (int)((double)(TimePosition * (float)sampleCount) - 0.5 * (double)num2);
            }
        }

        public float RecordedTime
        {
            get
            {
                return dsoModel.RecorderData.RecordedTime;
            }
            private set
            {
                dsoModel.RecorderData.RecordedTime = value;
            }
        }

        public long SampleCount
        {
            get
            {
                return dsoModel.RecorderData.SampleCount;
            }
            private set
            {
                dsoModel.RecorderData.SampleCount = value;
            }
        }

        public float SamplingRate
        {
            get
            {
                return dsoModel.RecorderData.SamplingRate;
            }
            private set
            {
                dsoModel.RecorderData.SamplingRate = value;
            }
        }

        public float SamplingRateInHerzOfRecordedTime
        {
            get
            {
                if (RecordedTime == 0f)
                {
                    Log.Error("DsoRecorder.SamplingRateInHerzOfRecordedTime", "Recorded time is 0. So division by 0.");
                    return 0f;
                }
                return 500f / RecordedTime;
            }
        }

        public decimal MaxSamplingRateFrequence
        {
            get
            {
                if (RecordedTime == 0f)
                {
                    Log.Warning("DsoRecorder.MaxSamplingRateFrequence", "Recordingtime is 0.");
                    return 10000.0m;
                }
                decimal num = (decimal)((float)SampleCount / RecordedTime);
                if (num >= 10000.0m)
                {
                    num = 10000.0m;
                }
                return num;
            }
        }

        public float TimePosition
        {
            get
            {
                if (dsoModel.RecorderData != null)
                {
                    return dsoModel.RecorderData.TimePosition;
                }
                return 0.5f;
            }
            set
            {
                dsoManager.SetRecorderTimePosition(value);
            }
        }

        public float TimePositionMax => 1f - TimePositionMin;

        public float TimePositionMin => (float)(0.5 * (double)PercentageOfRecordTime);

        public Point TimeSliderEndPoint
        {
            get
            {
                Point result = default(Point);
                if (CalcCompressed || TimeSpan >= RecordedTime)
                {
                    result.X = 0.0;
                    result.Y = AmountOfChannelData;
                }
                else
                {
                    long sampleCount = SampleCount;
                    if (sampleCount == 0L)
                    {
                        result.X = 0.0;
                        result.Y = 0.0;
                    }
                    else
                    {
                        int num = (int)((float)sampleCount * PercentageOfRecordTime);
                        int num2 = (int)((double)(TimePosition * (float)sampleCount) - 0.5 * (double)num);
                        if (num2 < 0)
                        {
                            num2 = 0;
                        }
                        if (num2 + num >= sampleCount)
                        {
                            num = (int)sampleCount - num2;
                        }
                        result.X = (float)AmountOfChannelData * ((float)num2 / (float)sampleCount);
                        result.Y = (float)AmountOfChannelData * ((float)(num2 + num) / (float)sampleCount);
                    }
                }
                return result;
            }
        }

        public float TimeSpan => (float)AmountOfChannelData / SamplingRate;

        public decimal SamplingFrequencySelecteByCursors
        {
            get
            {
                decimal result = default(decimal);
                if (cursor.IsActive)
                {
                    float num = cursor.PercentageOfDisplayDetail * RecordedTime;
                    if (num != 0f)
                    {
                        return (decimal)(500f / num);
                    }
                    result = ((Math.Sign(num) <= -1) ? decimal.MinValue : decimal.MaxValue);
                }
                return result;
            }
        }

        private float PercentageOfRecordTime => 500f / SamplingRate / RecordedTime;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public DsoRecorderData(int amountOfChannelData, bool isRecordEnabled, float samplingRate, IDeviceDso dsoDevice, bool compressed, DsoCursor cursor)
        {
            this.dsoDevice = dsoDevice;
            IsRecordingEnabled = isRecordEnabled;
            SamplingRate = samplingRate;
            CalcCompressed = compressed;
            this.cursor = cursor;
            AmountOfChannelData = amountOfChannelData;
            try
            {
                RecordedTime = RecordedTimeCalculator(IsRecordingEnabled, SamplingRate, SampleCount);
            }
            catch (ArgumentException exception)
            {
                RecordedTime = 0f;
                Log.ErrorException("DsoRecorderData", exception);
                throw;
            }
            TimePosition = 0.5f;
        }

        public DsoRecorderData(IDsoManager dsoManager)
        {
            this.dsoManager = dsoManager;
            dsoModel = this.dsoManager.Model;
            cursor = this.dsoManager.Model.CursorData;
            dsoModel.RecorderData.PropertyChanged += RecorderData_PropertyChanged;
            dsoModel.PropertyChanged += RecorderData_PropertyChanged;
        }

        ~DsoRecorderData()
        {
            dsoModel.PropertyChanged -= RecorderData_PropertyChanged;
            dsoModel.RecorderData.PropertyChanged -= RecorderData_PropertyChanged;
        }

        private void RecorderData_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
            if ("TimePosition".Equals(e.PropertyName))
            {
                OnPropertyChanged("IsUpEnabled");
                OnPropertyChanged("IsDownEnabled");
            }
        }

        public void NewTimePosition(int change, bool commit)
        {
            long ticks = DateTime.Now.Ticks;
            if (ticks - clickTime < 10000000)
            {
                clickCount++;
                if (clickCount > 40)
                {
                    change *= 40;
                }
                else if (clickCount > 30)
                {
                    change *= 20;
                }
                else if (clickCount > 20)
                {
                    change *= 10;
                }
                else if (clickCount > 10)
                {
                    change *= 5;
                }
                else if (clickCount > 5)
                {
                    change *= 2;
                }
            }
            else
            {
                clickCount = 0;
            }
            clickTime = ticks;
            float nextTimePosValue = TimePositionValue(change);
            if ((commit || nextTimePosValue >= TimePositionMax || nextTimePosValue <= TimePositionMin) && dsoModel.RecorderData.CurrentState.IsViewingRecord())
            {
                Task.Run(delegate
                {
                    dsoManager.ReadRecorderCompresseData(nextTimePosValue);
                });
            }
            else
            {
                TimePosition = nextTimePosValue;
            }
        }

        private float TimePositionValue(int change)
        {
            float num = TimePosition + (float)change * PercentageOfRecordTime / 2f;
            if (num < TimePositionMin)
            {
                num = TimePositionMin;
            }
            if (num > TimePositionMax)
            {
                num = TimePositionMax;
            }
            return num;
        }

        private static float RecordedTimeCalculator(bool isRecordEnabled, float samplingRate, long sampleCount)
        {
            if (isRecordEnabled)
            {
                return -1f;
            }
            return (float)sampleCount * 1f / samplingRate;
        }
    }
}
