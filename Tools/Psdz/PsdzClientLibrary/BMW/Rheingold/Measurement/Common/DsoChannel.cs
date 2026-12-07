using BMW.iLean.CommonServiceSec.Logging;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.Measurement.Common.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class DsoChannel : ModelBase
    {
        public const int DATAWIDTH = 500;
        private readonly Dictionary<MeasuringSensor, MeasuringSource> cache = new Dictionary<MeasuringSensor, MeasuringSource>();
        private readonly object measurementDataLock = new object ();
        private IList<Point[]> measuringAreaData;
        private readonly object measuringAreaDataLock = new object ();
        private List<Point> measuringData;
        private List<MinMaxValue> physicalAreaData;
        private List<float> physicalData;
        private bool calculateLogarythmic;
        private MeasurementModus currentKindOfMeasurement;
        private Clipping highClipping;
        private bool isActive;
        private Clipping lowClipping;
        private int offset;
        private RangeData rangeInfo;
        private string rangeUnit;
        private MeasuringSource source;
        private IEnumerable<string> availableSensors;
        private bool isDeviceConfigured;
        private bool wasActive;
        [DataMember]
        public IEnumerable<string> AvailableSensors
        {
            get
            {
                return availableSensors;
            }

            set
            {
                availableSensors = value;
                OnPropertyChanged("AvailableSensors");
            }
        }

        [DataMember]
        public bool CalculateLogarythmic
        {
            get
            {
                return calculateLogarythmic;
            }

            set
            {
                if (calculateLogarythmic != value)
                {
                    calculateLogarythmic = value;
                    if (calculateLogarythmic)
                    {
                        Offset = -100;
                    }
                    else
                    {
                        Offset = 0;
                    }

                    NotifyModelChanged("CalculateLogarythmic");
                }
            }
        }

        [DataMember]
        public MeasuringRangeStatus ChannelMeasureStatus { get; set; }

        [DataMember]
        public int ChannelNo { get; set; }

        [DataMember]
        public Clipping HighClipping
        {
            get
            {
                return highClipping;
            }

            set
            {
                highClipping = value;
                NotifyModelChanged("HighClipping");
            }
        }

        [DataMember]
        public bool IsActive
        {
            get
            {
                return isActive;
            }

            set
            {
                isActive = value;
                if (!isActive)
                {
                    CleanMeasuringData();
                }

                LowClipping = Clipping.NOCL;
                HighClipping = Clipping.NOCL;
                NotifyModelChanged("IsActive");
            }
        }

        [DataMember]
        public bool WasActive
        {
            get
            {
                return wasActive;
            }

            set
            {
                wasActive = value;
                OnPropertyChanged("WasActive");
            }
        }

        [DataMember]
        public bool IsDeviceConfigured
        {
            get
            {
                return isDeviceConfigured;
            }

            set
            {
                isDeviceConfigured = value;
                OnPropertyChanged("IsDeviceConfigured");
            }
        }

        [DataMember]
        public Clipping LowClipping
        {
            get
            {
                return lowClipping;
            }

            set
            {
                lowClipping = value;
                NotifyModelChanged("LowClipping");
            }
        }

        [DataMember]
        public IList<Point[]> MeasuringAreaData
        {
            get
            {
                return measuringAreaData;
            }

            set
            {
                measuringAreaData = new List<Point[]>(value);
                OnPropertyChanged("MeasuringAreaData");
            }
        }

        [DataMember]
        public IList<Point> MeasuringData
        {
            get
            {
                return new List<Point>(measuringData);
            }

            set
            {
                measuringData = value.ToList();
                OnPropertyChanged("MeasuringData");
            }
        }

        [DataMember]
        public float[] NormalizedData { get; set; }

        [DataMember]
        public int Offset
        {
            get
            {
                return offset;
            }

            set
            {
                offset = value;
                NotifyModelChanged("Offset");
            }
        }

        [DataMember]
        public IList<MinMaxValue> PhysicalAreaData
        {
            get
            {
                return physicalAreaData.ToList();
            }

            set
            {
                physicalAreaData = value.ToList();
                OnPropertyChanged("PhysicalAreaData");
            }
        }

        [DataMember]
        public IList<float> PhysicalData
        {
            get
            {
                return physicalData.ToList();
            }

            set
            {
                physicalData = value.ToList();
                OnPropertyChanged("PhysicalData");
            }
        }

        [DataMember]
        public string Range
        {
            get
            {
                if (Source == null)
                {
                    return string.Empty;
                }

                if (!(Source.Function == null))
                {
                    return Source.Function.Range;
                }

                return string.Empty;
            }

            set
            {
                if (Source?.Function != null && Source.Function.Range != value)
                {
                    Source.Function.Range = value;
                    RangeInfo = RangeData.SplitRangeToParts(value);
                    NotifyModelChanged("Range");
                }
            }
        }

        [DataMember]
        public RangeData RangeInfo
        {
            get
            {
                return rangeInfo;
            }

            set
            {
                rangeInfo = value;
                OnPropertyChanged("RangeInfo");
            }
        }

        [DataMember]
        public string RangeUnit
        {
            get
            {
                return rangeUnit;
            }

            set
            {
                rangeUnit = value;
                NotifyModelChanged("RangeUnit");
            }
        }

        [DataMember]
        public int ScreenCenterY { get; set; }

        [DataMember]
        public MeasuringSource Source
        {
            get
            {
                return source;
            }

            set
            {
                if (source != null)
                {
                    source.PropertyChanged -= SourcePropertyChanged;
                }

                source = value;
                if (source != null)
                {
                    source.PropertyChanged += SourcePropertyChanged;
                }

                NotifyModelChanged("Source");
            }
        }

        public bool IsActivatable
        {
            get
            {
                if (WasActive)
                {
                    return IsActive != WasActive;
                }

                return false;
            }

            set
            {
            }
        }

        public MeasurementModus CurrentKindOfMeasurement
        {
            get
            {
                return currentKindOfMeasurement;
            }

            set
            {
                currentKindOfMeasurement = value;
                OnPropertyChanged("CurrentKindOfMeasurement");
            }
        }

        public DsoChannel()
        {
            physicalData = new List<float>(500);
            NormalizedData = new float[600];
            physicalAreaData = new List<MinMaxValue>(500);
            ScreenCenterY = 200;
            Offset = 0;
            IsActive = false;
            WasActive = false;
            measuringData = new List<Point>(500);
            measuringAreaData = new List<Point[]>(500);
            Source = new MeasuringSource(MeasuringSensor.None)
            {
                Function = new MeasuringFunctionData(MeasuringFunction.None, MeasuringCoupling.None)
            };
        }

        public DsoChannel(int channelNumber) : this()
        {
            if (channelNumber != 1 && channelNumber != 2)
            {
                throw new ArgumentException("Number \"channelNumber\" must not be " + channelNumber + ", but 1 or 2.");
            }

            if (channelNumber == 1)
            {
                Source.SensorName = MeasuringSensor.Probes1;
            }

            if (channelNumber == 2)
            {
                Source.SensorName = MeasuringSensor.Probes2;
            }

            Source.Function.Range = "50V";
            Source.Function.RangeList = new List<string>
            {
                "Auto"
            };
            ChannelNo = channelNumber;
        }

        public void CleanMeasuringData()
        {
            measuringAreaData?.Clear();
            measuringData?.Clear();
            NotifyModelChanged("MeasuringAreaData");
            NotifyModelChanged("MeasuringData");
        }

        private void NotifyModelChanged(string name)
        {
            OnPropertyChanged(name);
        }

        public void SaveTemporaryly()
        {
            WasActive = IsActive;
        }

        public ChannelType Save()
        {
            ChannelType channelType = new ChannelType();
            if (Source != null)
            {
                channelType.SourceName = Source.SensorName.ToText();
                channelType.Offset = Offset;
                channelType.Range = Range.ToString(CultureInfo.InvariantCulture);
                channelType.Coupling = Source.Function.Coupling.ToString();
                channelType.Active = IsActive;
            }

            return channelType;
        }

        public void SetSource(MeasuringSensor name)
        {
            if (cache.Keys.Contains(name))
            {
                Source.Update(cache[name]);
            }
            else if (Source != null && Source.SensorName == name)
            {
                MeasuringSource measuringSource = new MeasuringSource(Source.SensorName);
                if (Source.Function == null)
                {
                    measuringSource.Function = new MeasuringFunctionData(MeasuringFunction.None, MeasuringCoupling.None);
                }
                else
                {
                    measuringSource.Function = Source.Function;
                }

                Source.Update(measuringSource);
                cache.Add(name, measuringSource);
            }
            else
            {
                MeasuringSource measuringSource2 = new MeasuringSource(name);
                measuringSource2.Function = new MeasuringFunctionData(MeasuringFunction.None, MeasuringCoupling.None);
                Source.Update(measuringSource2);
                cache.Add(name, measuringSource2);
            }
        }

        public void UpdateFunction(MeasuringFunctionData functionFromImib)
        {
            if (functionFromImib != null)
            {
                Source.UpdateFunction(functionFromImib);
                cache[Source.SensorName].Function.Update(Source.Function);
                RangeInfo = RangeData.SplitRangeToParts(Range);
                RangeUnit = RangeInfo.Unit;
            }
            else
            {
                Log.Warning("DsoChannel.UpdateFunction()", "Parameter is null.");
            }
        }

        public void UpdateMeasuringData(DsoMeasuringValue newMeasuringValue)
        {
            if (!IsActive)
            {
                return;
            }

            ChannelMeasureStatus = newMeasuringValue.MeasuringRangeStatus;
            HighClipping = newMeasuringValue.HighClipping;
            LowClipping = newMeasuringValue.LowClipping;
            CurrentKindOfMeasurement = newMeasuringValue.KindOfMeasurement;
            switch (newMeasuringValue.KindOfMeasurement)
            {
                case MeasurementModus.Normal:
                    lock (measurementDataLock)
                    {
                        if (Enumerable.Count(measuringAreaData) > 0)
                        {
                            measuringAreaData.Clear();
                            NotifyModelChanged("MeasuringAreaData");
                        }

                        UpdateSinglePointData(newMeasuringValue);
                        break;
                    }

                case MeasurementModus.Peak:
                    lock (measuringAreaDataLock)
                    {
                        if (measuringData.Count > 0)
                        {
                            measuringData.Clear();
                            NotifyModelChanged("MeasuringData");
                        }

                        UpdateMeasuringMinMaxData(newMeasuringValue);
                        break;
                    }

                default:
                    Log.Error("DsoChannel.UpdateMeasuringData()", "Kind of measurement '{0}' is not supported.", newMeasuringValue.KindOfMeasurement.ToString());
                    break;
            }
        }

        private void SourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if ("RangeList".Equals(e.PropertyName))
            {
                NotifyModelChanged("RangeList");
            }
            else if ("Range".Equals(e.PropertyName))
            {
                NotifyModelChanged("Range");
            }
            else if ("Coupling".Equals(e.PropertyName))
            {
                NotifyModelChanged("Coupling");
            }
            else if ("NotSupportedCoupling".Equals(e.PropertyName))
            {
                NotifyModelChanged("NotSupportedCoupling");
            }
        }

        private void UpdateMeasuringMinMaxData(DsoMeasuringValue newMeasuringValue)
        {
            int num = newMeasuringValue.MeasuringAreaData.Count();
            if (num < 0)
            {
                throw new ArgumentException("ValueCount " + newMeasuringValue.ValueCount + " > " + int.MaxValue + " not supported.");
            }

            int num2 = PhysicalAreaData.Count;
            if (num2 > num)
            {
                num2 = num;
            }

            physicalAreaData.RemoveRange(0, num2);
            for (int i = 0; i < physicalAreaData.Count; i++)
            {
                MinMaxValue value = new MinMaxValue
                {
                    Min = 0f,
                    Max = 0f
                };
                physicalAreaData[i] = value;
            }

            physicalAreaData.AddRange(newMeasuringValue.MeasuringAreaData);
            if (physicalAreaData.Count > 500)
            {
                physicalAreaData.RemoveRange(0, physicalAreaData.Count - 500);
                Log.Warning("DsoChannel.UpdateMeasuringAreaData()", "Values are more than 500.");
            }

            OnPropertyChanged("PhysicalAreaData");
        }

        public void UpdateNormalizedData(int index, float value)
        {
            if (index < NormalizedData.Length)
            {
                NormalizedData[index] = value;
            }
            else
            {
                Log.Error("DsoChannel.UpdateNormalizedData()", "Index is out of bound.");
            }
        }

        private void UpdateSinglePointData(DsoMeasuringValue newMeasuringValue)
        {
            int num = newMeasuringValue.PhysicalData.Count();
            if (num < 0)
            {
                throw new ArgumentException("ValueCount " + newMeasuringValue.ValueCount + " > " + int.MaxValue + " not supported.");
            }

            int num2 = PhysicalData.Count;
            if (num2 > num)
            {
                num2 = num;
            }

            physicalData.RemoveRange(0, num2);
            physicalData.AddRange(newMeasuringValue.PhysicalData);
            if (physicalAreaData.Count > 500)
            {
                physicalData.RemoveRange(0, physicalAreaData.Count - 500);
                Log.Warning("UpdateMeasuringAreaData()", "Values are more than 500.");
            }

            OnPropertyChanged("PhysicalData");
        }
    }
}