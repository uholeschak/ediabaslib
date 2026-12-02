using System;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    public class IStufe : IIStufe, IHideObjectMembers
    {
        private readonly string _HO = "";

        private readonly int _HOasYYMMIII = -1;

        private readonly string _Werk = "";

        private readonly int _WerkasYYMMIII = -1;

        private readonly string _Backup = "";

        private readonly int _BackupasYYMMIII = -1;

        public string IStufeHO => _HO;

        public string IStufeWerk => _Werk;

        public IStufe(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            _HO = vehicle.ILevel;
            string hO = _HO;
            if (hO != null && hO.Length >= 14)
            {
                int.TryParse(_HO.Substring(5, 2) + _HO.Substring(8, 2) + _HO.Substring(11, 3), out _HOasYYMMIII);
            }
            _Werk = vehicle.ILevelWerk;
            string werk = _Werk;
            if (werk != null && werk.Length >= 14)
            {
                int.TryParse(_Werk.Substring(5, 2) + _Werk.Substring(8, 2) + _Werk.Substring(11, 3), out _WerkasYYMMIII);
            }
            _Backup = vehicle.ILevelBackup;
            string backup = _Backup;
            if (backup != null && backup.Length >= 14)
            {
                int.TryParse(_Backup.Substring(5, 2) + _Backup.Substring(8, 2) + _Backup.Substring(11, 3), out _BackupasYYMMIII);
            }
        }

        public bool IStufeHO_Equals(int YYMMIII, params int[] YYMMIII_)
        {
            List<int> list = new List<int>();
            list.Add(YYMMIII);
            list.AddRange(YYMMIII_);
            return IStufeHO_Equals(list.ToArray());
        }

        public bool IStufeHO_Equals(int[] YYMMIII)
        {
            foreach (int num in YYMMIII)
            {
                if (_HOasYYMMIII == num)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IStufeHO_GreaterThan(int YYMMIII)
        {
            if (_HOasYYMMIII > YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeHO_GreaterThanOrEqual(int YYMMIII)
        {
            if (_HOasYYMMIII >= YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeHO_LowerThan(int YYMMIII)
        {
            if (_HOasYYMMIII < YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeHO_LowerThanOrEqual(int YYMMIII)
        {
            if (_HOasYYMMIII <= YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeWerk_Equals(int YYMMIII, params int[] YYMMIII_)
        {
            List<int> list = new List<int>();
            list.Add(YYMMIII);
            list.AddRange(YYMMIII_);
            return IStufeWerk_Equals(list.ToArray());
        }

        public bool IStufeWerk_Equals(int[] YYMMIII)
        {
            foreach (int num in YYMMIII)
            {
                if (_WerkasYYMMIII == num)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IStufeWerk_GreaterThan(int YYMMIII)
        {
            if (_WerkasYYMMIII > YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeWerk_LowerThan(int YYMMIII)
        {
            if (_WerkasYYMMIII < YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeWerk_GreaterThanOrEqual(int YYMMIII)
        {
            if (_WerkasYYMMIII >= YYMMIII)
            {
                return true;
            }
            return false;
        }

        public bool IStufeWerk_LowerThanOrEqual(int YYMMIII)
        {
            if (_WerkasYYMMIII <= YYMMIII)
            {
                return true;
            }
            return false;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
