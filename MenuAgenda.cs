using System;
using System.IO;
using System.Net.Mail;

class MenuAgenda
{
    private readonly Agenda agenda = new Agenda();

    // Validar que los campos no esten vacios
    private string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);

            string texto = (Console.ReadLine() ??
                throw new EndOfStreamException()).Trim();

            if (texto.Length > 0)
                return texto;

            Console.WriteLine("El campo no puede estar vacio.");
        }
    }

    // Solicitar los datos del contacto
    private void RegistrarContacto()
    {
        Console.WriteLine("\n===== REGISTRAR CONTACTO =====");

        string nombre = LeerTexto("Nombre: ");

        // Validar el telefono
        string telefono;

        while (true)
        {
            telefono = LeerTexto("Telefono (10 digitos): ");

            bool valido = telefono.Length == 10;

            foreach (char caracter in telefono)
            {
                if (caracter < '0' || caracter > '9')
                    valido = false;
            }

            if (valido)
                break;

            Console.WriteLine("Telefono no valido.");
        }

        // Validar el correo
        string correo;

        while (true)
        {
            correo = LeerTexto("Correo: ");

            if (MailAddress.TryCreate(correo, out var direccion) &&
                direccion != null &&
                direccion.Address == correo &&
                direccion.Host.Contains("."))
            {
                break;
            }

            Console.WriteLine("Correo no valido.");
        }

        // Validar y convertir la edad
        int edad;

        while (!int.TryParse(LeerTexto("Edad: "), out edad) ||
               edad < 0 || edad > 120)
        {
            Console.WriteLine("Ingrese una edad valida.");
        }

        // Seleccionar categoria
        char categoria;

        while (true)
        {
            string entrada = LeerTexto(
                "Categoria (F: Familia, T: Trabajo, O: Otro): ")
                .ToUpperInvariant();

            if (entrada == "F" || entrada == "T" || entrada == "O")
            {
                categoria = entrada[0];
                break;
            }

            Console.WriteLine("Categoria no valida.");
        }

        // Seleccionar si es favorito
        bool favorito;

        while (true)
        {
            string respuesta = LeerTexto("Favorito (S/N): ")
                .ToUpperInvariant();

            if (respuesta == "S" || respuesta == "N")
            {
                favorito = respuesta == "S";
                break;
            }

            Console.WriteLine("Ingrese S o N.");
        }

        Contacto contacto = new Contacto(
            nombre, telefono, correo, edad, categoria, favorito);

        agenda.Registrar(contacto);
    }

    // Menu principal
    public void Ejecutar()
    {
        while (true)
        {
            Console.WriteLine("\n===== AGENDA TELEFONICA =====");
            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar contactos");
            Console.WriteLine("3. Buscar contacto");
            Console.WriteLine("4. Mostrar reporte");
            Console.WriteLine("5. Salir");

            try
            {
                string opcion = LeerTexto("Seleccione una opcion: ");

                switch (opcion)
                {
                    case "1":
                        RegistrarContacto();
                        break;

                    case "2":
                        agenda.Visualizar();
                        break;

                    case "3":
                        agenda.Buscar(LeerTexto("Nombre a buscar: "));
                        break;

                    case "4":
                        agenda.MostrarReporte();
                        break;

                    case "5":
                        Console.WriteLine("Programa finalizado.");
                        return;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("Entrada finalizada.");
                return;
            }
        }
    }
}