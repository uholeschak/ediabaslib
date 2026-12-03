using BMW.ISPI.TRIC.ISTA.Contracts.Models.BatteryDemandService;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BMW.Authoring.Vehicle
{
    public class CCMList : ICCMList, IHideObjectMembers
    {
        private readonly List<ICCM> listOfCcms = new List<ICCM>();

        public bool IsAvailable { get; private set; }

        public int Count => listOfCcms.Count;

        public ICCM this[long code] => listOfCcms.FirstOrDefault((ICCM c) => c.Code == code);

        public ICCM this[int index]
        {
            get
            {
                if (listOfCcms.Count > index)
                {
                    return listOfCcms[index];
                }
                return null;
            }
        }

        [PreserveSource(Hint = "No change", SignatureModified = true)]
        public CCMList(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFaultList faultList)
        {
            //[-] IsAvailable = SessionInfoAccessor.SessionInfo.IsCcmReadoutDone;
            //[+] IsAvailable = ClientContext.GetClientContext(vehicle)?.SessionInfo?.IsCcmReadoutDone == true;
            IsAvailable = ClientContext.GetClientContext(vehicle)?.SessionInfo?.IsCcmReadoutDone == true;
            foreach (CheckControlMessage checkControlMessage in vehicle.CheckControlMessages)
            {
                listOfCcms.Add(new CCM(checkControlMessage, faultList.FilterByIsarIds(checkControlMessage.SourceDtcIds)));
            }
        }

        [PreserveSource(Hint = "No change", SignatureModified = true)]
        private CCMList(List<ICCM> listOfCcms)
        {
            IsAvailable = true;
            this.listOfCcms = listOfCcms;
        }

        public IEnumerator<ICCM> GetEnumerator()
        {
            return listOfCcms.GetEnumerator();
        }

        public ICCM CCM_GetByCode(long code)
        {
            return listOfCcms.FirstOrDefault((ICCM c) => c.Code == code);
        }

        public bool CCM_IsSet(long code)
        {
            return listOfCcms.Any((ICCM c) => c.Code == code);
        }

        public ICCMList FilterByKm(double km, double plus, double minus, bool ohneKMberücksichtigen)
        {
            List<ICCM> list = new List<ICCM>();
            foreach (ICCM listOfCcm in listOfCcms)
            {
                if (listOfCcm.Mileage >= km - minus && listOfCcm.Mileage <= km + plus)
                {
                    list.Add(listOfCcm);
                }
                else if (ohneKMberücksichtigen && (listOfCcm.Mileage == -1.0 || listOfCcm.Mileage == 0.0))
                {
                    list.Add(listOfCcm);
                }
            }
            return new CCMList(list);
        }

        public ICCMList FilterByKm(double km, double plus, double minus)
        {
            return FilterByKm(km, plus, minus, ohneKMberücksichtigen: false);
        }

        public ICCMList FilterByKm(double km, double plusMinus)
        {
            return FilterByKm(km, plusMinus, plusMinus, ohneKMberücksichtigen: false);
        }

        public ICCMList FilterByKm(double km)
        {
            return FilterByKm(km, 0.0, 0.0, ohneKMberücksichtigen: false);
        }

        public ICCMList FilterByZeit(double zeit, double plus, double minus, bool ohneZeitberücksichtigen)
        {
            List<ICCM> list = new List<ICCM>();
            foreach (ICCM listOfCcm in listOfCcms)
            {
                if (listOfCcm.Timestamp >= zeit - minus && listOfCcm.Timestamp <= zeit + plus)
                {
                    list.Add(listOfCcm);
                }
                else if (ohneZeitberücksichtigen && listOfCcm.Timestamp == -1.0)
                {
                    list.Add(listOfCcm);
                }
            }
            return new CCMList(list);
        }

        public ICCMList FilterByZeit(double zeit, double plus, double minus)
        {
            return FilterByZeit(zeit, plus, minus, ohneZeitberücksichtigen: false);
        }

        public ICCMList FilterByZeit(double zeit, double plusMinus)
        {
            return FilterByZeit(zeit, plusMinus, plusMinus, ohneZeitberücksichtigen: false);
        }

        public ICCMList FilterByZeit(double zeit)
        {
            return FilterByZeit(zeit, 0.0, 0.0, ohneZeitberücksichtigen: false);
        }

        public ICCMList FilterByCode(long code, double plus, double minus)
        {
            List<ICCM> list = new List<ICCM>();
            foreach (ICCM listOfCcm in listOfCcms)
            {
                if ((double)listOfCcm.Code >= (double)code - minus && (double)listOfCcm.Code <= (double)code + plus)
                {
                    list.Add(listOfCcm);
                }
            }
            return new CCMList(list);
        }

        public ICCMList FilterByCode(long code, double plusMinus)
        {
            return FilterByCode(code, plusMinus, plusMinus);
        }

        public ICCMList FilterByCode(long code)
        {
            return FilterByCode(code, 0.0, 0.0);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
