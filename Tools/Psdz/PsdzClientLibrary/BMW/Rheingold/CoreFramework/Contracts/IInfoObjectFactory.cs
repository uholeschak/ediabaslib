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

    InfoObject GetDocument(DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews);

    InfoObject GetDocument(DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, string controlIdXepInfoobjects, bool isRgNews, string language);

    ICollection<InfoObject> GetDocuemnts(ICollection<string> controlIds, DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver);

    ICollection<InfoObject> GetDocumentByAttributWert(string attributWert, DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, bool getHidden);

    ICollection<InfoObject> GetDocumentByDiagObjects(ICollection<XEP_DIAGNOSISOBJECTSEX> diagObjects, DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmDynamicResolver, bool getHidden);

    ICollection<InfoObject> GetIndirectDocument(DatabaseProvider.Vehicle vehicle, decimal diagObjId, string nodeClassName, string informationsTyp, IFFMDynamicResolver ffmResolver, bool getHidden);

    ICollection<InfoObject> GetIndirectDocument(DatabaseProvider.Vehicle vehicle, string title, string nodeClassName, string informationsTyp, IFFMDynamicResolver ffmResolver, bool getHidden);

    InfoObject FillInfoObjectsAfterDeserialization(InfoObject source);

    InfoObject GetFaultCodeDocument(decimal faulCodeId, string fortAsHexString, DatabaseProvider.Vehicle vehicle);

    void Clear();
}
