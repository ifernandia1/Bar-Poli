using System.Net.NetworkInformation;

int opcion = 0;

//Arrays paralelos con los nombres de los productos y los precios
string[] productos = { "Bocata", "Hamburguesa", "Ensalada" };
double[] precios = { 7.50, 10.00, 9.50 };

//Matriz del stock
int[,] stock =
{
    {30,0,30},
    {20,0,20},
    {15,0,15}
};

int[,] informe = new int[3, 2];

// Lista para hacer el historial de pedidos, guardar los nombres de los clientes y los extras
List<string> historialDePedidos = new List<string>();
List<string> clientes = new List<string>();
List<double> importes = new List<double>();

Dictionary<int, string> tickets = new Dictionary<int, string>();

Dictionary<string, double> extrasBocatas = new Dictionary<string, double>()
{
    {"Queso", 1.00},
    {"Bacon", 2.00},
    {"Queso y bacon", 2.50}
};
Dictionary<string, double> extrasHamburguesas = new Dictionary<string, double>()
{
    {"Lechuga", 0.50},
    {"Doble Carne", 2.00},
    {"Triple Carne", 3.00},
};
Dictionary<string, double> extrasEnsaladas = new Dictionary<string, double>()
{
    {"Lechuga", 0.50},
    {"Tomate", 1.00},
    {"Frutos secos", 2.00},
};

do
{
    MostrarMenu();
    opcion = LeerOpcion("Elige una opción: ", 0, 6);
    Console.WriteLine("");

    if (opcion == 1)
    {
        RegistrarPedido(productos, precios, stock, informe, historialDePedidos, clientes, importes, tickets, extrasBocatas, extrasHamburguesas, extrasEnsaladas);
    }
    #region opcion2
    else if (opcion == 2)
    {
        MostrarCaja(clientes, importes);
        #endregion
    }
    #region opcion3
    else if (opcion == 3)
    {
        mostrarHistorialYtickets(historialDePedidos);
        ConsultarTicket(tickets);
    }
    #endregion
    #region opcion4
    else if (opcion == 4)
    {
        BuscarPedidoPorCliente(clientes, tickets);
    }
    #endregion

    #region opcion5
    else if (opcion == 5)
    {
        MostrarStock(stock, productos);
    }
    #endregion

    #region opcion6
    else if (opcion == 6)
    {
        MostrarInforme(informe, productos);
    }
    #endregion
} while (opcion != 0);

Console.WriteLine("");
Console.WriteLine("==============================");
Console.WriteLine("        CIERRE DE CAJA        ");
Console.WriteLine("==============================");

double recaudacionFinal = 0;
for (int i = 0; i < importes.Count; i++)
{
    recaudacionFinal += importes[i];
}
Console.WriteLine($"Pedidos realizados: {importes.Count}");
Console.WriteLine($"Recaudación total: {recaudacionFinal:F2} €");
Console.WriteLine($"Gracias por visitar el BAR POLI, vuelve pronto!");
Console.WriteLine("");

#region leerOpcion

static int LeerOpcion(string mensaje, int minimo, int maximo)
{
    int opcion;
    do
    {
        Console.Write(mensaje);
        opcion = int.Parse(Console.ReadLine()!);

        if (opcion < minimo || opcion > maximo)
        {
            Console.WriteLine("Esa opción no es valida.");
        }
    } while (opcion < minimo || opcion > maximo);
    return opcion;
}
#endregion

