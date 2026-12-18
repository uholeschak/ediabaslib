using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;

namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    public class XmlWriterSpy : XmlWriter, IDisposable
    {
        private XmlWriter _wrappedXmlWriter;

        private XmlWriter _spyXmlWriter;

        private StringWriter _stringWriter;

        public string Xml => _stringWriter.ToString();

        public override XmlWriterSettings Settings => _wrappedXmlWriter.Settings;

        public override XmlSpace XmlSpace => _wrappedXmlWriter.XmlSpace;

        public override string XmlLang => _wrappedXmlWriter.XmlLang;

        public override WriteState WriteState => _wrappedXmlWriter.WriteState;

        public XmlWriterSpy(XmlWriter parent)
        {
            _wrappedXmlWriter = parent;
            _stringWriter = new StringWriter();
            _spyXmlWriter = XmlWriter.Create(_stringWriter, new XmlWriterSettings
            {
                Indent = true
            });
        }

        public override void Flush()
        {
            _wrappedXmlWriter.Flush();
            _spyXmlWriter.Flush();
            _stringWriter.Flush();
        }

        public override void Close()
        {
            _wrappedXmlWriter.Close();
            _spyXmlWriter.Close();
        }

        public override string LookupPrefix(string ns)
        {
            return _wrappedXmlWriter.LookupPrefix(ns);
        }

        public override void WriteBase64(byte[] buffer, int index, int count)
        {
            _wrappedXmlWriter.WriteBase64(buffer, index, count);
            _spyXmlWriter.WriteBase64(buffer, index, count);
        }

        public override void WriteCData(string text)
        {
            _wrappedXmlWriter.WriteCData(text);
            _spyXmlWriter.WriteCData(text);
        }

        public override void WriteCharEntity(char ch)
        {
            _wrappedXmlWriter.WriteCharEntity(ch);
            _spyXmlWriter.WriteCharEntity(ch);
        }

        public override void WriteChars(char[] buffer, int index, int count)
        {
            _wrappedXmlWriter.WriteChars(buffer, index, count);
            _spyXmlWriter.WriteChars(buffer, index, count);
        }

        public override void WriteComment(string text)
        {
            _wrappedXmlWriter.WriteComment(text);
            _spyXmlWriter.WriteComment(text);
        }

        public override void WriteDocType(string name, string pubid, string sysid, string subset)
        {
            _wrappedXmlWriter.WriteDocType(name, pubid, sysid, subset);
            _spyXmlWriter.WriteDocType(name, pubid, sysid, subset);
        }

        public override void WriteEndAttribute()
        {
            _wrappedXmlWriter.WriteEndAttribute();
            _spyXmlWriter.WriteEndAttribute();
        }

        public override void WriteEndDocument()
        {
            _wrappedXmlWriter.WriteEndDocument();
            _spyXmlWriter.WriteEndDocument();
        }

        public override void WriteEndElement()
        {
            _wrappedXmlWriter.WriteEndElement();
            _spyXmlWriter.WriteEndElement();
        }

        public override void WriteEntityRef(string name)
        {
            _wrappedXmlWriter.WriteEntityRef(name);
            _spyXmlWriter.WriteEntityRef(name);
        }

        public override void WriteFullEndElement()
        {
            _wrappedXmlWriter.WriteFullEndElement();
            _spyXmlWriter.WriteFullEndElement();
        }

        public override void WriteProcessingInstruction(string name, string text)
        {
            _wrappedXmlWriter.WriteProcessingInstruction(name, text);
            _spyXmlWriter.WriteProcessingInstruction(name, text);
        }

        public override void WriteRaw(string data)
        {
            _wrappedXmlWriter.WriteRaw(data);
            _spyXmlWriter.WriteRaw(data);
        }

        public override void WriteRaw(char[] buffer, int index, int count)
        {
            _wrappedXmlWriter.WriteRaw(buffer, index, count);
            _spyXmlWriter.WriteRaw(buffer, index, count);
        }

        public override void WriteStartAttribute(string prefix, string localName, string ns)
        {
            _wrappedXmlWriter.WriteStartAttribute(prefix, localName, ns);
            _spyXmlWriter.WriteStartAttribute(prefix, localName, ns);
        }

        public override void WriteStartDocument(bool standalone)
        {
            _wrappedXmlWriter.WriteStartDocument(standalone);
            _spyXmlWriter.WriteStartDocument(standalone);
        }

        public override void WriteStartDocument()
        {
            _wrappedXmlWriter.WriteStartDocument();
            _spyXmlWriter.WriteStartDocument();
        }

        public override void WriteStartElement(string prefix, string localName, string ns)
        {
            _wrappedXmlWriter.WriteStartElement(prefix, localName, ns);
            _spyXmlWriter.WriteStartElement(prefix, localName, ns);
        }

        public override void WriteString(string text)
        {
            _wrappedXmlWriter.WriteString(text);
            _spyXmlWriter.WriteString(text);
        }

        public override void WriteSurrogateCharEntity(char lowChar, char highChar)
        {
            _wrappedXmlWriter.WriteSurrogateCharEntity(lowChar, highChar);
            _spyXmlWriter.WriteSurrogateCharEntity(lowChar, highChar);
        }

        public override void WriteWhitespace(string ws)
        {
            _wrappedXmlWriter.WriteWhitespace(ws);
            _spyXmlWriter.WriteWhitespace(ws);
        }

        public override void WriteBinHex(byte[] buffer, int index, int count)
        {
            _spyXmlWriter.WriteBinHex(buffer, index, count);
            _wrappedXmlWriter.WriteBinHex(buffer, index, count);
        }

        public override void WriteNmToken(string name)
        {
            _spyXmlWriter.WriteNmToken(name);
            _wrappedXmlWriter.WriteNmToken(name);
        }

        public override void WriteName(string name)
        {
            _spyXmlWriter.WriteName(name);
            _wrappedXmlWriter.WriteName(name);
        }

        public override void WriteQualifiedName(string localName, string ns)
        {
            _spyXmlWriter.WriteQualifiedName(localName, ns);
            _wrappedXmlWriter.WriteQualifiedName(localName, ns);
        }

        public override void WriteValue(object value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(string value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(bool value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(DateTime value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(DateTimeOffset value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(double value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(float value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(decimal value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(int value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteValue(long value)
        {
            _spyXmlWriter.WriteValue(value);
            _wrappedXmlWriter.WriteValue(value);
        }

        public override void WriteAttributes(XmlReader reader, bool defattr)
        {
            _spyXmlWriter.WriteAttributes(reader, defattr);
            _wrappedXmlWriter.WriteAttributes(reader, defattr);
        }

        public override void WriteNode(XmlReader reader, bool defattr)
        {
            _spyXmlWriter.WriteNode(reader, defattr);
            _wrappedXmlWriter.WriteNode(reader, defattr);
        }

        public override void WriteNode(XPathNavigator navigator, bool defattr)
        {
            _spyXmlWriter.WriteNode(navigator, defattr);
            _wrappedXmlWriter.WriteNode(navigator, defattr);
        }

        public new void Dispose()
        {
            _wrappedXmlWriter?.Dispose();
            _spyXmlWriter?.Dispose();
            _stringWriter?.Dispose();
            base.Dispose();
        }

        public override string ToString()
        {
            return _wrappedXmlWriter.ToString();
        }
    }
}
