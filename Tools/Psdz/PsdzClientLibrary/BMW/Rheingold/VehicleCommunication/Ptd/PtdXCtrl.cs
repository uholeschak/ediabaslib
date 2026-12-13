using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BMW.Rheingold.VehicleCommunication.Ptd
{
    [ComImport]
    [Guid("7E9990A5-C793-4B3B-B103-733064FFC1EF")]
    [TypeLibType(2)]
    public class PtdXCtrl : IPtdXCtrl, IPtdXCtrlBase
    {
        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(1)]
        public virtual extern int InitPttDevice();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(2)]
        public virtual extern int DeInitPttDevice();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(3)]
        public virtual extern int GetBMWDriverFirmwareEx();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(4)]
        public virtual extern int GetDeviceName(ref sbyte szDeviceName);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(5)]
        public virtual extern int GetClamp15Voltage();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(6)]
        public virtual extern int GetClamp30Voltage();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(7)]
        public virtual extern int GetDeviceStatusEx(ref uint pulClamp30, ref uint pulClamp15);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(8)]
        public virtual extern int InitPttDeviceRplus();

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(9)]
        public virtual extern int GetPttDeviceEnetCapability(out int pbSupported);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(10)]
        public virtual extern int InitPttDeviceEnetEx(out object pInfo);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(11)]
        public virtual extern int GetPttDeviceEnetAdapterInfo(out object pInfo);

        [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
        [DispId(14)]
        public virtual extern int InitPttDeviceEnet();
    }
}
