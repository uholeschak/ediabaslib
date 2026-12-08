using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    public class ProgramingActionNop : IProgramingAction, IProtocolTransaction
    {
        public string ActionAdded { get; set; }

        public string ActionType { get; set; }

        public string Comment { get; set; }

        public DateTime End { get; set; }

        public string IsarId { get; set; }

        public string ProgrammingResult { get; set; }

        public string Protocol { get; set; }

        public string Reason { get; set; }

        public ActionResult Result { get; set; }

        public DateTime Start { get; set; }

        public IList<LocalizedText> Text { get; set; }

        public bool Visible { get; set; }

        public void Fill(ITherapyPlanAction action, TherapyPlanItemCategory category, IList<SecureFeatureData> targetSecureFeatures = null, IList<SecureFeatureData> currentSecureFeatures = null, IEnumerable<EnablingCodeData> enablingCodes = null)
        {
            Log.Debug("ProgrammingActionNop.Fill()", "Not operation executed.");
        }

        public void AddEcuData(IEcuProgrammingInfo ecuProgInfo)
        {
            Log.Debug("ProgramingActionNop.AddEcuData()", "Not operation executed.");
        }

        public void AddSwiAction(string link, string name, string category, bool visible, IList<string> linkedTo)
        {
            Log.Debug("ProgramingActionNop.AddSwiAction()", "Not operation executed.");
        }
    }
}
