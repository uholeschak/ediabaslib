using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    public class ModuleStepNop : Fasta2ServiceNop, IModuleStep, IProtocolBasic, IProtocolBasicBase, IFastaGroupingBase, IFastaGrouping
    {
        public new bool HasFeedback { get; set; }

        public override bool AddMeasuringAction(DateTime start, DateTime end, ActionResult result, string measuredVariable, string actualValue, string actualValueUnit, string desiredValue, string desiredValueUnit, string adaption, string signalName, string deviceIdentification, IList<string> lang)
        {
            Log.Debug("ModuleStepNop.CheckProtocolTime()", "Not operation executed.");
            return false;
        }

        public new IFastaGrouping CreateSubGroup(GroupingType groupingType, IList<LocalizedText> subgroupTitleList)
        {
            switch (groupingType)
            {
                case GroupingType.Testmodul:
                    Log.Debug("ModuleStepNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new TestModuleNop();
                case GroupingType.Servicefunktion:
                case GroupingType.Sonstige:
                    return new TestModuleNop();
                case GroupingType.Ablaufschritt:
                    return new ModuleStepNop();
                case GroupingType.Unterablauf:
                    Log.Debug("ModuleStepNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new SubModuleNop();
                default:
                    Log.Debug("ModuleStepNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return null;
            }
        }
    }
}
