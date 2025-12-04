namespace demon.Entity
{
    public enum Role
    {
        MANAGER,
        DEVELOPER
    }

    public abstract class Employe
    {
        private static int compteur = 1; 
        public int Id { get; set; }
        public string Name { get; set; }
        public Departement Departement { get; set; }
        public Role RoleEmp { get; set; }

        // Constructeur sans paramètres
        public Employe()
        {
            Id = compteur++;
            Name = "Inconnu";
            Departement = new Departement();
            RoleEmp = Role.DEVELOPER;
        }

        // Constructeur avec paramètres
        public Employe(int id, string name, Departement dept, Role role)
        {
            Id = id;
            Name = name;
            Departement = dept;
            RoleEmp = role;
        }

        // Méthode ToString
        public override string ToString()
        {
            return $"Employe[Id={Id}, Name={Name}, Role={RoleEmp}, Departement={Departement?.Name}]";
        }

        // Méthode abstraite à implémenter dans les sous-classes
        public abstract void AssigneTache(string tache);

        // Affiche le rôle
        public void AfficherRole()
        {
            System.Console.WriteLine($"Role de l'employé {Name} est {RoleEmp}");
        }
    }
}
