using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.ISTA.CoreFramework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PsdzClient;

namespace BMW.Rheingold.CoreFramework
{
    public class SuspicionLinkCounter : ISuspicionLinkCounter
    {
        private readonly IstaModuleBase module;

        private readonly Vehicle vehicle;

        private readonly IFFMDynamicResolver ffmresolver;

        public SuspicionLinkCounter(IstaModuleBase module, Vehicle vehicle, IFFMDynamicResolver ffmresolver)
        {
            this.module = module;
            this.vehicle = vehicle;
            this.ffmresolver = ffmresolver;
        }

        public void GetSuspicionLinkCounts(string[] diagnosticObjectNames, out int[] selectedSuspicionLinksCount, out int[] validSuspicionLinksCount, out int[] allSuspicionLinksCount)
        {
            selectedSuspicionLinksCount = new int[0];
            validSuspicionLinksCount = new int[0];
            allSuspicionLinksCount = new int[0];
            try
            {
                //[-] IDatabaseProvider instance = DatabaseProviderFactory.Instance;
                //[+] PsdzDatabase instance = ClientContext.GetDatabase(vehicle);
                PsdzDatabase instance = ClientContext.GetDatabase(vehicle);
                if (diagnosticObjectNames == null)
                {
                    return;
                }
                selectedSuspicionLinksCount = new int[diagnosticObjectNames.Length];
                validSuspicionLinksCount = new int[diagnosticObjectNames.Length];
                allSuspicionLinksCount = new int[diagnosticObjectNames.Length];
                int num = 0;
                foreach (string text in diagnosticObjectNames)
                {
                    //[-] ICollection<XEP_DIAGNOSISOBJECTSEX> diagObjectsByName = instance.GetDiagObjectsByName(text, vehicle, ffmresolver, getHidden: true);
                    //[+] ICollection<XEP_DIAGNOSISOBJECTSEX> diagObjectsByName = XepConverter.Convert(instance.GetDiagObjectsByName(text, vehicle, ffmresolver, getHidden: true));
                    ICollection<XEP_DIAGNOSISOBJECTSEX> diagObjectsByName = XepConverter.Convert(instance.GetDiagObjectsByName(text, vehicle, ffmresolver, getHidden: true));
                    if (diagObjectsByName.Count > 0)
                    {
                        ISPELocator[] incomingLinks = module.__DiagnosticObject(diagObjectsByName.First().Id).GetIncomingLinks();
                        allSuspicionLinksCount[num] = ((incomingLinks != null) ? incomingLinks.Length : 0);
                        int num2 = 0;
                        int num3 = 0;
                        if (incomingLinks != null)
                        {
                            ISPELocator[] array = incomingLinks;
                            foreach (ISPELocator iSPELocator in array)
                            {
                                decimal num4 = Convert.ToDecimal(iSPELocator.Id);
                                //[-] if (instance.EvaluateXepRulesById(num4, vehicle, ffmresolver))
                                //[+] if (instance.EvaluateXepRulesById(num4.ToString(CultureInfo.InvariantCulture), vehicle, ffmresolver))
                                if (instance.EvaluateXepRulesById(num4.ToString(CultureInfo.InvariantCulture), vehicle, ffmresolver))
                                {
                                    num2++;
                                }
                                IFaultCodeLocator faultCode = module.GetFaultCode(iSPELocator.Id);
                                if (faultCode != null && module.GetVehicleContext().IsSet(faultCode))
                                {
                                    num3++;
                                    continue;
                                }
                                faultCode = module.GetVirtualFaultCode(iSPELocator.Id);
                                if (faultCode != null && module.GetVehicleContext().IsSet(faultCode))
                                {
                                    num3++;
                                    continue;
                                }
                                XEP_COMBINEDFAULTS xepCombinedFaultById = instance.GetXepCombinedFaultById(num4, vehicle, ffmresolver);
                                if (xepCombinedFaultById == null)
                                {
                                    continue;
                                }
                                foreach (DTC combinedFault in vehicle.CombinedFaults)
                                {
                                    decimal? id = combinedFault.Id;
                                    decimal iD = xepCombinedFaultById.ID;
                                    if ((id.GetValueOrDefault() == iD) & id.HasValue)
                                    {
                                        num3++;
                                    }
                                }
                            }
                        }
                        validSuspicionLinksCount[num] = num2;
                        selectedSuspicionLinksCount[num] = num3;
                        num++;
                    }
                    else
                    {
                        Log.Warning("SuspicionLinkCounter.GetSuspicionLinkCounts()", "Did not found valid diag object for sysname: {0}", text);
                        num++;
                    }
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("SuspicionLinkCounter.GetSuspicionLinkCounts()", exception);
            }
        }
    }
}
