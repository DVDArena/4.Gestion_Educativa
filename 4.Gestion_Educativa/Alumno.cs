using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.Gestion_Educativa
{
    internal class Alumno : Persona
    {
        protected int legajo;
        protected double promedio;

        public Alumno() { }

        public Alumno(int id, string nombre, int edad, int legajo, double promedio)
            : base(id, nombre, edad)
        {
            this.legajo = legajo;
            this.promedio = promedio;
        }

        public int Legajo { get => legajo; set => legajo = value; }
        public double Promedio { get => promedio; set => promedio = value; }

        public override void mostrar()
        {
            Console.WriteLine("alumno id: " + id + " nombre: " + nombre + " edad: " + edad + " legajo: " + legajo + " promedio: " + promedio);
        }
    }
}
