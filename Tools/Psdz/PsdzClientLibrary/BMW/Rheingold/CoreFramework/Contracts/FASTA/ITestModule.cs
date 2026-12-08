using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public interface ITestModule : IFastaGrouping, IFastaGroupingBase, IFastaServiceProgram
    {
        IModuleStep CurrentUsedStep { get; }

        string Source { get; set; }

        string TestPlanNodeId { get; set; }

        bool WithGui { get; set; }

        TestModulResult TechnicalResult { get; set; }

        string LayoutGroup { get; set; }

        void SetTitle(IList<LocalizedText> testModuleTitleList);

        void AddSwiAction(string link, string name, string category, bool visible, IList<string> linkedTo);
    }
}
