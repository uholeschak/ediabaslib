using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public interface IUiDiagnosisCode
    {
        void Add(string diagnosisCode, IEnumerable<LocalizedText> dcInstruction);

        void Add(string diagnosisCode, bool teileClearing, string diagnosisCodeSuffix, IEnumerable<string> repairPackages, IEnumerable<LocalizedText> dcInstruction);
    }
}
