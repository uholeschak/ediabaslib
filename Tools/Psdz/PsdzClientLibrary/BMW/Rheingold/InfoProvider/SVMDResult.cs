using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider
{
    public class SVMDResult<T>
    {
        public RequestState State { get; }

        public T Result { get; }

        public SVMDResult(RequestState state, T result)
            : this(state)
        {
            Result = result;
        }

        public SVMDResult(RequestState state)
        {
            State = state;
        }
    }
}
