using BMW.Authoring.API.Implementation.Sfa.Models;
using BMW.Authoring.API.Implementation.Sfa.Models.Request;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Authoring.API.Implementation
{
    public interface ISfaService
    {
        ISfaTokenPackageResponse RequestTokenDirect(SfaTokenPackageRequest request);

        ISfaTokenPackageResponse RequestNewestPackageForVehicle(SfaNewestPackageForVehicleRequest request);

        ISfaTokenPackageResponse SfaResponseHandling(SfaTokenPackageResponse response, string source);

        SfaTokenPackageResponse RetrieveSfaResponseFromServer(string requestContentJson, BackendServiceType backendServiceType);

        string SerializeObjectToJson<T>(T request);

        T DeserializeObject<T>(string json);

        void AddMissingTokens(SfaTokenPackageResponse response);
    }
}
