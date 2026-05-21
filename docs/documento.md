# Documento Técnico – Problema 2

# Sistema de Red Social con Grafos en C#

---

# 1. Descripción del problema y motivación

El presente proyecto consiste en el desarrollo de un sistema de red social utilizando grafos en el lenguaje C#. El sistema modela usuarios y relaciones de amistad mediante una estructura de grafo no dirigido, permitiendo representar conexiones sociales de manera eficiente.

La finalidad principal del proyecto es aplicar conceptos fundamentales de estructuras de datos y teoría de grafos en un contexto práctico similar al funcionamiento básico de plataformas sociales modernas.

El sistema desarrollado permite realizar operaciones como:

- Registrar usuarios.
- Crear amistades entre usuarios.
- Eliminar usuarios y relaciones.
- Consultar amigos directos.
- Encontrar el camino más corto entre dos usuarios.
- Recomendar amigos según afinidad.

Este proyecto permite comprender cómo las redes sociales pueden representarse mediante nodos y conexiones, además de aplicar algoritmos de búsqueda y estructuras dinámicas de datos.

---

# 2. Modelado del problema con grafos

## Tipo de grafo utilizado

Para el desarrollo del sistema se implementó un grafo no dirigido.

Esto significa que si un usuario A tiene amistad con un usuario B, automáticamente el usuario B también tendrá amistad con A.

---

## Nodos

Los nodos representan los usuarios registrados dentro de la red social.

### Ejemplo de nodos

- Juan
- Ana
- Pedro
- Luisa
- Camila

---

## Aristas

Las aristas representan las relaciones de amistad entre usuarios.

### Ejemplo de aristas

- Juan ↔ Ana
- Ana ↔ Luisa
- Luisa ↔ Camila

---

## Dirección

El grafo implementado es no dirigido debido a que las amistades son relaciones bidireccionales.

### Ejemplo

```text
Juan ↔ Ana
```

---

## Pesos

El sistema no utiliza pesos en las aristas, ya que todas las conexiones tienen el mismo valor.

Debido a esto, el algoritmo BFS es suficiente para encontrar rutas mínimas entre usuarios.

---

## Diagrama del grafo

![Diagrama del grafo](grafo_red_social.png)

```text
Nivel 1:
Juan

Nivel 2:
Ana, Pedro

Nivel 3:
Carlos, Luisa, Mateo

Nivel 4:
Sofia, Diego, Camila, Valeria
```

---

# 3. Estructuras de datos utilizadas

## Dictionary

Se utilizó un `Dictionary<string, Usuario>` para almacenar los usuarios registrados en la red social.

### Justificación

El uso de diccionarios permite:

- Buscar usuarios rápidamente.
- Acceder directamente mediante el nombre.
- Reducir tiempos de búsqueda.
- Optimizar operaciones frecuentes.

### Ejemplo

```csharp
private Dictionary<string, Usuario> usuarios;
```

---

## List

Cada usuario posee una lista de amigos implementada mediante `List<string>`.

### Justificación

Las listas permiten:

- Agregar amistades fácilmente.
- Recorrer conexiones entre usuarios.
- Implementar la representación mediante lista de adyacencia.

### Ejemplo

```csharp
public List<string> Amigos { get; set; }
```

---

## Queue

Se utilizó una cola (`Queue`) para implementar el algoritmo BFS.

### Justificación

La cola permite recorrer el grafo por niveles, característica fundamental para encontrar el camino más corto entre dos usuarios.

### Ejemplo

```csharp
Queue<List<string>> cola;
```

---

## HashSet

Se utilizó un `HashSet` para almacenar los nodos visitados durante los recorridos.

### Justificación

El uso de `HashSet` evita recorrer nodos repetidos y previene ciclos infinitos dentro del grafo.

### Ejemplo

```csharp
HashSet<string> visitados;
```

---

# 4. Operaciones implementadas

## 4.1 Carga de datos desde archivo

Permite leer automáticamente el archivo `usuarios.txt` y construir el grafo de relaciones.

### Complejidad

```text
O(n)
```

Donde `n` representa la cantidad de líneas del archivo.

---

## 4.2 Agregar usuario

Permite registrar nuevos usuarios en la red social.

### Complejidad

```text
O(1)
```

Gracias al uso de `Dictionary`.

---

## 4.3 Agregar amistad

Permite crear relaciones entre dos usuarios.

### Complejidad

```text
O(1)
```

---

## 4.4 Eliminar usuario

Permite eliminar un usuario y todas sus conexiones asociadas.

### Complejidad

```text
O(n)
```

Debido a que es necesario recorrer las relaciones existentes.

---

## 4.5 Eliminar amistad

Permite eliminar la conexión entre dos usuarios.

### Complejidad

```text
O(n)
```

---

## 4.6 Mostrar amigos

Muestra las conexiones directas de un usuario específico.

### Complejidad

```text
O(n)
```

---

## 4.7 Recomendador de amigos

El sistema recomienda usuarios basándose en amigos en común.

### Funcionamiento

1. Obtiene amigos directos.
2. Busca amigos de esos amigos.
3. Cuenta coincidencias.
4. Ordena las sugerencias según afinidad.

