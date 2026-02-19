using System;
using System.Collections.Generic;

namespace suivitvaccin
{
    public class Maman
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nom { get; set; }
        public string Email { get; set; }
    }

    public class Enfant
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid MamanId { get; set; }
        public string Nom { get; set; }
        public DateTime DateNaissance { get; set; }
    }

    public class VaccinReference
    {
        public string Nom { get; set; }
        public int MoisApresNaissance { get; set; }
    }

    public class SuiviVaccin
    {
        public Guid EnfantId { get; set; }
        public string NomVaccin { get; set; }
        public DateTime DatePrevue { get; set; }
        public bool EstFait { get; set; } = false;
        public bool RappelEnvoye { get; set; } = false;
        public int IdSql { get; internal set; }
    }
}
