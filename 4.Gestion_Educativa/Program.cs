namespace _4.Gestion_Educativa

{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Persona> personas = new List<Persona>();

            personas.Add(new Alumno(1, "lisa", 18, 2163, 4));
            personas.Add(new Profesor(2, "homero", 40, "lengua y literatura", 1000000m));

            Console.WriteLine("listado gral");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            AgregarPersona(new Alumno(3, "bart", 19, 2164, 7));

            Console.WriteLine("listado gral despues de agregar nuevo alumno");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            ModificarPersona(1, 20); 

            Console.WriteLine("listado gral despues de modificar edad");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            EliminarPersona(2);

            Console.WriteLine("listado general despues de eliminar persona");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            void AgregarPersona(Persona per)
            {
                personas.Add(per);
            }

            void ModificarPersona(int id, int nuevaEdad)
            {
                foreach (Persona p in personas)
                {
                    if (p.Id == id)
                    {
                        p.Edad = nuevaEdad;
                    }
                }
            }

            void EliminarPersona(int id)
            {
                Persona aEliminar = null;
                foreach (Persona p in personas)
                {
                    if (p.Id == id) aEliminar = p;
                }
                if (aEliminar != null) personas.Remove(aEliminar);
            }
        }
    }
}

