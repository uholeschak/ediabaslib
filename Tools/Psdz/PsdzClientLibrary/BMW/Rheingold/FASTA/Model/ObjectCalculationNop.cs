using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;

namespace BMW.Rheingold.FASTA.Model
{
    public class ObjectCalculationNop : IObjectCalculation
    {
        public ObjectCalculationObjectType ObjectType { get; set; }

        public string ObjectId => string.Empty;

        public void Initialize(ObjectCalculationObjectType objectType)
        {
            Log.Debug("ObjectCalculationNop.Initialize()", "Not operation executed.");
        }
    }
}
