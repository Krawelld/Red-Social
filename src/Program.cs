using System;

using System;

class Program
{
    static void Main(string[] args)
    {
        RedSocial red = new RedSocial();

        // CARGAR ARCHIVO
        red.CargarDesdeArchivo(
            @"..\..\..\..\data\usuarios.txt"
        );

        int opcion = -1;

        while (opcion != 0)
        {
            Console.WriteLine("\n===== RED SOCIAL =====");
            Console.WriteLine("1. Mostrar grafo");
            Console.WriteLine("2. Mostrar amigos de un usuario");
            Console.WriteLine("3. Sugerir amigos");
            Console.WriteLine("4. Buscar camino mas corto");
            Console.WriteLine("5. Agregar usuario");
            Console.WriteLine("6. Agregar amistad");
            Console.WriteLine("7. Eliminar usuario");
            Console.WriteLine("8. Eliminar amistad");
            Console.WriteLine("0. Salir");

            Console.Write("\nSeleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:

                    red.MostrarGrafo();

                    break;

                case 2:

                    Console.Write(
                        "\nIngrese el nombre del usuario: "
                    );

                    string usuario =
                        Console.ReadLine();

                    red.MostrarAmigos(usuario);

                    break;

                case 3:

                    Console.Write(
                        "\nIngrese el nombre del usuario: "
                    );

                    string sugerido =
                        Console.ReadLine();

                    red.SugerirAmigos(sugerido);

                    break;

                case 4:

                    Console.Write(
                        "\nUsuario de inicio: "
                    );

                    string inicio =
                        Console.ReadLine();

                    Console.Write(
                        "Usuario destino: "
                    );

                    string fin =
                        Console.ReadLine();

                    red.CaminoMasCorto(inicio, fin);

                    break;

                case 5:

                    Console.Write(
                        "\nNombre del nuevo usuario: "
                    );

                    string nuevo =
                        Console.ReadLine();

                    red.AgregarUsuario(nuevo);

                    Console.WriteLine(
                        "Usuario agregado correctamente."
                    );

                    break;

                case 6:

                    Console.Write(
                        "\nPrimer usuario: "
                    );

                    string u1 =
                        Console.ReadLine();

                    Console.Write(
                        "Segundo usuario: "
                    );

                    string u2 =
                        Console.ReadLine();

                    red.AgregarAmistad(u1, u2);

                    Console.WriteLine(
                        "Amistad agregada correctamente."
                    );

                    break;

                case 7:

                    Console.Write(
                        "\nUsuario a eliminar: "
                    );

                    string eliminar =
                        Console.ReadLine();

                    red.EliminarUsuario(eliminar);

                    break;

                case 8:

                    Console.Write(
                        "\nPrimer usuario: "
                    );

                    string e1 =
                        Console.ReadLine();

                    Console.Write(
                        "Segundo usuario: "
                    );

                    string e2 =
                        Console.ReadLine();

                    red.EliminarAmistad(e1, e2);

                    break;

                case 0:

                    Console.WriteLine(
                        "\nSaliendo del programa..."
                    );

                    break;

                default:

                    Console.WriteLine(
                        "\nOpcion invalida."
                    );

                    break;
            }
        }
    }
}