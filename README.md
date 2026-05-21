# Red Social con Grafos en C#

Proyecto académico desarrollado en C# para modelar una red social utilizando grafos no dirigidos. El sistema permite gestionar usuarios, amistades, recomendaciones y búsqueda de caminos mínimos mediante estructuras de datos y algoritmos de grafos.

---

# Descripción general

El proyecto implementa una red social básica utilizando teoría de grafos y estructuras de datos dinámicas.

Cada usuario es representado como un nodo y cada amistad como una arista dentro de un grafo no dirigido.

El sistema permite:

- Mostrar el grafo completo.
- Consultar amigos de un usuario.
- Recomendar amigos por afinidad.
- Encontrar el camino más corto entre usuarios usando BFS.
- Agregar usuarios.
- Agregar amistades.
- Eliminar usuarios.
- Eliminar amistades.

---

# Tecnologías utilizadas

- C#
- .NET
- Grafos no dirigidos
- BFS (Breadth First Search)
- Dictionary
- List
- Queue
- HashSet

---

# Integrantes

- Jean Pierre Valencia
- Edwin Andres Agudelo

---

# Estructura del proyecto

```text
ProyectoRedSocial/
│
├── src/
│   ├── Program.cs
│   ├── RedSocial.cs
│   ├── Usuario.cs
│   └── RedSocial.csproj
│
├── data/
│   └── usuarios.txt
│
├── docs/
│   ├── documento.md
│   ├── grafo_red_social.png
│   ├── flujo_programa.png
│   ├── opcion1_mostrar_grafo.png
│   ├── opcion2_mostrar_amigos.png
│   ├── opcion3_recomendaciones.png
│   ├── opcion4_bfs.png
│   ├── opcion5_agregar_usuario.png
│   ├── opcion6_agregar_amistad.png
│   ├── opcion7_eliminar_usuario.png
│   └── opcion8_eliminar_amistad.png
│
└── README.md
```

---

# Instrucciones de ejecución

## Requisitos

- Tener instalado .NET SDK.
- Tener instalado Visual Studio o Visual Studio Code.

---

## Pasos para ejecutar

### 1. Abrir el proyecto

Abrir la carpeta raíz del proyecto en Visual Studio o VS Code.

---

### 2. Verificar el archivo de entrada

El archivo:

```text
data/usuarios.txt
```

contiene las relaciones de amistad iniciales.

### Ejemplo

```text
Juan,Ana
Juan,Pedro
Ana,Carlos
```

---

### 3. Ejecutar el programa

Abrir la terminal en la carpeta `src` y ejecutar:

```bash
dotnet run
```

O ejecutar directamente desde Visual Studio / VS Code usando:

```text
Ctrl + F5
```

---

# Funcionalidades del sistema

1. Mostrar grafo.
2. Mostrar amigos de un usuario.
3. Recomendar amigos.
4. Buscar camino más corto.
5. Agregar usuario.
6. Agregar amistad.
7. Eliminar usuario.
8. Eliminar amistad.

---

# Algoritmos utilizados

## BFS (Breadth First Search)

Se utilizó BFS para encontrar el camino más corto entre dos usuarios dentro del grafo.

### Complejidad

```text
O(V + E)
```

Donde:

- `V` representa los vértices.
- `E` representa las aristas.

---

# Representación del grafo

El sistema utiliza:

- Lista de adyacencia.
- Dictionary para usuarios.
- List para amistades.

Esto permite optimizar las búsquedas y recorridos dentro del sistema.

---

# Estado del proyecto

Proyecto funcional y desarrollado con fines académicos para aplicar conceptos de:

- Grafos.
- Estructuras de datos.
- Algoritmos de búsqueda.
- Modelado de redes sociales.