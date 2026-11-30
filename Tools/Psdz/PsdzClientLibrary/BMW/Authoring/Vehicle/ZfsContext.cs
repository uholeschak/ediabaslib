using System;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.Authoring.Vehicle
{
    public class ZfsContext : IZfsContext, IHideObjectMembers
    {
        public long STAT_DM_ZEITSTEMPEL { get; }

        public int STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT { get; }

        public ZfsContext(ZFSResult ZFSResult)
        {
            if (ZFSResult != null)
            {
                if (ZFSResult.STAT_DM_ZEITSTEMPEL.HasValue)
                {
                    STAT_DM_ZEITSTEMPEL = (long)ZFSResult.STAT_DM_ZEITSTEMPEL.Value;
                }
                else
                {
                    STAT_DM_ZEITSTEMPEL = -1L;
                }
                if (ZFSResult.STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT.HasValue)
                {
                    STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT = ZFSResult.STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT.Value;
                }
                else
                {
                    STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT = -1;
                }
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
