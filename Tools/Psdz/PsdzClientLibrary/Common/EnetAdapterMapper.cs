using System;
using System.Text;
using BmwFileReader.Common;

public static class EnetAdapterMapper
{
    public static EnetAdapterInformation Map(byte[] bytes)
    {
        if (bytes == null)
        {
            throw new ArgumentNullException("bytes");
        }
        if (bytes.Length < 307)
        {
            throw new ArgumentException("Byte array must contain at least 307 bytes.");
        }
        return new EnetAdapterInformation
        {
            AdapterUniqueID = ReadAsciiString(bytes, 0, 128),
            AdapterName = ReadAsciiString(bytes, 128, 64),
            Status = BitConverter.ToUInt32(bytes, 192),
            MAC_Address = Copy(bytes, 196, 6),
            IPV6_Address = Copy(bytes, 202, 16),
            IPV4_Address = Copy(bytes, 218, 4),
            EthernetPinConfig = BitConverter.ToUInt32(bytes, 222),
            MAC_Address_String = ReadAsciiString(bytes, 226, 18),
            IPV6_Address_String = ReadAsciiString(bytes, 244, 46),
            IPV4_Address_String = ReadAsciiString(bytes, 290, 16),
            BmwPinning = (bytes[306] != 0)
        };
    }

    private static byte[] Copy(byte[] source, int start, int length)
    {
        byte[] array = new byte[length];
        Array.Copy(source, start, array, 0, length);
        return array;
    }

    private static string ReadAsciiString(byte[] source, int start, int length)
    {
        byte[] array = Copy(source, start, length);
        int num = Array.IndexOf(array, (byte)0);
        if (num >= 0)
        {
            return Encoding.ASCII.GetString(array, 0, num);
        }
        return Encoding.ASCII.GetString(array);
    }
}
