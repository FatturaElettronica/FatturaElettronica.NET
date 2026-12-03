using System;
using System.Linq;
using FatturaElettronica.Tabelle;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FatturaElettronica.Test.Tabelle
{
    [TestClass]
    public class TabellaOrdinamento
    {
        [TestMethod]
        public void ListIsOrderedByCodice()
        {
            var tipi = typeof(Tabella).Assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(Tabella)) && !t.IsAbstract)
                .ToList();
            Assert.IsTrue(tipi.Count > 0);

            foreach (var tipo in tipi)
            {
                var codici = ((Tabella)Activator.CreateInstance(tipo)).List.Select(x => x.Codice).ToList();
                var attesi = codici.OrderBy(c => c, StringComparer.Ordinal).ToList();
                CollectionAssert.AreEqual(attesi, codici, tipo.Name);
            }
        }

        [TestMethod]
        public void RegimeFiscaleRF20BeforeRF21()
        {
            var codici = new RegimeFiscale().List.Select(x => x.Codice).ToList();
            Assert.IsTrue(codici.IndexOf("RF20") < codici.IndexOf("RF21"));
            Assert.AreEqual("RF21", codici.Last());
        }
    }
}
