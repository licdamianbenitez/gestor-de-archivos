using System;

namespace ModeloParcialCarpetas
{
    public static partial class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-test") return Probar();
            if (args.Length != 0)
            {
                Console.Error.WriteLine("Uso: GestorArchivos [--self-test]");
                return 2;
            }
            CarpetaCompartida[] carpetas = CargarDemo();
            Console.WriteLine("Gestor de archivos de demostración. No se accede al disco.");
            try
            {
                int opcion;
                do
                {
                    Console.WriteLine("\n1. Guardar archivo | 2. Resumen | 3. Listar | 4. TXT (recursivo)");
                    Console.WriteLine("5. Agregar (método básico) | 6. Ver | 7. Eliminar | 8. Buscar | 0. Salir");
                    opcion = PedirEntero("Opción:");
                    try
                    {
                        switch (opcion)
                        {
                            case 0: break;
                            case 1: Alta(ElegirCarpeta(carpetas), true); break;
                            case 2:
                                foreach (Carpeta carpeta in carpetas) carpeta.MostrarDatos();
                                break;
                            case 3:
                                foreach (Carpeta carpeta in carpetas) Listar(carpeta);
                                break;
                            case 4:
                                Console.WriteLine("Archivos TXT:");
                                foreach (Carpeta carpeta in carpetas)
                                    if (MostrarTxtRecursivo(carpeta, 0, carpeta.CantArchivos()) == 0)
                                        Console.WriteLine(carpeta.Nombre + ": sin archivos TXT.");
                                break;
                            case 5: Alta(ElegirCarpeta(carpetas), false); break;
                            case 6: ElegirArchivo(ElegirCarpeta(carpetas), false); break;
                            case 7: ElegirArchivo(ElegirCarpeta(carpetas), true); break;
                            case 8:
                                Carpeta destino = ElegirCarpeta(carpetas);
                                Console.WriteLine(destino.ExisteArchivo(Leer("Nombre completo (ej. apunte.txt):"))
                                    ? "Archivo encontrado." : "Archivo no encontrado.");
                                break;
                            default: Console.WriteLine("Opción incorrecta."); break;
                        }
                    }
                    catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
                    catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
                } while (opcion != 0);
            }
            catch (System.IO.EndOfStreamException) { }
            Console.WriteLine("Fin del programa.");
            return 0;
        }

        private static string Leer(string mensaje)
        {
            Console.WriteLine(mensaje);
            string texto = Console.ReadLine();
            if (texto == null) throw new System.IO.EndOfStreamException();
            return texto.Trim();
        }

        private static int PedirEntero(string mensaje)
        {
            int valor;
            while (!int.TryParse(Leer(mensaje), out valor))
                Console.WriteLine("Ingresá un número entero.");
            return valor;
        }

        private static int PedirTamanioValido()
        {
            while (true)
            {
                try
                {
                    int valor;
                    if (!int.TryParse(Leer("Tamaño en bytes:"), out valor) || valor < 0)
                        throw new ValueError("El tamaño debe ser un entero no negativo.");
                    return valor;
                }
                catch (ValueError ex) { Console.WriteLine(ex.Message); }
            }
        }

        private static CarpetaCompartida ElegirCarpeta(CarpetaCompartida[] carpetas)
        {
            for (int i = 0; i < carpetas.Length; i++)
                Console.WriteLine((i + 1) + ". " + carpetas[i].Nombre);
            int opcion = PedirEntero("Carpeta:");
            if (opcion < 1 || opcion > carpetas.Length)
                throw new ArgumentException("Carpeta incorrecta; no se hicieron cambios.");
            return carpetas[opcion - 1];
        }

        private static void Alta(CarpetaCompartida carpeta, bool usarGuardar)
        {
            string nombre = Leer("Nombre sin extensión:");
            int tamanio = PedirTamanioValido();
            string extension = Leer("Extensión:");
            Archivo nuevo = new Archivo(nombre, tamanio, extension);
            bool agregado = usarGuardar ? carpeta.GuardarArchivo(nuevo) : carpeta.AgregarArchivo(nuevo);
            Console.WriteLine(agregado ? "Archivo agregado correctamente." : "Ya existe un archivo con ese nombre y extensión.");
        }

        private static void Listar(Carpeta carpeta)
        {
            Console.WriteLine(carpeta.Nombre + ":");
            if (carpeta.CantArchivos() == 0) Console.WriteLine("No hay archivos.");
            for (int i = 0; i < carpeta.CantArchivos(); i++)
            {
                Console.Write(i + ": ");
                carpeta.VerArchivo(i).Mostrar();
            }
        }

        private static void ElegirArchivo(Carpeta carpeta, bool eliminar)
        {
            Listar(carpeta);
            if (carpeta.CantArchivos() == 0) return;
            int posicion = PedirEntero("Posición:");
            if (posicion < 0 || posicion >= carpeta.CantArchivos())
                throw new ArgumentException("Posición inválida.");
            Archivo elegido = carpeta.VerArchivo(posicion);
            if (!eliminar) elegido.Mostrar();
            else if (carpeta.EliminarArchivo(elegido)) Console.WriteLine("Archivo eliminado correctamente.");
        }

        // Partición recursiva del rango [inicio, fin); conserva el orden sin una llamada
        // apilada por archivo. El recorrido vive en la aplicación, no en Carpeta.
        private static int MostrarTxtRecursivo(Carpeta carpeta, int inicio, int fin)
        {
            if (fin == inicio) return 0;
            if (fin - inicio == 1)
            {
                Archivo archivo = carpeta.VerArchivo(inicio);
                if (archivo.Extension != "txt") return 0;
                Console.WriteLine(carpeta.Nombre + " / " + archivo.NombreCompleto);
                return 1;
            }
            int mitad = inicio + (fin - inicio) / 2;
            return MostrarTxtRecursivo(carpeta, inicio, mitad) + MostrarTxtRecursivo(carpeta, mitad, fin);
        }

        private static CarpetaCompartida[] CargarDemo()
        {
            CarpetaCompartida documentos = new CarpetaCompartida("Carpeta TXT", true);
            CarpetaCompartida multimedia = new CarpetaCompartida("Carpeta JPG", true);
            documentos.GuardarArchivo(new Archivo("apunte", 1200, "txt"));
            multimedia.GuardarArchivo(new Archivo("foto", 3500, "jpg"));
            documentos.GuardarArchivo(new Archivo("resumen", 900, "txt"));
            documentos.GuardarArchivo(new Archivo("tabla", 2100, "xlsx"));
            multimedia.GuardarArchivo(new Archivo("presentacion", 5000, "pptx"));
            documentos.GuardarArchivo(new Archivo("notas", 700, "txt"));
            documentos.GuardarArchivo(new Archivo("contrato", 1800, "pdf"));
            multimedia.GuardarArchivo(new Archivo("imagen", 2600, "png"));
            documentos.GuardarArchivo(new Archivo("tarea", 1100, "txt"));
            multimedia.GuardarArchivo(new Archivo("video", 8000, "mp4"));
            return new CarpetaCompartida[] { documentos, multimedia };
        }
    }
}
