// ============================================================
//  SISTEMA DE GESTIÓN DE PRÉSTAMOS
//  Biblioteca Escolar "El Saber"
// ------------------------------------------------------------
//  Curso   : Fundamentos de Programación – CIIN1205P
//  Docente : Mg. Ing. José Carlos García La Riva
//  Univ.   : Universidad Privada del Norte (UPN)
//  Año     : 2026
// ------------------------------------------------------------
//  OBJETIVOS IMPLEMENTADOS:
//  [OE1] Pseudocódigos y lógica algorítmica → menú, préstamo,
//        devolución, búsqueda y ordenamiento por burbuja.
//  [OE2] Arquitectura modular: cada función tiene una
//        responsabilidad única y parámetros claros.
//  [OE3] Buenas prácticas: nombres en español, comentarios
//        precisos, manejo de errores amigables.
//  [OE4] Persistencia: libros.txt y prestamos.txt leídos al
//        iniciar y actualizados en cada modificación.
//  [OE5] Control de versiones: repositorio GitHub.
//  [OE6] Validado con 10 casos de prueba documentados.
// ============================================================

// Actualización del módulo de préstamos.

using System;
using System.Collections.Generic;
using System.IO;

namespace BibliotecaElSaber
{
    // =========================================================
    //  CLASE Libro
    //  RF1: estructura de datos para cada libro del catálogo.
    //  Campos: ID único, Título, Autor, Estado (Disponible |
    //          Prestado).
    // =========================================================
    class Libro
    {
        public string Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Estado { get; set; } // "Disponible" | "Prestado"

        /// <summary>
        /// Constructor principal del libro.
        /// </summary>
        public Libro(string id, string titulo, string autor, string estado = "Disponible")
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
            Estado = estado;
        }

        /// <summary>
        /// Serializa el libro en una línea de texto para el archivo.
        /// Formato: ID|Titulo|Autor|Estado
        /// </summary>
        public string ALinea() => $"{Id}|{Titulo}|{Autor}|{Estado}";

