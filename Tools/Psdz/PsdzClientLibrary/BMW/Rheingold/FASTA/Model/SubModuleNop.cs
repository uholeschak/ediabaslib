using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    public class SubModuleNop : ISubModule, IFastaGrouping, IFastaGroupingBase, IFastaServiceProgram, IJournalizeManager, IProtocolTransaction
    {
        public ActionResult Result { get; set; }

        public IProtocolBasic ProtocolingInstance => CurrentStep;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Identifier { get; set; }

        public IModuleStep CurrentStep => new ModuleStepNop();

        public CollectiveResultSet CollectiveResult { get; set; }

        public IFastaGrouping CreateSubGroup(GroupingType groupingType, IList<LocalizedText> subgroupTitleList)
        {
            switch (groupingType)
            {
                case GroupingType.Testmodul:
                    Log.Debug("SubModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new TestModuleNop();
                case GroupingType.Servicefunktion:
                case GroupingType.Sonstige:
                    Log.Debug("SubModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new Fasta2ServiceNop();
                case GroupingType.Ablaufschritt:
                    return new ModuleStepNop();
                case GroupingType.Unterablauf:
                    Log.Debug("SubModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new SubModuleNop();
                default:
                    Log.Debug("SubModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return null;
            }
        }

        public void HandOverData()
        {
            Log.Debug("SubModuleNop.HandOverData()", "Not operation executed.");
        }
    }
}
