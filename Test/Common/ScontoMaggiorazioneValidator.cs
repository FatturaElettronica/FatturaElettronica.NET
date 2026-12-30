using FatturaElettronica.Common;
using FluentValidation.TestHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FatturaElettronica.Test.Common
{
    [TestClass]
    public class ScontoMaggiorazioneValidator
        : BaseClass<ScontoMaggiorazione, FatturaElettronica.Validators.ScontoMaggiorazioneValidator>
    {
        [TestMethod]
        public void TipoIsRequired()
        {
            AssertRequired(x => x.Tipo);
        }

        [TestMethod]
        public void TipoOnlyAcceptsTableValues()
        {
            // Necessario per non incappare nell'errore 00437.
            Challenge.Importo = 1;

            AssertOnlyAcceptsTableValues<FatturaElettronica.Tabelle.ScontoMaggiorazione>(x => x.Tipo);
        }

        [TestMethod]
        public void TipoValidateAgainstError00437()
        {
            Challenge.Tipo = "SC";

            Challenge.Importo = null;
            Challenge.Percentuale = null;
            var result = Validator.TestValidate(Challenge);
            result.ShouldHaveValidationErrorFor(x => x.Tipo).WithErrorCode("00437");

            Challenge.Importo = null;
            Challenge.Percentuale = 0;
            result = Validator.TestValidate(Challenge);
            result.ShouldNotHaveValidationErrorFor(x => x.Tipo);
            
            Challenge.Importo = 0;
            Challenge.Percentuale = null;
            result = Validator.TestValidate(Challenge);
            result.ShouldNotHaveValidationErrorFor(x => x.Tipo);
        }
        
        [TestMethod]
        public void Importo()
        {
            AssertDecimalType(x => x.Importo, 8, 19);
        }
        [TestMethod]
        public void Percentuale()
        {
            foreach (var percentuale in new decimal?[] { null, 0, 0.01m, 99.99m, 100 })
            {
                Challenge.Percentuale = percentuale;
                Validator.TestValidate(Challenge).ShouldNotHaveValidationErrorFor(x => x.Percentuale);
            }

            // RateType ammette valori tra 0 e 100, con due decimali (#448).
            foreach (var percentuale in new decimal?[] { -0.01m, 0.001m, 100.01m, 140 })
            {
                Challenge.Percentuale = percentuale;
                Validator.TestValidate(Challenge).ShouldHaveValidationErrorFor(x => x.Percentuale);
            }
        }
    }
}