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
    [XmlType(AnonymousType = true)]
    public class EcuTypeExtendedDetails : INotifyPropertyChanged
    {
        private string serialNumberField;

        private string ecuUidField;

        private string supplierIDField;

        private string supplierNameField;

        private DateTime productionDateField;

        private bool productionDateFieldSpecified;

        private ObservableCollection<EcuTypeExtendedDetailsCarbUnit> carbListField;

        private EcuTypeExtendedDetailsRxSwinList rxSwinListField;

        public string SerialNumber
        {
            get
            {
                return serialNumberField;
            }
            set
            {
                if (serialNumberField != null)
                {
                    if (!serialNumberField.Equals(value))
                    {
                        serialNumberField = value;
                        OnPropertyChanged("SerialNumber");
                    }
                }
                else
                {
                    serialNumberField = value;
                    OnPropertyChanged("SerialNumber");
                }
            }
        }

        public string EcuUid
        {
            get
            {
                return ecuUidField;
            }
            set
            {
                if (ecuUidField != null)
                {
                    if (!ecuUidField.Equals(value))
                    {
                        ecuUidField = value;
                        OnPropertyChanged("EcuUid");
                    }
                }
                else
                {
                    ecuUidField = value;
                    OnPropertyChanged("EcuUid");
                }
            }
        }

        public string SupplierID
        {
            get
            {
                return supplierIDField;
            }
            set
            {
                if (supplierIDField != null)
                {
                    if (!supplierIDField.Equals(value))
                    {
                        supplierIDField = value;
                        OnPropertyChanged("SupplierID");
                    }
                }
                else
                {
                    supplierIDField = value;
                    OnPropertyChanged("SupplierID");
                }
            }
        }

        public string SupplierName
        {
            get
            {
                return supplierNameField;
            }
            set
            {
                if (supplierNameField != null)
                {
                    if (!supplierNameField.Equals(value))
                    {
                        supplierNameField = value;
                        OnPropertyChanged("SupplierName");
                    }
                }
                else
                {
                    supplierNameField = value;
                    OnPropertyChanged("SupplierName");
                }
            }
        }

        [XmlElement(DataType = "date")]
        public DateTime ProductionDate
        {
            get
            {
                return productionDateField;
            }
            set
            {
                if (!productionDateField.Equals(value))
                {
                    productionDateField = value;
                    OnPropertyChanged("ProductionDate");
                }
            }
        }

        [XmlIgnore]
        public bool ProductionDateSpecified
        {
            get
            {
                return productionDateFieldSpecified;
            }
            set
            {
                if (!productionDateFieldSpecified.Equals(value))
                {
                    productionDateFieldSpecified = value;
                    OnPropertyChanged("ProductionDateSpecified");
                }
            }
        }

        [XmlArrayItem("CarbUnit", IsNullable = false)]
        public ObservableCollection<EcuTypeExtendedDetailsCarbUnit> CarbList
        {
            get
            {
                return carbListField;
            }
            set
            {
                if (carbListField != null)
                {
                    if (!carbListField.Equals(value))
                    {
                        carbListField = value;
                        OnPropertyChanged("CarbList");
                    }
                }
                else
                {
                    carbListField = value;
                    OnPropertyChanged("CarbList");
                }
            }
        }

        public EcuTypeExtendedDetailsRxSwinList RxSwinList
        {
            get
            {
                return rxSwinListField;
            }
            set
            {
                if (rxSwinListField != null)
                {
                    if (!rxSwinListField.Equals(value))
                    {
                        rxSwinListField = value;
                        OnPropertyChanged("RxSwinList");
                    }
                }
                else
                {
                    rxSwinListField = value;
                    OnPropertyChanged("RxSwinList");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public EcuTypeExtendedDetails()
        {
            rxSwinListField = new EcuTypeExtendedDetailsRxSwinList();
            carbListField = new ObservableCollection<EcuTypeExtendedDetailsCarbUnit>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
