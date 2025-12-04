namespace demon.Entity
{
    public enum Level
    {
        JUNIOR,
        MID,
        SENIOR
    }

    public class Developper : Employe
    {
        public Level LevelDev { get; set; }

        // Constructeur par défaut
        public Developper() : base()
        {
            LevelDev = Level.JUNIOR;
            RoleEmp = Role.DEVELOPER;
        }

        // Constructeur avec paramètres
        public Developper(int id, string name, Departement dept, Level level) 
            : base(id, name, dept, Role.DEVELOPER)
        {
            LevelDev = level;
        }

        // Override ToString
        public override string ToString()
        {
            return $"Developper[Id={Id}, Name={Name}, Role={RoleEmp}, Departement={Departement?.Name}, Level={LevelDev}]";
        }

        // Implémentation de la méthode abstraite
        public override void AssigneTache(string tache)
        {
            System.Console.WriteLine($"Developper {Name} travaille sur la tâche: {tache}");
        }
    }
}
