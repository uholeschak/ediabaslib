using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;

public class vehicleBasicVehicleVehicleType
{
    private string seriesDevtField;

    private string seriesDevtDiffField;

    private string seriesField;

    private string modelField;

    private string powerTransmField;

    private string countryField;

    private string bodyTypeField;

    private string steeringField;

    private string doorCountField;

    private string chargingField;

    private string cubicCapacityField;

    private string powerField;

    private string hybridField;

    private string transmissionTypeField;

    private vehicleBasicVehicleVehicleTypeEngineType engineTypeField;

    private string brandField;

    private string modelCodeField;

    private string internalModelCodeField;

    private string entryDateField;

    private string dropDateField;

    public string seriesDevt
    {
        get
        {
            return seriesDevtField;
        }
        set
        {
            seriesDevtField = value;
        }
    }

    public string seriesDevtDiff
    {
        get
        {
            return seriesDevtDiffField;
        }
        set
        {
            seriesDevtDiffField = value;
        }
    }

    public string series
    {
        get
        {
            return seriesField;
        }
        set
        {
            seriesField = value;
        }
    }

    public string model
    {
        get
        {
            return modelField;
        }
        set
        {
            modelField = value;
        }
    }

    public string powerTransm
    {
        get
        {
            return powerTransmField;
        }
        set
        {
            powerTransmField = value;
        }
    }

    public string country
    {
        get
        {
            return countryField;
        }
        set
        {
            countryField = value;
        }
    }

    public string bodyType
    {
        get
        {
            return bodyTypeField;
        }
        set
        {
            bodyTypeField = value;
        }
    }

    public string steering
    {
        get
        {
            return steeringField;
        }
        set
        {
            steeringField = value;
        }
    }

    public string doorCount
    {
        get
        {
            return doorCountField;
        }
        set
        {
            doorCountField = value;
        }
    }

    public string charging
    {
        get
        {
            return chargingField;
        }
        set
        {
            chargingField = value;
        }
    }

    public string cubicCapacity
    {
        get
        {
            return cubicCapacityField;
        }
        set
        {
            cubicCapacityField = value;
        }
    }

    public string power
    {
        get
        {
            return powerField;
        }
        set
        {
            powerField = value;
        }
    }

    public string hybrid
    {
        get
        {
            return hybridField;
        }
        set
        {
            hybridField = value;
        }
    }

    public string transmissionType
    {
        get
        {
            return transmissionTypeField;
        }
        set
        {
            transmissionTypeField = value;
        }
    }

    public vehicleBasicVehicleVehicleTypeEngineType engineType
    {
        get
        {
            return engineTypeField;
        }
        set
        {
            engineTypeField = value;
        }
    }

    public string brand
    {
        get
        {
            return brandField;
        }
        set
        {
            brandField = value;
        }
    }

    [XmlAttribute]
    public string modelCode
    {
        get
        {
            return modelCodeField;
        }
        set
        {
            modelCodeField = value;
        }
    }

    [XmlAttribute]
    public string internalModelCode
    {
        get
        {
            return internalModelCodeField;
        }
        set
        {
            internalModelCodeField = value;
        }
    }

    public string entryDate
    {
        get
        {
            return entryDateField;
        }
        set
        {
            entryDateField = value;
        }
    }

    public string dropDate
    {
        get
        {
            return dropDateField;
        }
        set
        {
            dropDateField = value;
        }
    }

    public vehicleBasicVehicleVehicleType()
    {
        engineTypeField = new vehicleBasicVehicleVehicleTypeEngineType();
    }
}
