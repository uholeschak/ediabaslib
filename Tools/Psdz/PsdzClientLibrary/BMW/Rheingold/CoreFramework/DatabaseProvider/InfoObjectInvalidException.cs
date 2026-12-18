using System;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class InfoObjectInvalidException : Exception
    {
        public IXepInfoObject Xep { get; private set; }

        public InfoObjectInvalidException(IXepInfoObject xep)
        {
            Xep = xep;
        }
    }
}
