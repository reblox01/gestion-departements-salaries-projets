using DESKTOP_HGMOAAO.Models;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_HGMOAAO.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Departements.AnyAsync())
                return;

            var info = new Departement { Code = "INFO", Nom = "Informatique", Ville = "Tunis" };
            var meca = new Departement { Code = "MECA", Nom = "Mécanique", Ville = "Sousse" };
            var gest = new Departement { Code = "GEST", Nom = "Gestion", Ville = "Sfax" };
            context.Departements.AddRange(info, meca, gest);
            await context.SaveChangesAsync();

            var s1 = new Salarie { Matricule = "MAT001", Nom = "Ben Ali", Prenom = "Ahmed", Email = "a.benali@exemple.tn", DateEmbauche = new DateTime(2019, 9, 1), Salaire = 2400.50m, Poste = "Chef de projet", DepartementId = info.Id };
            var s2 = new Salarie { Matricule = "MAT002", Nom = "Trabelsi", Prenom = "Sonia", Email = "s.trabelsi@exemple.tn", DateEmbauche = new DateTime(2021, 3, 15), Salaire = 1850m, Poste = "Développeuse", DepartementId = info.Id };
            var s3 = new Salarie { Matricule = "MAT003", Nom = "Khelifi", Prenom = "Mohamed", Email = "m.khelifi@exemple.tn", DateEmbauche = new DateTime(2018, 1, 10), Salaire = 3100m, Poste = "Ingénieur", DepartementId = meca.Id };
            var s4 = new Salarie { Matricule = "MAT004", Nom = "Gharbi", Prenom = "Ines", Email = "i.gharbi@exemple.tn", DateEmbauche = new DateTime(2022, 6, 1), Salaire = 1600m, Poste = "Comptable", DepartementId = gest.Id };
            var s5 = new Salarie { Matricule = "MAT005", Nom = "Mansour", Prenom = "Yassine", Email = "y.mansour@exemple.tn", DateEmbauche = new DateTime(2020, 11, 20), Salaire = 2050m, Poste = "Technicien", DepartementId = meca.Id };
            context.Salaries.AddRange(s1, s2, s3, s4, s5);
            await context.SaveChangesAsync();

            context.Projets.AddRange(
                new Projet { Code = "PRJ-001", Nom = "Refonte du portail RH", DateDebut = new DateTime(2026, 1, 5), DateFin = new DateTime(2026, 6, 30), Budget = 45000m, Statut = "En cours", Description = "Modernisation du portail ressources humaines.", ResponsableId = s1.Id },
                new Projet { Code = "PRJ-002", Nom = "Application mobile de pointage", DateDebut = new DateTime(2026, 2, 1), DateFin = null, Budget = 28000m, Statut = "En cours", Description = "Pointage des salariés via smartphone.", ResponsableId = s2.Id },
                new Projet { Code = "PRJ-003", Nom = "Maintenance ligne de production", DateDebut = new DateTime(2025, 9, 1), DateFin = new DateTime(2025, 12, 20), Budget = 12000m, Statut = "Terminé", Description = "Révision annuelle des machines.", ResponsableId = s3.Id },
                new Projet { Code = "PRJ-004", Nom = "Audit comptable 2025", DateDebut = new DateTime(2025, 10, 15), DateFin = new DateTime(2026, 1, 15), Budget = 8500m, Statut = "Terminé", Description = "Audit des comptes de l'exercice 2025.", ResponsableId = s4.Id },
                new Projet { Code = "PRJ-005", Nom = "Migration ERP", DateDebut = new DateTime(2026, 3, 1), DateFin = new DateTime(2026, 12, 31), Budget = 96000m, Statut = "Suspendu", Description = "Migration vers le nouvel ERP.", ResponsableId = s5.Id },
                new Projet { Code = "PRJ-006", Nom = "Formation sécurité", DateDebut = new DateTime(2026, 4, 10), DateFin = new DateTime(2026, 4, 30), Budget = 3500m, Statut = "En cours", Description = "Sensibilisation à la sécurité informatique.", ResponsableId = null }
            );
            await context.SaveChangesAsync();
        }
    }
}
