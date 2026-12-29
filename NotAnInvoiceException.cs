using System;
using FatturaElettronica.Extensions.Resources;

namespace FatturaElettronica
{
    /// <summary>
    /// Il documento XML non contiene una fattura elettronica (ad esempio file metadati o ricevute dello SdI).
    /// </summary>
    public class NotAnInvoiceException : FormatException
    {
        public NotAnInvoiceException() : base(ErrorMessages.NotAnInvoice) { }

        public NotAnInvoiceException(string message) : base(message) { }

        public NotAnInvoiceException(string message, Exception innerException) : base(message, innerException) { }
    }
}
