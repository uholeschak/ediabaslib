using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BMW.Rheingold.VehicleCommunication.Ptd
{
    [ComImport]
    [Guid("B5EF9FBA-BD93-4BDB-A980-047B6397ECEA")]
    [InterfaceType(2)]
    [TypeLibType(4096)]
    public interface IPtdXCtrlBase
    {
        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(1)]
        int InitPttDevice();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(2)]
        int DeInitPttDevice();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(3)]
        int GetBMWDriverFirmwareEx();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(4)]
        int GetDeviceName(ref sbyte szDeviceName);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(5)]
        int GetClamp15Voltage();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(6)]
        int GetClamp30Voltage();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(7)]
        int GetDeviceStatusEx(ref uint pulClamp30, ref uint pulClamp15);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(8)]
        int InitPttDeviceRplus();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(9)]
        int GetPttDeviceEnetCapability(out int pbSupported);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(10)]
        int InitPttDeviceEnetEx(out object pInfo);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(11)]
        int GetPttDeviceEnetAdapterInfo(out object pInfo);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(14)]
        int InitPttDeviceEnet();
    }
}
