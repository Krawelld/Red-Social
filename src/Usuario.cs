using System.Collections.Generic;

public class Usuario
{
    public string Nombre { get; set; }

    public List<string> Amigos { get; set; }

    public Usuario(string nombre)
    {
        Nombre = nombre;
        Amigos = new List<string>();
    }

    public void AgregarAmigo(string amigo)
    {
        if (!Amigos.Contains(amigo))
        {
            Amigos.Add(amigo);
        }
    }
}