using System;
using System.Collections.Generic;
using System.Linq;

namespace suivitvaccin
{
    public class GestionnaireVaccin
    {
        private BaseDeDonnees _db;
        public GestionnaireVaccin(BaseDeDonnees db) { _db = db; }

        public Maman EnregistrerMaman(string nom, string email)
        {
            var maman = new Maman { Nom = nom, Email = email };
            _db.SauvegarderMaman(maman);
            return maman;
        }

        public void EnregistrerEnfant(string nom, DateTime naissance, Guid mamanId)
        {
            var enfant = new Enfant { Nom = nom, DateNaissance = naissance, MamanId = mamanId };
            _db.SauvegarderEnfant(enfant);

            // On récupère la liste des vaccins depuis la table de référence (XAMPP)
            var calendrierRef = _db.ChargerVaccinsReference();

            foreach (var v in calendrierRef)
            {
                var suivi = new SuiviVaccin
                {
                    EnfantId = enfant.Id,
                    NomVaccin = v.Nom,
                    DatePrevue = enfant.DateNaissance.AddMonths(v.MoisApresNaissance)
                };
                _db.SauvegarderSuivi(suivi);
            }
        }

        public void VerifierEtEnvoyerRappels()
        {
            // On récupère les suivis qui n'ont pas encore reçu de rappel
            var suivisAnotifier = _db.ChargerSuivisAnotifier();

            foreach (var s in suivisAnotifier)
            {
                // Si la date est dans les 3 jours
                if ((s.DatePrevue - DateTime.Now).TotalDays <= 3)
                {
                    var maman = _db.TrouverMamanParEnfant(s.EnfantId);
                    var enfantNom = _db.TrouverNomEnfant(s.EnfantId);

                    if (maman != null)
                    {
                        EmailService.EnvoyerRappel(maman.Email, enfantNom, s.NomVaccin, s.DatePrevue);
                        _db.MarquerRappelEnvoye(s.IdSql); // On met à jour MySQL
                    }
                }
            }
        }
    }
}