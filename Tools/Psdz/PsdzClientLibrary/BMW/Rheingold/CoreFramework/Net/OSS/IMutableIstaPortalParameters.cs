using BMW.Rheingold.CoreFramework.OSS;

namespace BMW.Rheingold.CoreFramework.Net.OSS
{
    internal interface IMutableIstaPortalParameters : IIstaPortalParameters
    {
        new string TricCentralServer { get; set; }

        new string TricCentralServerCloud { get; set; }
    }
}
