namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    public enum typeTransferState
    {
        SuccessfullyDone,
        Failed,
        Ongoing,
        OngoingButWithErrors,
        NotStarted,
        Queued,
        Unknown,
        FBM_OK,
        FBM_NOK,
        FBM_Processing,
        FBM_NO_FILENAME_PROVIDED
    }
}
