using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using FatturaElettronica.Defaults;
using FatturaElettronica.Extensions;
using FatturaElettronica.Ordinaria;
using BaseClassSerializable = FatturaElettronica.Core.BaseClassSerializable;

namespace FatturaElettronica
{
    public abstract class FatturaBase : BaseClassSerializable
    {
        static FatturaBase()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public override void ReadXml(XmlReader r)
        {
            r.MoveToContent();
            base.ReadXml(r);
        }

        public override void WriteXml(XmlWriter w)
        {
            w.WriteStartElement(RootElement.Prefix, GetLocalName(), GetNameSpace());
            w.WriteAttributeString("versione", GetFormatoTrasmissione());
            if (!string.IsNullOrEmpty(SistemaEmittente))
            {
                w.WriteAttributeString("SistemaEmittente", SistemaEmittente);
            }

            foreach (var a in RootElement.ExtraAttributes)
            {
                w.WriteAttributeString(a.Prefix, a.LocalName, a.ns, a.value);
            }

            base.WriteXml(w);
            w.WriteEndElement();
        }

        public static FatturaBase CreateInstanceFromXml(Stream stream, bool validateSignature = false)
        {
            using var contentStream = StreamExtensions.PreprocessStreamEncoding(stream);
            try
            {
                return CreateInstanceFromPlainXml(contentStream);
            }
            catch (XmlException)
            {
                stream.Position = 0;
                return CreateInstanceFromXmlSigned(contentStream, validateSignature);
            }
        }

        private static FatturaBase CreateInstanceFromPlainXml(Stream stream)
        {
            FatturaBase ret;
            using (var r = XmlReader.Create(stream,
                new()
                {
                    IgnoreWhitespace = true, IgnoreComments = true, IgnoreProcessingInstructions = true
                }))
            {
                while (r.Read() && !r.LocalName.Contains("Fattura"))
                {
                }

                if (r.EOF)
                    throw new NotAnInvoiceException();

                var att = r.GetAttribute("versione");

                if (att == FormatoTrasmissione.Semplificata)
                    ret = Semplificata.FatturaSemplificata.CreateInstance(Instance.Semplificata);
                else
                    ret = FatturaOrdinaria.CreateInstance(
                        att == FormatoTrasmissione.PubblicaAmministrazione
                            ? Instance.PubblicaAmministrazione
                            : Instance.Privati);
                stream.Position = 0;
            }

            using (var r = XmlReader.Create(stream,
                new()
                {
                    IgnoreWhitespace = true, IgnoreComments = true, IgnoreProcessingInstructions = true
                }))
            {
                ret.ReadXml(r);
            }

            return ret;
        }

        private static FatturaBase CreateInstanceFromXmlSigned(Stream stream,
            bool validateSignature = true)
        {
            try
            {
                using var parsed = SignedFileExtensions.ParseSignature(stream, validateSignature);
                var newStream = new MemoryStream();
                parsed.WriteTo(newStream);
                newStream.Position = 0;
                return CreateInstanceFromXml(newStream);
            }
            catch (Exception ex) when (ex is CryptographicException or SignatureException)
            {
                stream.Position = 0;
                return CreateInstanceFromXmlSignedBase64(stream, validateSignature);
            }
        }

        private static FatturaBase CreateInstanceFromXmlSignedBase64(Stream stream,
            bool validateSignature = true)
        {
            byte[] converted;
            using (var reader = new StreamReader(stream))
            {
                converted = Convert.FromBase64String(reader.ReadToEnd());
            }

            return CreateInstanceFromXmlSigned(new MemoryStream(converted), validateSignature);
        }

        protected override void ReadAndHandleXmlStartElement(XmlReader r)
        {
            SistemaEmittente = r.GetAttribute("SistemaEmittente");
            base.ReadAndHandleXmlStartElement(r);
        }

        public string SistemaEmittente { get; set; }
        public abstract string GetFormatoTrasmissione();
        protected abstract string GetLocalName();
        protected abstract string GetNameSpace();
    }
}