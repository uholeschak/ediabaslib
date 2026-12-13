namespace BmwFileReader.Common;

public class EnetAdapterInformation
{
    public string AdapterUniqueID { get; set; }

    public string AdapterName { get; set; }

    public uint Status { get; set; }

    public byte[] MAC_Address { get; set; }

    public byte[] IPV6_Address { get; set; }

    public byte[] IPV4_Address { get; set; }

    public uint EthernetPinConfig { get; set; }

    public string MAC_Address_String { get; set; }

    public string IPV6_Address_String { get; set; }

    public string IPV4_Address_String { get; set; }

    public bool BmwPinning { get; set; }
}
