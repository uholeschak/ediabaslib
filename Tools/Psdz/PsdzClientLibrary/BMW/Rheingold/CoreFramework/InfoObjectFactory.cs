using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.DatabaseProvider.SmartMaintenance;
using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using PsdzClient;

#pragma warning disable CS0649
namespace BMW.Rheingold.CoreFramework
{
    public class InfoObjectFactory : IInfoObjectFactory
    {
        [PreserveSource(Hint = "Removed", Placeholder = true)]
        private static readonly PlaceholderType FactoryInstance;

        [PreserveSource(Hint = "IDatabaseProvider", Placeholder = true)]
        private readonly PsdzDatabase database;

        private readonly Dictionary<decimal, InfoObject> infoObjects = new Dictionary<decimal, InfoObject>();

        [PreserveSource(Hint = "Removed", Placeholder = true)]
        public static PlaceholderType Instance => FactoryInstance;

        [PreserveSource(Hint = "IDatabaseProvider", SignatureModified = true)]
        public InfoObjectFactory(PsdzDatabase db)
        {
            database = db;
        }

        public ICollection<InfoObject> GetXepInfoObjectsNews(NewsPeriod period)
        {
            //[-] ICollection<IXepInfoObject> xepInfoObjectsNews = database.GetXepInfoObjectsNews(period);
            //[+] ICollection<IXepInfoObject> xepInfoObjectsNews = new List<IXepInfoObject>();
            ICollection<IXepInfoObject> xepInfoObjectsNews = new List<IXepInfoObject>();
            ICollection <InfoObject> collection = new Collection<InfoObject>();
            ResetDocumentTransformationForCachedInfoObjects();
            foreach (IXepInfoObject item in xepInfoObjectsNews)
            {
                collection.Add(CachedDocument(item));
            }
            return collection;
        }

        public InfoObject GetDocument(Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews, string language)
        {
            ConfigSettings.CurrentUICulture = language;
            return DoGetDocument(vehicle, ffmDynamicResolver, controlIdXepInfoobjects, isRgNews, loadContent: true);
        }

        public InfoObject GetDocument(Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews)
        {
            return GetDocument(vehicle, ffmDynamicResolver, controlIdXepInfoobjects, isRgNews, ConfigSettings.CurrentUICulture);
        }

        public ICollection<InfoObject> GetDocumentByDiagObjects(ICollection<XEP_DIAGNOSISOBJECTSEX> diagObjects, Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, bool getHidden)
        {
            ICollection<InfoObject> collection = new Collection<InfoObject>();
            //[-] ICollection<IXepInfoObject> documentsByDiagObjects = database.GetDocumentsByDiagObjects(diagObjects, vehicle, ffmDynamicResolver, getHidden);
            //[+] ICollection<IXepInfoObject> documentsByDiagObjects = new List<IXepInfoObject>();
            ICollection<IXepInfoObject> documentsByDiagObjects = new List<IXepInfoObject>();
            int num = 1;
            foreach (IXepInfoObject item in documentsByDiagObjects)
            {
                if (string.Equals(item.InfoType, "SSP"))
                {
                    InfoObject infoObject = CreateInfoObject(item);
                    infoObject.Index = num++;
                    collection.AddIfNotContains(infoObject);
                }
                else
                {
                    collection.Add(CeateInfoObjectWithContent(item, vehicle, ffmDynamicResolver));
                }
            }
            return collection;
        }

        public ICollection<InfoObject> GetDocuemnts(ICollection<string> controlIds, Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver)
        {
            List<InfoObject> list = new List<InfoObject>();
            foreach (string controlId in controlIds)
            {
                if (string.IsNullOrEmpty(controlId))
                {
                    Log.Error("DocumentLoader.FindInfoObjects()", "Control ID of document is empty.");
                    continue;
                }
                InfoObject document = GetDocument(vehicle, ffmDynamicResolver, controlId.Trim(), isRgNews: false);
                if (document != null)
                {
                    list.Add(document);
                }
            }
            return list;
        }

        public ICollection<InfoObject> GetDocumentByAttributWert(string attributWert, Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, bool getHidden)
        {
            ICollection<InfoObject> collection = new Collection<InfoObject>();
            //[-] foreach (IXepInfoObject item in database.GetDocumentByAttributWert(attributWert, vehicle, ffmDynamicResolver, getHidden))
            //[-] {
            //[-] collection.Add(CeateInfoObjectWithContent(item, vehicle, ffmDynamicResolver));
            //[-] }
            return collection;
        }

