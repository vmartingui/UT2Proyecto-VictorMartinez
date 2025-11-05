//PROYECTOUT2 de Victor Martinez
//Descripcion del proyecto: un programa que va a permitir gestionar partidos de futbol(el registro de entradas, visualizacion e ingresos)
//uso lo dado en clase
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Principal;
using System.Xml.Schema;

List<string> equiposLocales = new List<string>();
List<string> equiposVisitantes = new List<string>();
List<double> precios = new List<double>();
List<int> entradas = new List<int>();

bool seguir = true;

//bucle principal
//Aqui vas a poder elegir que quieres hacer
while (seguir)
{
    Console.WriteLine("GOAL MASTER");
    Console.WriteLine("1. Registrar el partido");
    Console.WriteLine("2. Ver partidos");
    Console.WriteLine("3. Calcular ingresos");
    Console.WriteLine("4. Salir");
    Console.WriteLine("5. Buscar un partido");
    Console.WriteLine("6. Ver estadisticas");
    Console.WriteLine("7. Eliminar partido");
    Console.WriteLine("8. Mostrar Resumen");
    Console.WriteLine("9. Ordenar por precio");
    Console.WriteLine("10. Limpiar registros");
    Console.Write("Elige una opcion: ");


    int opcion = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine();

    switch (opcion)
    {// casos que puedan ocurrir
        case 1:
            RegistrarPartido(equiposLocales, equiposVisitantes, precios, entradas);
            break;
// Aqui registras un partido poniendo el precio de las entradas y los espectadores que va haber
        case 2:
            MostrarPartidos(equiposLocales, equiposVisitantes, precios, entradas);
            break;
// Muestra los partidos que has hecho en el caso 1
        case 3:
            double igual = CalcularIngresos(precios, entradas);
            Console.WriteLine("Los ingresos totales son:" + igual + "euros");
            break;
// calculas los ingreso al hacer la multiplicacion de el precio de las entradas por el numero de espectadores
        case 4:
            seguir = false;
            Console.WriteLine("Fin del programa. Gracias y disfruta del futbol");
            break;
// sales del programa
        case 5:
            BuscarPartidoPorEquipo(equiposLocales, equiposVisitantes, precios, entradas);
            break;
// si por ejemplo haces un partido con osasuna, si aqui buscas osasuna te salen los partidos de osasuna
        case 6:
            MostrarEstadisticas(equiposLocales, equiposVisitantes, precios, entradas);
            break;
//Muestra las estadisticas de todo, cuantos partidos hay, cuantas entradas se han vendndo en total, el precio medio de las entradas, y los ingresos
        case 7:
            EliminarPartido(equiposLocales, equiposVisitantes, precios, entradas);
            break;
//eliminas un partido
        case 8:
            MostrarResumen(equiposLocales, equiposVisitantes, precios, entradas);
            break;
// el resumen de lo que pones en el caso 1
        case 9:
            Ordenarporprecio(equiposLocales, equiposVisitantes, precios, entradas);
            break;
// ordenamos por precio menor a mayor
        case 10:
            LimpiarRegistros(equiposLocales, equiposVisitantes, precios, entradas);
            break;
// limpaimos los partidos
        default:
            Console.WriteLine("Opcion no valida, intentalo de nuevo.");
            break;
            // si pones 11 en elegir una opcion no te dejara y te saldra ese texto
    }
    Console.WriteLine();

}
void RegistrarPartido(List<string> locales, List<string> visitantes, List<double> preciosLista, List<int> ventas)
{
    Console.WriteLine("Registrar partido");

    Console.Write("Equipo local: ");
    string local = Console.ReadLine();

    Console.Write("Equipo visitante: ");
    string visitante = Console.ReadLine();

    Console.WriteLine("Precio de la entrada (pon solo el numero): ");
    double Precio = Convert.ToDouble(Console.ReadLine());

    Console.Write("Entradas vendidas: ");
    int vendidas = Convert.ToInt32(Console.ReadLine());

    // Guardamos estos datos en las listas

    locales.Add(local);
    visitantes.Add(visitante);
    precios.Add(Precio);
    entradas.Add(vendidas);

    Console.WriteLine("Partido registrado correctamente: ");

}
//funcion para mostrar los partidos guardados

