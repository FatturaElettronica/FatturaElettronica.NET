using FluentValidation.TestHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FatturaElettronica.Ordinaria.FatturaElettronicaBody.DatiGenerali;
using FatturaElettronica.Tabelle;

namespace FatturaElettronica.Test.Ordinaria
{
    [TestClass]
    public class DatiRitenutaValidator : BaseClass<DatiRitenuta, FatturaElettronica.Validators.DatiRitenutaValidator>
    {
        [TestMethod]
        public void TipoRitenutaIsRequired()
        {
            AssertRequired(x => x.TipoRitenuta);
        }

        [TestMethod]
        public void TipoRitenutaOnlyAcceptsTableValues()
        {
            AssertOnlyAcceptsTableValues<TipoRitenuta>(x => x.TipoRitenuta);
        }

        [TestMethod]
        public void CausalePagamentoIsRequired()
        {
            AssertRequired(x => x.CausalePagamento);
        }

        [TestMethod]
        public void CausalePagamentoOnlyAcceptsTableValues()
        {
            AssertOnlyAcceptsTableValues<CausalePagamento>(x => x.CausalePagamento);
        }

        [TestMethod]
        [DataRow("F")]
        [DataRow("J")]
        [DataRow("K")]
        [DataRow("V2")]
        public void CausalePagamentoRejectsCodesNotInSchema(string codice)
        {
            Challenge.CausalePagamento = codice;
            Validator.TestValidate(Challenge).ShouldHaveValidationErrorFor(x => x.CausalePagamento);
        }

        [TestMethod]
        public void CausalePagamentoAcceptsZ()
        {
            Challenge.CausalePagamento = "Z";
            Validator.TestValidate(Challenge).ShouldNotHaveValidationErrorFor(x => x.CausalePagamento);
        }
        
        [TestMethod]
        public void AliquotaRitenutaMustBeBetween0And100()
        {
            AssertRateRange(x => x.AliquotaRitenuta);
        }

        [TestMethod]
        public void ImponibileImporto()
        {
            AssertDecimalType(x => x.ImportoRitenuta, 2, 13);
        }
    }
}