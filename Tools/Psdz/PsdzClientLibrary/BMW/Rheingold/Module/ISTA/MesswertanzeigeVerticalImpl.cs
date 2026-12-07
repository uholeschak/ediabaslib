using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    internal class MesswertanzeigeVerticalImpl : MesswertanzeigeImpl<MesswertanzeigeVerticalModel>
    {
        protected override string KindOfDialog => "Messwertanzeige_V";

        public override int Angle => -90;

        public MesswertanzeigeVerticalImpl(ParameterContainer inParam)
            : base(inParam)
        {
        }
    }
}