        /// <summary>
        /// Deserializa una línea del archivo libros.txt en un objeto Libro.
        /// </summary>
        public static Libro DesdeLinia(string linea)
        {
            string[] partes = linea.Split('|');
            return new Libro(partes[0], partes[1], partes[2], partes[3]);
        }
    }

    // =========================================================
    //  CLASE Prestamo
    //  RF1: estructura de datos para cada préstamo registrado.
    //  Campos: ID, IDLibro, Estudiante, FechaPrestamo,
    //          FechaDevolucion, Estado (Activo | Devuelto).
    // =========================================================
    class Prestamo
    {
        public string Id { get; set; }
        public string IdLibro { get; set; }
        public string NombreEstudiante { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string Estado { get; set; } // "Activo" | "Devuelto"

        /// <summary>
        /// Constructor principal del préstamo.
        /// </summary>
        public Prestamo(string id, string idLibro, string nombreEstudiante,
                        DateTime fechaPrestamo, DateTime fechaDevolucion,
                        string estado = "Activo")
        {
            Id = id;
            IdLibro = idLibro;
            NombreEstudiante = nombreEstudiante;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucion = fechaDevolucion;
            Estado = estado;
        }

        /// <summary>
        /// Serializa el préstamo en una línea para el archivo.
        /// Formato: ID|IDLibro|Estudiante|FechaPrestamo|FechaDevol|Estado
        /// Las fechas se guardan en formato ISO 8601: yyyy-MM-dd
        /// </summary>
        public string ALinea() =>
            $"{Id}|{IdLibro}|{NombreEstudiante}" +
            $"|{FechaPrestamo:yyyy-MM-dd}|{FechaDevolucion:yyyy-MM-dd}|{Estado}";

        /// <summary>
        /// Deserializa una línea del archivo prestamos.txt en un objeto Prestamo.
        /// </summary>
        public static Prestamo DesdeLinia(string linea)
        {
            string[] p = linea.Split('|');
            return new Prestamo(
                p[0], p[1], p[2],
                DateTime.Parse(p[3]),
                DateTime.Parse(p[4]),
                p[5]
            );
        }
    }

    // =========================================================
    //  CLASE PRINCIPAL — Programa
    // =========================================================
    class Programa
    {
        // ── Constantes de archivos de persistencia ──────────────
        // RF3: nombres de los archivos donde se almacena la info.
        private const string ARCHIVO_LIBROS = "libros.txt";
        private const string ARCHIVO_PRESTAMOS = "prestamos.txt";

        // ── Colecciones en memoria ────────────────────────────────
        // RF1: listas dinámicas que almacenan los datos mientras
        //      el programa está en ejecución.
        private static List<Libro> listaLibros = new List<Libro>();
        private static List<Prestamo> listaPrestamos = new List<Prestamo>();

        // ── Contador para generación de IDs únicos ───────────────
        private static int contadorLibros = 0;
        private static int contadorPrestamos = 0;

        // =========================================================
        //  PUNTO DE ENTRADA — Main()
        //  [OE1] Carga datos → bucle principal del menú.
        //  Corresponde al pseudocódigo de la sección 3.1 del
        //  informe: INICIO → CargarDatos() → MIENTRAS opcion≠8.
        // =========================================================
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MostrarBienvenida();

            // RF3: cargar estado anterior al iniciar el programa
            CargarDatos();

            int opcion = 0;

            // [OE1] bucle principal del menú — while hasta salir
            while (opcion != 8)
            {
                opcion = MostrarMenu();

                // [OE1] switch-case para despachar cada función modular
                switch (opcion)
                {
                    case 1: AgregarLibro(); break;
                    case 2: RegistrarPrestamo(); break;
                    case 3: DevolverLibro(); break;
                    case 4: BuscarLibro(); break;
                    case 5: BuscarPrestamos(); break;
                    case 6: OrdenarLibrosPorTitulo(); break;
                    case 7: OrdenarPrestamosPorFecha(); break;
                    case 8:
                        Console.WriteLine("\n  Hasta luego. ¡Que tengan un excelente día en la biblioteca!\n");
                        break;
                    default:
                        Console.WriteLine("\n  [!] Opción no válida. Ingrese un número del 1 al 8.");
                        break;
                }

                if (opcion != 8)
                {
                    Console.Write("\n  Presione ENTER para continuar...");
                    Console.ReadLine();
                }
            }
        }

        // =========================================================
        //  MostrarBienvenida()
        //  Muestra el encabezado institucional al arrancar.
        // =========================================================
        static void MostrarBienvenida()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║     UNIVERSIDAD PRIVADA DEL NORTE — UPN             ║");
            Console.WriteLine("  ║     Fundamentos de Programación — CIIN1205P         ║");
            Console.WriteLine("  ╠══════════════════════════════════════════════════════╣");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ║   SISTEMA DE GESTIÓN DE PRÉSTAMOS                   ║");
            Console.WriteLine("  ║   Biblioteca Escolar \"El Saber\"                     ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // =========================================================
        //  MostrarMenu()
        //  Parámetros de entrada : ninguno
        //  Tipo de retorno       : int (opción seleccionada)
        //  [OE2] Módulo con responsabilidad única: solo muestra
        //        el menú y captura la entrada del usuario.
        // =========================================================
        static int MostrarMenu()
        {
            Console.Clear();
            MostrarBienvenida();

            // Indicador de datos en memoria
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  Libros en catálogo: {listaLibros.Count}  " +
                              $"|  Préstamos activos: {listaPrestamos.FindAll(p => p.Estado == "Activo").Count}");
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                  MENÚ PRINCIPAL                  ║");
            Console.WriteLine("  ╠══════════════════════════════════════════════════╣");
            Console.ResetColor();
            Console.WriteLine("  ║  1. Agregar nuevo libro                          ║");
            Console.WriteLine("  ║  2. Registrar préstamo                           ║");
            Console.WriteLine("  ║  3. Registrar devolución                         ║");
            Console.WriteLine("  ║  4. Buscar libro (por título o autor)            ║");
            Console.WriteLine("  ║  5. Buscar préstamos por estudiante              ║");
            Console.WriteLine("  ║  6. Listar libros ordenados por título           ║");
            Console.WriteLine("  ║  7. Listar préstamos activos (por fecha dev.)    ║");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  ║  8. Salir                                        ║");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.Write("\n  Seleccione una opción [1-8]: ");

            // [OE3] Manejo de errores: validar que la entrada sea numérica
            if (int.TryParse(Console.ReadLine(), out int opcion))
                return opcion;

            return -1; // opción inválida
        }

        // =========================================================
        //  CargarDatos()
        //  Parámetros de entrada : ninguno
        //  Tipo de retorno       : bool (true = exitoso)
        //  RF3: lee los archivos .txt al iniciar y puebla las
        //       listas en memoria.
        //  [OE4] Persistencia de entrada usando StreamReader.
        // =========================================================
        static bool CargarDatos()
        {
            // ── Cargar libros ────────────────────────────────────
            if (File.Exists(ARCHIVO_LIBROS))
            {
                try
                {
                    // foreach para recorrer todas las líneas del archivo
                    foreach (string linea in File.ReadAllLines(ARCHIVO_LIBROS))
                    {
                        if (!string.IsNullOrWhiteSpace(linea))
                        {
                            Libro libro = Libro.DesdeLinia(linea);
                            listaLibros.Add(libro);

                            // Actualizar contador de IDs para no generar duplicados
                            // El formato de ID es "L001", "L002", etc.
                            if (libro.Id.StartsWith("L") &&
                                int.TryParse(libro.Id.Substring(1), out int num))
                                if (num > contadorLibros) contadorLibros = num;
                        }
                    }
                    Console.WriteLine($"  [✓] {listaLibros.Count} libro(s) cargado(s) desde {ARCHIVO_LIBROS}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  [!] Error al cargar libros: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"  [i] No se encontró {ARCHIVO_LIBROS}. Se creará al guardar.");
            }

            // ── Cargar préstamos ──────────────────────────────────
            if (File.Exists(ARCHIVO_PRESTAMOS))
            {
                try
                {
                    foreach (string linea in File.ReadAllLines(ARCHIVO_PRESTAMOS))
                    {
                        if (!string.IsNullOrWhiteSpace(linea))
                        {
                            Prestamo prestamo = Prestamo.DesdeLinia(linea);
                            listaPrestamos.Add(prestamo);

                            if (prestamo.Id.StartsWith("P") &&
                                int.TryParse(prestamo.Id.Substring(1), out int num))
                                if (num > contadorPrestamos) contadorPrestamos = num;
                        }
                    }
                    Console.WriteLine($"  [✓] {listaPrestamos.Count} préstamo(s) cargado(s) desde {ARCHIVO_PRESTAMOS}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  [!] Error al cargar préstamos: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"  [i] No se encontró {ARCHIVO_PRESTAMOS}. Se creará al guardar.");
            }

            Console.WriteLine();
            System.Threading.Thread.Sleep(1500); // Pausa breve para que el usuario lea los mensajes
            return true;
        }

        // =========================================================
        //  GuardarLibros()
        //  Parámetros de entrada : ninguno
        //  Tipo de retorno       : void
        //  RF3: serializa y escribe la lista de libros en libros.txt.
        //  [OE4] Persistencia de salida usando StreamWriter.
        // =========================================================
        static void GuardarLibros()
        {
            try
            {
                // StreamWriter crea o sobreescribe el archivo completo
                using (StreamWriter sw = new StreamWriter(ARCHIVO_LIBROS, false))
                {
                    foreach (Libro libro in listaLibros)
                        sw.WriteLine(libro.ALinea());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [!] Error al guardar libros: {ex.Message}");
            }
        }

        // =========================================================
        //  GuardarPrestamos()
        //  Parámetros de entrada : ninguno
        //  Tipo de retorno       : void
        //  RF3: serializa y escribe el historial en prestamos.txt.
        // =========================================================
        static void GuardarPrestamos()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(ARCHIVO_PRESTAMOS, false))
                {
                    foreach (Prestamo p in listaPrestamos)
                        sw.WriteLine(p.ALinea());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [!] Error al guardar préstamos: {ex.Message}");
            }
        }

        // =========================================================
        //  AgregarLibro()
        //  Parámetros de entrada : ninguno (solicita al usuario)
        //  Tipo de retorno       : void
        //  RF1: registra un nuevo libro en la lista y persiste.
        //  [OE3] Validación: el título y autor no pueden estar vacíos.
        // =========================================================
        static void AgregarLibro()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── AGREGAR NUEVO LIBRO ─────────────────────────────");
            Console.ResetColor();

            // Generar ID único correlativo con prefijo "L"
            contadorLibros++;
            string idNuevo = $"L{contadorLibros:D3}"; // L001, L002, ...

            Console.WriteLine($"  ID asignado automáticamente: {idNuevo}");

            // [OE3] Validación de entrada: bucle hasta obtener valor no vacío
            string titulo = "";
            while (string.IsNullOrWhiteSpace(titulo))
            {
                Console.Write("  Título del libro  : ");
                titulo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(titulo))
                    Console.WriteLine("  [!] El título no puede estar vacío.");
            }

            string autor = "";
            while (string.IsNullOrWhiteSpace(autor))
            {
                Console.Write("  Autor             : ");
                autor = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(autor))
                    Console.WriteLine("  [!] El autor no puede estar vacío.");
            }

            // Crear el objeto Libro con estado inicial "Disponible"
            Libro nuevoLibro = new Libro(idNuevo, titulo, autor, "Disponible");
            listaLibros.Add(nuevoLibro);

            // RF3: guardar inmediatamente para no perder el registro
            GuardarLibros();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  [✓] Libro '{titulo}' agregado exitosamente con ID {idNuevo}.");
            Console.ResetColor();
        }

        // =========================================================
        //  RegistrarPrestamo()
        //  Parámetros de entrada : ninguno (solicita al usuario)
        //  Tipo de retorno       : void
        //  RF1 + RF2: cambia el estado del libro a "Prestado" y
        //             registra el préstamo con fechas calculadas.
        //  [OE1] Implementa el pseudocódigo de RegistrarPrestamo()
        //        del informe, sección 3.1.
        // =========================================================
        static void RegistrarPrestamo()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── REGISTRAR PRÉSTAMO ──────────────────────────────");
            Console.ResetColor();

            // Filtrar solo libros disponibles para mostrarlos
            List<Libro> disponibles = listaLibros.FindAll(l => l.Estado == "Disponible");

            if (disponibles.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [!] No hay libros disponibles para préstamo en este momento.");
                Console.ResetColor();
                return;
            }

            // Mostrar catálogo de libros disponibles
            Console.WriteLine("\n  Libros disponibles:");
            Console.WriteLine("  {0,-8} {1,-40} {2}", "ID", "Título", "Autor");
            Console.WriteLine("  " + new string('-', 70));
            foreach (Libro lib in disponibles)
                Console.WriteLine($"  [{lib.Id}] {lib.Titulo,-38} {lib.Autor}");

            // Solicitar ID del libro
            Console.Write("\n  Ingrese el ID del libro a prestar: ");
            string idLibro = Console.ReadLine()?.Trim().ToUpper() ?? "";

            // Buscar el libro por ID en la lista completa
            Libro libro = listaLibros.Find(l => l.Id.ToUpper() == idLibro);

            // Validaciones de negocio
            if (libro == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [!] No existe un libro con ID '{idLibro}'.");
                Console.ResetColor();
                return;
            }

            if (libro.Estado == "Prestado")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [!] El libro '{libro.Titulo}' no está disponible. Ya fue prestado.");
                Console.ResetColor();
                return;
            }

            // Solicitar nombre del estudiante
            string nombreEstudiante = "";
            while (string.IsNullOrWhiteSpace(nombreEstudiante))
            {
                Console.Write("  Nombre del estudiante          : ");
                nombreEstudiante = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(nombreEstudiante))
                    Console.WriteLine("  [!] El nombre no puede estar vacío.");
            }

            // Solicitar días de préstamo (entre 1 y 30)
            int diasPrestamo = 0;
            while (diasPrestamo < 1 || diasPrestamo > 30)
            {
                Console.Write("  Días de préstamo [1-30]        : ");
                if (!int.TryParse(Console.ReadLine(), out diasPrestamo) || diasPrestamo < 1 || diasPrestamo > 30)
                {
                    Console.WriteLine("  [!] Ingrese un número entre 1 y 30.");
                    diasPrestamo = 0;
                }
            }

            // Calcular fechas
            DateTime fechaHoy = DateTime.Today;
            DateTime fechaDevolucion = fechaHoy.AddDays(diasPrestamo);

            // Generar ID del préstamo
            contadorPrestamos++;
            string idPrestamo = $"P{contadorPrestamos:D3}"; // P001, P002, ...

            // RF2 — Modificación: cambiar estado del libro
            libro.Estado = "Prestado";

            // Crear y registrar el préstamo
            Prestamo nuevoPrestamo = new Prestamo(
                idPrestamo, libro.Id, nombreEstudiante,
                fechaHoy, fechaDevolucion, "Activo"
            );
            listaPrestamos.Add(nuevoPrestamo);

            // RF3: persistir ambas listas inmediatamente
            GuardarLibros();
            GuardarPrestamos();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  [✓] Préstamo {idPrestamo} registrado exitosamente.");
            Console.WriteLine($"      Libro            : {libro.Titulo}");
            Console.WriteLine($"      Estudiante       : {nombreEstudiante}");
            Console.WriteLine($"      Fecha préstamo   : {fechaHoy:dd/MM/yyyy}");
            Console.WriteLine($"      Fecha devolución : {fechaDevolucion:dd/MM/yyyy}");
            Console.ResetColor();
        }

        // =========================================================
        //  DevolverLibro()
        //  Parámetros de entrada : ninguno (solicita al usuario)
        //  Tipo de retorno       : void
        //  RF2 — Modificación: marca el libro como "Disponible"
        //        y el préstamo como "Devuelto".
        // =========================================================
        static void DevolverLibro()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── REGISTRAR DEVOLUCIÓN ────────────────────────────");
            Console.ResetColor();

            // Filtrar solo préstamos activos
            List<Prestamo> activos = listaPrestamos.FindAll(p => p.Estado == "Activo");

            if (activos.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [!] No hay préstamos activos registrados.");
                Console.ResetColor();
                return;
            }

            // Mostrar préstamos activos con información del libro
            Console.WriteLine("\n  Préstamos activos:");
            Console.WriteLine("  {0,-8} {1,-10} {2,-30} {3,-12}", "ID", "ID Libro", "Estudiante", "Fecha Dev.");
            Console.WriteLine("  " + new string('-', 68));

            foreach (Prestamo prest in activos)
            {
                // Verificar si el préstamo está vencido
                bool vencido = prest.FechaDevolucion < DateTime.Today;
                if (vencido) Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [{prest.Id}] {prest.IdLibro,-8} " +
                                  $"{prest.NombreEstudiante,-30} " +
                                  $"{prest.FechaDevolucion:dd/MM/yyyy}" +
                                  (vencido ? " ⚠ VENCIDO" : ""));
                Console.ResetColor();
            }

            Console.Write("\n  Ingrese el ID del préstamo a cerrar: ");
            string idPrestamo = Console.ReadLine()?.Trim().ToUpper() ?? "";

            Prestamo prestamo = listaPrestamos.Find(p => p.Id.ToUpper() == idPrestamo && p.Estado == "Activo");

            if (prestamo == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [!] No se encontró un préstamo activo con ID '{idPrestamo}'.");
                Console.ResetColor();
                return;
            }

            // RF2 — Modificación: actualizar estado del préstamo y del libro
            prestamo.Estado = "Devuelto";

            Libro libro = listaLibros.Find(l => l.Id == prestamo.IdLibro);
            if (libro != null)
                libro.Estado = "Disponible";

            // RF3: persistir cambios
            GuardarLibros();
            GuardarPrestamos();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  [✓] Devolución registrada.");
            Console.WriteLine($"      Préstamo         : {prestamo.Id}");
            Console.WriteLine($"      Libro devuelto   : {libro?.Titulo ?? prestamo.IdLibro}");
            Console.WriteLine($"      Estudiante       : {prestamo.NombreEstudiante}");
            Console.ResetColor();
        }

        // =========================================================
        //  BuscarLibro()
        //  Parámetros de entrada : ninguno (solicita al usuario)
        //  Tipo de retorno       : void
        //  RF2 — Búsqueda: búsqueda lineal por título o por autor,
        //        insensible a mayúsculas (OrdinalIgnoreCase).
        //  [OE1] Búsqueda lineal implementada con foreach + Contains.
        // =========================================================
        static void BuscarLibro()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── BUSCAR LIBRO ────────────────────────────────────");
            Console.ResetColor();

            Console.WriteLine("  Criterio de búsqueda:");
            Console.WriteLine("   1. Por título");
            Console.WriteLine("   2. Por autor");
            Console.Write("  Seleccione [1-2]: ");

            string criterioStr = Console.ReadLine()?.Trim() ?? "";

            if (criterioStr != "1" && criterioStr != "2")
            {
                Console.WriteLine("  [!] Criterio inválido. Debe ser 1 o 2.");
                return;
            }

            string etiqueta = criterioStr == "1" ? "título" : "autor";
            Console.Write($"  Ingrese el {etiqueta} a buscar: ");
            string textoBusqueda = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                Console.WriteLine("  [!] El texto de búsqueda no puede estar vacío.");
                return;
            }

            // RF2: búsqueda lineal insensible a mayúsculas
            List<Libro> resultados = new List<Libro>();
            foreach (Libro lib in listaLibros)
            {
                bool coincide = criterioStr == "1"
                    ? lib.Titulo.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase)
                    : lib.Autor.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase);

                if (coincide)
                    resultados.Add(lib);
            }

            // Mostrar resultados
            if (resultados.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n  [i] No se encontraron resultados para '{textoBusqueda}'.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n  {resultados.Count} resultado(s) encontrado(s):");
                Console.ResetColor();
                Console.WriteLine("  {0,-8} {1,-38} {2,-25} {3}", "ID", "Título", "Autor", "Estado");
                Console.WriteLine("  " + new string('-', 85));

                foreach (Libro res in resultados)
                {
                    // Colorear según estado del libro
                    Console.ForegroundColor = res.Estado == "Disponible" ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.WriteLine($"  [{res.Id}] {res.Titulo,-36} {res.Autor,-25} [{res.Estado}]");
                    Console.ResetColor();
                }
            }
        }

        // =========================================================
        //  BuscarPrestamos()
        //  Parámetros de entrada : ninguno (solicita al usuario)
        //  Tipo de retorno       : void
        //  RF2 — Búsqueda: busca préstamos activos por nombre del
        //        estudiante (búsqueda lineal insensible a mayúsculas).
        // =========================================================
        static void BuscarPrestamos()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── BUSCAR PRÉSTAMOS POR ESTUDIANTE ─────────────────");
            Console.ResetColor();

            Console.Write("  Nombre del estudiante a buscar: ");
            string textoBusqueda = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                Console.WriteLine("  [!] El texto de búsqueda no puede estar vacío.");
                return;
            }

            // Búsqueda lineal en préstamos activos
            List<Prestamo> resultados = new List<Prestamo>();
            foreach (Prestamo prest in listaPrestamos)
            {
                if (prest.NombreEstudiante.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase))
                    resultados.Add(prest);
            }

            if (resultados.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n  [i] No se encontraron préstamos para '{textoBusqueda}'.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  {resultados.Count} préstamo(s) encontrado(s):");
            Console.ResetColor();
            Console.WriteLine("  {0,-8} {1,-10} {2,-30} {3,-12} {4,-12} {5}",
                "ID", "ID Libro", "Estudiante", "F.Préstamo", "F.Devol.", "Estado");
            Console.WriteLine("  " + new string('-', 90));

            foreach (Prestamo res in resultados)
            {
                Console.ForegroundColor = res.Estado == "Activo" ? ConsoleColor.White : ConsoleColor.DarkGray;
                Console.WriteLine($"  [{res.Id}] {res.IdLibro,-8} {res.NombreEstudiante,-30} " +
                                  $"{res.FechaPrestamo:dd/MM/yy}    {res.FechaDevolucion:dd/MM/yy}   {res.Estado}");
                Console.ResetColor();
            }
        }

        // =========================================================
        //  OrdenarLibrosPorTitulo()
        //  Parámetros de entrada : ninguno (usa lista global)
        //  Tipo de retorno       : void
        //  RF2 — Ordenamiento: ordena alfabéticamente la lista de
        //        libros usando el algoritmo de Burbuja (Bubble Sort).
        //  [OE1] Implementa el pseudocódigo de OrdenarBurbuja() del
        //        informe, sección 3.1, adaptado para objetos Libro.
        // =========================================================
        static void OrdenarLibrosPorTitulo()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── LIBROS ORDENADOS POR TÍTULO (A → Z) ─────────────");
            Console.ResetColor();

            if (listaLibros.Count == 0)
            {
                Console.WriteLine("  [i] No hay libros registrados.");
                return;
            }

            // ── Algoritmo de Burbuja (Bubble Sort) ───────────────
            // [OE1] Pseudocódigo → Código real:
            // PARA i DESDE 0 HASTA n-2 HACER
            //   PARA j DESDE 0 HASTA n-2-i HACER
            //     SI libros[j].Titulo > libros[j+1].Titulo ENTONCES
            //       intercambiar libros[j] y libros[j+1]
            int n = listaLibros.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    // Comparar títulos alfabéticamente usando StringComparer
                    if (string.Compare(listaLibros[j].Titulo,
                                       listaLibros[j + 1].Titulo,
                                       StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Intercambio de posiciones (swap)
                        Libro temp = listaLibros[j];
                        listaLibros[j] = listaLibros[j + 1];
                        listaLibros[j + 1] = temp;
                    }
                }
            }

            // Mostrar lista ordenada
            Console.WriteLine($"\n  {listaLibros.Count} libro(s) en catálogo (orden alfabético por título):");
            Console.WriteLine("  {0,-6} {1,-38} {2,-25} {3}", "#", "Título", "Autor", "Estado");
            Console.WriteLine("  " + new string('-', 80));

            for (int i = 0; i < listaLibros.Count; i++)
            {
                Console.ForegroundColor = listaLibros[i].Estado == "Disponible"
                    ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"  {i + 1,-4} [{listaLibros[i].Id}] " +
                                  $"{listaLibros[i].Titulo,-36} " +
                                  $"{listaLibros[i].Autor,-25} " +
                                  $"[{listaLibros[i].Estado}]");
                Console.ResetColor();
            }

            // RF3: persistir el nuevo orden en el archivo
            GuardarLibros();
        }

        // =========================================================
        //  OrdenarPrestamosPorFecha()
        //  Parámetros de entrada : ninguno (usa lista global)
        //  Tipo de retorno       : void
        //  RF2 — Ordenamiento: ordena los préstamos activos por
        //        fecha de devolución estimada (más próxima primero).
        //  [OE1] Implementa el pseudocódigo de
        //        OrdenarPrestamosPorFecha() del informe, sección 3.1,
        //        con comparación de objetos DateTime.
        // =========================================================
        static void OrdenarPrestamosPorFecha()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ── PRÉSTAMOS ACTIVOS ORDENADOS POR FECHA DE DEVOLUCIÓN ──");
            Console.ResetColor();

            // Extraer solo los préstamos activos en una sub-lista
            List<Prestamo> activos = listaPrestamos.FindAll(p => p.Estado == "Activo");

            if (activos.Count == 0)
            {
                Console.WriteLine("  [i] No hay préstamos activos en este momento.");
                return;
            }

            // ── Algoritmo de Burbuja para fechas ─────────────────
            // Compara DateTime directamente con el operador >
            int n = activos.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    // Si la fecha del préstamo j es POSTERIOR a la del j+1,
                    // intercambiar para que el más próximo quede primero.
                    if (activos[j].FechaDevolucion > activos[j + 1].FechaDevolucion)
                    {
                        Prestamo temp = activos[j];
                        activos[j] = activos[j + 1];
                        activos[j + 1] = temp;
                    }
                }
            }

            // Mostrar lista ordenada con indicadores visuales
            Console.WriteLine($"\n  {activos.Count} préstamo(s) activo(s) (del más próximo al más lejano):");
            Console.WriteLine("  {0,-6} {1,-10} {2,-30} {3,-12} {4}", "#", "ID", "Estudiante", "F.Devol.", "Días restantes");
            Console.WriteLine("  " + new string('-', 80));

            for (int i = 0; i < activos.Count; i++)
            {
                int diasRestantes = (activos[i].FechaDevolucion - DateTime.Today).Days;

                // Colorear según urgencia de devolución
                if (diasRestantes < 0)
                    Console.ForegroundColor = ConsoleColor.Red;        // Vencido
                else if (diasRestantes <= 2)
                    Console.ForegroundColor = ConsoleColor.Yellow;     // Urgente
                else
                    Console.ForegroundColor = ConsoleColor.Green;      // A tiempo

                string indicador = diasRestantes < 0
                    ? $"⚠ VENCIDO ({Math.Abs(diasRestantes)} días)"
                    : $"{diasRestantes} día(s)";

                Console.WriteLine($"  {i + 1,-4} [{activos[i].Id}] " +
                                  $"{activos[i].NombreEstudiante,-30} " +
                                  $"{activos[i].FechaDevolucion:dd/MM/yyyy}   " +
                                  indicador);
                Console.ResetColor();
            }
        }
    }
}