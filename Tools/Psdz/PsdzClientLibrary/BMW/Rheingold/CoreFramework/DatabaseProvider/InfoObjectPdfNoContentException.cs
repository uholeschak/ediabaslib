using System;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class InfoObjectPdfNoContentException : Exception
    {
        public IXepInfoObject Xep { get; private set; }

        public InfoObjectPdfNoContentException(IXepInfoObject xep)
        {
            Xep = xep;
        }
    }
}
