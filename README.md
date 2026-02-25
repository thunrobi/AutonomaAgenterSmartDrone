# Drone Delivery Ab – Route Finding with A*

A Java console application that finds the shortest delivery route between libraries in Helsinki using the A* pathfinding algorithm. Built as a school project simulating an autonomous drone delivery system.

## Features

- **Graph of Helsinki libraries** – 15 nodes with predefined flight routes between them
- **A* pathfinding** – finds the shortest route between any two libraries
- **Geographic distance** – calculates straight-line (haversine) distance between nodes
- **Sorted library listing** – sort alphabetically (A–Ö) or by latitude (North–South)
- **Interactive UI** – input validation, per-leg distances, total route length, and loop for multiple searches

## How to Run

1. Compile and run `Main.java`
2. Choose sorting order for the library list
3. Enter a start node and goal node using their 4-letter keys (e.g. `hank`, `arca`)
4. The shortest route is printed with distances for each leg and the total
5. Choose to run a new search or exit

## Example

```
Ange startnod: hank
Ange slutnod: arca
Geografiskt avstånd (fågelvägen): 4.07 km
Kortaste rutten (4.48 km):
1. [hank] Hankens bibliotek         0.00 km
2. [oodi] Centrumbiblioteket Ode    0.87 km
3. [berg] Berghälls bibliotek       1.37 km
4. [vall] Vallgårds bibliotek       1.08 km
5. [diak] Diaks bibliotek           0.80 km
6. [arca] Arcadas bibliotek         0.36 km
```

## Project Structure

- `Node` – represents a library with coordinates, neighbors, and A* values (f, g, h)
- `Route` – contains start/goal nodes and runs the A* algorithm
- `GraphData` – defines the graph (nodes and edges)
- `Utils` – helper methods: distance calculation, node lookup, sorting
- `UI` – handles all user interaction and output

## Work Distribution

Both parts of the project were completed in full, covering all 7 assignment sections: Node class, graph listing, geographic distance, A* algorithm, UI/UX, sorting, and code style.
