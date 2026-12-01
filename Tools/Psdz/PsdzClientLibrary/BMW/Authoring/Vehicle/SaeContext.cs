using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Linq;
using BMW.Rheingold.Diagnostics;

namespace BMW.Authoring.Vehicle
{
    public class SaeContext : ISaeContext, IHideObjectMembers
    {
        public string SaeCodeString { get; private set; }

        public ITextContent SaeCodeTitel { get; private set; }

        public SaeCodeStatus SaeCodeStatus { get; private set; }

        private typeSAEContext saeContextTechnical { get; set; }

        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private PsdzDatabase databaseProvider { get; set; }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public SaeContext(typeSAEContext saeContext, PsdzDatabase databaseProvider)
        {
            this.databaseProvider = databaseProvider;
            if (saeContext != null)
            {
                saeContextTechnical = saeContext;
                SaeCodeString = saeContext.SAECode;
                SaeCodeTitel = new TextContent(saeContext.SAEText, toStringAsPlainText: true);
                SaeCodeStatus = (SaeCodeStatus)(saeContext.SAEStatus ?? (-1));
            }
        }

        public void _Write_SaeCodeStatus(SaeCodeStatus newValue)
        {
            SaeCodeStatus = newValue;
            saeContextTechnical.SAEStatus = (int)newValue;
        }

        public void ReplaceSaeCode(string newValue)
        {
            ICollection<CODEASSIGNMENT> errorCodesForPKode = databaseProvider.GetErrorCodesForPKode(newValue);
            string text = ((errorCodesForPKode == null || !errorCodesForPKode.Any()) ? saeContextTechnical.SAEText.Replace(SaeCodeString, newValue) : VehicleIdent.CreateSaeTitle(newValue, errorCodesForPKode.First().Title));
            saeContextTechnical.SAEText = text;
            saeContextTechnical.SAECode = newValue;
            SaeCodeString = newValue;
            SaeCodeTitel = new TextContent(text, toStringAsPlainText: true);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
