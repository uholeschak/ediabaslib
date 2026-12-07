using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    internal class MesswertanzeigeHorizontalImpl : MesswertanzeigeImpl<MesswertanzeigeHorizontalModel>
    {
        protected override string KindOfDialog => "Messwertanzeige_H";

        public MesswertanzeigeHorizontalImpl(ParameterContainer inParam)
            : base(inParam)
        {
        }
    }
}
