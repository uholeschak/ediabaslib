using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;

#pragma warning disable CS0253
namespace BMW.Authoring.Vehicle
{
    public class Fault : IFault, IHideObjectMembers, IEquatable<IFault>
    {
        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private PsdzDatabase databaseProvider;

        private readonly BMW.Authoring.Vehicle.Vehicle authoringVehicle;

        private readonly BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle rheingoldVehicle;

        private readonly decimal isarID;

        private FaultType faultType;

        private IDtc dtc;

        private IDtcVirtuell dtcVirtuell;

        private readonly DtcSammel dtcSammel;

        private readonly ECU rheingoldEcu;

        private readonly DTC rheingoldDtc;

        public FaultType FaultType
        {
            get
            {
                return faultType;
            }
            set
            {
                faultType = value;
            }
        }

        public IDtc Dtc
        {
            get
            {
                return dtc;
            }
            private set
            {
                dtc = value;
            }
        }

        public IDtcVirtuell DtcVirtuell
        {
            get
            {
                return dtcVirtuell;
            }
            private set
            {
                dtcVirtuell = value;
            }
        }

        public IDtcSammel DtcSammel => dtcSammel;

        public decimal IsarID => isarID;

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public Fault(PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, ECU ecu, DTC dtc)
        {
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            rheingoldDtc = dtc;
            rheingoldEcu = ecu;
            if (rheingoldDtc != null && rheingoldDtc.Id.HasValue)
            {
                isarID = rheingoldDtc.Id.Value;
            }
            else
            {
                isarID = -1m;
            }
            if (!rheingoldDtc.IsVirtual)
            {
                faultType = FaultType.Dtc;
                this.dtc = new Dtc(databaseProvider, authoringVehicle, rheingoldVehicle, rheingoldEcu, rheingoldDtc, this);
            }
            else if (ecu != null)
            {
                faultType = FaultType.DtcVirtuell;
                dtcVirtuell = new DtcVirtuell(databaseProvider, authoringVehicle, rheingoldVehicle, ecu, dtc);
            }
        }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public Fault(PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, BMW.Rheingold.CoreFramework.DatabaseProvider.Fault fault)
        {
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            if (fault != null && fault.DTC.Id.HasValue)
            {
                isarID = fault.DTC.Id.Value;
            }
            else
            {
                isarID = -1m;
            }
            if (!fault.DTC.IsVirtual)
            {
                faultType = FaultType.Dtc;
                dtc = new Dtc(databaseProvider, authoringVehicle, rheingoldVehicle, fault.ECU, fault.DTC, this);
            }
            else if (fault.ECU != null)
            {
                faultType = FaultType.DtcVirtuell;
                dtcVirtuell = new DtcVirtuell(databaseProvider, authoringVehicle, rheingoldVehicle, fault.ECU, fault.DTC);
            }
        }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public Fault(PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, DTC dtc, List<IDtc> relatedDtcs)
        {
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            if (dtc != null && dtc.Id.HasValue)
            {
                isarID = dtc.Id.Value;
            }
            else
            {
                isarID = -1m;
            }
            faultType = FaultType.DtcSammel;
            dtcSammel = new DtcSammel(databaseProvider, rheingoldVehicle, null, dtc, relatedDtcs);
        }

        internal Fault(IDtcVirtuell dtcVirtual)
        {
            DtcVirtuell = dtcVirtual;
            faultType = FaultType.DtcVirtuell;
        }

        public bool Equals(IFault other)
        {
            if (other == null)
            {
                return false;
            }
            if (this == other)
            {
                return true;
            }
            if (FaultType == other.FaultType)
            {
                switch (FaultType)
                {
                    case FaultType.Dtc:
                        return Dtc.CodeAsString == other.Dtc.CodeAsString;
                    case FaultType.DtcVirtuell:
                        return DtcVirtuell.CodeAsString == other.DtcVirtuell.CodeAsString;
                    case FaultType.DtcSammel:
                        return DtcSammel.CodeAsString == other.DtcSammel.CodeAsString;
                    default:
                        return false;
                }
            }
            return false;
        }

        public override bool Equals(object obj)
        {
            if (obj is IFault other)
            {
                return Equals(other);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (int)isarID;
        }

        public static bool operator ==(BMW.Authoring.Vehicle.Fault left, BMW.Authoring.Vehicle.Fault right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(BMW.Authoring.Vehicle.Fault left, BMW.Authoring.Vehicle.Fault right)
        {
            return !(left == right);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