#region BucarPedidoPorcliente
static void BuscarPedidoPorCliente(List<string> clientes, Dictionary<int, string> tickets)
{
    Console.WriteLine();
    Console.Write("¿Como se llama el cliente? ");
    string nombreBuscar = Console.ReadLine()!;
    bool encontrado = false;

    for (int i = 0; i < clientes.Count; i++)
    {

        if (clientes[i].ToLower() == nombreBuscar.ToLower())
        {
            Console.WriteLine(tickets[i + 1]);
            encontrado = true;
        }
    }
    if (encontrado == false)
    {
        Console.WriteLine("No se han encontrado pedidos");
    }
}
#endregion
#region MostrarMenu
static void MostrarMenu()
{
    Console.WriteLine("");
    Console.WriteLine("--------------------");
    Console.WriteLine("      BAR POLI");
    Console.WriteLine("--------------------");
    Console.WriteLine("");
    Console.WriteLine("Opción 1: Pedir");
    Console.WriteLine("Opción 2: Consultar Caja");
    Console.WriteLine("Opción 3: Mostrar historial y tickets");
    Console.WriteLine("Opción 4: Mostrar pedidos por cliente");
    Console.WriteLine("Opción 5: Consultar Stock");
    Console.WriteLine("Opción 6: Informe de actividad");
    Console.WriteLine("Opción 0: Salir");
}
#endregion
#region PedirNombre
static string PedirNombre()
{
    string nombreCliente;

    do
    {
        Console.Write("Introduce tu nombre: ");
        nombreCliente = Console.ReadLine()!;

        if (nombreCliente.Trim() == "")
        {
            Console.WriteLine("El nombre no puede estar vacio");
        }
    } while (nombreCliente.Trim() == "");
    return nombreCliente;
}
#endregion
#region MostrarHistorial y tickets
static void mostrarHistorialYtickets(List<string> historialDePedidos)
{
    Console.WriteLine("========================================");
    Console.WriteLine("     HISTORIAL DE PEDIDOS Y TICKETS     ");
    Console.WriteLine("========================================");
    if (historialDePedidos.Count == 0)
    {
        Console.WriteLine("No hay pedidos");
        Console.WriteLine("");
    }
    else
    {
        for (int i = 0; i < historialDePedidos.Count; i++)
        {
            Console.WriteLine($"Pedido nº {i + 1}: {historialDePedidos[i]}");
        }

    }
}
#endregion
#region MostrarCaja
static void MostrarCaja(List<string> clientes, List<double> importes)
{
    int pedidosTotales = importes.Count;
    double recaudacion = 0;

    Console.WriteLine("===============================");
    Console.WriteLine("            CAJA");
    Console.WriteLine("===============================");
    Console.WriteLine("");

    if (pedidosTotales == 0)
    {
        Console.WriteLine("No hay pedidos");
    }
    else
    {
        double pedidoMasCaro = importes[0];
        double pedidoMasBarato = importes[0];

        string nombrePedidoMasCaro = clientes[0];
        string nombrePedidoMasBarato = clientes[0];

        for (int i = 0; i < importes.Count; i++)
        {
            recaudacion += importes[i];

            if (importes[i] > pedidoMasCaro)
            {
                pedidoMasCaro = importes[i];
                nombrePedidoMasCaro = clientes[i];
            }
            if (importes[i] < pedidoMasBarato)
            {
                pedidoMasBarato = importes[i];
                nombrePedidoMasBarato = clientes[i];
            }
        }
        double mediaDinero = recaudacion / pedidosTotales;

        Console.WriteLine($"Pedidos totales: {pedidosTotales}");
        Console.WriteLine($"Recaudación: {recaudacion:F2}");
        Console.WriteLine($"Media de dinero: {mediaDinero:F2}");
        Console.WriteLine($"Pedido más caro: {pedidoMasCaro:F2}");
        Console.WriteLine($"Nombre del cliente del pedido más caro: {nombrePedidoMasCaro}");
        Console.WriteLine($"Pedido más barato: {pedidoMasBarato:F2}");
        Console.WriteLine($"Nombre del cliente del pedido más barato: {nombrePedidoMasBarato}");
    }
    Console.WriteLine("");
}
#endregion
#region PedirDomicilio
static bool PedirDomicilio()
{
    string respuestaDomicilio;
    do
    {
        Console.WriteLine("");
        Console.Write("¿Quieres el pedido a domicilio? 3€ extra (s/n)");
        respuestaDomicilio = (Console.ReadLine()!).Trim().ToLower();
        if (respuestaDomicilio == "" || (respuestaDomicilio[0] != 's' && respuestaDomicilio[0] != 'n'))
        {
            Console.WriteLine("Contesta solo con s (si) o n (no)");
        }
    } while (respuestaDomicilio == "" || (respuestaDomicilio[0] != 's' && respuestaDomicilio[0] != 'n'));
    return respuestaDomicilio[0] == 's';
}
#endregion
#region PedirDireccion
static string PedirDireccion()
{
    string direccion;
    do
    {
        Console.Write("Introduce tu dirección: ");
        direccion = Console.ReadLine()!;
        if (direccion.Trim() == "")
        {
            Console.WriteLine("La dirección no puede estar vacia.");
        }
    } while (direccion.Trim() == "");
    return direccion;
}
#endregion
#region TotalPedido
static void TotalPedido(string nombreCliente, double precioPedido, double precioExtras, double precioDomicilio, double preciototal)
{
    Console.WriteLine("");
    Console.WriteLine("========================");
    Console.WriteLine("     TOTAL DEL PEDIDO   ");
    Console.WriteLine("========================");
    Console.WriteLine("");
    Console.WriteLine($"Cliente: {nombreCliente}");
    Console.WriteLine($"Precio producto: {precioPedido:F2} €");
    Console.WriteLine($"Precio extras: {precioExtras:F2} €");
    Console.WriteLine($"Precio Domicilio: {precioDomicilio:F2} €");
    Console.WriteLine($"Precio total: {preciototal:F2} €");
}
#endregion
#region CalcularTotal
static double CalcularTotal(double precioPedido, double precioExtras, double precioDomicilio)
{
    double preciototal = precioPedido + precioExtras + precioDomicilio;
    return preciototal;
}
#endregion

