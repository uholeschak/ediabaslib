using BMW.Authoring.Vehicle.Enums;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BMW.Authoring.Vehicle
{
    public class EcuList : IEcuList, IHideObjectMembers
    {
        private readonly List<IEcu> ecus = new List<IEcu>();

        public int Count => ecus.Count;

        public IEnumerator<IEcu> GetEnumerator()
        {
            return ecus.GetEnumerator();
        }

        public EcuList(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            foreach (ECU item in vehicle.ECU)
            {
                ecus.Add(new Ecu(item));
            }
        }

        public bool Variante_IsSet(string Variante, params string[] Variante_)
        {
            List<string> list = new List<string> { Variante };
            list.AddRange(Variante_);
            return Variante_IsSet(list.ToArray());
        }

        public bool Variante_IsSet(string[] Variante)
        {
            foreach (string variante in Variante)
            {
                if (ecus.Any((IEcu ecu) => string.Equals(ecu.Variante, variante, StringComparison.InvariantCultureIgnoreCase)))
                {
                    return true;
                }
            }
            return false;
        }

        public bool Gruppe_IsSet(string Gruppe, params string[] Gruppe_)
        {
            List<string> list = new List<string> { Gruppe };
            list.AddRange(Gruppe_);
            return Gruppe_IsSet(list.ToArray());
        }

        public bool Gruppe_IsSet(string[] Gruppe)
        {
            foreach (string gruppe in Gruppe)
            {
                if (ecus.Any((IEcu ecu) => string.Equals(ecu.Gruppe, gruppe, StringComparison.InvariantCultureIgnoreCase)))
                {
                    return true;
                }
            }
            return false;
        }

        public bool Adresse_IsSet(long Adresse, params long[] Adresse_)
        {
            List<long> list = new List<long> { Adresse };
            list.AddRange(Adresse_);
            return Adresse_IsSet(list.ToArray());
        }

        public bool Adresse_IsSet(long[] Adresse)
        {
            foreach (long adresse in Adresse)
            {
                if (ecus.Any((IEcu ecu) => object.Equals(ecu.Adresse, adresse)))
                {
                    return true;
                }
            }
            return false;
        }

        public IEcu Ecu_GetByGruppe(string Gruppe)
        {
            return ecus.FirstOrDefault((IEcu ecu) => string.Equals(ecu.Gruppe, Gruppe, StringComparison.InvariantCultureIgnoreCase));
        }

        public IEcu Ecu_GetByAdresse(long Adresse)
        {
            return ecus.FirstOrDefault((IEcu ecu) => object.Equals(ecu.Adresse, Adresse));
        }

        public IEcu Ecu_GetByVariante(string Variante, params string[] Variante_)
        {
            return Ecu_GetByVariante(Variante_.Append(Variante).ToArray());
        }

        public IEcu Ecu_GetByVariante(string[] Variante)
        {
            return ecus.FirstOrDefault((IEcu ecu) => Variante.Any((string v) => string.Equals(ecu.Variante, v, StringComparison.InvariantCultureIgnoreCase)));
        }

        public bool Generation_IsSet(EcuGeneration Generation)
        {
            foreach (IEcu ecu in ecus)
            {
                if (ecu.Generation == Generation)
                {
                    return true;
                }
            }
            return false;
        }

        public IList<IEcu> Ecu_GetByGeneration(EcuGeneration Generation)
        {
            List<IEcu> list = new List<IEcu>();
            foreach (IEcu ecu in ecus)
            {
                if (ecu.Generation == Generation)
                {
                    list.Add(ecu);
                }
            }
            return list;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
