using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;

namespace BMW.Rheingold.InfoProvider
{
    public class SVMDResponse<T>
    {
        public T Data { get; }

        public SvmdError Error { get; }

        public bool HasError => Error != null;

        public SVMDResponse(T data)
        {
            Data = data;
        }

        public SVMDResponse(SvmdError error)
        {
            Error = error;
        }
    }
}
