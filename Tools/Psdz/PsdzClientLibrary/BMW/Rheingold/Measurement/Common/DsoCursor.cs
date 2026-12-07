using BMW.Rheingold.CoreFramework;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using BMW.iLean.CommonServiceSec.Logging;
using BMW.Rheingold.Measurement.Common.Data;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class DsoCursor : ModelBase
    {
        private DsoChannel channelInUse;
        private int difPixel;
        [DataMember]
        private int difPos;
        private double difValue;
        [DataMember]
        private bool isCoupled;
        private int refPixel;
        [DataMember]
        private int refPos;
        private double refValue;
        [DataMember]
        private string unit;
        [DataMember]
        private int channelNumberInUse;
        public const int CursorsStartPosition = 100;
        public int ChannelNumberInUse
        {
            get
            {
                return channelNumberInUse;
            }

            set
            {
                channelNumberInUse = value;
                OnPropertyChanged("ChannelNumberInUse");
            }
        }

        public DsoChannel ChannelInUse
        {
            get
            {
                return channelInUse;
            }

            set
            {
                if (channelInUse != null)
                {
                    channelInUse.PropertyChanged -= ChannelInUseModelChangedEventHandler;
                    channelNumberInUse = 0;
                }

                channelInUse = value;
                if (channelInUse != null)
                {
                    channelInUse.PropertyChanged += ChannelInUseModelChangedEventHandler;
                    Update();
                    Unit = channelInUse.RangeUnit;
                    channelNumberInUse = channelInUse.ChannelNo;
                }

                RaiseModelChanged("ChannelInUse");
            }
        }

        public double DeltaDifRef => Math.Abs(DifValue - RefValue);

        public int DeltaPixel
        {
            get
            {
                return Math.Abs(RefPos - DifPos);
            }

            private set
            {
            }
        }

        public int DifPixel
        {
            get
            {
                return difPixel;
            }

            private set
            {
                difPixel = value;
                RaiseModelChanged("DifPixel");
            }
        }

        public int DifPos
        {
            get
            {
                return difPos;
            }

            set
            {
                difPos = value;
                RaiseModelChanged("DifPos");
                RaiseModelChanged("DeltaPixel");
                Update();
            }
        }

        public double DifValue
        {
            get
            {
                return difValue;
            }

            private set
            {
                difValue = value;
                RaiseModelChanged("DifValue");
                RaiseModelChanged("DeltaDifRef");
            }
        }

        public bool IsActive => channelInUse != null;

        public bool IsCoupled
        {
            get
            {
                return isCoupled;
            }

            set
            {
                isCoupled = value;
                RaiseModelChanged("IsCoupled");
            }
        }

        public int RefPixel
        {
            get
            {
                return refPixel;
            }

            private set
            {
                refPixel = value;
                RaiseModelChanged("RefPixel");
            }
        }

        public int RefPos
        {
            get
            {
                return refPos;
            }

            set
            {
                refPos = value;
                RaiseModelChanged("RefPos");
                RaiseModelChanged("DeltaPixel");
                Update();
            }
        }

        public double RefValue
        {
            get
            {
                return refValue;
            }

            private set
            {
                refValue = value;
                RaiseModelChanged("RefValue");
                RaiseModelChanged("DeltaDifRef");
            }
        }

        public string Unit
        {
            get
            {
                return unit;
            }

            set
            {
                unit = value;
                RaiseModelChanged("Unit");
            }
        }

        public float PercentageOfDisplayDetail => (float)(DifPos - RefPos) / 500f;
        public float PrecentageOfRefPos => (float)RefPos / 500f;
        public float TimePostion => PrecentageOfRefPos + 0.5f * PercentageOfDisplayDetail;

        private string LogChannelInUse
        {
            get
            {
                if (ChannelInUse == null)
                {
                    return "null";
                }

                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("ChannelNo=").Append(channelInUse.ChannelNo);
                if (ChannelInUse != null && channelInUse.Source != null)
                {
                    stringBuilder.Append("SensorName=").Append(channelInUse.Source.SensorName.ToText());
                }

                return stringBuilder.ToString();
            }
        }

        public DsoCursor()
        {
            Reset();
            unit = string.Empty;
        }

        public DsoCursor(DsoCursor sourceCursor)
        {
            channelInUse = sourceCursor.ChannelInUse;
            channelNumberInUse = ((sourceCursor.ChannelInUse != null) ? sourceCursor.ChannelInUse.ChannelNo : 0);
            difPos = sourceCursor.DifPos;
            isCoupled = sourceCursor.IsCoupled;
            refPos = sourceCursor.RefPos;
            unit = sourceCursor.Unit;
        }

        public void Reset()
        {
            DifPos = 400;
            RefPos = 100;
        }

        public float DeltaTime(float samplingRate)
        {
            if (Math.Abs(samplingRate) < float.Epsilon)
            {
                Log.Error("DosCursor.DeltaTime", "Divison with zero.");
                return 0f;
            }

            return (float)DeltaPixel / samplingRate;
        }

        public CursorType Save()
        {
            CursorType cursorType = new CursorType();
            cursorType.Difference = DifPos.ToString(CultureInfo.InvariantCulture);
            cursorType.Reference = RefPos.ToString(CultureInfo.InvariantCulture);
            cursorType.Coupled = IsCoupled;
            if (IsActive)
            {
                cursorType.Channel = ChannelInUse.ChannelNo;
            }
            else
            {
                cursorType.Channel = -1;
            }

            return cursorType;
        }

        public void Update(DsoCursor sourceData)
        {
            if (ChannelNumberInUse != sourceData.ChannelNumberInUse)
            {
                ChannelNumberInUse = sourceData.ChannelNumberInUse;
            }

            if (DifPos != sourceData.DifPos)
            {
                DifPos = sourceData.DifPos;
            }

            if (IsCoupled != sourceData.IsCoupled)
            {
                IsCoupled = sourceData.IsCoupled;
            }

            if (RefPos != sourceData.RefPos)
            {
                RefPos = sourceData.RefPos;
            }

            if (Unit != sourceData.Unit)
            {
                Unit = sourceData.Unit;
            }
        }

        private void ChannelInUseModelChangedEventHandler(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Source")
            {
                RaiseModelChanged("ChannelSource");
            }
            else
            {
                Update();
            }
        }

        private void RaiseModelChanged(string propertyName)
        {
            OnPropertyChanged(propertyName);
        }

        private void Update()
        {
            try
            {
                if (ChannelInUse != null)
                {
                    if (ChannelInUse.NormalizedData != null && DifPos < ChannelInUse.NormalizedData.Length)
                    {
                        DifPixel = (int)ChannelInUse.NormalizedData[DifPos];
                    }

                    if (ChannelInUse.NormalizedData != null && RefPos < ChannelInUse.NormalizedData.Length)
                    {
                        RefPixel = (int)ChannelInUse.NormalizedData[RefPos];
                    }

                    if (ChannelInUse.PhysicalData != null && DifPos < Enumerable.Count(ChannelInUse.PhysicalData))
                    {
                        DifValue = ChannelInUse.PhysicalData[DifPos];
                    }
                    else if (ChannelInUse.PhysicalAreaData != null && DifPos < Enumerable.Count(ChannelInUse.PhysicalAreaData))
                    {
                        DifValue = ChannelInUse.PhysicalAreaData[DifPos].Max;
                    }

                    if (ChannelInUse.PhysicalData != null && RefPos < Enumerable.Count(ChannelInUse.PhysicalData))
                    {
                        RefValue = ChannelInUse.PhysicalData[RefPos];
                    }
                    else if (ChannelInUse.PhysicalAreaData != null && RefPos < Enumerable.Count(ChannelInUse.PhysicalAreaData))
                    {
                        RefValue = ChannelInUse.PhysicalAreaData[RefPos].Max;
                    }

                    RaiseModelChanged("DeltaPixel");
                }
            }
            catch (NullReferenceException ex)
            {
                Log.Warning("DsoCursor.Update()", "Probably ChannelInUse was set to null by another thread while updating. ChannelInUse: {0}; Exception: {1}.", LogChannelInUse, ex);
            }
        }
    }
}