void MostrarPartidos(List<string> locales, List<string> visitantes, List<double>
 preciosLista, List<int> ventas)
{
    Console.WriteLine("Lista de partidos");

    if (equiposLocales.Count == 0)
    {
        Console.WriteLine("No hay partidos registrados");

    }
    else
    {
        for (int i = 0; i < equiposLocales.Count; i++)
        {
            Console.WriteLine((i + 1) + " . " + locales[i] + " vs " + visitantes[i]);
            Console.WriteLine("Precio: " + preciosLista[i] + "euros | entradas: " + ventas[i]);
        }
    }

}
double CalcularIngresos(List<double> precios, List<int> entradas)
{
    double igual = 0;
    for (int i = 0; i < precios.Count; i++)
    {
        igual = igual + (precios[i] * entradas[i]);
    }
    return igual;
}
void BuscarPartidoPorEquipo(List<string> locales, List<string> visitantes, List<double> precios, List<int> ventas)
{
    Console.WriteLine("Buscar partido por nombre de equipo");
    Console.Write("Introduce el nombre del equipo (local o visitante): ");
    string nombre = Console.ReadLine();

    bool encontrado = false;
    for (int i = 0; i < locales.Count; i++)
    {
        if (locales[i].ToLower().Contains(nombre.ToLower()) || visitantes[i].ToLower().Contains(nombre.ToLower()))

        {
            Console.WriteLine("Partido encontrado: ");
            Console.WriteLine(locales[i] + " vs " + visitantes[i]);
            Console.WriteLine("Precio: " + precios[i] + "euros | entradas: " + ventas[i]);
            encontrado = true;
        }
    }
    if (!encontrado)
    {
        Console.WriteLine("No se han encontrado partidos con ese nombre.");

    }
}
//nueva funcion para mostrar estadisticas
void MostrarEstadisticas(List<string> locales, List<string> visitantes, List<double> precios, List<int> ventas)
{
    if (locales.Count == 0)
    {
        Console.WriteLine("No hay datos registrados todavia.");
        return;
    }
    double totalIngresos = CalcularIngresos(precios, ventas);
    int totalEntradas = 0;
    double precioMedio = 0;

    for (int i = 0; i < precios.Count; i++)
    {
        totalEntradas += ventas[i];
        precioMedio += precios[i];
    }
    precioMedio = precioMedio / precios.Count;
    Console.WriteLine("ESTADISTICAS");
    Console.WriteLine("Total de partidos registrados: " + locales.Count);
    Console.WriteLine("Total de entradas vendidas: " + totalEntradas);
    Console.WriteLine("precio medio de las entradas" + precioMedio + " Euros");
    Console.WriteLine("Ingresos totales acumulados" + totalIngresos + " Euros");
    Console.WriteLine("=============================");
}
//Otra funcion mas, pero ahora para eliminar un partido
void EliminarPartido(List<string> locales, List<string> visitantes, List <double> precios, List<int> ventas)
{
    if (locales.Count == 0)
    {
        Console.WriteLine("No hay partidos para eliminar.");
        return;
    }
    Console.WriteLine("Lista de partidos registrados: ");
    for (int i = 0; i < locales.Count; i++)
    {
        Console.WriteLine((i + 1) + " . " + locales[i] + " vs " + visitantes[i]);

    }
    Console.Write("Introduce el numero del partido que quiere eliminar: ");
    int eliminar = Convert.ToInt32(Console.ReadLine());

    if (eliminar > 0 && eliminar <= locales.Count)
    {
        Console.WriteLine("Se eliminara el partido: " + locales[eliminar - 1] + " vs " + visitantes[eliminar - 1]);
        locales.RemoveAt(eliminar - 1);
        visitantes.RemoveAt(eliminar - 1);
        precios.RemoveAt(eliminar - 1);
        ventas.RemoveAt(eliminar - 1);
        Console.WriteLine("Partido eliminado correctamente.");
    }
    else
    {
        Console.WriteLine("Numero no valido.");
    }
}
//Funcion para mostrar un resumen de todos los partidos
void MostrarResumen(List<string> locales, List<string> visitantes, List<double> precios, List<int> ventas)
{
    Console.WriteLine("Resumen de todos los partidos");

    if (locales.Count == 0)
    {
        Console.WriteLine("No hay partidos registrados. ");
        return;
    }

    for (int i = 0; i < locales.Count; i++)
    {
        double ingresoPartido = precios[i] * ventas[i];
        Console.WriteLine($"Partido {i + 1}: {locales[i]} vs {visitantes[i]}");
        Console.WriteLine($"Entradas: {ventas[i]} | Precio: {precios[i]} | Ingresos:{ingresoPartido}");
        Console.WriteLine("------------------------------------");
    }
}
    //funcion para ordenar los partidos
    void Ordenarporprecio(List<string> locales, List<string> visitantes, List<double> precios, List<int> ventas)
{
    Console.WriteLine("Ordenando partidos por precio (de menor a mayor)...");
    for (int i = 0; i < precios.Count - 1; i++)
    {
        for (int j = i + 1; j < precios.Count; j++)
        {
            if (precios[i] > precios[j])
            {
                double tempPrecio = precios[i];
                precios[i] = precios[j];
                precios[j] = tempPrecio;

                string tempLocal = locales[i];
                locales[i] = locales[j];
                locales[j] = tempLocal;

                string tempVisitante = visitantes[i];
                visitantes[i] = visitantes[j];
                visitantes[j] = tempVisitante;

                int temEntradas = ventas[i];
                ventas[i] = ventas[j];
                ventas[j] = temEntradas;
            }
        }
    }
    Console.WriteLine("Partidos ordenados correctamente por precio");
}

// funcion para limpiar todos los registros
void LimpiarRegistros(List<string> locales, List<string> visitantes, List<double> precios, List <int> ventas)
{
    Console.WriteLine("¿Seguro que quieres eliminar todos los datos? (s/n)");
    string respuesta = Console.ReadLine();
    if (respuesta.ToLower() == "s")
    {
        locales.Clear();
        visitantes.Clear();
        precios.Clear();
        ventas.Clear();
        Console.WriteLine("Todos los registros han sido eliminados.");
    }
    else
    {
        Console.WriteLine("Operacion Cancelada");
    }
}