        [PreserveSource(Hint = "No change", SignatureModified = true)]
        public ICollection<InfoObject> GetIndirectDocument(Vehicle vehicle, decimal diagObjId, string nodeClassName, string informationsTyp, IFFMDynamicResolver ffmResolver, bool getHidden)
        {
            Log.Info("InfoObjectFactory.GetIndirectDocument()", "Called with diagObjId {0}, node class name {1},information typ {2}, getHidden{0} ", diagObjId, nodeClassName, informationsTyp, getHidden);
            //[-] ICollection<IXepInfoObject> indirectDocument = database.GetIndirectDocument(vehicle, diagObjId, nodeClassName, informationsTyp, ffmResolver, getHidden);
            //[+] ICollection<IXepInfoObject> indirectDocument = new List<IXepInfoObject>();
            ICollection<IXepInfoObject> indirectDocument = new List<IXepInfoObject>();
            ICollection <InfoObject> collection = new Collection<InfoObject>();
            foreach (IXepInfoObject item in indirectDocument)
            {
                Log.Info("InfoObjectFactory.GetIndirectDocument()", "Document {0} found.", item.Id);
                InfoObject indirectDocumentFilter = GetIndirectDocumentFilter(item, vehicle, ffmResolver);
                if (indirectDocumentFilter != null)
                {
                    Log.Info("InfoObjectFactory.GetIndirectDocument()", "Document {0} added.", item.Id);
                    collection.Add(indirectDocumentFilter);
                }
            }
            return collection;
        }

        [PreserveSource(Hint = "No change", SignatureModified = true)]
        public ICollection<InfoObject> GetIndirectDocument(Vehicle vehicle, string title, string nodeClassName, string informationsTyp, IFFMDynamicResolver ffmResolver, bool getHidden)
        {
            Log.Info("InfoObjectFactory.GetIndirectDocument()", "Called with Title {0}, node class name {1},information typ {2}, getHidden{3} ", title, nodeClassName, informationsTyp, getHidden);
            //[-] ICollection<IXepInfoObject> indirectDocument = database.GetIndirectDocument(vehicle, title, nodeClassName, informationsTyp, ffmResolver, getHidden);
            //[+] ICollection<IXepInfoObject> indirectDocument = new List<IXepInfoObject>();
            ICollection<IXepInfoObject> indirectDocument = new List<IXepInfoObject>();
            ICollection<InfoObject> collection = new Collection<InfoObject>();
            foreach (IXepInfoObject item in indirectDocument)
            {
                Log.Info("InfoObjectFactory.GetIndirectDocument()", "Document {0} found.", item.Id);
                InfoObject indirectDocumentFilter = GetIndirectDocumentFilter(item, vehicle, ffmResolver);
                if (indirectDocumentFilter != null)
                {
                    Log.Info("InfoObjectFactory.GetIndirectDocument()", "Document {0} added.", item.Id);
                    collection.Add(indirectDocumentFilter);
                }
            }
            return collection;
        }

        public InfoObject CreateInfoObject(IXepInfoObject xep)
        {
            return CachedDocument(xep);
        }

        public InfoObject CreateInfoObject(EslDocumentIsta eslDocument, bool addToCache = true)
        {
            if (addToCache)
            {
                return CachedDocument(eslDocument);
            }
            return new InfoObject(eslDocument);
        }

        private void ResetDocumentTransformationForCachedInfoObjects()
        {
            foreach (KeyValuePair<decimal, InfoObject> infoObject in infoObjects)
            {
                if (infoObject.Value != null)
                {
                    infoObject.Value.ResetDocumentTransformation();
                }
            }
        }

        public InfoObject GetCachedInfoObject(decimal id)
        {
            if (!infoObjects.ContainsKey(id))
            {
                return null;
            }
            return infoObjects[id];
        }

        public InfoObject FillInfoObjectsAfterDeserialization(InfoObject infoObj)
        {
            InfoObject infoObject;
            if (infoObjects.ContainsKey(infoObj.Id))
            {
                infoObject = infoObjects[infoObj.Id];
            }
            else
            {
                infoObject = new InfoObject(database.GetInfoObjectById(infoObj.Id));
                infoObjects.Add(infoObject.Id, infoObject);
            }
            return infoObject;
        }

