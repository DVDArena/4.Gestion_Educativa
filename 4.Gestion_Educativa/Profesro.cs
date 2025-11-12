using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.Gestion_Educativa
{
    internal class Profesor : Persona
    {
        protected string materia;
        protected decimal sueldo;

        public Profesor() { }

        public Profesor(int id, string nombre, int edad, string materia, decimal sueldo)
            : base(id, nombre, edad)
        {
            this.materia = materia;
            this.sueldo = sueldo;
        }

        public string Materia { get => materia; set => materia = value; }
        public decimal Sueldo { get => sueldo; set => sueldo = value; }

        public override void mostrar()
        {
            Console.WriteLine("profesor id: " + id + " nombre: " + nombre + " edad: " + edad + " materia: " + materia + " sueldo: " + sueldo);
        }
    }
}

