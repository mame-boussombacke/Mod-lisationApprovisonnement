using System;

namespace demon.Entity
{
    public class Manager : Employe
    {
        // Constructeur
        public Manager(int id, string name, Departement departement) 
            : base(id, name, departement, Role.MANAGER)
        {
        }

        // Implémentation de la méthode abstraite
        public override void AssigneTache(string tache)
        {
            Console.WriteLine($"Manager {Name} assigne la tâche: {tache}");
        }

        // Override ToString
        public override string ToString()
        {
            return $"Manager[Id={Id}, Name={Name}, Role={RoleEmp}, Departement={Departement?.Name}]";
        }
    }
}
