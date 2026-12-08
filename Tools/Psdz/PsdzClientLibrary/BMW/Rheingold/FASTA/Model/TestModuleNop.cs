using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    internal class TestModuleNop : FastaProtocoler, ITestModule, IFastaGrouping, IFastaGroupingBase, IFastaServiceProgram, IProtocolTransaction
    {
        public IProtocolBasic ProtocolingInstance => CurrentUsedStep;

        public IModuleStep CurrentUsedStep => new ModuleStepNop();

        public string Source { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Identifier { get; set; }

        public ActionResult Result { get; set; }

        public TestModulResult TechnicalResult { get; set; }

        public string LayoutGroup { get; set; }

        public string TestPlanNodeId { get; set; }

        public bool WithGui { get; set; }

        public CollectiveResultSet CollectiveResult { get; set; }

        public void SetTitle(IList<LocalizedText> testModuleTitleList)
        {
            Log.Debug("TestModuleNop.SetTitle()", "Not operation executed.");
        }

        public IFastaGrouping CreateSubGroup(GroupingType groupingType, IList<LocalizedText> subgroupTitleList)
        {
            switch (groupingType)
            {
                case GroupingType.Testmodul:
                    Log.Debug("TestModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new TestModuleNop();
                case GroupingType.Servicefunktion:
                case GroupingType.Sonstige:
                    Log.Debug("TestModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new Fasta2ServiceNop();
                case GroupingType.Ablaufschritt:
                    return new ModuleStepNop();
                case GroupingType.Unterablauf:
                    Log.Debug("TestModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return new SubModuleNop();
                default:
                    Log.Debug("TestModuleNop.CreateSubGroup()", "Groupingtype '{0}' not supported.", groupingType);
                    return null;
            }
        }

        public void AddSwiAction(string link, string name, string category, bool visible, IList<string> linkedTo)
        {
            Log.Debug("TestModuleNop.AddAwiAction()", "Not operation executed.");
        }
    }
}