### Complejidad

```text
O(n²)
```

---

## 4.8 Camino más corto mediante BFS

Se implementó el algoritmo Breadth First Search (BFS) para encontrar rutas mínimas entre usuarios.

### Funcionamiento

1. Recorre el grafo por niveles.
2. Utiliza una cola para explorar conexiones.
3. Encuentra la ruta con menor cantidad de conexiones.

### Complejidad

```text
O(V + E)
```

Donde:

- `V` representa los vértices.
- `E` representa las aristas.

---

# 5. Casos de prueba

## Caso 1 – Mostrar grafo

### Entrada

```text
1
```

### Salida esperada

```text
Juan -> Ana Pedro
Ana -> Juan Luisa Carlos
Pedro -> Juan Luisa Mateo
Luisa -> Ana Pedro Camila
Carlos -> Ana Sofia Diego
Mateo -> Pedro Camila Valeria
Sofia -> Carlos
Diego -> Carlos Camila
Camila -> Luisa Mateo Diego Valeria
Valeria -> Camila Mateo
```

---

## Caso 2 – Recomendación de amigos

### Entrada

```text
3
Juan
```

### Salida esperada

```text
Luisa -> Amigos en comun: 2
Carlos -> Amigos en comun: 1
Mateo -> Amigos en comun: 1
```

---

## Caso 3 – Camino más corto

### Entrada

```text
4
Juan
Camila
```

### Salida esperada

```text
Juan -> Ana -> Luisa -> Camila
```

---

## Caso 4 – Agregar amistad

### Entrada

```text
6
Sofia
Valeria
```

### Resultado esperado

Se crea una nueva conexión entre Sofia y Valeria.

---

# 6. Diagramas e imágenes

## 6.1 Diagrama del grafo

![Diagrama del grafo](grafo_red_social.png)

---

## 6.2 Flujo lógico del programa

![Flujo lógico](flujo_programa.png)

---

# 6.3 Capturas del programa

## Opción 1 – Mostrar grafo

![Mostrar grafo](grafo_consola.png)

---

## Opción 2 – Mostrar amigos de un usuario

![Mostrar amigos](mostrar_amigos.png)

---

## Opción 3 – Recomendación de amigos

![Recomendaciones](recomendaciones.png)

---

## Opción 4 – Camino más corto entre usuarios

![Camino mas corto](bfs.png)

---

## Opción 5 – Agregar usuario

![Agregar usuario](agregar_usuario.png)

---

## Opción 6 – Agregar amistad

![Agregar amistad](agregar_amistad.png)

---

## Opción 7 – Eliminar usuario

![Eliminar usuario](eliminar_usuario.png)

---

## Opción 8 – Eliminar amistad

![Eliminar amistad](eliminar_amistad.png)

---

# 7. Instrucciones para ejecutar el código

## Requisitos

- Tener instalado .NET SDK.
- Tener Visual Studio o Visual Studio Code.

---

## Pasos para ejecutar

### 1. Abrir el proyecto

Abrir la carpeta raíz del proyecto en Visual Studio o VS Code.

---

### 2. Verificar la estructura del proyecto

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
│   ├── agregar_amistad.png
│   ├── agregar_usuario.png
│   ├── bfs.png
│   ├── documento.md
│   ├── eliminar_amistad.png
│   ├── eliminar_usuario.png
│   ├── flujo_programa.png
│   ├── grafo_consola.png
│   ├── grafo_red_social.png
│   ├── menu_principal.png
│   └── mostraramigos.png
│   
└── README.md
```

---

### 3. Ejecutar el programa

Presionar:

```text
Ctrl + F5
```

O utilizar el botón de ejecución de VS Code.

---

### 4. Archivo de entrada

El archivo `usuarios.txt` contiene las relaciones de amistad.

### Ejemplo

```text
Juan,Ana
Juan,Pedro
Ana,Carlos
```

---

# 8. Limitaciones de la solución

Actualmente el sistema presenta algunas limitaciones:

- No existe persistencia automática de cambios.
- No cuenta con interfaz gráfica.
- Los usuarios no poseen información adicional.
- No utiliza bases de datos.
- El sistema funciona únicamente en consola.

---

# 9. Posibles mejoras

Como mejoras futuras podrían implementarse:

- Interfaz gráfica.
- Integración con bases de datos.
- Sistema de autenticación.
- Recomendaciones más avanzadas.
- Grafos ponderados.
- Exportación de datos.
- Persistencia automática.
- Visualización gráfica interactiva.

---

# 10. Conclusiones

El desarrollo de este proyecto permitió aplicar conceptos fundamentales relacionados con estructuras de datos y teoría de grafos mediante la implementación de una red social básica en C#.

Además, se implementaron algoritmos importantes como BFS para la búsqueda de caminos mínimos y un sistema de recomendaciones basado en afinidad entre usuarios.

El proyecto también permitió trabajar con estructuras dinámicas como listas, diccionarios, colas y conjuntos, fortaleciendo el conocimiento práctico sobre modelado de problemas mediante grafos.