using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    public class TransactionMetaData : INotifyPropertyChanged, ICloneable, IMetaData
    {
        private string vIN17Field;

        private string distributionPartnerNumberField;

        private string outletNumberField;

        private string dealerNumberField;

        private ObservableCollection<TransferType> transferListField;

        private typeTransferUnit programmingDataField;

        private typeTransferUnit transactionField;

        private typeTransferUnit fASTAField;

        private typeTransferUnit oBFCMFeld;

        private typeTransferUnit eCUKomField;

        private typeTransferUnit mIBKomField;

        private DateTime startDateField;

        private DateTime endDateField;

        private typeBasicFeatures basicFeaturesField;

        private string computerNameField;

        private string userNameField;

        private string vIN17_OEMField;

        private string istaCaseIdField;

        private DateTime? dateOfFastaReadField;

        private decimal? distanceOfFastaReadField;

        private string workStateField;

        private string vehicleCommunicationField;

        private string schemaRefField;

        private string schemaVersionField;

        private originType originField;

        private TransferStateType transferStateField;

        private bool transferStateFieldSpecified;

        private static XmlSerializer serializer;

        public string VIN17
        {
            get
            {
                return vIN17Field;
            }
            set
            {
                if (vIN17Field != null)
                {
                    if (!vIN17Field.Equals(value))
                    {
                        vIN17Field = value;
                        OnPropertyChanged("VIN17");
                    }
                }
                else
                {
                    vIN17Field = value;
                    OnPropertyChanged("VIN17");
                }
            }
        }

        public string distributionPartnerNumber
        {
            get
            {
                return distributionPartnerNumberField;
            }
            set
            {
                if (distributionPartnerNumberField != null)
                {
                    if (!distributionPartnerNumberField.Equals(value))
                    {
                        distributionPartnerNumberField = value;
                        OnPropertyChanged("distributionPartnerNumber");
                    }
                }
                else
                {
                    distributionPartnerNumberField = value;
                    OnPropertyChanged("distributionPartnerNumber");
                }
            }
        }

        public string outletNumber
        {
            get
            {
                return outletNumberField;
            }
            set
            {
                if (outletNumberField != null)
                {
                    if (!outletNumberField.Equals(value))
                    {
                        outletNumberField = value;
                        OnPropertyChanged("outletNumber");
                    }
                }
                else
                {
                    outletNumberField = value;
                    OnPropertyChanged("outletNumber");
                }
            }
        }

        public string DealerNumber
        {
            get
            {
                return dealerNumberField;
            }
            set
            {
                if (dealerNumberField != null)
                {
                    if (!dealerNumberField.Equals(value))
                    {
                        dealerNumberField = value;
                        OnPropertyChanged("DealerNumber");
                    }
                }
                else
                {
                    dealerNumberField = value;
                    OnPropertyChanged("DealerNumber");
                }
            }
        }

        public ObservableCollection<TransferType> TransferList
        {
            get
            {
                if (transferListField == null)
                {
                    transferListField = new ObservableCollection<TransferType>();
                }
                return transferListField;
            }
            set
            {
                if (transferListField != null)
                {
                    if (!transferListField.Equals(value))
                    {
                        transferListField = value;
                        OnPropertyChanged("TransferList");
                    }
                }
                else
                {
                    transferListField = value;
                    OnPropertyChanged("TransferList");
                }
            }
        }

        public TransferType OperationReport { get; set; }

        public typeTransferUnit ProgrammingData
        {
            get
            {
                return programmingDataField;
            }
            set
            {
                if (programmingDataField != null)
                {
                    if (!programmingDataField.Equals(value))
                    {
                        programmingDataField = value;
                        OnPropertyChanged("ProgrammingData");
                    }
                }
                else
                {
                    programmingDataField = value;
                    OnPropertyChanged("ProgrammingData");
                }
            }
        }

        public typeTransferUnit Transaction
        {
            get
            {
                return transactionField;
            }
            set
            {
                if (transactionField != null)
                {
                    if (!transactionField.Equals(value))
                    {
                        transactionField = value;
                        OnPropertyChanged("Transaction");
                    }
                }
                else
                {
                    transactionField = value;
                    OnPropertyChanged("Transaction");
                }
            }
        }

        public typeTransferUnit FASTA
        {
            get
            {
                return fASTAField;
            }
            set
            {
                if (fASTAField != null)
                {
                    if (!fASTAField.Equals(value))
                    {
                        fASTAField = value;
                        OnPropertyChanged("FASTA");
                    }
                }
                else
                {
                    fASTAField = value;
                    OnPropertyChanged("FASTA");
                }
            }
        }

        public typeTransferUnit OBFCM
        {
            get
            {
                return oBFCMFeld;
            }
            set
            {
                if (oBFCMFeld != null && !oBFCMFeld.Equals(value))
                {
                    oBFCMFeld = value;
                    OnPropertyChanged("OBFCM");
                }
                else
                {
                    oBFCMFeld = value;
                    OnPropertyChanged("OBFCM");
                }
            }
        }

        public typeTransferUnit ECUKom
        {
            get
            {
                return eCUKomField;
            }
            set
            {
                if (eCUKomField != null)
                {
                    if (!eCUKomField.Equals(value))
                    {
                        eCUKomField = value;
                        OnPropertyChanged("ECUKom");
                    }
                }
                else
                {
                    eCUKomField = value;
                    OnPropertyChanged("ECUKom");
                }
            }
        }

        public typeTransferUnit MIBKom
        {
            get
            {
                return mIBKomField;
            }
            set
            {
                if (mIBKomField != null)
                {
                    if (!mIBKomField.Equals(value))
                    {
                        mIBKomField = value;
                        OnPropertyChanged("MIBKom");
                    }
                }
                else
                {
                    mIBKomField = value;
                    OnPropertyChanged("MIBKom");
                }
            }
        }

        public DateTime StartDate
        {
            get
            {
                return startDateField;
            }
            set
            {
                if (!startDateField.Equals(value))
                {
                    startDateField = value;
                    OnPropertyChanged("StartDate");
                }
            }
        }

        public DateTime EndDate
        {
            get
            {
                return endDateField;
            }
            set
            {
                if (!endDateField.Equals(value))
                {
                    endDateField = value;
                    OnPropertyChanged("EndDate");
                }
            }
        }

        public typeBasicFeatures BasicFeatures
        {
            get
            {
                return basicFeaturesField;
            }
            set
            {
                if (basicFeaturesField != null)
                {
                    if (!basicFeaturesField.Equals(value))
                    {
                        basicFeaturesField = value;
                        OnPropertyChanged("BasicFeatures");
                    }
                }
                else
                {
                    basicFeaturesField = value;
                    OnPropertyChanged("BasicFeatures");
                }
            }
        }

        public string ComputerName
        {
            get
            {
                return computerNameField;
            }
            set
            {
                if (computerNameField != null)
                {
                    if (!computerNameField.Equals(value))
                    {
                        computerNameField = value;
                        OnPropertyChanged("ComputerName");
                    }
                }
                else
                {
                    computerNameField = value;
                    OnPropertyChanged("ComputerName");
                }
            }
        }

        public string UserName
        {
            get
            {
                return userNameField;
            }
            set
            {
                if (userNameField != null)
                {
                    if (!userNameField.Equals(value))
                    {
                        userNameField = value;
                        OnPropertyChanged("UserName");
                    }
                }
                else
                {
                    userNameField = value;
                    OnPropertyChanged("UserName");
                }
            }
        }

        public string VIN17_OEM
        {
            get
            {
                return vIN17_OEMField;
            }
            set
            {
                if (vIN17_OEMField != null)
                {
                    if (!vIN17_OEMField.Equals(value))
                    {
                        vIN17_OEMField = value;
                        OnPropertyChanged("VIN17_OEM");
                    }
                }
                else
                {
                    vIN17_OEMField = value;
                    OnPropertyChanged("VIN17_OEM");
                }
            }
        }

        public string IstaCaseId
        {
            get
            {
                return istaCaseIdField;
            }
            set
            {
                if (istaCaseIdField != null)
                {
                    if (!istaCaseIdField.Equals(value))
                    {
                        istaCaseIdField = value;
                        OnPropertyChanged("IstaCaseId");
                    }
                }
                else
                {
                    istaCaseIdField = value;
                    OnPropertyChanged("IstaCaseId");
                }
            }
        }

        public DateTime? DateOfFastaRead
        {
            get
            {
                return dateOfFastaReadField;
            }
            set
            {
                if (dateOfFastaReadField.HasValue)
                {
                    if (!dateOfFastaReadField.Equals(value))
                    {
                        dateOfFastaReadField = value;
                        OnPropertyChanged("DateOfFastaRead");
                    }
                }
                else
                {
                    dateOfFastaReadField = value;
                    OnPropertyChanged("DateOfFastaRead");
                }
            }
        }

        public decimal? DistanceOfFastaRead
        {
            get
            {
                return distanceOfFastaReadField;
            }
            set
            {
                if (distanceOfFastaReadField.HasValue)
                {
                    if (!distanceOfFastaReadField.Equals(value))
                    {
                        distanceOfFastaReadField = value;
                        OnPropertyChanged("DistanceOfFastaRead");
                    }
                }
                else
                {
                    distanceOfFastaReadField = value;
                    OnPropertyChanged("DistanceOfFastaRead");
                }
            }
        }

        public string WorkState
        {
            get
            {
                return workStateField;
            }
            set
            {
                if (workStateField != null)
                {
                    if (!workStateField.Equals(value))
                    {
                        workStateField = value;
                        OnPropertyChanged("WorkState");
                    }
                }
                else
                {
                    workStateField = value;
                    OnPropertyChanged("WorkState");
                }
            }
        }

        public string VehicleCommunication
        {
            get
            {
                return vehicleCommunicationField;
            }
            set
            {
                if (vehicleCommunicationField != null)
                {
                    if (!vehicleCommunicationField.Equals(value))
                    {
                        vehicleCommunicationField = value;
                        OnPropertyChanged("VehicleCommunication");
                    }
                }
                else
                {
                    vehicleCommunicationField = value;
                    OnPropertyChanged("VehicleCommunication");
                }
            }
        }

        public string schemaRef
        {
            get
            {
                return schemaRefField;
            }
            set
            {
                if (schemaRefField != null)
                {
                    if (!schemaRefField.Equals(value))
                    {
                        schemaRefField = value;
                        OnPropertyChanged("schemaRef");
                    }
                }
                else
                {
                    schemaRefField = value;
                    OnPropertyChanged("schemaRef");
                }
            }
        }

        public string schemaVersion
        {
            get
            {
                return schemaVersionField;
            }
            set
            {
                if (schemaVersionField != null)
                {
                    if (!schemaVersionField.Equals(value))
                    {
                        schemaVersionField = value;
                        OnPropertyChanged("schemaVersion");
                    }
                }
                else
                {
                    schemaVersionField = value;
                    OnPropertyChanged("schemaVersion");
                }
            }
        }

        [DefaultValue(originType.offline)]
        public originType origin
        {
            get
            {
                return originField;
            }
            set
            {
                if (!originField.Equals(value))
                {
                    originField = value;
                    OnPropertyChanged("origin");
                }
            }
        }

        public TransferStateType TransferState
        {
            get
            {
                return transferStateField;
            }
            set
            {
                if (!transferStateField.Equals(value))
                {
                    transferStateField = value;
                    OnPropertyChanged("TransferState");
                }
            }
        }

        [XmlIgnore]
        public bool TransferStateSpecified
        {
            get
            {
                return transferStateFieldSpecified;
            }
            set
            {
                if (!transferStateFieldSpecified.Equals(value))
                {
                    transferStateFieldSpecified = value;
                    OnPropertyChanged("TransferStateSpecified");
                }
            }
        }

        private static XmlSerializer Serializer
        {
            get
            {
                if (serializer == null)
                {
                    serializer = new XmlSerializer(typeof(TransactionMetaData));
                }
                return serializer;
            }
        }

        public TransferStateType SccTransferState { get; set; } = TransferStateType.WaitingForTransfer;

        public DateTime? SccLastAttemptDate { get; set; }

        [XmlIgnore]
        public bool IsLatestProgrammingSession { get; set; }

        [XmlIgnore]
        public bool IsLocal => ComputerName == Environment.MachineName;

        [XmlIgnore]
        public bool IsProgrammingSession
        {
            get
            {
                if (!(WorkState == WorkStateValues.OpenIDRActions.ToString()))
                {
                    return WorkState == WorkStateValues.FurtherActionNecessary.ToString();
                }
                return true;
            }
        }

        [XmlIgnore]
        public string DisplayVIN17
        {
            get
            {
                if (!string.IsNullOrEmpty(VIN17_OEM) && VIN17_OEM.StartsWith("W09", StringComparison.Ordinal))
                {
                    return VIN17_OEM;
                }
                return VIN17;
            }
        }

        public bool IsVehicleCommunicationDone => VehicleCommunication != null;

        public event PropertyChangedEventHandler PropertyChanged;

        public TransactionMetaData()
        {
            basicFeaturesField = new typeBasicFeatures();
            mIBKomField = new typeTransferUnit();
            eCUKomField = new typeTransferUnit();
            fASTAField = new typeTransferUnit();
            transactionField = new typeTransferUnit();
            programmingDataField = new typeTransferUnit();
            transferListField = new ObservableCollection<TransferType>();
            distributionPartnerNumberField = "00000";
            outletNumberField = "0";
            schemaRefField = "MetaData.xsd";
            schemaVersionField = "0.6.7.3390";
            originField = originType.offline;
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual string Serialize()
        {
            StreamReader streamReader = null;
            MemoryStream memoryStream = null;
            try
            {
                memoryStream = new MemoryStream();
                Serializer.Serialize(memoryStream, this);
                memoryStream.Seek(0L, SeekOrigin.Begin);
                streamReader = new StreamReader(memoryStream);
                return streamReader.ReadToEnd();
            }
            finally
            {
                streamReader?.Dispose();
                memoryStream?.Dispose();
            }
        }

        private static bool Deserialize(string xml, out TransactionMetaData obj, out Exception exception)
        {
            exception = null;
            obj = null;
            try
            {
                obj = Deserialize(xml);
                return true;
            }
            catch (Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        private static bool Deserialize(string xml, out TransactionMetaData obj)
        {
            Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        private static TransactionMetaData Deserialize(string xml)
        {
            StringReader stringReader = null;
            try
            {
                stringReader = new StringReader(xml);
                return (TransactionMetaData)Serializer.Deserialize(XmlReader.Create(stringReader));
            }
            finally
            {
                stringReader?.Dispose();
            }
        }

        public virtual bool SaveToFile(string fileName, out Exception exception)
        {
            exception = null;
            try
            {
                SaveToFile(fileName);
                return true;
            }
            catch (Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public virtual void SaveToFile(string fileName)
        {
            StreamWriter streamWriter = null;
            try
            {
                string value = Serialize();
                streamWriter = new FileInfo(fileName).CreateText();
                streamWriter.WriteLine(value);
                streamWriter.Close();
            }
            finally
            {
                streamWriter?.Dispose();
            }
        }

        public static bool LoadFromFile(string fileName, out TransactionMetaData obj, out Exception exception)
        {
            exception = null;
            obj = null;
            try
            {
                obj = LoadFromFile(fileName);
                return true;
            }
            catch (Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        public static bool LoadFromFile(string fileName, out TransactionMetaData obj)
        {
            Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static TransactionMetaData LoadFromFile(string fileName)
        {
            FileStream fileStream = null;
            StreamReader streamReader = null;
            try
            {
                fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                streamReader = new StreamReader(fileStream);
                string xml = streamReader.ReadToEnd();
                streamReader.Close();
                fileStream.Close();
                return Deserialize(xml);
            }
            finally
            {
                fileStream?.Dispose();
                streamReader?.Dispose();
            }
        }

        public ICollection<string> GetVehicleCaseFiles()
        {
            return (from y in TransferList
                    where y.TypedTarget == MetaFileTarget.IPS
                    select y.FilePath).ToList();
        }

        public string FastaFilePath(string fastaDirPath)
        {
            return FilePath(FASTA.Uri, fastaDirPath);
        }

        private string FilePath(string uri, string dir)
        {
            if (uri == null)
            {
                return null;
            }
            if (uri.Contains('/'))
            {
                string text = uri.Replace("file:///", string.Empty);
                text = text.Replace("file://", string.Empty);
                text = text.Replace("/", "\\");
                return text.Replace("%20", " ");
            }
            return Path.Combine(dir, uri);
        }

        public static string BuildBitsJobName(string type, string vin17, DateTime start)
        {
            if (type != null && vin17 != null)
            {
                return string.Format(CultureInfo.InvariantCulture, "RG_{0}_{1}{2}{3}", type, vin17, start.ToString("yyyyMMdd", CultureInfo.InvariantCulture), start.ToString("HHmmss", CultureInfo.InvariantCulture));
            }
            return null;
        }

        public string BuildBitsJobName(string type)
        {
            return BuildBitsJobName(type, VIN17, StartDate);
        }

        public object Clone()
        {
            TransactionMetaData transactionMetaData = (TransactionMetaData)MemberwiseClone();
            if (transactionMetaData != null)
            {
                if (ProgrammingData != null)
                {
                    transactionMetaData.ProgrammingData = new typeTransferUnit();
                    transactionMetaData.ProgrammingData.TransferState = ProgrammingData.TransferState;
                    transactionMetaData.ProgrammingData.Uri = ProgrammingData.Uri;
                    transactionMetaData.ProgrammingData.RetryIndex = ProgrammingData.RetryIndex;
                    transactionMetaData.ProgrammingData.LastTransferDate = ProgrammingData.LastTransferDate;
                }
                if (FASTA != null)
                {
                    transactionMetaData.FASTA = new typeTransferUnit();
                    transactionMetaData.FASTA.TransferState = FASTA.TransferState;
                    transactionMetaData.FASTA.Uri = FASTA.Uri;
                    transactionMetaData.FASTA.RetryIndex = FASTA.RetryIndex;
                    transactionMetaData.FASTA.LastTransferDate = FASTA.LastTransferDate;
                }
                if (TransferList != null)
                {
                    transactionMetaData.TransferList = new ObservableCollection<TransferType>();
                    foreach (TransferType transfer in TransferList)
                    {
                        transactionMetaData.TransferList.Add(new TransferType
                        {
                            Name = transfer.Name,
                            LastTransferDate = transfer.LastTransferDate,
                            State = transfer.State,
                            Target = transfer.Target
                        });
                    }
                }
                if (ECUKom != null)
                {
                    transactionMetaData.ECUKom = new typeTransferUnit();
                    transactionMetaData.ECUKom.TransferState = ECUKom.TransferState;
                    transactionMetaData.ECUKom.Uri = ECUKom.Uri;
                    transactionMetaData.ECUKom.RetryIndex = ECUKom.RetryIndex;
                    transactionMetaData.ECUKom.LastTransferDate = ECUKom.LastTransferDate;
                }
                if (MIBKom != null)
                {
                    transactionMetaData.MIBKom = new typeTransferUnit();
                    transactionMetaData.MIBKom.TransferState = MIBKom.TransferState;
                    transactionMetaData.MIBKom.Uri = MIBKom.Uri;
                    transactionMetaData.MIBKom.RetryIndex = MIBKom.RetryIndex;
                    transactionMetaData.MIBKom.LastTransferDate = MIBKom.LastTransferDate;
                }
                if (Transaction != null)
                {
                    transactionMetaData.Transaction = new typeTransferUnit();
                    transactionMetaData.Transaction.TransferState = Transaction.TransferState;
                    transactionMetaData.Transaction.Uri = Transaction.Uri;
                    transactionMetaData.Transaction.RetryIndex = Transaction.RetryIndex;
                    transactionMetaData.Transaction.LastTransferDate = Transaction.LastTransferDate;
                }
            }
            return transactionMetaData;
        }

        public string GetMetaFilename()
        {
            if (!string.IsNullOrEmpty(VIN17))
            {
                return BuildBitsJobName("META") + ".xml";
            }
            return null;
        }

        public override string ToString()
        {
            return GetMetaFilename();
        }

        public override bool Equals(object obj)
        {
            if (obj is TransactionMetaData transactionMetaData && GetMetaFilename() == transactionMetaData.GetMetaFilename() && GetHashCode() == transactionMetaData.GetHashCode())
            {
                return true;
            }
            return false;
        }

        public string VehicleShortDescription()
        {
            if (BasicFeatures == null)
            {
                return null;
            }
            return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}", BasicFeatures.Baureihe, BasicFeatures.Ereihe, BasicFeatures.Karosserie, BasicFeatures.VerkaufsBezeichnung, BasicFeatures.Motor, BasicFeatures.Getriebe, BasicFeatures.Land, BasicFeatures.Lenkung, BasicFeatures.Modelljahr, BasicFeatures.Modellmonat);
        }

        public override int GetHashCode()
        {
            decimal num = default(decimal);
            if (VIN17 != null)
            {
                num += (decimal)VIN17.GetHashCode();
            }
            num += (decimal)StartDate.GetHashCode();
            num += (decimal)EndDate.GetHashCode();
            if (distributionPartnerNumber != null)
            {
                num += (decimal)distributionPartnerNumber.GetHashCode();
            }
            if (ECUKom != null)
            {
                num += (decimal)ECUKom.GetHashCode();
            }
            if (FASTA != null)
            {
                num += (decimal)FASTA.GetHashCode();
            }
            if (Transaction != null)
            {
                num += (decimal)Transaction.GetHashCode();
            }
            if (ComputerName != null)
            {
                num += (decimal)ComputerName.GetHashCode();
            }
            if (distributionPartnerNumber != null)
            {
                num += (decimal)distributionPartnerNumber.GetHashCode();
            }
            return num.GetHashCode();
        }

        public TransferStateType ConvertTransferState(typeTransferState transferState)
        {
            TransferStateType result = TransferStateType.Successful;
            switch (transferState)
            {
                case typeTransferState.Failed:
                case typeTransferState.OngoingButWithErrors:
                case typeTransferState.FBM_NOK:
                case typeTransferState.FBM_NO_FILENAME_PROVIDED:
                    result = TransferStateType.Error;
                    break;
                case typeTransferState.Ongoing:
                case typeTransferState.FBM_Processing:
                    result = TransferStateType.Transferring;
                    break;
                case typeTransferState.NotStarted:
                case typeTransferState.Queued:
                case typeTransferState.Unknown:
                    result = TransferStateType.WaitingForTransfer;
                    break;
            }
            return result;
        }

        public bool AddPrivateDataFile(string fileNameP)
        {
            string fileName = Path.GetFileName(fileNameP);
            if ((from y in TransferList
                 where y.TypedTarget == MetaFileTarget.IPS
                 select y.Name).ToList().Contains(fileName))
            {
                return false;
            }
            if (File.Exists(fileNameP))
            {
                TransferList.Add(new TransferType
                {
                    Name = fileName,
                    TypedTarget = MetaFileTarget.IPS,
                    FilePath = fileNameP,
                    State = TransferStateType.WaitingForTransfer
                });
            }
            return true;
        }
    }
}
