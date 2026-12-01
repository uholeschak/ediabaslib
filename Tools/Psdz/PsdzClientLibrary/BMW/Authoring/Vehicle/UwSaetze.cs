using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BMW.Authoring.Vehicle
{
    public class UwSaetze : IUwSaetze, IHideObjectMembers
    {
        public List<IUw> UWs { get; private set; }
        public int UW_ANZ { get; private set; }
        public double UW_KM { get; private set; }
        public double UW_ZEIT { get; private set; }
        public DateTime UW_ZEITasDateTime { get; private set; }

        public UwSaetze(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, typeDTCContext dtcContext)
        {
            UWs = new List<IUw>();
            foreach (F_UW item in dtcContext.F_UW)
            {
                UWs.Add(new Uw(item));
            }

            UW_ANZ = UWs.Count;
            UW_KM = (dtcContext.F_UW_KM_SUPREME.HasValue ? dtcContext.F_UW_KM_SUPREME.Value : ((double)(dtcContext.F_UW_KM ?? (-1))));
            UW_ZEIT = (dtcContext.F_UW_ZEIT_SUPREME.HasValue ? dtcContext.F_UW_ZEIT_SUPREME.Value : ((double)(dtcContext.F_UW_ZEIT ?? (-1))));
            UW_ZEITasDateTime = ((UW_ZEIT != -1.0) ? vehicle.VehicleLifeStartDate.AddSeconds(UW_ZEIT).AddMilliseconds(UW_ZEIT % 1.0 * 1000.0) : DateTime.MinValue);
        }

        public bool UW_IsAvailableByNrName(long UW_NR, string UW_NAME)
        {
            foreach (IUw uW in UWs)
            {
                if (uW.UW_NR == UW_NR && (string.IsNullOrEmpty(UW_NAME) || string.Equals(uW.UW_NAME, UW_NAME, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }

            return false;
        }

        public T UW_getWertByNrName<T>(long UW_NR, string UW_NAME)
        {
            foreach (IUw uW in UWs)
            {
                if (uW.UW_NR == UW_NR && (string.IsNullOrEmpty(UW_NAME) || string.Equals(uW.UW_NAME, UW_NAME, StringComparison.OrdinalIgnoreCase)))
                {
                    return uW.UW_WERT_getAs<T>();
                }
            }

            Type typeFromHandle = typeof(T);
            if (new List<Type>
            {
                typeof(short),
                typeof(int),
                typeof(long),
                typeof(double)
            }.Contains(typeFromHandle))
            {
                return (T)Convert.ChangeType(-1, typeof(T));
            }

            _ = typeFromHandle == typeof(byte[]);
            return default;
        }

        public T UW_getWertByName<T>(string UW_NAME_Regelement)
        {
            Regex regex = new Regex("^" + UW_NAME_Regelement + "$");
            foreach (IUw uW in UWs)
            {
                if (regex.Match(uW.UW_NAME).Success)
                {
                    return uW.UW_WERT_getAs<T>();
                }
            }

            Type typeFromHandle = typeof(T);
            if (new List<Type>
            {
                typeof(short),
                typeof(int),
                typeof(long),
                typeof(double)
            }.Contains(typeFromHandle))
            {
                return (T)Convert.ChangeType(-1, typeof(T));
            }

            _ = typeFromHandle == typeof(byte[]);
            return default;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}