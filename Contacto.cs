struct Contacto
{
    public string Nombre { get; }
    public string Telefono { get; }
    public string Correo { get; }
    public int Edad { get; }
    public char Categoria { get; }
    public bool Favorito { get; }

    public Contacto(string nombre, string telefono, string correo,
                    int edad, char categoria, bool favorito)
    {
        Nombre = nombre;
        Telefono = telefono;
        Correo = correo;
        Edad = edad;
        Categoria = categoria;
        Favorito = favorito;
    }
}