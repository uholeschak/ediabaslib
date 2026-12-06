using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Rheingold.Module.ISTA
{
    public class Qualität : ISTAModule
    {
        public Qualität(ParameterContainer InParameter)
        {
            if (InParameter != null)
            {
                _globalModuleInParameter = InParameter;
            }

            __handleInParameter();
        }

        public virtual void Prepare()
        {
        }

        public virtual void Reset()
        {
        }

        public virtual void Rückfall_Verzweigung_Selektiert(string F_SELEKT_ORT_NR_HEX, string F_SELEKT_ORT_TEXT, string F_SELEKT_VORHANDEN_TEXT, int F_SELEKT_HFK)
        {
            int num = 0;
            Logger.WriteInformation("Rückfall_Verzweigung_Selektiertcalled");
            ITextLocator parameter = __Text("68916385163");
            ParameterContainer parameterContainer = new ParameterContainer();
            ParameterContainer outParam = new ParameterContainer();
            ParameterContainer parameterContainer2 = new ParameterContainer();
            parameterContainer.setParameter("Display", true);
            parameterContainer.setParameter("__Anfang", __Text("68916208523", new __TextParameter[4] { new __TextParameter("Fehlerkode_Hex", F_SELEKT_ORT_NR_HEX), new __TextParameter("Fehlerkode_Text", F_SELEKT_ORT_TEXT), new __TextParameter("Fehlerart_Vorhanden_Text", F_SELEKT_VORHANDEN_TEXT), new __TextParameter("Fehlerkode_HFK", F_SELEKT_HFK) }));
            parameterContainer.setParameter("_1er_Button", __Text("68916369803"));
            parameterContainer.setParameter("_1er_Diagnosekode", parameter);
            Factory.CreateServiceDialog(this, "Rückfall_Verzweigung_Selektiert", "51937067403", _globalTabModuleISTA, 33961, parameterContainer, parameterContainer2).Invoke("Maximal_6_Diagnosekodes", parameterContainer, outParam, parameterContainer2);
            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }
    }
}