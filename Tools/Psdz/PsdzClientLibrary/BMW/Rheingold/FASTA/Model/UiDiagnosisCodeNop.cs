using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    public class UiDiagnosisCodeNop : IUiDiagnosisCode
    {
        public void Add(string diagnosisCode, IEnumerable<LocalizedText> dcInstruction)
        {
            Log.Info("UiDiagnosisCodeNop.Add", "No operation is excecuted.");
        }

        public void Add(string diagnosisCode, bool teileClearing, string diagnosisCodeSuffix, IEnumerable<string> repairPackages, IEnumerable<LocalizedText> dcInstruction)
        {
            Log.Info("UiDiagnosisCodeNop.Add", "No operation is excecuted.");
        }
    }
}