        public InfoObject GetFaultCodeDocument(decimal faulCodeId, string fortAsHexString, Vehicle vehicle)
        {
            InfoObject result;
            if (database == null || database.DatabaseAccessType == DatabaseType.None)
            {
                result = null;
            }
            else
            {
                try
                {
                    //[-] RG_ECUFAULT_DOCIDS rgEcuFaultDocIdsByFaultCodeId = database.GetRgEcuFaultDocIdsByFaultCodeId(faulCodeId, vehicle, null);
                    //[+] RG_ECUFAULT_DOCIDS rgEcuFaultDocIdsByFaultCodeId = new RG_ECUFAULT_DOCIDS();
                    RG_ECUFAULT_DOCIDS rgEcuFaultDocIdsByFaultCodeId = new RG_ECUFAULT_DOCIDS();
                    XepInfoObject xep = new XepInfoObject();
                    InfoObject infoObject = new InfoObject(xep);
                    if (rgEcuFaultDocIdsByFaultCodeId != null)
                    {
                        //[-] XepInfoObject xepInfoObject = database.GetInfoObjectById(rgEcuFaultDocIdsByFaultCodeId.InfoObjectId.Value, vehicle, null, getHidden: true) as XepInfoObject;
                        //[+] XepInfoObject xepInfoObject = new XepInfoObject();
                        XepInfoObject xepInfoObject = new XepInfoObject();
                        //[-] IInfoObjectContent infoObjectContent = database.GetInfoObjectContent(xepInfoObject, vehicle, null);
                        //[+] IInfoObjectContent infoObjectContent = new InfoObjectContent();
                        IInfoObjectContent infoObjectContent = new InfoObjectContent();
                        if (infoObjectContent == null)
                        {
                            CreateDummyDocument(faulCodeId, fortAsHexString, xep, infoObject);
                        }
                        else
                        {
                            xepInfoObject.DocumentType = "FKB-FKB-XML-1";
                            xepInfoObject.InfoType = "FKB";
                            xepInfoObject.Title_engb = $"FKB_{fortAsHexString}";
                            xepInfoObject.ControlId = faulCodeId;
                            infoObject = new InfoObject(xepInfoObject);
                            infoObject.Content.Doc = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?>" + infoObjectContent.Doc;
                            //[-] infoObject.Content.StyleSheet = database.GetStyleSheet("FKB-FKB-XML-1");
                            infoObject.DoDocumentTransformation();
                        }
                    }
                    else
                    {
                        CreateDummyDocument(faulCodeId, fortAsHexString, xep, infoObject);
                    }
                    result = infoObject;
                }
                catch (Exception ex)
                {
                    result = null;
                    Log.Error("InfoObjectFactory.GetFaultCodeDocument()", "Failed to get document for ID {0}, fault {1}. {2}", faulCodeId, fortAsHexString, ex);
                }
            }
            return result;
        }

        private static void CreateDummyDocument(decimal faulCodeId, string fortAsHexString, XepInfoObject xep, InfoObject tmp)
        {
            tmp.Content.Doc = new FormatedData("#014", fortAsHexString).Localize();
            xep.DocumentType = "NONE";
            xep.ControlId = faulCodeId;
            xep.Title_engb = fortAsHexString;
            xep.InfoType = "FKB";
            tmp.DoDocumentTransformation();
        }

        public void Clear()
        {
            infoObjects.Clear();
        }

        public void ClearTestplan()
        {
        }

        private void CopyContent(InfoObject infoObj, IInfoObjectContent content)
        {
            infoObj.Content.Doc = content.Doc;
            infoObj.Content.BinaryDocument = content.BinaryDocument;
            infoObj.Content.ListLinks = content.ListLinks;
            infoObj.Content.ListSvgLinks = content.ListSvgLinks;
            infoObj.Content.ListGraphics = content.ListGraphics;
            infoObj.Content.ListIncludes = content.ListIncludes;
        }

        private InfoObject CeateInfoObjectWithContent(IXepInfoObject xep, Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver)
        {
            try
            {
                InfoObject infoObject = CachedDocument(xep);
                //[-] IInfoObjectContent infoObjectContent = database.GetInfoObjectContent(xep, vehicle, ffmDynamicResolver);
                //[+] IInfoObjectContent infoObjectContent = new InfoObjectContent();
                IInfoObjectContent infoObjectContent = new InfoObjectContent();
                if (infoObjectContent == null)
                {
                    return null;
                }
                CopyContent(infoObject, infoObjectContent);
                return infoObject;
            }
            catch (InfoObjectPdfNoContentException ex)
            {
                return CreateErrorObject(ex);
            }
        }

