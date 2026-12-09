using System;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface ISdpPatchBomContent
    {
        string SwiDataVersion { get; set; }

        IDictionary<string, Version> MainSeriesILevels { get; }
    }
}
