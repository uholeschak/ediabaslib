using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.DatabaseProvider.SmartMaintenance;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts;
public interface IInfoObjectFactory
{
    InfoObject CreateInfoObject(IXepInfoObject xep);
    InfoObject CreateInfoObject(EslDocumentIsta eslDocument, bool addToCache = true);
    InfoObject GetCachedInfoObject(decimal id);
    void ClearTestplan();
    ICollection<InfoObject> GetXepInfoObjectsNews(NewsPeriod period);
    InfoObject GetDocument(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews);
    InfoObject GetDocument(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews, string language);
    ICollection<InfoObject> GetDocuemnts(ICollection<string> controlIds, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver);
    ICollection<InfoObject> GetDocumentByAttributWert(string attributWert, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, bool getHidden);
    ICollection<InfoObject> GetDocumentByDiagObjects(ICollection<XEP_DIAGNOSISOBJECTSEX> diagObjects, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, bool getHidden);
    ICollection<InfoObject> GetIndirectDocument(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, decimal diagObjId, string nodeClassName, string informationsTyp, IFFMDynamicResolver ffmResolver, bool getHidden);
    ICollection<InfoObject> GetIndirectDocument(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, string title, string nodeClassName, string informationsTyp, IFFMDynamicResolver ffmResolver, bool getHidden);
    InfoObject FillInfoObjectsAfterDeserialization(InfoObject source);
    InfoObject GetFaultCodeDocument(decimal faulCodeId, string fortAsHexString, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle);
    void Clear();
}