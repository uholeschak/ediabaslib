namespace BMW.Rheingold.Measurement.Common
{
    public static class RecordTypeExtension
    {
        public static bool IsViewingRecord(this RecordType recordType)
        {
            if (recordType != RecordType.ViewRecordCompressed)
            {
                return recordType == RecordType.ViewRecordUnCompressed;
            }
            return true;
        }
    }
}
