using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    public class XmlReaderSpy : XmlReader, IDisposable
    {
        private XmlReader _wrappedXmlReader;

        private XmlDocument _xmlDocument = new XmlDocument();

        public string Xml
        {
            get
            {
                using (StringWriter stringWriter = new StringWriter())
                {
                    using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
                    {
                        Indent = true
                    }))
                    {
                        _xmlDocument.WriteTo(xmlWriter);
                        xmlWriter.Flush();
                        return stringWriter.ToString();
                    }
                }
            }
        }

        public override XmlNodeType NodeType => _wrappedXmlReader.NodeType;

        public override string LocalName => _wrappedXmlReader.LocalName;

        public override string NamespaceURI => _wrappedXmlReader.NamespaceURI;

        public override string Prefix => _wrappedXmlReader.Prefix;

        public override string Value => _wrappedXmlReader.Value;

        public override int Depth => _wrappedXmlReader.Depth;

        public override string BaseURI => _wrappedXmlReader.BaseURI;

        public override bool IsEmptyElement => _wrappedXmlReader.IsEmptyElement;

        public override int AttributeCount => _wrappedXmlReader.AttributeCount;

        public override bool EOF => _wrappedXmlReader.EOF;

        public override ReadState ReadState => _wrappedXmlReader.ReadState;

        public override XmlNameTable NameTable => _wrappedXmlReader.NameTable;

        public override XmlReaderSettings Settings => _wrappedXmlReader.Settings;

        public override string Name => _wrappedXmlReader.Name;

        public override bool HasValue => _wrappedXmlReader.HasValue;

        public override bool IsDefault => _wrappedXmlReader.IsDefault;

        public override char QuoteChar => _wrappedXmlReader.QuoteChar;

        public override XmlSpace XmlSpace => _wrappedXmlReader.XmlSpace;

        public override string XmlLang => _wrappedXmlReader.XmlLang;

        public override IXmlSchemaInfo SchemaInfo => _wrappedXmlReader.SchemaInfo;

        public override Type ValueType => _wrappedXmlReader.ValueType;

        public override bool CanResolveEntity => _wrappedXmlReader.CanResolveEntity;

        public override bool CanReadBinaryContent => _wrappedXmlReader.CanReadBinaryContent;

        public override bool CanReadValueChunk => _wrappedXmlReader.CanReadValueChunk;

        public override bool HasAttributes => _wrappedXmlReader.HasAttributes;

        public override string this[string name, string namespaceURI] => _wrappedXmlReader[name, namespaceURI];

        public override string this[string name] => _wrappedXmlReader[name];

        public override string this[int i] => _wrappedXmlReader[i];

        public XmlReaderSpy(XmlReader parent)
        {
            _wrappedXmlReader = parent;
            _xmlDocument.Load(_wrappedXmlReader);
            string s = _xmlDocument.InnerXml.ToString();
            _wrappedXmlReader = XmlReader.Create(new StringReader(s), _wrappedXmlReader.Settings);
        }

        public override string GetAttribute(string name)
        {
            return _wrappedXmlReader.GetAttribute(name);
        }

        public override string GetAttribute(string name, string namespaceURI)
        {
            return _wrappedXmlReader.GetAttribute(name, namespaceURI);
        }

        public override string GetAttribute(int i)
        {
            return _wrappedXmlReader.GetAttribute(i);
        }

        public override string LookupNamespace(string prefix)
        {
            return _wrappedXmlReader.LookupNamespace(prefix);
        }

        public override bool MoveToAttribute(string name)
        {
            return _wrappedXmlReader.MoveToAttribute(name);
        }

        public override bool MoveToAttribute(string name, string ns)
        {
            return _wrappedXmlReader.MoveToAttribute(name, ns);
        }

        public override bool MoveToElement()
        {
            return _wrappedXmlReader.MoveToElement();
        }

        public override bool MoveToFirstAttribute()
        {
            return _wrappedXmlReader.MoveToFirstAttribute();
        }

        public override bool MoveToNextAttribute()
        {
            return _wrappedXmlReader.MoveToNextAttribute();
        }

        public override bool Read()
        {
            return _wrappedXmlReader.Read();
        }

        public override bool ReadAttributeValue()
        {
            return _wrappedXmlReader.ReadAttributeValue();
        }

        public override void ResolveEntity()
        {
            _wrappedXmlReader.ResolveEntity();
        }

        public override string ToString()
        {
            return _wrappedXmlReader.ToString();
        }

        public override bool Equals(object obj)
        {
            return _wrappedXmlReader.Equals(obj);
        }

        public override int GetHashCode()
        {
            return _wrappedXmlReader.GetHashCode();
        }

        public override object ReadContentAsObject()
        {
            return _wrappedXmlReader.ReadContentAsObject();
        }

        public override bool ReadContentAsBoolean()
        {
            return _wrappedXmlReader.ReadContentAsBoolean();
        }

        public override DateTime ReadContentAsDateTime()
        {
            return _wrappedXmlReader.ReadContentAsDateTime();
        }

        public override DateTimeOffset ReadContentAsDateTimeOffset()
        {
            return _wrappedXmlReader.ReadContentAsDateTimeOffset();
        }

        public override double ReadContentAsDouble()
        {
            return _wrappedXmlReader.ReadContentAsDouble();
        }

        public override float ReadContentAsFloat()
        {
            return _wrappedXmlReader.ReadContentAsFloat();
        }

        public override decimal ReadContentAsDecimal()
        {
            return _wrappedXmlReader.ReadContentAsDecimal();
        }

        public override int ReadContentAsInt()
        {
            return _wrappedXmlReader.ReadContentAsInt();
        }

        public override long ReadContentAsLong()
        {
            return _wrappedXmlReader.ReadContentAsLong();
        }

        public override string ReadContentAsString()
        {
            return _wrappedXmlReader.ReadContentAsString();
        }

        public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
        {
            return _wrappedXmlReader.ReadContentAs(returnType, namespaceResolver);
        }

        public override object ReadElementContentAsObject()
        {
            return _wrappedXmlReader.ReadElementContentAsObject();
        }

        public override object ReadElementContentAsObject(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsObject(localName, namespaceURI);
        }

        public override bool ReadElementContentAsBoolean()
        {
            return _wrappedXmlReader.ReadElementContentAsBoolean();
        }

        public override bool ReadElementContentAsBoolean(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsBoolean(localName, namespaceURI);
        }

        public override DateTime ReadElementContentAsDateTime()
        {
            return _wrappedXmlReader.ReadElementContentAsDateTime();
        }

        public override DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsDateTime(localName, namespaceURI);
        }

        public override double ReadElementContentAsDouble()
        {
            return _wrappedXmlReader.ReadElementContentAsDouble();
        }

        public override double ReadElementContentAsDouble(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsDouble(localName, namespaceURI);
        }

        public override float ReadElementContentAsFloat()
        {
            return _wrappedXmlReader.ReadElementContentAsFloat();
        }

        public override float ReadElementContentAsFloat(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsFloat(localName, namespaceURI);
        }

        public override decimal ReadElementContentAsDecimal()
        {
            return _wrappedXmlReader.ReadElementContentAsDecimal();
        }

        public override decimal ReadElementContentAsDecimal(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsDecimal(localName, namespaceURI);
        }

        public override int ReadElementContentAsInt()
        {
            return _wrappedXmlReader.ReadElementContentAsInt();
        }

        public override int ReadElementContentAsInt(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsInt(localName, namespaceURI);
        }

        public override long ReadElementContentAsLong()
        {
            return _wrappedXmlReader.ReadElementContentAsLong();
        }

        public override long ReadElementContentAsLong(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsLong(localName, namespaceURI);
        }

        public override string ReadElementContentAsString()
        {
            return _wrappedXmlReader.ReadElementContentAsString();
        }

        public override string ReadElementContentAsString(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAsString(localName, namespaceURI);
        }

        public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
        {
            return _wrappedXmlReader.ReadElementContentAs(returnType, namespaceResolver);
        }

        public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadElementContentAs(returnType, namespaceResolver, localName, namespaceURI);
        }

        public override void MoveToAttribute(int i)
        {
            _wrappedXmlReader.MoveToAttribute(i);
        }

        public override void Close()
        {
            _wrappedXmlReader.Close();
        }

        public override void Skip()
        {
            _wrappedXmlReader.Skip();
        }

        public override int ReadContentAsBase64(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadContentAsBase64(buffer, index, count);
        }

        public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadElementContentAsBase64(buffer, index, count);
        }

        public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadContentAsBinHex(buffer, index, count);
        }

        public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadElementContentAsBinHex(buffer, index, count);
        }

        public override int ReadValueChunk(char[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadValueChunk(buffer, index, count);
        }

        public override string ReadString()
        {
            return _wrappedXmlReader.ReadString();
        }

        public override XmlNodeType MoveToContent()
        {
            return _wrappedXmlReader.MoveToContent();
        }

        public override void ReadStartElement()
        {
            _wrappedXmlReader.ReadStartElement();
        }

        public override void ReadStartElement(string name)
        {
            _wrappedXmlReader.ReadStartElement(name);
        }

        public override void ReadStartElement(string localname, string ns)
        {
            _wrappedXmlReader.ReadStartElement(localname, ns);
        }

        public override string ReadElementString()
        {
            return _wrappedXmlReader.ReadElementString();
        }

        public override string ReadElementString(string name)
        {
            return _wrappedXmlReader.ReadElementString(name);
        }

        public override string ReadElementString(string localname, string ns)
        {
            return _wrappedXmlReader.ReadElementString(localname, ns);
        }

        public override void ReadEndElement()
        {
            base.ReadEndElement();
        }

        public override bool IsStartElement()
        {
            return _wrappedXmlReader.IsStartElement();
        }

        public override bool IsStartElement(string name)
        {
            return _wrappedXmlReader.IsStartElement(name);
        }

        public override bool IsStartElement(string localname, string ns)
        {
            return _wrappedXmlReader.IsStartElement(localname, ns);
        }

        public override bool ReadToFollowing(string name)
        {
            return _wrappedXmlReader.ReadToFollowing(name);
        }

        public override bool ReadToFollowing(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadToFollowing(localName, namespaceURI);
        }

        public override bool ReadToDescendant(string name)
        {
            return _wrappedXmlReader.ReadToDescendant(name);
        }

        public override bool ReadToDescendant(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadToDescendant(localName, namespaceURI);
        }

        public override bool ReadToNextSibling(string name)
        {
            return _wrappedXmlReader.ReadToNextSibling(name);
        }

        public override bool ReadToNextSibling(string localName, string namespaceURI)
        {
            return _wrappedXmlReader.ReadToNextSibling(localName, namespaceURI);
        }

        public override string ReadInnerXml()
        {
            return _wrappedXmlReader.ReadInnerXml();
        }

        public override string ReadOuterXml()
        {
            return _wrappedXmlReader.ReadOuterXml();
        }

        public override XmlReader ReadSubtree()
        {
            return _wrappedXmlReader.ReadSubtree();
        }

        public override Task<string> GetValueAsync()
        {
            return _wrappedXmlReader.GetValueAsync();
        }

        public override Task<object> ReadContentAsObjectAsync()
        {
            return _wrappedXmlReader.ReadContentAsObjectAsync();
        }

        public override Task<string> ReadContentAsStringAsync()
        {
            return _wrappedXmlReader.ReadContentAsStringAsync();
        }

        public override Task<object> ReadContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
        {
            return _wrappedXmlReader.ReadContentAsAsync(returnType, namespaceResolver);
        }

        public override Task<object> ReadElementContentAsObjectAsync()
        {
            return _wrappedXmlReader.ReadElementContentAsObjectAsync();
        }

        public override Task<string> ReadElementContentAsStringAsync()
        {
            return _wrappedXmlReader.ReadElementContentAsStringAsync();
        }

        public override Task<object> ReadElementContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
        {
            return _wrappedXmlReader.ReadElementContentAsAsync(returnType, namespaceResolver);
        }

        public override Task<bool> ReadAsync()
        {
            return _wrappedXmlReader.ReadAsync();
        }

        public override Task SkipAsync()
        {
            return _wrappedXmlReader.SkipAsync();
        }

        public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadContentAsBase64Async(buffer, index, count);
        }

        public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadElementContentAsBase64Async(buffer, index, count);
        }

        public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadContentAsBinHexAsync(buffer, index, count);
        }

        public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadElementContentAsBinHexAsync(buffer, index, count);
        }

        public override Task<int> ReadValueChunkAsync(char[] buffer, int index, int count)
        {
            return _wrappedXmlReader.ReadValueChunkAsync(buffer, index, count);
        }

        public override Task<XmlNodeType> MoveToContentAsync()
        {
            return _wrappedXmlReader.MoveToContentAsync();
        }

        public override Task<string> ReadInnerXmlAsync()
        {
            return _wrappedXmlReader.ReadInnerXmlAsync();
        }

        public override Task<string> ReadOuterXmlAsync()
        {
            return _wrappedXmlReader.ReadOuterXmlAsync();
        }

        public new void Dispose()
        {
            _wrappedXmlReader?.Dispose();
            base.Dispose();
        }
    }
}
