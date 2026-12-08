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
    public class CurrentContextTypeVehicle : INotifyPropertyChanged
    {
        private string typField;

        private string baseTypeField;

        private string brandField;

        private CurrentContextTypeVehicleProdart prodartField;

        private string eSeriesField;

        private string serieField;

        private string modelField;

        private string bodyTypeField;

        private string driveUnitField;

        private CurrentContextTypeVehicleEngine engineField;

        private ObservableCollection<CurrentContextTypeVehicleElectricEngine> electricEngineField;

        private string countryField;

        private string steeringField;

        private string transmissionField;

        private string driveField;

        private DateTime productionDateField;

        private string buildLevelYearField;

        private string buildLevelMonthField;

        private string iLevelHOField;

        private string iLevelHOBackupField;

        private string iLevelBuildField;

        private CurrentContextTypeVehicleDistance distanceField;

        private VehicleOrderType vehicleOrderField;

        private DateTime registrationDateField;

        private bool registrationDateFieldSpecified;

        private string modelGroupField;

        private CurrentContextTypeVehicleBnGeneration bnGenerationField;

        private string vehicleCommunicationTypeField;

        private string basicFeatureField;

        private string countryOfAssemblyField;

        private string hybridField;

        private CurrentContextTypeVehicleRxSwinList rxSwinListField;

        private string hmiVersionField;

        private CurrentContextTypeVehicleTransmissionData transmissionDataField;

        private string remoteDiagnosisCapabilityField;

        private CurrentContextTypeVehicleTvvData tvvDataField;

        private CurrentContextTypeVehicleVpc vpcField;

        private CurrentContextTypeVehicleBatteryInfo batteryInfoField;

        private CurrentContextTypeVehicleFuelTankInfo fuelTankInfoField;

        private string naviMapVersionField;

        public string Typ
        {
            get
            {
                return typField;
            }
            set
            {
                if (typField != null)
                {
                    if (!typField.Equals(value))
                    {
                        typField = value;
                        OnPropertyChanged("Typ");
                    }
                }
                else
                {
                    typField = value;
                    OnPropertyChanged("Typ");
                }
            }
        }

        public string BaseType
        {
            get
            {
                return baseTypeField;
            }
            set
            {
                if (baseTypeField != null)
                {
                    if (!baseTypeField.Equals(value))
                    {
                        baseTypeField = value;
                        OnPropertyChanged("BaseType");
                    }
                }
                else
                {
                    baseTypeField = value;
                    OnPropertyChanged("BaseType");
                }
            }
        }

        public string Brand
        {
            get
            {
                return brandField;
            }
            set
            {
                if (brandField != null)
                {
                    if (!brandField.Equals(value))
                    {
                        brandField = value;
                        OnPropertyChanged("Brand");
                    }
                }
                else
                {
                    brandField = value;
                    OnPropertyChanged("Brand");
                }
            }
        }

        public CurrentContextTypeVehicleProdart Prodart
        {
            get
            {
                return prodartField;
            }
            set
            {
                if (prodartField != null)
                {
                    if (!prodartField.Equals(value))
                    {
                        prodartField = value;
                        OnPropertyChanged("Prodart");
                    }
                }
                else
                {
                    prodartField = value;
                    OnPropertyChanged("Prodart");
                }
            }
        }

        public string ESeries
        {
            get
            {
                return eSeriesField;
            }
            set
            {
                if (eSeriesField != null)
                {
                    if (!eSeriesField.Equals(value))
                    {
                        eSeriesField = value;
                        OnPropertyChanged("ESeries");
                    }
                }
                else
                {
                    eSeriesField = value;
                    OnPropertyChanged("ESeries");
                }
            }
        }

        public string Serie
        {
            get
            {
                return serieField;
            }
            set
            {
                if (serieField != null)
                {
                    if (!serieField.Equals(value))
                    {
                        serieField = value;
                        OnPropertyChanged("Serie");
                    }
                }
                else
                {
                    serieField = value;
                    OnPropertyChanged("Serie");
                }
            }
        }

        public string Model
        {
            get
            {
                return modelField;
            }
            set
            {
                if (modelField != null)
                {
                    if (!modelField.Equals(value))
                    {
                        modelField = value;
                        OnPropertyChanged("Model");
                    }
                }
                else
                {
                    modelField = value;
                    OnPropertyChanged("Model");
                }
            }
        }

        public string BodyType
        {
            get
            {
                return bodyTypeField;
            }
            set
            {
                if (bodyTypeField != null)
                {
                    if (!bodyTypeField.Equals(value))
                    {
                        bodyTypeField = value;
                        OnPropertyChanged("BodyType");
                    }
                }
                else
                {
                    bodyTypeField = value;
                    OnPropertyChanged("BodyType");
                }
            }
        }

        public string DriveUnit
        {
            get
            {
                return driveUnitField;
            }
            set
            {
                if (driveUnitField != null)
                {
                    if (!driveUnitField.Equals(value))
                    {
                        driveUnitField = value;
                        OnPropertyChanged("DriveUnit");
                    }
                }
                else
                {
                    driveUnitField = value;
                    OnPropertyChanged("DriveUnit");
                }
            }
        }

        public CurrentContextTypeVehicleEngine Engine
        {
            get
            {
                return engineField;
            }
            set
            {
                if (engineField != null)
                {
                    if (!engineField.Equals(value))
                    {
                        engineField = value;
                        OnPropertyChanged("Engine");
                    }
                }
                else
                {
                    engineField = value;
                    OnPropertyChanged("Engine");
                }
            }
        }

        [XmlElement("ElectricEngine")]
        public ObservableCollection<CurrentContextTypeVehicleElectricEngine> ElectricEngine
        {
            get
            {
                return electricEngineField;
            }
            set
            {
                if (electricEngineField != null)
                {
                    if (!electricEngineField.Equals(value))
                    {
                        electricEngineField = value;
                        OnPropertyChanged("ElectricEngine");
                    }
                }
                else
                {
                    electricEngineField = value;
                    OnPropertyChanged("ElectricEngine");
                }
            }
        }

        public string Country
        {
            get
            {
                return countryField;
            }
            set
            {
                if (countryField != null)
                {
                    if (!countryField.Equals(value))
                    {
                        countryField = value;
                        OnPropertyChanged("Country");
                    }
                }
                else
                {
                    countryField = value;
                    OnPropertyChanged("Country");
                }
            }
        }

        public string Steering
        {
            get
            {
                return steeringField;
            }
            set
            {
                if (steeringField != null)
                {
                    if (!steeringField.Equals(value))
                    {
                        steeringField = value;
                        OnPropertyChanged("Steering");
                    }
                }
                else
                {
                    steeringField = value;
                    OnPropertyChanged("Steering");
                }
            }
        }

        public string Transmission
        {
            get
            {
                return transmissionField;
            }
            set
            {
                if (transmissionField != null)
                {
                    if (!transmissionField.Equals(value))
                    {
                        transmissionField = value;
                        OnPropertyChanged("Transmission");
                    }
                }
                else
                {
                    transmissionField = value;
                    OnPropertyChanged("Transmission");
                }
            }
        }

        public string Drive
        {
            get
            {
                return driveField;
            }
            set
            {
                if (driveField != null)
                {
                    if (!driveField.Equals(value))
                    {
                        driveField = value;
                        OnPropertyChanged("Drive");
                    }
                }
                else
                {
                    driveField = value;
                    OnPropertyChanged("Drive");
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

        public string BuildLevelYear
        {
            get
            {
                return buildLevelYearField;
            }
            set
            {
                if (buildLevelYearField != null)
                {
                    if (!buildLevelYearField.Equals(value))
                    {
                        buildLevelYearField = value;
                        OnPropertyChanged("BuildLevelYear");
                    }
                }
                else
                {
                    buildLevelYearField = value;
                    OnPropertyChanged("BuildLevelYear");
                }
            }
        }

        public string BuildLevelMonth
        {
            get
            {
                return buildLevelMonthField;
            }
            set
            {
                if (buildLevelMonthField != null)
                {
                    if (!buildLevelMonthField.Equals(value))
                    {
                        buildLevelMonthField = value;
                        OnPropertyChanged("BuildLevelMonth");
                    }
                }
                else
                {
                    buildLevelMonthField = value;
                    OnPropertyChanged("BuildLevelMonth");
                }
            }
        }

        public string ILevelHO
        {
            get
            {
                return iLevelHOField;
            }
            set
            {
                if (iLevelHOField != null)
                {
                    if (!iLevelHOField.Equals(value))
                    {
                        iLevelHOField = value;
                        OnPropertyChanged("ILevelHO");
                    }
                }
                else
                {
                    iLevelHOField = value;
                    OnPropertyChanged("ILevelHO");
                }
            }
        }

        public string ILevelHOBackup
        {
            get
            {
                return iLevelHOBackupField;
            }
            set
            {
                if (iLevelHOBackupField != null)
                {
                    if (!iLevelHOBackupField.Equals(value))
                    {
                        iLevelHOBackupField = value;
                        OnPropertyChanged("ILevelHOBackup");
                    }
                }
                else
                {
                    iLevelHOBackupField = value;
                    OnPropertyChanged("ILevelHOBackup");
                }
            }
        }

        public string ILevelBuild
        {
            get
            {
                return iLevelBuildField;
            }
            set
            {
                if (iLevelBuildField != null)
                {
                    if (!iLevelBuildField.Equals(value))
                    {
                        iLevelBuildField = value;
                        OnPropertyChanged("ILevelBuild");
                    }
                }
                else
                {
                    iLevelBuildField = value;
                    OnPropertyChanged("ILevelBuild");
                }
            }
        }

        public CurrentContextTypeVehicleDistance Distance
        {
            get
            {
                return distanceField;
            }
            set
            {
                if (distanceField != null)
                {
                    if (!distanceField.Equals(value))
                    {
                        distanceField = value;
                        OnPropertyChanged("Distance");
                    }
                }
                else
                {
                    distanceField = value;
                    OnPropertyChanged("Distance");
                }
            }
        }

        public VehicleOrderType VehicleOrder
        {
            get
            {
                return vehicleOrderField;
            }
            set
            {
                if (vehicleOrderField != null)
                {
                    if (!vehicleOrderField.Equals(value))
                    {
                        vehicleOrderField = value;
                        OnPropertyChanged("VehicleOrder");
                    }
                }
                else
                {
                    vehicleOrderField = value;
                    OnPropertyChanged("VehicleOrder");
                }
            }
        }

        [XmlElement(DataType = "date")]
        public DateTime RegistrationDate
        {
            get
            {
                return registrationDateField;
            }
            set
            {
                if (!registrationDateField.Equals(value))
                {
                    registrationDateField = value;
                    OnPropertyChanged("RegistrationDate");
                }
            }
        }

        [XmlIgnore]
        public bool RegistrationDateSpecified
        {
            get
            {
                return registrationDateFieldSpecified;
            }
            set
            {
                if (!registrationDateFieldSpecified.Equals(value))
                {
                    registrationDateFieldSpecified = value;
                    OnPropertyChanged("RegistrationDateSpecified");
                }
            }
        }

        public string ModelGroup
        {
            get
            {
                return modelGroupField;
            }
            set
            {
                if (modelGroupField != null)
                {
                    if (!modelGroupField.Equals(value))
                    {
                        modelGroupField = value;
                        OnPropertyChanged("ModelGroup");
                    }
                }
                else
                {
                    modelGroupField = value;
                    OnPropertyChanged("ModelGroup");
                }
            }
        }

        public CurrentContextTypeVehicleBnGeneration BnGeneration
        {
            get
            {
                return bnGenerationField;
            }
            set
            {
                if (!bnGenerationField.Equals(value))
                {
                    bnGenerationField = value;
                    OnPropertyChanged("BnGeneration");
                }
            }
        }

        public string VehicleCommunicationType
        {
            get
            {
                return vehicleCommunicationTypeField;
            }
            set
            {
                if (vehicleCommunicationTypeField != null)
                {
                    if (!vehicleCommunicationTypeField.Equals(value))
                    {
                        vehicleCommunicationTypeField = value;
                        OnPropertyChanged("VehicleCommunicationType");
                    }
                }
                else
                {
                    vehicleCommunicationTypeField = value;
                    OnPropertyChanged("VehicleCommunicationType");
                }
            }
        }

        public string BasicFeature
        {
            get
            {
                return basicFeatureField;
            }
            set
            {
                if (basicFeatureField != null)
                {
                    if (!basicFeatureField.Equals(value))
                    {
                        basicFeatureField = value;
                        OnPropertyChanged("BasicFeature");
                    }
                }
                else
                {
                    basicFeatureField = value;
                    OnPropertyChanged("BasicFeature");
                }
            }
        }

        public string CountryOfAssembly
        {
            get
            {
                return countryOfAssemblyField;
            }
            set
            {
                if (countryOfAssemblyField != null)
                {
                    if (!countryOfAssemblyField.Equals(value))
                    {
                        countryOfAssemblyField = value;
                        OnPropertyChanged("CountryOfAssembly");
                    }
                }
                else
                {
                    countryOfAssemblyField = value;
                    OnPropertyChanged("CountryOfAssembly");
                }
            }
        }

        public string Hybrid
        {
            get
            {
                return hybridField;
            }
            set
            {
                if (hybridField != null)
                {
                    if (!hybridField.Equals(value))
                    {
                        hybridField = value;
                        OnPropertyChanged("Hybrid");
                    }
                }
                else
                {
                    hybridField = value;
                    OnPropertyChanged("Hybrid");
                }
            }
        }

        public CurrentContextTypeVehicleRxSwinList RxSwinList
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

        public string HmiVersion
        {
            get
            {
                return hmiVersionField;
            }
            set
            {
                if (hmiVersionField != null)
                {
                    if (!hmiVersionField.Equals(value))
                    {
                        hmiVersionField = value;
                        OnPropertyChanged("HmiVersion");
                    }
                }
                else
                {
                    hmiVersionField = value;
                    OnPropertyChanged("HmiVersion");
                }
            }
        }

        public CurrentContextTypeVehicleTransmissionData TransmissionData
        {
            get
            {
                return transmissionDataField;
            }
            set
            {
                if (transmissionDataField != null)
                {
                    if (!transmissionDataField.Equals(value))
                    {
                        transmissionDataField = value;
                        OnPropertyChanged("TransmissionData");
                    }
                }
                else
                {
                    transmissionDataField = value;
                    OnPropertyChanged("TransmissionData");
                }
            }
        }

        public string RemoteDiagnosisCapability
        {
            get
            {
                return remoteDiagnosisCapabilityField;
            }
            set
            {
                if (remoteDiagnosisCapabilityField != null)
                {
                    if (!remoteDiagnosisCapabilityField.Equals(value))
                    {
                        remoteDiagnosisCapabilityField = value;
                        OnPropertyChanged("RemoteDiagnosisCapability");
                    }
                }
                else
                {
                    remoteDiagnosisCapabilityField = value;
                    OnPropertyChanged("RemoteDiagnosisCapability");
                }
            }
        }

        public CurrentContextTypeVehicleTvvData TvvData
        {
            get
            {
                return tvvDataField;
            }
            set
            {
                if (tvvDataField != null)
                {
                    if (!tvvDataField.Equals(value))
                    {
                        tvvDataField = value;
                        OnPropertyChanged("TvvData");
                    }
                }
                else
                {
                    tvvDataField = value;
                    OnPropertyChanged("TvvData");
                }
            }
        }

        public CurrentContextTypeVehicleVpc Vpc
        {
            get
            {
                return vpcField;
            }
            set
            {
                if (vpcField != null)
                {
                    if (!vpcField.Equals(value))
                    {
                        vpcField = value;
                        OnPropertyChanged("Vpc");
                    }
                }
                else
                {
                    vpcField = value;
                    OnPropertyChanged("Vpc");
                }
            }
        }

        public CurrentContextTypeVehicleBatteryInfo BatteryInfo
        {
            get
            {
                return batteryInfoField;
            }
            set
            {
                if (batteryInfoField != null)
                {
                    if (!batteryInfoField.Equals(value))
                    {
                        batteryInfoField = value;
                        OnPropertyChanged("BatteryInfo");
                    }
                }
                else
                {
                    batteryInfoField = value;
                    OnPropertyChanged("BatteryInfo");
                }
            }
        }

        public CurrentContextTypeVehicleFuelTankInfo FuelTankInfo
        {
            get
            {
                return fuelTankInfoField;
            }
            set
            {
                if (fuelTankInfoField != null)
                {
                    if (!fuelTankInfoField.Equals(value))
                    {
                        fuelTankInfoField = value;
                        OnPropertyChanged("FuelTankInfo");
                    }
                }
                else
                {
                    fuelTankInfoField = value;
                    OnPropertyChanged("FuelTankInfo");
                }
            }
        }

        public string NaviMapVersion
        {
            get
            {
                return naviMapVersionField;
            }
            set
            {
                if (naviMapVersionField != null)
                {
                    if (!naviMapVersionField.Equals(value))
                    {
                        naviMapVersionField = value;
                        OnPropertyChanged("NaviMapVersion");
                    }
                }
                else
                {
                    naviMapVersionField = value;
                    OnPropertyChanged("NaviMapVersion");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public CurrentContextTypeVehicle()
        {
            fuelTankInfoField = new CurrentContextTypeVehicleFuelTankInfo();
            batteryInfoField = new CurrentContextTypeVehicleBatteryInfo();
            tvvDataField = new CurrentContextTypeVehicleTvvData();
            transmissionDataField = new CurrentContextTypeVehicleTransmissionData();
            rxSwinListField = new CurrentContextTypeVehicleRxSwinList();
            vehicleOrderField = new VehicleOrderType();
            distanceField = new CurrentContextTypeVehicleDistance();
            electricEngineField = new ObservableCollection<CurrentContextTypeVehicleElectricEngine>();
            engineField = new CurrentContextTypeVehicleEngine();
            prodartField = new CurrentContextTypeVehicleProdart();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
