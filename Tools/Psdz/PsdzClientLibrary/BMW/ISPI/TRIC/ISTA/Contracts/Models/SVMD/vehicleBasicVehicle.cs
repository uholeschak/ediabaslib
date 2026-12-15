using System.Collections.Generic;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD
{
    public class vehicleBasicVehicle
    {
        private vehicleBasicVehicleVehicleType vehicleTypeField;

        private vehicleBasicVehiclePlant plantField;

        private string packingNotificationDateField;

        private string prodDateField;

        private string f2DateField;

        private vehicleBasicVehicleDistributionData distributionDataField;

        private List<vehicleBasicVehicleSerialNumber> serialNumbersField;

        private vehicleBasicVehicleEquipment equipmentField;

        private vehicleBasicVehicleMarketspecSalesdesc marketspecSalesdescField;

        private string vinLongField;

        private string vinShortField;

        private string vinWorldField;

        private string vinTypeField;

        private string vinConstField;

        private string vinCheckField;

        private string vinYearField;

        private string prodTypeField;

        private string upgradeFlagField;

        private string cancelledFlagField;

        public vehicleBasicVehicleVehicleType vehicleType
        {
            get
            {
                return vehicleTypeField;
            }
            set
            {
                vehicleTypeField = value;
            }
        }

        public vehicleBasicVehiclePlant plant
        {
            get
            {
                return plantField;
            }
            set
            {
                plantField = value;
            }
        }

        public string packingNotificationDate
        {
            get
            {
                return packingNotificationDateField;
            }
            set
            {
                packingNotificationDateField = value;
            }
        }

        public string prodDate
        {
            get
            {
                return prodDateField;
            }
            set
            {
                prodDateField = value;
            }
        }

        public string F2Date
        {
            get
            {
                return f2DateField;
            }
            set
            {
                f2DateField = value;
            }
        }

        public vehicleBasicVehicleDistributionData distributionData
        {
            get
            {
                return distributionDataField;
            }
            set
            {
                distributionDataField = value;
            }
        }

        [XmlArrayItem("serialNumber", IsNullable = false)]
        public List<vehicleBasicVehicleSerialNumber> serialNumbers
        {
            get
            {
                return serialNumbersField;
            }
            set
            {
                serialNumbersField = value;
            }
        }

        public vehicleBasicVehicleEquipment equipment
        {
            get
            {
                return equipmentField;
            }
            set
            {
                equipmentField = value;
            }
        }

        public vehicleBasicVehicleMarketspecSalesdesc marketspecSalesdesc
        {
            get
            {
                return marketspecSalesdescField;
            }
            set
            {
                marketspecSalesdescField = value;
            }
        }

        [XmlAttribute]
        public string vinLong
        {
            get
            {
                return vinLongField;
            }
            set
            {
                vinLongField = value;
            }
        }

        [XmlAttribute]
        public string vinShort
        {
            get
            {
                return vinShortField;
            }
            set
            {
                vinShortField = value;
            }
        }

        public string vinWorld
        {
            get
            {
                return vinWorldField;
            }
            set
            {
                vinWorldField = value;
            }
        }

        [XmlAttribute]
        public string vinType
        {
            get
            {
                return vinTypeField;
            }
            set
            {
                vinTypeField = value;
            }
        }

        public string vinConst
        {
            get
            {
                return vinConstField;
            }
            set
            {
                vinConstField = value;
            }
        }

        public string vinCheck
        {
            get
            {
                return vinCheckField;
            }
            set
            {
                vinCheckField = value;
            }
        }

        public string vinYear
        {
            get
            {
                return vinYearField;
            }
            set
            {
                vinYearField = value;
            }
        }

        public string prodType
        {
            get
            {
                return prodTypeField;
            }
            set
            {
                prodTypeField = value;
            }
        }

        public string upgradeFlag
        {
            get
            {
                return upgradeFlagField;
            }
            set
            {
                upgradeFlagField = value;
            }
        }

        public string cancelledFlag
        {
            get
            {
                return cancelledFlagField;
            }
            set
            {
                cancelledFlagField = value;
            }
        }

        public vehicleBasicVehicle()
        {
            marketspecSalesdescField = new vehicleBasicVehicleMarketspecSalesdesc();
            equipmentField = new vehicleBasicVehicleEquipment();
            serialNumbersField = new List<vehicleBasicVehicleSerialNumber>();
            distributionDataField = new vehicleBasicVehicleDistributionData();
            plantField = new vehicleBasicVehiclePlant();
            vehicleTypeField = new vehicleBasicVehicleVehicleType();
        }
    }
}
