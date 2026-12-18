using PsdzClient;
using System;

namespace System.Web.Services
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    [Flags]
    public enum WsiProfiles
    {
        None = 0,
        BasicProfile1_1 = 1
    }
}
