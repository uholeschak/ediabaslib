using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class VehicleOrderType : INotifyPropertyChanged
    {
        private string vOValueField;

        private string zcsField;

        private string vOeSerieField;

        private string typeField;

        private string timeCriteriaField;

        private string paintCodeField;

        private string cushionCodeField;

        private ObservableCollection<string> equipmentListField;

        private ObservableCollection<string> unitListField;

        private ObservableCollection<string> eWordListField;

        private ObservableCollection<string> hoWordListField;

        private ObservableCollection<string> sxCodeListField;

        private bool interpretableField;

        public string VOValue
        {
            get
            {
                return vOValueField;
            }
            set
            {
                if (vOValueField != null)
                {
                    if (!vOValueField.Equals(value))
                    {
                        vOValueField = value;
                        OnPropertyChanged("VOValue");
                    }
                }
                else
                {
                    vOValueField = value;
                    OnPropertyChanged("VOValue");
                }
            }
        }

        public string Zcs
        {
            get
            {
                return zcsField;
            }
            set
            {
                if (zcsField != null)
                {
                    if (!zcsField.Equals(value))
                    {
                        zcsField = value;
                        OnPropertyChanged("Zcs");
                    }
                }
                else
                {
                    zcsField = value;
                    OnPropertyChanged("Zcs");
                }
            }
        }

        public string VOeSerie
        {
            get
            {
                return vOeSerieField;
            }
            set
            {
                if (vOeSerieField != null)
                {
                    if (!vOeSerieField.Equals(value))
                    {
                        vOeSerieField = value;
                        OnPropertyChanged("VOeSerie");
                    }
                }
                else
                {
                    vOeSerieField = value;
                    OnPropertyChanged("VOeSerie");
                }
            }
        }

        public string Type
        {
            get
            {
                return typeField;
            }
            set
            {
                if (typeField != null)
                {
                    if (!typeField.Equals(value))
                    {
                        typeField = value;
                        OnPropertyChanged("Type");
                    }
                }
                else
                {
                    typeField = value;
                    OnPropertyChanged("Type");
                }
            }
        }

        public string TimeCriteria
        {
            get
            {
                return timeCriteriaField;
            }
            set
            {
                if (timeCriteriaField != null)
                {
                    if (!timeCriteriaField.Equals(value))
                    {
                        timeCriteriaField = value;
                        OnPropertyChanged("TimeCriteria");
                    }
                }
                else
                {
                    timeCriteriaField = value;
                    OnPropertyChanged("TimeCriteria");
                }
            }
        }

        public string PaintCode
        {
            get
            {
                return paintCodeField;
            }
            set
            {
                if (paintCodeField != null)
                {
                    if (!paintCodeField.Equals(value))
                    {
                        paintCodeField = value;
                        OnPropertyChanged("PaintCode");
                    }
                }
                else
                {
                    paintCodeField = value;
                    OnPropertyChanged("PaintCode");
                }
            }
        }

        public string CushionCode
        {
            get
            {
                return cushionCodeField;
            }
            set
            {
                if (cushionCodeField != null)
                {
                    if (!cushionCodeField.Equals(value))
                    {
                        cushionCodeField = value;
                        OnPropertyChanged("CushionCode");
                    }
                }
                else
                {
                    cushionCodeField = value;
                    OnPropertyChanged("CushionCode");
                }
            }
        }

        [XmlArrayItem("Equipment", IsNullable = false)]
        public ObservableCollection<string> EquipmentList
        {
            get
            {
                return equipmentListField;
            }
            set
            {
                if (equipmentListField != null)
                {
                    if (!equipmentListField.Equals(value))
                    {
                        equipmentListField = value;
                        OnPropertyChanged("EquipmentList");
                    }
                }
                else
                {
                    equipmentListField = value;
                    OnPropertyChanged("EquipmentList");
                }
            }
        }

        [XmlArrayItem("Unit", IsNullable = false)]
        public ObservableCollection<string> UnitList
        {
            get
            {
                return unitListField;
            }
            set
            {
                if (unitListField != null)
                {
                    if (!unitListField.Equals(value))
                    {
                        unitListField = value;
                        OnPropertyChanged("UnitList");
                    }
                }
                else
                {
                    unitListField = value;
                    OnPropertyChanged("UnitList");
                }
            }
        }

        [XmlArrayItem("EWord", IsNullable = false)]
        public ObservableCollection<string> EWordList
        {
            get
            {
                return eWordListField;
            }
            set
            {
                if (eWordListField != null)
                {
                    if (!eWordListField.Equals(value))
                    {
                        eWordListField = value;
                        OnPropertyChanged("EWordList");
                    }
                }
                else
                {
                    eWordListField = value;
                    OnPropertyChanged("EWordList");
                }
            }
        }

        [XmlArrayItem("HoWord", IsNullable = false)]
        public ObservableCollection<string> HoWordList
        {
            get
            {
                return hoWordListField;
            }
            set
            {
                if (hoWordListField != null)
                {
                    if (!hoWordListField.Equals(value))
                    {
                        hoWordListField = value;
                        OnPropertyChanged("HoWordList");
                    }
                }
                else
                {
                    hoWordListField = value;
                    OnPropertyChanged("HoWordList");
                }
            }
        }

        [XmlArrayItem("SxCode", IsNullable = false)]
        public ObservableCollection<string> SxCodeList
        {
            get
            {
                return sxCodeListField;
            }
            set
            {
                if (sxCodeListField != null)
                {
                    if (!sxCodeListField.Equals(value))
                    {
                        sxCodeListField = value;
                        OnPropertyChanged("SxCodeList");
                    }
                }
                else
                {
                    sxCodeListField = value;
                    OnPropertyChanged("SxCodeList");
                }
            }
        }

        [XmlAttribute]
        public bool Interpretable
        {
            get
            {
                return interpretableField;
            }
            set
            {
                if (!interpretableField.Equals(value))
                {
                    interpretableField = value;
                    OnPropertyChanged("Interpretable");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public VehicleOrderType()
        {
            sxCodeListField = new ObservableCollection<string>();
            hoWordListField = new ObservableCollection<string>();
            eWordListField = new ObservableCollection<string>();
            unitListField = new ObservableCollection<string>();
            equipmentListField = new ObservableCollection<string>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
