namespace BMW.Rheingold.CoreFramework.OSS
{
    internal interface IMutableIstaPortalParameters : IIstaPortalParameters
    {
        new string TricCentralServer { get; set; }

        new string TricCentralServerCloud { get; set; }
    }
}
