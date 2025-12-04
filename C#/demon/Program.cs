using System;
using demon.Entity;

namespace demon
{
    class Program
    {
        static void Main(string[] args)
        {
            // Création d'un département
            Departement dept = new Departement();
            dept.Id = 101;
            dept.Name = "Research and Development";
            Console.WriteLine(dept.ToString());

            // Création d'un manager
            Manager mgr = new Manager(1, "Alice", dept);
            Console.WriteLine(mgr.ToString());

            // Création d'un développeur
            Developper dev = new Developper();
            dev.Id = 2;
            dev.Name = "Bob";
            dev.LevelDev = Level.SENIOR;
            dev.Departement = dept;
            Console.WriteLine(dev.ToString());

            // Test assignation de tâche
            mgr.AssigneTache("Créer l'architecture du projet");
            dev.AssigneTache("Développer le module Employe");
        }
    }
}
