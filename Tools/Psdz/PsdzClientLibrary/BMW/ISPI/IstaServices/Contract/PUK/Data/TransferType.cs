using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    public class TransferType : INotifyPropertyChanged, IEquatable<TransferType>
    {
        private string nameField;
        private string targetField;
        private DateTime? lastTransferDateField;
        private TransferStateType stateField;
        private static XmlSerializer serializer;
        public string Name
        {
            get
            {
                return nameField;
            }

            set
            {
                if (nameField != null)
                {
                    if (!nameField.Equals(value))
                    {
                        nameField = value;
                        OnPropertyChanged("Name");
                    }
                }
                else
                {
                    nameField = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        public string Target
        {
            get
            {
                return targetField;
            }

            set
            {
                if (targetField != null)
                {
                    if (!targetField.Equals(value))
                    {
                        targetField = value;
                        OnPropertyChanged("Target");
                    }
                }
                else
                {
                    targetField = value;
                    OnPropertyChanged("Target");
                }
            }
        }

        public DateTime? LastTransferDate
        {
            get
            {
                return lastTransferDateField;
            }

            set
            {
                if (lastTransferDateField.HasValue)
                {
                    if (!lastTransferDateField.Equals(value))
                    {
                        lastTransferDateField = value;
                        OnPropertyChanged("LastTransferDate");
                    }
                }
                else
                {
                    lastTransferDateField = value;
                    OnPropertyChanged("LastTransferDate");
                }
            }
        }

        public TransferStateType State
        {
            get
            {
                return stateField;
            }

            set
            {
                if (!stateField.Equals(value))
                {
                    stateField = value;
                    OnPropertyChanged("State");
                }
            }
        }

        private static XmlSerializer Serializer
        {
            get
            {
                if (serializer == null)
                {
                    serializer = new XmlSerializer(typeof(TransferType));
                }

                return serializer;
            }
        }

        [XmlIgnore]
        public string StateToConvert
        {
            get
            {
                return State.ToString();
            }

            set
            {
                if (value.Equals("Error"))
                {
                    State = TransferStateType.Error;
                }

                if (value.Equals("Succcessful"))
                {
                    State = TransferStateType.Successful;
                }

                if (value.Equals("Succccessful"))
                {
                    State = TransferStateType.Successful;
                }

                if (value.Equals("Transferring"))
                {
                    State = TransferStateType.Transferring;
                }

                if (value.Equals("WaitingForTransfer"))
                {
                    State = TransferStateType.WaitingForTransfer;
                }
            }
        }

        [XmlIgnore]
        public string FilePath { get; set; }

        [XmlIgnore]
        public MetaFileTarget TypedTarget
        {
            get
            {
                if (Target == null)
                {
                    Target = Convert(MetaFileTarget.IPS);
                }

                return Convert(Target);
            }

            set
            {
                Target = Convert(value);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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

        public static bool Deserialize(string xml, out TransferType obj, out Exception exception)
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

        public static bool Deserialize(string xml, out TransferType obj)
        {
            Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static TransferType Deserialize(string xml)
        {
            StringReader stringReader = null;
            try
            {
                stringReader = new StringReader(xml);
                return (TransferType)Serializer.Deserialize(XmlReader.Create(stringReader));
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

        public static bool LoadFromFile(string fileName, out TransferType obj, out Exception exception)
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

        public static bool LoadFromFile(string fileName, out TransferType obj)
        {
            Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static TransferType LoadFromFile(string fileName)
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

        public bool Equals(TransferType other)
        {
            return Equals(this, other);
        }

        public bool Equals(TransferType x, TransferType y)
        {
            if (x.Name.Equals(y.Name))
            {
                return x.Target.Equals(y.Target);
            }

            return false;
        }

        public int GetHashCode(TransferType obj)
        {
            return obj.Name.GetHashCode() ^ obj.Target.GetHashCode();
        }

        private MetaFileTarget Convert(string target)
        {
            if (target.Equals("IPS"))
            {
                return MetaFileTarget.IPS;
            }

            return MetaFileTarget.BMW;
        }

        private string Convert(MetaFileTarget typedTarget)
        {
            switch (typedTarget)
            {
                case MetaFileTarget.BMW:
                    return "BMW";
                case MetaFileTarget.IPS:
                    return "IPS";
                default:
                    return "IPS";
            }
        }
    }
}