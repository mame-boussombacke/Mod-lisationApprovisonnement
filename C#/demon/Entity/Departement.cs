using System.Collections.Generic;

namespace demon.Entity
{
    public class Departement
    {
        private static int compteur = 1; // pour auto-incrémenter les IDs
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Employe> Employes { get; set; } = new List<Employe>();

        // Constructeur sans paramètres
        public Departement()
        {
            Id = compteur++;
            Name = "Inconnu";
        }

        // Constructeur avec nom
        public Departement(string name)
        {
            Id = compteur++;
            Name = name;
        }

        // Constructeur complet avec ID personnalisé
        public Departement(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Méthode ToString()
        public override string ToString()
        {
            return $"Departement[Id={Id}, Name={Name}, Nbre Employe={Employes.Count}]";
        }
    }
}
