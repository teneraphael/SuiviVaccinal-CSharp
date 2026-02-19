using System;
using System.Net;
using System.Net.Mail;

namespace suivitvaccin
{
    public static class EmailService
    {
        public static void EnvoyerRappel(string emailMaman, string nomEnfant, string nomVaccin, DateTime date)
        {
            // 1. Vos informations de configuration
            string monEmail = "votre-adresse@gmail.com"; // REMPLACEZ ICI
            string monMotDePasseApp = "votre-code-16-lettres"; // REMPLACEZ ICI (le code de l'étape 1)

            try
            {
                // 2. Configuration du client Gmail
                var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(monEmail, monMotDePasseApp),
                    EnableSsl = true
                };

                // 3. Création du message
                var mail = new MailMessage();
                mail.From = new MailAddress(monEmail, "Service de Suivi Vaccinal");
                mail.To.Add(emailMaman);
                mail.Subject = $"Rappel important : Vaccin pour {nomEnfant}";

                mail.Body = $@"
                    Bonjour,

                    Ceci est un rappel automatique pour la santé de votre enfant.
                    Le vaccin : {nomVaccin}
                    Est prévu pour le : {date:dd/MM/yyyy}

                    Merci de vous rapprocher de votre centre de santé.
                    Cordialement,
                    Votre assistant de santé.";

                mail.IsBodyHtml = false;

                // 4. Envoi réel
                client.Send(mail);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[REEL] Email envoyé avec succès à {emailMaman}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERREUR SMTP] Impossible d'envoyer l'email : {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}