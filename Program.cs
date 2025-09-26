using System;

namespace AdministradorDeInstancias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creamos un arreglo de 4 máquinas virtuales
            MaquinaVirtual[] maquinas = new MaquinaVirtual[4];

            // Dos máquinas de tipo ProcesoDatos
            maquinas[0] = new ProcesoDatos("Proceso1", "1.0", "Linux", 0, "Origen1", "Destino1");
            maquinas[1] = new ProcesoDatos("Proceso2", "1.1", "Linux", 0, "Origen2", "Destino2");

            // Dos máquinas de tipo Aplicacion
            maquinas[2] = new Aplicacion("App1", "3.0", "Windows", 0, "C#", "10", "BaseDeDatos1");
            maquinas[3] = new Aplicacion("App2", "3.5", "Windows", 0, "Python", "3.9", "BaseDeDatos2");

            Console.WriteLine("Levantando máquinas:\n");

            // Levantamos todas
            for (int i = 0; i < maquinas.Length; i++)
            {
                maquinas[i].Levantar(); // Cada tipo tiene su forma de levantarse
                Console.WriteLine("Estado actual: " + maquinas[i].ObtenerEstado());
                Console.WriteLine();
            }

            Console.WriteLine("Bajando máquinas:\n");

            // Bajamos todas
            for (int i = 0; i < maquinas.Length; i++)
            {
                maquinas[i].Bajar();
                Console.WriteLine("Estado actual: " + maquinas[i].ObtenerEstado());
                Console.WriteLine();
            }

            Console.WriteLine("Fin del programa.");
        }
    }

    // Clase base abstracta
    abstract class MaquinaVirtual
    {
        protected string nombre;
        protected string version;
        protected string sistemaOperativo;
        protected int estado; // 0 = apagada, 1 = encendida

        // Constructor para asignar los valores
        public MaquinaVirtual(string nom, string ver, string so, int est)
        {
            nombre = nom;
            version = ver;
            sistemaOperativo = so;
            estado = est;
        }

        // Método abstracto que las hijas deben completar
        public abstract void Levantar();

        // Método para bajar la máquina
        public void Bajar()
        {
            estado = 0;
            Console.WriteLine("La máquina " + nombre + " fue bajada.");
        }

        // Devuelve "up" o "down"
        public string ObtenerEstado()
        {
            if (estado == 1)
            {
                return "up";
            }
            else
            {
                return "down";
            }
        }
    }

    // Subclase para máquinas de procesamiento de datos
    class ProcesoDatos : MaquinaVirtual
    {
        private string datosOrigen;
        private string datosDestino;

        // Constructor
        public ProcesoDatos(string nom, string ver, string so, int est, string origen, string destino)
            : base(nom, ver, so, est)
        {
            datosOrigen = origen;
            datosDestino = destino;
        }

        // Método para levantar la máquina
        public override void Levantar()
        {
            // Solo la levantamos si los datos están definidos
            if (datosOrigen != "" && datosDestino != "")
            {
                estado = 1;
                Console.WriteLine("La máquina " + nombre + " fue levantada.");
                Console.WriteLine("Datos de origen: " + datosOrigen);
                Console.WriteLine("Datos de destino: " + datosDestino);
            }
            else
            {
                Console.WriteLine("Error: Faltan datos de origen o destino.");
            }
        }
    }

    // Subclase para máquinas de aplicación
    class Aplicacion : MaquinaVirtual
    {
        private string lenguaje;
        private string versionLenguaje;
        private string baseDatos;

        // Constructor
        public Aplicacion(string nom, string ver, string so, int est, string leng, string verLeng, string bd)
            : base(nom, ver, so, est)
        {
            lenguaje = leng;
            versionLenguaje = verLeng;
            baseDatos = bd;
        }

        // Método para levantar la máquina
        public override void Levantar()
        {
            // Solo se levanta si todo está definido
            if (lenguaje != "" && versionLenguaje != "" && baseDatos != "")
            {
                estado = 1;
                Console.WriteLine("La máquina " + nombre + " fue levantada.");
                Console.WriteLine("Lenguaje: " + lenguaje + " versión " + versionLenguaje);
                Console.WriteLine("Base de datos: " + baseDatos);
            }
            else
            {
                Console.WriteLine("Error: Faltan datos del lenguaje o base de datos.");
            }
        }
    }
}
