using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class typeServiceHistoryEntry : IServiceHistoryEntry, INotifyPropertyChanged
    {
        private string idField;

        private DateTime? creationDateField;

        private DateTime? completionDateField;

        private string dealerPartnerNumberField;

        private string sumFlatRateUnitsField;

        private decimal? totalDistanceField;

        private string milageUnitField;

        private typeSettlement settlementField;

        private typeRoadsideAssistanceCause roadsideAssistanceCauseField;

        public string LocalizedOrderType
        {
            get
            {
                if (Settlement != null)
                {
                    typeSettlement settlement = Settlement;
                    if (settlement.Warranty == true)
                    {
                        return FormatedData.Localize("#RepairHistorySettlementWarranty", "ISTAGui", false);
                    }
                    if (settlement.Dealer == true)
                    {
                        return FormatedData.Localize("#RepairHistorySettlementWorkshopRepair", "ISTAGui", false);
                    }
                    if (settlement.ServiceInclusive == true)
                    {
                        return FormatedData.Localize("#RepairHistorySettlementServiceInclusive", "ISTAGui", false);
                    }
                    if (!string.IsNullOrEmpty(settlement.Customer))
                    {
                        switch (settlement.Customer)
                        {
                            case "C":
                                return FormatedData.Localize("#RepairHistorySettlementCustomer", "ISTAGui", false);
                            case "L":
                                return FormatedData.Localize("#RepairHistorySettlementLeasing", "ISTAGui", false);
                            case "I":
                                return FormatedData.Localize("#RepairHistorySettlementInsurance", "ISTAGui", false);
                            default:
                                return settlement.Customer;
                        }
                    }
                    if (this != null && RoadsideAssistanceCause != null)
                    {
                        return FormatedData.Localize("#RepairHistorySettlementRoadsideAssistance", "ISTAGui", false);
                    }
                    return FormatedData.Localize("Unknown", "ISTAGui", false);
                }
                Log.Warning("typeServiceHistoryEntry.get_LocalizedOrderType()", "used with null or unsupported value type.");
                return null;
            }
        }

        [XmlIgnore]
        ISettlement IServiceHistoryEntry.Settlement => Settlement;

        [XmlIgnore]
        IRoadsideAssistanceCause IServiceHistoryEntry.RoadsideAssistanceCause => RoadsideAssistanceCause;

        public string Id
        {
            get
            {
                return idField;
            }
            set
            {
                if (idField != null)
                {
                    if (!idField.Equals(value))
                    {
                        idField = value;
                        OnPropertyChanged("Id");
                    }
                }
                else
                {
                    idField = value;
                    OnPropertyChanged("Id");
                }
            }
        }

        public DateTime? CreationDate
        {
            get
            {
                return creationDateField;
            }
            set
            {
                if (creationDateField.HasValue)
                {
                    if (!creationDateField.Equals(value))
                    {
                        creationDateField = value;
                        OnPropertyChanged("CreationDate");
                    }
                }
                else
                {
                    creationDateField = value;
                    OnPropertyChanged("CreationDate");
                }
            }
        }

        public DateTime? CompletionDate
        {
            get
            {
                return completionDateField;
            }
            set
            {
                if (completionDateField.HasValue)
                {
                    if (!completionDateField.Equals(value))
                    {
                        completionDateField = value;
                        OnPropertyChanged("CompletionDate");
                    }
                }
                else
                {
                    completionDateField = value;
                    OnPropertyChanged("CompletionDate");
                }
            }
        }

        public string DealerPartnerNumber
        {
            get
            {
                return dealerPartnerNumberField;
            }
            set
            {
                if (dealerPartnerNumberField != null)
                {
                    if (!dealerPartnerNumberField.Equals(value))
                    {
                        dealerPartnerNumberField = value;
                        OnPropertyChanged("DealerPartnerNumber");
                    }
                }
                else
                {
                    dealerPartnerNumberField = value;
                    OnPropertyChanged("DealerPartnerNumber");
                }
            }
        }

        public string SumFlatRateUnits
        {
            get
            {
                return sumFlatRateUnitsField;
            }
            set
            {
                if (sumFlatRateUnitsField != null)
                {
                    if (!sumFlatRateUnitsField.Equals(value))
                    {
                        sumFlatRateUnitsField = value;
                        OnPropertyChanged("SumFlatRateUnits");
                    }
                }
                else
                {
                    sumFlatRateUnitsField = value;
                    OnPropertyChanged("SumFlatRateUnits");
                }
            }
        }

        public decimal? TotalDistance
        {
            get
            {
                return totalDistanceField;
            }
            set
            {
                if (totalDistanceField.HasValue)
                {
                    if (!totalDistanceField.Equals(value))
                    {
                        totalDistanceField = value;
                        OnPropertyChanged("TotalDistance");
                    }
                }
                else
                {
                    totalDistanceField = value;
                    OnPropertyChanged("TotalDistance");
                }
            }
        }

        public string MilageUnit
        {
            get
            {
                return milageUnitField;
            }
            set
            {
                if (milageUnitField != null)
                {
                    if (!milageUnitField.Equals(value))
                    {
                        milageUnitField = value;
                        OnPropertyChanged("MilageUnit");
                    }
                }
                else
                {
                    milageUnitField = value;
                    OnPropertyChanged("MilageUnit");
                }
            }
        }

        public typeSettlement Settlement
        {
            get
            {
                return settlementField;
            }
            set
            {
                if (settlementField != null)
                {
                    if (!settlementField.Equals(value))
                    {
                        settlementField = value;
                        OnPropertyChanged("Settlement");
                    }
                }
                else
                {
                    settlementField = value;
                    OnPropertyChanged("Settlement");
                }
            }
        }

        public typeRoadsideAssistanceCause RoadsideAssistanceCause
        {
            get
            {
                return roadsideAssistanceCauseField;
            }
            set
            {
                if (roadsideAssistanceCauseField != null)
                {
                    if (!roadsideAssistanceCauseField.Equals(value))
                    {
                        roadsideAssistanceCauseField = value;
                        OnPropertyChanged("RoadsideAssistanceCause");
                    }
                }
                else
                {
                    roadsideAssistanceCauseField = value;
                    OnPropertyChanged("RoadsideAssistanceCause");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public typeServiceHistoryEntry()
        {
            roadsideAssistanceCauseField = new typeRoadsideAssistanceCause();
            settlementField = new typeSettlement();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
