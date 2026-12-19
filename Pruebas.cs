using System;
using System.IO;

namespace ModeloParcialCarpetas
{
    public static partial class Program
    {
        private static int verificaciones;

        private static void Verificar(bool resultado, string caso)
        {
            if (!resultado) throw new Exception("Falló: " + caso);
            verificaciones++;
        }

        private static void VerificarExcepcion<T>(Action accion, string caso) where T : Exception
        {
            try { accion(); }
            catch (T) { verificaciones++; return; }
            throw new Exception("No se lanzó la excepción esperada: " + caso);
        }

        private static int Probar()
        {
            try
            {
                CarpetaCompartida carpeta = new CarpetaCompartida("Prueba", true);
                Archivo apunte = new Archivo("apunte", 16, ".TXT");
                Archivo foto = new Archivo("foto", 32, "jpg");
                Verificar(apunte.Extension == "txt", "normalización");
                Verificar(carpeta.GuardarArchivo(apunte), "guardar");
                Verificar(!carpeta.GuardarArchivo(new Archivo("APUNTE", 9, "txt")), "duplicado del mismo nombre completo");
                Verificar(carpeta.AgregarArchivo(foto), "agregar básico");
                Verificar(!carpeta.AgregarArchivo(new Archivo("FOTO", 90, "JPG")), "duplicado desde alta básica");
                Verificar(carpeta.CantArchivos() == 2 && carpeta.Tamanio == 48, "cantidad y total");
                Verificar(carpeta.ExisteArchivo(" APUNTE.TXT "), "buscar sin importar mayúsculas");
                Verificar(carpeta.VerArchivo(0) == apunte, "ver por posición");
                VerificarExcepcion<ArgumentOutOfRangeException>(delegate { carpeta.VerArchivo(2); }, "posición inválida");
                Verificar(!carpeta.EliminarArchivo(new Archivo("no existente", 48, "txt")), "eliminar ausente");
                Verificar(carpeta.EliminarArchivo(apunte), "eliminar");
                Verificar(!carpeta.ExisteArchivo("apunte.txt") && carpeta.Tamanio == 32, "total y búsqueda después de eliminar");
                VerificarExcepcion<ValueError>(delegate { new Archivo("invalido", -1, "txt"); }, "tamaño no negativo");
                VerificarExcepcion<ArgumentException>(delegate { new Archivo("invalido", 1, "."); }, "extensión vacía");
                CarpetaCompartida lectura = new CarpetaCompartida("Lectura", false);
                VerificarExcepcion<InvalidOperationException>(delegate { lectura.GuardarArchivo(apunte); }, "permiso guardar");
                VerificarExcepcion<InvalidOperationException>(delegate { lectura.AgregarArchivo(apunte); }, "permiso agregar");
                VerificarExcepcion<InvalidOperationException>(delegate { lectura.EliminarArchivo(apunte); }, "permiso eliminar");
                CarpetaCompartida[] demo = CargarDemo();
                Verificar(demo[0].CantArchivos() + demo[1].CantArchivos() == 10, "diez archivos");
                TextWriter salida = Console.Out;
                using (StringWriter captura = new StringWriter())
                {
                    try
                    {
                        Console.SetOut(captura);
                        Verificar(MostrarTxtRecursivo(demo[0], 0, demo[0].CantArchivos()) == 4, "cuatro txt");
                        Verificar(MostrarTxtRecursivo(lectura, 0, 0) == 0, "recursión en vacío");
                    }
                    finally { Console.SetOut(salida); }
                    string txt = captura.ToString();
                    Verificar(txt.Contains("apunte.txt") && txt.Contains("tarea.txt") && !txt.Contains("contrato.pdf"), "filtro de salida");
                }
                Console.WriteLine(verificaciones + " verificaciones correctas.");
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
        }
    }
}
