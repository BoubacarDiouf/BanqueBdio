using System;

namespace Banque
{
    public class CompteBancaire
    {
        private readonly string? _nomClient;
        private bool _bloqué = false;

        private CompteBancaire() { }

        public CompteBancaire(string nomClient, double solde)
        {
            _nomClient = nomClient;
            Solde = solde;
        }

        public double Solde { get; private set; }

        public void Debiter(double montant)
        {
            if (_bloqué)
            {
                throw new Exception("Compte Bloqué");
            }
            ArgumentOutOfRangeException.ThrowIfGreaterThan(montant, other: Solde);
            if (montant < 0)
            {
                throw new ApplicationException("Le montant retiré doit être Positif");
            }
            Solde -= montant; // soustraire le montant
        }

        public void Créditer(double montant)
        {
            if (_bloqué)
            {
                throw new Exception("Compte Bloqué");
            }
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montant);
            Solde += montant;
        }

        public void Virement(CompteBancaire destinataire, double montant)
        {
            this.Debiter(montant);
            destinataire.Créditer(montant);
        }

        public void BloquerCompte() { _bloqué = true; }

        public void DebloquerCompte() { _bloqué = false; }

        public static void Main()
        {
            var cb = new CompteBancaire(nomClient: "Pr Mamadou Samba Camara", solde: 500000);
            cb.Créditer(montant: 1000000);
            cb.Debiter(montant: 500000);
            Console.WriteLine($"Solde disponible : {cb.Solde}");
        }
    }
}