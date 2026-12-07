using System;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class MeasuringDisplayData : INotifyPropertyChanged
    {
        [DataMember]
        private int afterCommata;

        [DataMember]
        private bool dirty;

        [DataMember]
        private string graphText;

        [DataMember]
        private string unit;

        [DataMember]
        private double value;

        [DataMember]
        private double minLimit;

        [DataMember]
        private double min;

        [DataMember]
        private double max;

        [DataMember]
        private double maxLimit;

        [DataMember]
        private readonly int id;

        public int AmountOfDigitsAfterCommata
        {
            get
            {
                return afterCommata;
            }
            set
            {
                int num = Math.Min(value, GetMaxAmountOfDigitsAfterComma());
                if (!object.Equals(afterCommata, num))
                {
                    afterCommata = num;
                    OnPropertyChanged("AmountOfDigitsAfterCommata");
                }
            }
        }

        public string GraphText
        {
            get
            {
                return graphText;
            }
            set
            {
                if (!object.Equals(graphText, value))
                {
                    graphText = value;
                    OnPropertyChanged("GraphText");
                }
            }
        }

        public int Id => id;

        public bool IsChanged => dirty;

        public double Max
        {
            get
            {
                return max;
            }
            set
            {
                if (!object.Equals(max, value))
                {
                    max = value;
                    OnPropertyChanged("Max");
                }
            }
        }

        public double MaxLimit
        {
            get
            {
                return maxLimit;
            }
            set
            {
                if (!object.Equals(maxLimit, value))
                {
                    maxLimit = value;
                    OnPropertyChanged("MaxLimit");
                }
            }
        }

        public double Min
        {
            get
            {
                return min;
            }
            set
            {
                if (!object.Equals(min, value))
                {
                    min = value;
                    OnPropertyChanged("Min");
                }
            }
        }

        public double MinLimit
        {
            get
            {
                return minLimit;
            }
            set
            {
                if (!object.Equals(minLimit, value))
                {
                    minLimit = value;
                    OnPropertyChanged("MinLimit");
                }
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
                if (!object.Equals(unit, value))
                {
                    unit = value;
                    OnPropertyChanged("Unit");
                }
            }
        }

        public double Value
        {
            get
            {
                return value;
            }
            set
            {
                if (!object.Equals(this.value, value))
                {
                    this.value = value;
                    dirty = true;
                    OnPropertyChanged("Value");
                }
            }
        }

        public IList<LocalizedText> GraphTextList { get; set; }

        public TextContent GraphTextContent { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MeasuringDisplayData(int id)
        {
            this.id = id;
        }

        public MeasuringDisplayData(int id, TextContent graphTextContent, IList<LocalizedText> graphTextList, double min, double max, double minLimit, double maxLimit, double wert, string unit, int afterComma)
        {
            this.id = id;
            GraphTextContent = graphTextContent;
            GraphTextList = graphTextList;
            GraphText = ((graphTextList != null && graphTextList.Any()) ? graphTextList[0].TextItem : null);
            Unit = unit;
            Min = min;
            Max = max;
            MinLimit = minLimit;
            MaxLimit = maxLimit;
            Value = wert;
            AmountOfDigitsAfterCommata = afterComma;
        }

        private int GetMaxAmountOfDigitsAfterComma()
        {
            if (Value < 10.0)
            {
                return 3;
            }
            if (Value < 100.0)
            {
                return 2;
            }
            if (Value < 1000.0)
            {
                return 1;
            }
            return 0;
        }

        public override bool Equals(object obj)
        {
            return (obj as MeasuringDisplayData)?.Id == Id;
        }

        public override int GetHashCode()
        {
            return Id;
        }

        public void ResetChangedFlag()
        {
            dirty = false;
        }
    }
}
