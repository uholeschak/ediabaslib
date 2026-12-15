namespace BMW.Rheingold.CoreFramework.OSS
{
    public interface IIstaPortalParameters
    {
        string TricCentralServer { get; }

        string AprilUrl { get; }

        string DataServer { get; }

        string LogisticBaseVersion { get; }

        string Language { get; }

        string Portal { get; }

        bool IsIcsConfig { get; }

        string SessionId { get; }

        string Environment { get; }

        string EnvironmentUrl { get; }

        string Certificate { get; }

        string UserId { get; }

        string OrganizationId { get; }

        string JWT { get; }

        string ISTAEdgeUrl { get; }

        string SERMIUrl { get; }

        string ECUValidationUrl { get; }

        string Sec4Diag { get; }

        string AprilUrlCloud { get; }

        string EnvironmentUrlCloud { get; }

        string TricCentralServerCloud { get; }
    }
}