//Elegir los extras por el numero
#region ElegirExtras
static double ElegirExtras(Dictionary<string, double> extras, List<string> extrasSeleccionados, double precioPedido)
{
    double precioExtras = 0;
    int opcionExtra;

    List<string> nombresExtras = new List<string>(extras.Keys);

    do
    {
        Console.WriteLine("Extras disponibles");

        for (int i = 0; i < nombresExtras.Count; i++)
        {
            if (extrasSeleccionados.Contains(nombresExtras[i]))
            {
                Console.WriteLine($"{i + 1}. {nombresExtras[i]} --- {extras[nombresExtras[i]]:F2} € (seleccionado)");
            }
            else
            {
                Console.WriteLine($"{i + 1}. {nombresExtras[i]} --- {extras[nombresExtras[i]]:F2} €");
            }
        }

        Console.WriteLine("0. Salir");
        Console.Write("Escribe el número del extra: ");
        opcionExtra = int.Parse(Console.ReadLine()!);

        if (opcionExtra >= 1 && opcionExtra <= nombresExtras.Count)
        {
            string extra = nombresExtras[opcionExtra - 1];

            if (extrasSeleccionados.Contains(extra))
            {
                extrasSeleccionados.Remove(extra);
                precioExtras -= extras[extra];
                Console.WriteLine("Extra eliminado.");
                Console.WriteLine("");
            }
            else
            {
                extrasSeleccionados.Add(extra);
                precioExtras += extras[extra];
                Console.WriteLine("Extra añadido");
                Console.WriteLine("");
            }
        }
        else if (opcionExtra != 0)
        {
            Console.WriteLine("Ese extra no existe");
            Console.WriteLine("");
        }
        Console.WriteLine($"Extras seleccionados: {extrasSeleccionados.Count}");
        Console.WriteLine($"Precio de los extras: {precioExtras:F2}");
        Console.WriteLine($"Precio provisional: {precioPedido + precioExtras:F2} €");
        Console.WriteLine($"");
    } while (opcionExtra != 0);
    return precioExtras;
}
#endregion

#region CobrarPedido
static double CobrarPedido(double preciototal)
{
    double dineroEntregado;

    do
    {
        Console.Write("Introduce el dinero entregado: ");
        dineroEntregado = double.Parse(Console.ReadLine()!);

        if (dineroEntregado < preciototal)
        {
            Console.WriteLine("Dinero insuficiente");
        }
    } while (dineroEntregado < preciototal);

    double cambio = dineroEntregado - preciototal;

    Console.WriteLine($"Dinero entregado: {dineroEntregado:F2} €");
    Console.WriteLine($"Cambio: {cambio:F2} €");

    return dineroEntregado;
}
#endregion

#region Actualizarelstock

static void ActualizarStock(int[,] stock, int opcionPedido)
{
    stock[opcionPedido - 1, 1]++;
    stock[opcionPedido - 1, 2]--;
}
#endregion

#region MostrarStock

