using System;

class Agenda
{
    private readonly Contacto[] contactos = new Contacto[100];
    private int cantidad = 0;

    // Registrar contactos
    public void Registrar(Contacto contacto)
    {
        if (cantidad >= contactos.Length)
        {
            throw new InvalidOperationException("La agenda esta llena.");
        }

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Telefono == contacto.Telefono)
            {
                throw new InvalidOperationException(
                    "El telefono ya esta registrado.");
            }
        }

        contactos[cantidad] = contacto;
        cantidad++;

        Console.WriteLine("Contacto registrado correctamente.");
    }

    // Mostrar la informacion de un contacto
    private void MostrarContacto(Contacto contacto)
    {
        string categoria = contacto.Categoria == 'F' ? "Familia" :
                           contacto.Categoria == 'T' ? "Trabajo" : "Otro";

        Console.WriteLine("------------------------------");
        Console.WriteLine("Nombre: " + contacto.Nombre);
        Console.WriteLine("Telefono: " + contacto.Telefono);
        Console.WriteLine("Correo: " + contacto.Correo);
        Console.WriteLine("Edad: " + contacto.Edad);
        Console.WriteLine("Categoria: " + categoria);
        Console.WriteLine("Favorito: " +
                          (contacto.Favorito ? "Si" : "No"));
    }

    // Visualizar todos los contactos
    public void Visualizar()
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay contactos registrados.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            MostrarContacto(contactos[i]);
        }
    }

    // Buscar un contacto por nombre
    public void Buscar(string nombre)
    {
        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Nombre.Contains(
                nombre, StringComparison.OrdinalIgnoreCase))
            {
                MostrarContacto(contactos[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("Contacto no encontrado.");
        }
    }

    // Generar reporte mediante una matriz
    public void MostrarReporte()
    {
        int[,] matriz = new int[3, 2];
        int favoritos = 0;

        for (int i = 0; i < cantidad; i++)
        {
            int fila = contactos[i].Categoria == 'F' ? 0 :
                       contactos[i].Categoria == 'T' ? 1 : 2;

            int columna = contactos[i].Favorito ? 0 : 1;

            matriz[fila, columna]++;

            if (contactos[i].Favorito)
            {
                favoritos++;
            }
        }

        double porcentaje = cantidad == 0 ? 0 :
                            (double)favoritos / cantidad * 100;

        Console.WriteLine("\n===== REPORTE DE CONTACTOS =====");

        Console.WriteLine("Categoria    Favoritos    No favoritos");

        Console.WriteLine($"Familia      {matriz[0, 0],-12} {matriz[0, 1]}");
        Console.WriteLine($"Trabajo      {matriz[1, 0],-12} {matriz[1, 1]}");
        Console.WriteLine($"Otro         {matriz[2, 0],-12} {matriz[2, 1]}");

        Console.WriteLine("Total de contactos: " + cantidad);

        Console.WriteLine($"Porcentaje de favoritos: {porcentaje:F2}%");
    }
}