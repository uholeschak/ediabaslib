using System;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public interface IDatabaseInformationObject
    {
        DatabaseProviderTypes DatabaseProviderType { get; }

        DatabaseTypes DatabaseType { get; }

        bool IsAccessible { get; }

        DateTime DatabaseCreationDateTime { get; }

        string Language { get; }

        string VersionString { get; }

        int BuildNumber { get; }

        int MinorVersion { get; }

        int MajorVersion { get; }

        Uri FilePath { get; }
    }
}
