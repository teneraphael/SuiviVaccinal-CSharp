using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace suivitvaccin
{
    class Program
    {
        // On initialise la connexion MySQL
        static BaseDeDonnees db = new BaseDeDonnees();
        static GestionnaireVaccin gestionnaire = new GestionnaireVaccin(db);

        static void Main(string[] args)
        {
            // Lancement du moteur de surveillance (Thread séparé)
            Task.Run(() => SurveillerEtNotifier());

            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.WriteLine("=== GESTION VACCINALE (Connecté à XAMPP) ===");
                Console.WriteLine("1. Enregistrer une Maman");
                Console.WriteLine("2. Enregistrer un Enfant");
                Console.WriteLine("3. Consulter les calendriers");
                Console.WriteLine("4. Quitter");
                Console.Write("\nVotre choix : ");

                string choix = Console.ReadLine();
                switch (choix)
                {
                    case "1":
                        MenuMaman();
                        break;
                    case "2":
                        MenuEnfant();
                        break;
                    case "3":
                        MenuCalendrier();
                        break;
                    case "4":
                        continuer = false;
                        break;
                }
            }
        }

        static void MenuMaman()
        {
            Console.Write("Nom de la maman : ");
            string nom = Console.ReadLine();
            Console.Write("Email : ");
            string email = Console.ReadLine();

            gestionnaire.EnregistrerMaman(nom, email);
            Console.WriteLine("\n[OK] Maman enregistrée dans MySQL !");
            Console.ReadKey();
        }

        static void MenuEnfant()
        {
            // On récupère la liste des mamans depuis MySQL pour choisir
            List<Maman> mamans = db.ChargerMamans();

            if (mamans.Count == 0)
            {
                Console.WriteLine("Erreur : Aucune maman en base !");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nSélectionnez la maman :");
            for (int i = 0; i < mamans.Count; i++)
                Console.WriteLine($"{i} - {mamans[i].Nom} ({mamans[i].Email})");

            Console.Write("Index : ");
            int index = int.Parse(Console.ReadLine());

            Console.Write("Nom de l'enfant : ");
            string nomE = Console.ReadLine();
            Console.Write("Naissance (JJ/MM/AAAA) : ");
            DateTime dnais = DateTime.Parse(Console.ReadLine());

            gestionnaire.EnregistrerEnfant(nomE, dnais, mamans[index].Id);
            Console.WriteLine("\n[OK] Enfant et calendrier créés !");
            Console.ReadKey();
        }

        static void MenuCalendrier()
        {
            // On pourrait faire une requête JOIN complexe, 
            // mais pour tester, on affiche tout le contenu de la table 'suivis'
            db.AfficherToutLeSuivi();
            Console.ReadKey();
        }

        static void SurveillerEtNotifier()
        {
            while (true)
            {
                // Appelle la fonction de vérification des dates qu'on a créée dans GestionnaireVaccin
                gestionnaire.VerifierEtEnvoyerRappels();

                // On vérifie toutes les heures (3600000 ms) 
                // ou toutes les minutes pour tes tests (60000 ms)
                Thread.Sleep(60000);
            }
        }
    }
}