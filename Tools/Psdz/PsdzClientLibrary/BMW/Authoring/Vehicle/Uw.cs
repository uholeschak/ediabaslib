using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BMW.Authoring.Vehicle
{
    public class Uw : IUw, IHideObjectMembers
    {
        private readonly object UW_WERT;
        private readonly object UW_RAW;
        private readonly byte[] UW_DATA;
        public string UW_EINH { get; private set; }
        public long UW_NR { get; private set; }
        public string UW_NAME { get; private set; }
        public UwTyp UW_TYP { get; private set; }
        public string UW_TEXT { get; private set; }

        public Uw(F_UW uw)
        {
            if (uw != null && uw.F_UW_NR.HasValue)
            {
                UW_EINH = uw.F_UW_EINH;
                UW_NR = uw.F_UW_NR.Value;
                UW_NAME = uw.F_UW_NAME;
                UW_TYP = ConvertUwTyp(uw.F_UW_TYP);
                UW_TEXT = uw.F_UW_TEXT;
                UW_WERT = uw.F_UW_WERT;
                UW_RAW = uw.F_UW_RAW;
                UW_DATA = uw.F_UW_DATA;
            }
            else
            {
                UW_EINH = string.Empty;
                UW_NR = -1L;
                UW_NAME = "";
                UW_TYP = UwTyp.NONE;
                UW_TEXT = string.Empty;
                UW_WERT = "-1";
                UW_RAW = null;
                UW_DATA = null;
            }
        }

        public T UW_WERT_getAs<T>()
        {
            try
            {
                Type typeFromHandle = typeof(T);
                if (new List<Type>
                {
                    typeof(decimal),
                    typeof(short),
                    typeof(ushort),
                    typeof(int),
                    typeof(uint),
                    typeof(long),
                    typeof(ulong),
                    typeof(double),
                    typeof(string),
                    typeof(byte[])
                }.Contains(typeFromHandle))
                {
                    return (T)Convert.ChangeType(PrepareValueForConversion(typeof(T)), typeof(T), CultureInfo.InvariantCulture);
                }

                return default;
            }
            catch (Exception arg)
            {
                Log.Error(Log.CurrentMethod(), $"Error while converting: '{UW_WERT}' to type: '{typeof(T)}'. {arg}");
                return default;
            }
        }

        private object PrepareValueForConversion(Type type)
        {
            if (type == typeof(byte[]))
            {
                if (UW_TYP != UwTyp.DATA)
                {
                    return null;
                }

                return UW_DATA;
            }

            if (type == typeof(int) || type == typeof(uint) || type == typeof(long) || type == typeof(ulong) || type == typeof(double))
            {
                if (UW_TYP == UwTyp.Discrete)
                {
                    return UW_RAW;
                }

                if (UW_EINH == "HEX")
                {
                    return ulong.Parse(UW_WERT.ToString().Replace("0x", string.Empty), NumberStyles.HexNumber);
                }

                return UW_WERT;
            }

            if (type == typeof(string))
            {
                switch (UW_TYP)
                {
                    case UwTyp.DATA:
                        return string.Join(" ", UW_DATA.Select((byte x) => x.ToString("X2")));
                    case UwTyp.Discrete:
                        return UW_RAW;
                    case UwTyp.TEXT:
                        return UW_TEXT;
                    default:
                        return UW_WERT;
                }
            }

            if (UW_EINH == "HEX" && type != typeof(string))
            {
                return ulong.Parse(UW_WERT.ToString().Replace("0x", string.Empty), NumberStyles.HexNumber);
            }

            return UW_WERT;
        }

        private UwTyp ConvertUwTyp(UwType uwType)
        {
            switch (uwType)
            {
                case UwType.NONE:
                    return UwTyp.NONE;
                case UwType.DATA:
                    return UwTyp.DATA;
                case UwType.Discrete:
                    return UwTyp.Discrete;
                case UwType.LP:
                    return UwTyp.LP;
                case UwType.TEXT:
                    return UwTyp.TEXT;
                case UwType.WMU:
                    return UwTyp.WMU;
                case UwType.UNKNOWN:
                    return UwTyp.UNKNOWN;
                default:
                    return UwTyp.UNKNOWN;
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}