using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class RxSwinData
    {
        public List<string> BDC { get; private set; }

        public List<string> SAS { get; private set; }

        public void Update(IEcuKom ecuKom, int retryCount)
        {
            IEcuJob bdcJob = ecuKom.ApiJob("BDC_G05", "status_lesen", "ARG;RXSWIN", "", retryCount);
            UpdateBDC(bdcJob);
            IEcuJob sasJob = ecuKom.ApiJob("SAS_G05", "status_lesen", "ARG;RXSWIN_INT", "", retryCount);
            UpdateSAS(sasJob);
        }

        private bool AreAllValuesNull(params object[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] != null)
                {
                    return false;
                }
            }
            return true;
        }

        private void UpdateBDC(IEcuJob bdcJob)
        {
            if (bdcJob.IsOkay())
            {
                BDC = new List<string>();
                int num = 1;
                bool flag = false;
                while (!flag)
                {
                    string stringResult = bdcJob.getStringResult(1, $"STAT_RXSWIN_{num++}_TEXT");
                    flag = stringResult == null;
                    if (!flag)
                    {
                        BDC.Add(stringResult);
                    }
                }
            }
            else
            {
                BDC = null;
            }
        }

        private void UpdateSAS(IEcuJob sasJob)
        {
            if (sasJob.IsOkay())
            {
                SAS = new List<string>();
                int num = 1;
                bool flag = false;
                while (!flag)
                {
                    string stringResult = sasJob.getStringResult(1, $"STAT_REGULATION_AREA_{num}_TEXT");
                    int? num2 = sasJob.getintResult(1, $"STAT_REGULATION_NUMBER_{num}_WERT");
                    int? num3 = sasJob.getintResult(1, $"STAT_RXSWIN_VERSION_NUMBER_{num}_WERT");
                    int? num4 = sasJob.getintResult(1, $"STAT_RXSWIN_DATE_YEAR_NUMBER_{num}_WERT");
                    int? num5 = sasJob.getintResult(1, $"STAT_RXSWIN_DATE_MONTH_NUMBER_{num}_WERT");
                    int? num6 = sasJob.getintResult(1, $"STAT_RXSWIN_DATE_DAY_NUMBER_{num}_WERT");
                    flag = AreAllValuesNull(stringResult, num2, num3, num4, num5, num6);
                    if (!flag)
                    {
                        string item = $"{stringResult}{num2} {num3}{num4}{num5}{num6}";
                        SAS.Add(item);
                        num++;
                    }
                }
            }
            else
            {
                SAS = null;
            }
        }
    }
}