static void MostrarStock(int[,] stock, string[] productos)
{
    Console.WriteLine("=========================");
    Console.WriteLine("    Control de Stock    ");
    Console.WriteLine("=========================");

    for (int i = 0; i < productos.Length; i++)
    {
        Console.WriteLine(productos[i]);
        Console.WriteLine($"Stock inicial:  {stock[i, 0]}");
        Console.WriteLine($"Vendidos: {stock[i, 1]}");
        Console.WriteLine($"Disponibles: {stock[i, 2]}");

        if (stock[i, 2] == 0)
        {
            Console.WriteLine("No queda stock");

        }
        else if (stock[i, 2] < 5)
        {
            Console.WriteLine("Queda poco stock");
        }
        Console.WriteLine("----------------------");
    }
}
#endregion

#region ticketdelpedido

static string ticketdelpedido(int numeroPedido, string nombreCliente, string nombreProducto, List<string> extrasElegidos, bool aDomicilio, string direccion, double precioPedido, double precioExtras, double precioDomicilio, double preciototal, double dineroEntregado, double cambio)
{

    string ticket = "";
    ticket += "===========================\n";
    ticket += "          BAR POLI\n";
    ticket += "===========================\n";

    ticket += $"Pedido número {numeroPedido}\n";
    ticket += $"Cliente: {nombreCliente}\n";
    ticket += $"Producto: {nombreProducto}\n";

    ticket += $"Extras:\n";

    if (extrasElegidos.Count == 0)
    {
        ticket += "Sin extras.\n";
    }
    else
    {
        foreach (string extra in extrasElegidos)
        {
            ticket += $"- {extra}\n";
        }
    }

    if (aDomicilio)
    {
        ticket += "Modalidad: Domicilio\n";
        ticket += $"Dirección: {direccion}\n";
    }
    else
    {
        ticket += "Modalidad: Recogida\n";
    }

    ticket += $"Precio producto: {precioPedido:F2} €\n";
    ticket += $"Precio extras: {precioExtras:F2} €\n";
    ticket += $"Precio Domicilio: {precioDomicilio:F2} €\n";
    ticket += $"Precio total: {preciototal:F2} €\n";
    ticket += $"Dinero entregado: {dineroEntregado:F2} €\n";
    ticket += $"Cambio: {cambio:F2} €\n";
    return ticket;
}
#endregion

#region ConsultarTicket
static void ConsultarTicket(Dictionary<int, string> tickets)
{
    if (tickets.Count == 0)
    {
        Console.WriteLine("No hay tickets");
        return;
    }
    int numero;

    do
    {
        Console.WriteLine("");
        Console.Write("Introduce el número de ticket (0 para volver): ");
        numero = int.Parse(Console.ReadLine()!);

        if (tickets.ContainsKey(numero))
        {
            Console.WriteLine(tickets[numero]);
        }
        else if (numero != 0)
        {
            Console.WriteLine("Ese ticket no existe");
        }
    } while (numero != 0);
}
#endregion

#region informe
static void ActualizarInforme(int[,] informe, int opcionPedido, bool aDomicilio)
{
    if (aDomicilio)
    {
        informe[opcionPedido - 1, 1]++;
    }
    else
    {
        informe[opcionPedido - 1, 0]++;
    }
}
#endregion

#region MostrarInforme
static void MostrarInforme(int[,] informe, string[] productos)
{
    int totalRecogidos = 0;
    int totalADomicilio = 0;
    int TotalTotal = 0;

    Console.WriteLine("============================");
    Console.WriteLine("    INFORME DE ACTIVIDAD    ");
    Console.WriteLine("============================");

    for (int i = 0; i < productos.Length; i++)
    {
        int totalProducto = 0;

        Console.WriteLine(productos[i]);

        for (int x = 0; x < 2; x++)
        {
            if (x == 0)
            {
                Console.WriteLine($"Recogida: {informe[i, x]}");
                totalRecogidos += informe[i, x];
            }
            else
            {
                Console.WriteLine($"Domicilio: {informe[i, x]}");
                totalADomicilio += informe[i, x];
            }
            totalProducto += informe[i, x];
        }
        Console.WriteLine($"Total productos: {totalProducto}");
        Console.WriteLine($"---------------------------------------");

        TotalTotal += totalProducto;
    }
    Console.WriteLine($"Total recogida: {totalRecogidos}");
    Console.WriteLine($"Total domicilio: {totalADomicilio}");
    Console.WriteLine($"Total pedidos: {TotalTotal}");
}
#endregion

