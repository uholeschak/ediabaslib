using MathNet.Numerics;

namespace BMW.Authoring.API.Math
{
    public class MathFunctions : IMathFunctions
    {
        public double[] MirrorAngleRawAmplitudeFit(double[] mirrorAngles, double[] rawAmplitudes)
        {
            return Fit.Polynomial(mirrorAngles, rawAmplitudes, 2);
        }
    }
}