        private InfoObject CreateErrorObject(Exception ex)
        {
            InfoObjectPdfNoContentException ex2 = ex as InfoObjectPdfNoContentException;
            InfoObjectInvalidException ex3 = ex as InfoObjectInvalidException;
            InfoObject infoObject;
            if (ex2 != null)
            {
                IXepInfoObject xep = ex2.Xep;
                infoObject = CachedDocument(xep);
                infoObject.Content.Doc = "Content missing in database";
            }
            else if (ex3 != null)
            {
                IXepInfoObject xep = ex3.Xep;
                if (xep is XepInfoObject xepInfoObject)
                {
                    xepInfoObject.DocumentType = "NONE";
                    xepInfoObject.Title_dede = "Keine weiterführenden Dokumente";
                    xepInfoObject.Title_engb = "No resolveable documents found for given vehicle context.";
                }
                infoObject = CachedDocument(xep);
                infoObject.Content.Doc = "<!DOCTYPE html><HTML><HEAD><meta http-equiv=\"Content-Type\" content=\"text/html; charset = UTF-8\"></HEAD><BODY>" + WebUtility.HtmlEncode(FormatedData.Localize("#NoResolvableInfoObjectsContent", "ISTAGui", false)) + "</BODY></HTML>";
            }
            else if (ex is InfoObjectWrongControlIdException)
            {
                XepInfoObject xepInfoObject2 = new XepInfoObject();
                xepInfoObject2.DocumentType = "FB-FB-XML-1";
                xepInfoObject2.Id = -1002m;
                infoObject = CachedDocument(xepInfoObject2);
                infoObject.Content.Doc = "Unable to convert control id to decimal. No document can be provided.";
            }
            else
            {
                infoObject = null;
            }
            return infoObject;
        }

        private InfoObject DoGetDocument(Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews, bool loadContent)
        {
            try
            {
                //[-] IXepInfoObject document = database.GetDocument(vehicle, ffmDynamicResolver, controlIdXepInfoobjects, isRgNews);
                //[+] IXepInfoObject document = new XepInfoObject();
                IXepInfoObject document = new XepInfoObject();
                if (document == null)
                {
                    return null;
                }
                if (loadContent && document.DocumentType != null)
                {
                    return CeateInfoObjectWithContent(document, vehicle, ffmDynamicResolver);
                }
                return CreateInfoObject(document);
            }
            catch (InfoObjectInvalidException ex)
            {
                return CreateErrorObject(ex);
            }
            catch (InfoObjectWrongControlIdException ex2)
            {
                Log.Error("InfoObjectFactory.DoGetDocument()", "Unable to convert control id \"{0}\" to decimal", controlIdXepInfoobjects);
                return CreateErrorObject(ex2);
            }
        }

        private InfoObject GetIndirectDocumentFilter(IXepInfoObject infoObject, Vehicle vehicle, IFFMDynamicResolver ffmResolver)
        {
            InfoObject infoObject2 = null;
            //[-] IInfoObjectContent infoObjectContent = database.GetInfoObjectContent(infoObject, vehicle, ffmResolver);
            //[+] IInfoObjectContent infoObjectContent = new InfoObjectContent();
            IInfoObjectContent infoObjectContent = new InfoObjectContent();
            if (infoObjectContent == null || infoObjectContent.Doc == null)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(infoObjectContent.Doc) || string.Compare(infoObject.DocumentType, "NONE", StringComparison.OrdinalIgnoreCase) != 0)
            {
                infoObject2 = CachedDocument(infoObject);
                CopyContent(infoObject2, infoObjectContent);
            }
            return infoObject2;
        }

        private InfoObject CachedDocument(IXepInfoObject xep)
        {
            if (infoObjects.ContainsKey(xep.Id))
            {
                infoObjects[xep.Id].XepInfoObject = xep;
            }
            else
            {
                infoObjects.Add(xep.Id, new InfoObject(xep));
            }
            return infoObjects[xep.Id];
        }

        private InfoObject CachedDocument(EslDocumentIsta eslDocument)
        {
            if (infoObjects.ContainsKey(eslDocument.OID))
            {
                infoObjects[eslDocument.OID].EslDocument = eslDocument;
            }
            else
            {
                infoObjects.Add(eslDocument.OID, new InfoObject(eslDocument));
            }
            return infoObjects[eslDocument.OID];
        }
    }
}
