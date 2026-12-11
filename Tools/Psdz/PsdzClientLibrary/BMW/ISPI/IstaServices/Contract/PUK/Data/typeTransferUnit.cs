using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    public class typeTransferUnit : INotifyPropertyChanged
    {
        private string uriField;

        private typeTransferState transferStateField;

        private uint retryIndexField;

        private DateTime? lastTransferDateField;

        private static XmlSerializer serializer;

        public string Uri
        {
            get
            {
                return uriField;
            }
            set
            {
                if (uriField != null)
                {
                    if (!uriField.Equals(value))
                    {
                        uriField = value;
                        OnPropertyChanged("Uri");
                    }
                }
                else
                {
                    uriField = value;
                    OnPropertyChanged("Uri");
                }
            }
        }

        public typeTransferState TransferState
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

        public uint RetryIndex
        {
            get
            {
                return retryIndexField;
            }
            set
            {
                _ = retryIndexField;
                if (!retryIndexField.Equals(value))
                {
                    retryIndexField = value;
                    OnPropertyChanged("RetryIndex");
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

        private static XmlSerializer Serializer
        {
            get
            {
                if (serializer == null)
                {
                    serializer = new XmlSerializer(typeof(typeTransferUnit));
                }
                return serializer;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public typeTransferUnit()
        {
            transferStateField = typeTransferState.Unknown;
            retryIndexField = 0u;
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

        public static bool Deserialize(string xml, out typeTransferUnit obj, out Exception exception)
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

        public static bool Deserialize(string xml, out typeTransferUnit obj)
        {
            Exception exception = null;
            return Deserialize(xml, out obj, out exception);
        }

        public static typeTransferUnit Deserialize(string xml)
        {
            StringReader stringReader = null;
            try
            {
                stringReader = new StringReader(xml);
                return (typeTransferUnit)Serializer.Deserialize(XmlReader.Create(stringReader));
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

        public static bool LoadFromFile(string fileName, out typeTransferUnit obj, out Exception exception)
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

        public static bool LoadFromFile(string fileName, out typeTransferUnit obj)
        {
            Exception exception = null;
            return LoadFromFile(fileName, out obj, out exception);
        }

        public static typeTransferUnit LoadFromFile(string fileName)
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

        public override int GetHashCode()
        {
            decimal num = default(decimal);
            if (LastTransferDate.HasValue)
            {
                num += (decimal)LastTransferDate.GetHashCode();
            }
            if (Uri != null)
            {
                num += (decimal)Uri.GetHashCode();
            }
            num += (decimal)TransferState.GetHashCode();
            return (num + (decimal)RetryIndex.GetHashCode()).GetHashCode();
        }
    }
}
