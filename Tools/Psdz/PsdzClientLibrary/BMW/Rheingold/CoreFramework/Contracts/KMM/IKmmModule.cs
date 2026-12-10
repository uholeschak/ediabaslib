using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts.KMM
{
    [AuthorAPI(SelectableTypeDeclaration = true)]
    public interface IKmmModule
    {
        int KmmClose();

        int KmmGetCostsOfNextPlan();

        int KmmGetDiagnosticData(short diagnosticAddress, ref string szGroupName);

        int KmmGetFirstExpectedAddress(ref short pDiagnosticAddress);

        int KmmGetFirstPossibleAddress(ref short pDiagnosticAddress);

        string KmmGetLastFullRelease();

        int KmmGetNextExpectedAddress(ref short pDiagnosticAddress);

        IList<IKmmPlanElement> KmmGetNextPlan();

        int KmmGetNextPossibleAddress(ref short pDiagnosticAddress);

        int KmmHasTrivialPlan();

        int KmmInit(string pszPath, int nMode, int logLevel, string pszLogfilePath);

        int KmmInvalidateContext();

        int KmmQuery();

        int KmmSetActionContextElement(short nRealDiagAddr, string pszHwNr, string pszHwsNr, string pszZBNr, int swtFlags, uint nAction);

        int KmmSetCurrentConfig(string vehicleType, string buildLevel, string goalLevel, string lackCode, string polsterCode, IList<string> saList);

        void KmmSetFlags(bool bIgnoreIncompleteContext, int nTimeCriteriumEnd, uint ulFilter, int availableFlashWays, bool bedingtesCodieren, int swtLiefermedienFeld, bool etkVerwendungNR);

        int KmmSetFutureConfig(string vehicleType, string buildLevel, string goalLevel, string lackCode, string polsterCode, IList<string> saList);

        string KmmVersion();
    }
}
