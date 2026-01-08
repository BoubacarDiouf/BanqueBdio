using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banque;

namespace BanqueTests
{
    [TestClass]
    public sealed class CompteBancaireTests
    {
        [TestMethod]
        public void VerifierDébitCompteCorrect()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantDébit = 400000;
            const double soldeAttendu = 100000;
            var cb = new CompteBancaire(nomClient: "Pr Ibrahima Fall", soldeInitial);

            // Act
            cb.Debiter(montantDébit);

            // Assert
            Assert.AreEqual(soldeAttendu, cb.Solde, delta: 0.001, message: "Compte débité incorrectement");
        }

        [TestMethod]
        public void DebiterMontantNégatifSouLèveApplicationException()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantDébit = -400000;
            var cb = new CompteBancaire(nomClient: "Pr Ibrahima NGom", soldeInitial);
            
            // Act
            void Action() => cb.Debiter(montantDébit);

            // Assert
            var ex = Assert.Throws<ApplicationException>(Action);
            Assert.AreEqual("Le montant retiré doit être Positif", ex.Message);
        }

        [TestMethod]
        public void VerifierCreditCompteCorrect()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantCredit = 100000;
            const double soldeAttendu = 600000;
            var cb = new CompteBancaire("Fatima Sow", soldeInitial);

            // Act
            cb.Créditer(montantCredit);

            // Assert
            Assert.AreEqual(soldeAttendu, cb.Solde, delta: 0.001, message: "Compte crédité incorrectement");
        }

        [TestMethod]
        public void CrediterMontantNegatifSouleveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantCredit = -100000;
            var cb = new CompteBancaire("Aïssatou Ba", soldeInitial);

            // Act & Assert
            void Action() => cb.Créditer(montantCredit);
            Assert.Throws<ArgumentOutOfRangeException>(Action);
        }

        [TestMethod]
        public void DebiterMontantSuperiorAuSoldeSouleveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitial = 200000;
            const double montantDebit = 300000;
            var cb = new CompteBancaire("Moussa Diallo", soldeInitial);

            // Act & Assert
            void Action() => cb.Debiter(montantDebit);
            Assert.Throws<ArgumentOutOfRangeException>(Action);
        }

        [TestMethod]
        public void CrediterMontantZeroSouleveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantCredit = 0;
            var cb = new CompteBancaire("Aminata Sall", soldeInitial);

            // Act & Assert
            void Action() => cb.Créditer(montantCredit);
            Assert.Throws<ArgumentOutOfRangeException>(Action);
        }

        [TestMethod]
        public void DebiterCompteBloqueSouleveException()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantDebit = 100000;
            var cb = new CompteBancaire("Omar Sane", soldeInitial);
            cb.BloquerCompte();

            // Act & Assert
            void Action() => cb.Debiter(montantDebit);
            var ex = Assert.Throws<Exception>(Action);
            Assert.AreEqual("Compte Bloqué", ex.Message);
        }

        [TestMethod]
        public void VerifierVirementCompteCorrect()
        {
            // Arrange
            var source = new CompteBancaire("Source", 500000);
            var destination = new CompteBancaire("Destination", 200000);
            const double montantVirement = 100000;

            // Act
            source.Virement(destination, montantVirement);

            // Assert
            Assert.AreEqual(400000, source.Solde, delta: 0.001);
            Assert.AreEqual(300000, destination.Solde, delta: 0.001);
        }
    }
}
