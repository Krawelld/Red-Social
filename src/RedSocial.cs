using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class RedSocial
{
    private Dictionary<string, Usuario> usuarios;

    public RedSocial()
    {
        usuarios = new Dictionary<string, Usuario>();
    }

    // NORMALIZAR NOMBRES
    private string NormalizarNombre(string nombre)
    {
        nombre = nombre.Trim().ToLower();

        return char.ToUpper(nombre[0]) +
               nombre.Substring(1);
    }

    // CARGAR DESDE ARCHIVO
    public void CargarDesdeArchivo(string ruta)
    {
        if (!File.Exists(ruta))
        {
            Console.WriteLine("Archivo no encontrado.");
            return;
        }

        string[] lineas = File.ReadAllLines(ruta);

        foreach (string linea in lineas)
        {
            string[] datos = linea.Split(',');

            if (datos.Length == 2)
            {
                string usuario1 =
                    NormalizarNombre(datos[0]);

                string usuario2 =
                    NormalizarNombre(datos[1]);

                AgregarUsuario(usuario1);
                AgregarUsuario(usuario2);

                AgregarAmistad(usuario1, usuario2);
            }
        }

        Console.WriteLine(
            "Datos cargados correctamente."
        );
    }

    // AGREGAR USUARIO
    public void AgregarUsuario(string nombre)
    {
        nombre = NormalizarNombre(nombre);

        if (!usuarios.ContainsKey(nombre))
        {
            usuarios[nombre] = new Usuario(nombre);
        }
    }

    // AGREGAR AMISTAD
    public void AgregarAmistad(
        string nombre1,
        string nombre2
    )
    {
        nombre1 = NormalizarNombre(nombre1);
        nombre2 = NormalizarNombre(nombre2);

        if (usuarios.ContainsKey(nombre1) &&
            usuarios.ContainsKey(nombre2))
        {
            usuarios[nombre1]
                .AgregarAmigo(nombre2);

            usuarios[nombre2]
                .AgregarAmigo(nombre1);
        }
        else
        {
            Console.WriteLine(
                "Uno de los usuarios no existe."
            );
        }
    }

    // MOSTRAR GRAFO
    public void MostrarGrafo()
    {
        Console.WriteLine("\n===== GRAFO =====");

        foreach (var usuario in usuarios.Values)
        {
            Console.Write(usuario.Nombre + " -> ");

            foreach (var amigo in usuario.Amigos)
            {
                Console.Write(amigo + " ");
            }

            Console.WriteLine();
        }
    }

    // MOSTRAR AMIGOS
    public void MostrarAmigos(string nombre)
    {
        nombre = NormalizarNombre(nombre);

        if (!usuarios.ContainsKey(nombre))
        {
            Console.WriteLine(
                "Usuario no encontrado."
            );
            return;
        }

        Console.WriteLine(
            "\nAmigos de " + nombre + ":"
        );

        foreach (string amigo in usuarios[nombre].Amigos)
        {
            Console.WriteLine("- " + amigo);
        }
    }

    // SUGERIR AMIGOS
    public void SugerirAmigos(string nombre)
    {
        nombre = NormalizarNombre(nombre);

        if (!usuarios.ContainsKey(nombre))
        {
            Console.WriteLine(
                "Usuario no encontrado."
            );
            return;
        }

        Dictionary<string, int> sugerencias =
            new Dictionary<string, int>();

        Usuario usuario = usuarios[nombre];

        foreach (string amigo in usuario.Amigos)
        {
            foreach (string posible
                     in usuarios[amigo].Amigos)
            {
                if (posible != nombre &&
                    !usuario.Amigos.Contains(posible))
                {
                    if (!sugerencias.ContainsKey(posible))
                    {
                        sugerencias[posible] = 0;
                    }

                    sugerencias[posible]++;
                }
            }
        }

        Console.WriteLine(
            "\n===== SUGERENCIAS ====="
        );

        if (sugerencias.Count == 0)
        {
            Console.WriteLine(
                "No hay sugerencias disponibles."
            );
            return;
        }

        foreach (var sugerencia in
                 sugerencias.OrderByDescending(
                     x => x.Value
                 ))
        {
            Console.WriteLine(
                sugerencia.Key +
                " -> Amigos en comun: " +
                sugerencia.Value
            );
        }
    }

    // BFS - CAMINO MAS CORTO
    public void CaminoMasCorto(
        string inicio,
        string fin
    )
    {
        inicio = NormalizarNombre(inicio);
        fin = NormalizarNombre(fin);

        if (!usuarios.ContainsKey(inicio) ||
            !usuarios.ContainsKey(fin))
        {
            Console.WriteLine(
                "Usuarios no encontrados."
            );
            return;
        }

        Queue<List<string>> cola =
            new Queue<List<string>>();

        HashSet<string> visitados =
            new HashSet<string>();

        cola.Enqueue(
            new List<string> { inicio }
        );

        while (cola.Count > 0)
        {
            List<string> camino =
                cola.Dequeue();

            string actual =
                camino[camino.Count - 1];

            if (actual == fin)
            {
                Console.WriteLine(
                    "\nCamino mas corto:"
                );

                Console.WriteLine(
                    string.Join(" -> ", camino)
                );

                return;
            }

            if (!visitados.Contains(actual))
            {
                visitados.Add(actual);

                foreach (string vecino
                         in usuarios[actual].Amigos)
                {
                    List<string> nuevoCamino =
                        new List<string>(camino);

                    nuevoCamino.Add(vecino);

                    cola.Enqueue(nuevoCamino);
                }
            }
        }

        Console.WriteLine(
            "No existe conexion."
        );
    }

    // ELIMINAR USUARIO
    public void EliminarUsuario(string nombre)
    {
        nombre = NormalizarNombre(nombre);

        if (!usuarios.ContainsKey(nombre))
        {
            Console.WriteLine(
                "Usuario no encontrado."
            );
            return;
        }

        foreach (var usuario in usuarios.Values)
        {
            usuario.Amigos.Remove(nombre);
        }

        usuarios.Remove(nombre);

        Console.WriteLine(
            "Usuario eliminado."
        );
    }

    // ELIMINAR AMISTAD
    public void EliminarAmistad(
        string nombre1,
        string nombre2
    )
    {
        nombre1 = NormalizarNombre(nombre1);
        nombre2 = NormalizarNombre(nombre2);

        if (usuarios.ContainsKey(nombre1) &&
            usuarios.ContainsKey(nombre2))
        {
            usuarios[nombre1]
                .Amigos.Remove(nombre2);

            usuarios[nombre2]
                .Amigos.Remove(nombre1);

            Console.WriteLine(
                "Amistad eliminada."
            );
        }
        else
        {
            Console.WriteLine(
                "Uno de los usuarios no existe."
            );
        }
    }
}