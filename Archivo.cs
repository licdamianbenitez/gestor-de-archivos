using System;

namespace ModeloParcialCarpetas
{
    public sealed class ValueError : Exception
    {
        public ValueError(string mensaje) : base(mensaje) { }
    }

    public sealed class Archivo
    {
        private readonly string nombre;
        private readonly string extension;
        private readonly int tamanio;

        public Archivo(string nombre, int tamanio, string extension)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede quedar vacío.");
            nombre = nombre.Trim();
            foreach (char letra in nombre)
                if (!char.IsLetterOrDigit(letra) && letra != ' ' && letra != '-' && letra != '_')
                    throw new ArgumentException("El nombre admite letras, números, espacios, guiones y guiones bajos.");
            if (string.IsNullOrWhiteSpace(extension))
                throw new ArgumentException("La extensión no puede quedar vacía.");
            extension = extension.Trim();
            if (extension.StartsWith(".", StringComparison.Ordinal)) extension = extension.Substring(1);
            if (extension.Length == 0)
                throw new ArgumentException("La extensión no puede quedar vacía.");
            foreach (char letra in extension)
                if (!char.IsLetterOrDigit(letra))
                    throw new ArgumentException("La extensión admite solamente letras y números.");
            if (tamanio < 0)
                throw new ValueError("El tamaño debe ser un entero no negativo.");
            this.nombre = nombre;
            this.tamanio = tamanio;
            this.extension = extension.ToLowerInvariant();
        }

        public string Nombre { get { return nombre; } }
        public int Tamanio { get { return tamanio; } }
        public string Extension { get { return extension; } }
        public string NombreCompleto { get { return nombre + "." + extension; } }

        public void Mostrar()
        {
            Console.WriteLine(NombreCompleto + " | Tamaño: " + tamanio + " bytes");
        }
    }
}
