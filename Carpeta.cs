using System;
using System.Collections.Generic;

namespace ModeloParcialCarpetas
{
    public class Carpeta
    {
        private readonly string nombre;
        private long tamanio;
        private readonly List<Archivo> archivos;
        private readonly HashSet<string> nombres;

        public Carpeta(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("La carpeta necesita un nombre.");
            this.nombre = nombre.Trim();
            archivos = new List<Archivo>();
            nombres = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public string Nombre { get { return nombre; } }
        public long Tamanio { get { return tamanio; } }

        public virtual bool AgregarArchivo(Archivo archivo)
        {
            if (archivo == null) throw new ArgumentNullException("archivo");
            if (!nombres.Add(archivo.NombreCompleto)) return false;
            archivos.Add(archivo);
            tamanio += archivo.Tamanio;
            return true;
        }

        public virtual bool EliminarArchivo(Archivo archivo)
        {
            if (archivo == null || !archivos.Remove(archivo)) return false;
            nombres.Remove(archivo.NombreCompleto);
            tamanio -= archivo.Tamanio;
            return true;
        }

        public bool ExisteArchivo(string nombreCompleto)
        {
            return nombreCompleto != null && nombres.Contains(nombreCompleto.Trim());
        }

        public int CantArchivos() { return archivos.Count; }

        public Archivo VerArchivo(int posicion)
        {
            if (posicion < 0 || posicion >= archivos.Count)
                throw new ArgumentOutOfRangeException("posicion");
            return archivos[posicion];
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine(Nombre + ": " + CantArchivos() + " archivo(s) | " + Tamanio + " bytes");
        }
    }

    public sealed class CarpetaCompartida : Carpeta
    {
        private readonly bool escritura;

        public CarpetaCompartida(string nombre, bool escritura) : base(nombre)
        {
            this.escritura = escritura;
        }

        public string PermisoAcceso { get { return escritura ? "Lectura y escritura" : "Solo lectura"; } }

        private void VerificarEscritura()
        {
            if (!escritura) throw new InvalidOperationException("La carpeta es de solo lectura.");
        }

        public override bool AgregarArchivo(Archivo archivo)
        {
            VerificarEscritura();
            return base.AgregarArchivo(archivo);
        }

        public override bool EliminarArchivo(Archivo archivo)
        {
            VerificarEscritura();
            return base.EliminarArchivo(archivo);
        }

        public bool GuardarArchivo(Archivo archivo)
        {
            if (archivo == null) throw new ArgumentNullException("archivo");
            VerificarEscritura();
            return !ExisteArchivo(archivo.NombreCompleto) && AgregarArchivo(archivo);
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine("Permiso simulado: " + PermisoAcceso);
        }
    }
}