#region registrarPedido
static void RegistrarPedido(string[] productos, double[] precios, int[,] stock, int[,] informe, List<string> historialDePedidos, List<string> clientes, List<double> importes, Dictionary<int, string> tickets, Dictionary<string, double> extrasBocatas, Dictionary<string, double> extrasHamburguesas, Dictionary<string, double> extrasEnsaladas)
{

    string nombreProducto = "";
    double precioExtras = 0;
    double precioPedido = 0;
    double precioDomicilio = 0;
    string direccion = "";

    if (stock[0, 2] == 0 && stock[1, 2] == 0 && stock[2, 2] == 0)
    {
        Console.WriteLine("Todos los productos están agotados.");
        return;
    }
    List<string> extrasElegidos = new List<string>();

    // Pedir nombre al cliente

    string nombreCliente = PedirNombre();

    //Opciones de pedido 
    int opcionPedido = ElegirProducto(productos, precios, stock, nombreCliente) +1;

    do
    {

        Console.Write($"Hola {nombreCliente} que desea pedir: ");
        opcionPedido = int.Parse(Console.ReadLine()!);
        Console.WriteLine("");

        if (opcionPedido >= 1 && opcionPedido <= 3)
            if (stock[opcionPedido - 1, 2] == 0)
            {
                Console.WriteLine("Este producto está agotado.");
            }
    } while (opcionPedido < 1 || opcionPedido > 3 || stock[opcionPedido - 1, 2] == 0);

    switch (opcionPedido)
    {
        // Caso de los bocatas
        case 1:
            // extras de los bocatas
            nombreProducto = "bocata";
            precioPedido = precios[0];
            precioExtras = ElegirExtras(extrasBocatas, extrasElegidos, precioPedido);
            break;
        // caso de las hamburguesas
        case 2:
            nombreProducto = "hamburguesa";
            precioPedido = precios[1];
            precioExtras = ElegirExtras(extrasHamburguesas, extrasElegidos, precioPedido);
            //extras de las hamburguesas

            break;
        //caso de las ensaladas
        case 3:

            //extras de las ensaladas
            nombreProducto = "ensalada";
            precioPedido = precios[2];
            precioExtras = ElegirExtras(extrasEnsaladas, extrasElegidos, precioPedido);

            break;
    }
    bool aDomicilio = PedirDomicilio();

    if (aDomicilio)
    {
        direccion = PedirDireccion();
        precioDomicilio = 3;
    }
    else
    {
        precioDomicilio = 0;
        direccion = "";
    }

    double preciototal = CalcularTotal(precioPedido, precioExtras, precioDomicilio);
    TotalPedido(nombreCliente, precioPedido, precioExtras, precioDomicilio, preciototal);

    double dineroEntregado = CobrarPedido(preciototal);
    double cambio = dineroEntregado - preciototal;

    //actualizar el stock
    ActualizarStock(stock, opcionPedido);

    ActualizarInforme(informe, opcionPedido, aDomicilio);

    importes.Add(preciototal);
    clientes.Add(nombreCliente);

    int numeroPedido = importes.Count;

    historialDePedidos.Add($"{nombreCliente} - {nombreProducto} - {preciototal:F2} €");


    string ticket = ticketdelpedido(numeroPedido, nombreCliente, nombreProducto, extrasElegidos, aDomicilio, direccion, precioPedido, precioExtras, precioDomicilio, preciototal, dineroEntregado, cambio);
    tickets.Add(numeroPedido, ticket);
    Console.WriteLine(ticket);
}
#endregion

#region ElegirProducto

static int ElegirProducto(string[] productos, double[] precios, int[,] stock, string nombreCliente)
{
    int opcionPedido;

    Console.WriteLine("=================================");
    for (int i = 0; i < productos.Length; i++)
    {
        Console.WriteLine($"Opción {i + 1}: {productos[i]} --- {precios[i]:F2} €");
    }
    Console.WriteLine("=================================");

    do
    {
        opcionPedido = LeerOpcion($"Hola {nombreCliente}, que desea pedir?:", 1, productos.Length);

        if (stock[opcionPedido - 1, 2] == 0)
        {
            Console.WriteLine("Este producto está agotado.");
        }
    } while (stock[opcionPedido -1, 2] == 0);

return opcionPedido -1;
}
#endregion
