
int pedidosTotales = 0;
double recaudacion = 0;
double pedidoMasCaro = 0;
string nombrePedidoMasCaro = "";
double pedidoMasBarato = 0;
string nombrePedidoMasBarato = "";
int opcion = 0;
string direccion = "";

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

// Lista para hacer el historial de pedidos, guardar los nombres de los clientes y los extras
List<string> historialDePedidos = new List<string>();
List<string> clientes = new List<string>();
List<double> importes = new List<double>();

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
    string nombreProducto = "";
    double precioExtras = 0;
    double precioPedido = 0;
    double precioDomicilio = 0;


    MostrarMenu();
    Console.Write("Elige una opción: ");
    opcion = int.Parse(Console.ReadLine()!);
    Console.WriteLine("");

    if (opcion == 1)
    {
        if (stock[0,2] == 0 && stock [1,2] == 0 && stock[2,2] == 0)
        {
            Console.WriteLine("Todos los productos están agotados.");
            continue;
        }
        List<string> extrasElegidos = new List<string>();

        // Pedir nombre al cliente

        string nombreCliente = PedirNombre();


        //Opciones de pedido 
        int opcionPedido = 0;
        Console.WriteLine("======================================");
        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine($"Opción {i + 1}:  {productos[i]} --- {precios[i]:F2} €");
        }
        Console.WriteLine("======================================");
        Console.WriteLine("");

        do
        {

            Console.Write($"Hola {nombreCliente} que desea pedir: ");
            opcionPedido = int.Parse(Console.ReadLine()!);
            Console.WriteLine("");

            if (opcionPedido >= 1 && opcionPedido <= 3)
                if (stock[opcionPedido -1, 2] == 0)
                {
                    Console.WriteLine("Este producto está agotado.");
                }
        } while (opcionPedido < 1 || opcionPedido > 3 || stock[opcionPedido -1, 2] == 0);

        switch (opcionPedido)
        {
            // Caso de los bocatas
            case 1:
                // extras de los bocatas
                nombreProducto = "bocata";
                precioPedido = precios[0];
                precioExtras = ElegirExtras(extrasBocatas, extrasElegidos);
                break;
            // caso de las hamburguesas
            case 2:
                nombreProducto = "hamburguesa";
                precioPedido = precios[1];
                precioExtras = ElegirExtras(extrasHamburguesas, extrasElegidos);
                //extras de las hamburguesas

                break;
            //caso de las ensaladas
            case 3:

                //extras de las ensaladas
                nombreProducto = "ensalada";
                precioPedido = precios[2];
                precioExtras = ElegirExtras(extrasEnsaladas, extrasElegidos);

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

        pedidosTotales += 1;
        recaudacion += preciototal;
        importes.Add(preciototal);
        clientes.Add(nombreCliente);

        historialDePedidos.Add($"{nombreCliente} - {nombreProducto} - {preciototal:F2} €");

        if (pedidosTotales == 1 || preciototal < pedidoMasBarato)
        {
            pedidoMasBarato = preciototal;
            nombrePedidoMasBarato = nombreCliente;
        }

        if (preciototal > pedidoMasCaro)
        {
            pedidoMasCaro = preciototal;
            nombrePedidoMasCaro = nombreCliente;
        }
        ticketdelpedido(nombreCliente, precioPedido, precioExtras, precioDomicilio, preciototal, dineroEntregado, cambio);

    }
    #region opcion2
    else if (opcion == 2)
    {
        MostrarCaja(pedidosTotales, recaudacion, pedidoMasBarato, pedidoMasCaro, nombrePedidoMasBarato, nombrePedidoMasCaro);
        #endregion
    }
    #region opcion3
    else if (opcion == 3)
    {
        mostrarHistorial(historialDePedidos);
    }
    #endregion
    #region opcion4
    else if (opcion == 4)
    {
        BuscarPedidoPorCliente(clientes, importes);
    }
    #endregion
    else if (opcion == 5)
    {
        MostrarStock(stock, productos);
    }
} while (opcion != 0);

Console.WriteLine("");


#region BucarPedidoPorcliente

static void BuscarPedidoPorCliente(List<string> clientes, List<double> importes)
{
    Console.WriteLine();
    Console.WriteLine("Como se llama el cliente?");
    string nombreBuscar = Console.ReadLine()!;
    bool encontrado = false;

    for (int i = 0; i < clientes.Count; i++)
    {
        if (clientes[i] == nombreBuscar)
        {
            Console.WriteLine($"Pedido número: {i + 1}");
            Console.WriteLine($"Importe total: {importes[i]:F2} €");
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
    Console.WriteLine("Opción 3: Mostrar historial");
    Console.WriteLine("Opción 4: Mostrar pedidos por cliente");
    Console.WriteLine("Opción 5: Consultar Stock");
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
#region MostrarHistorial
static void mostrarHistorial(List<string> historialDePedidos)
{
    Console.WriteLine("===============================");
    Console.WriteLine("HISTORIAL DE PEDIDOS");
    Console.WriteLine("===============================");
    if (historialDePedidos.Count == 0)
    {
        Console.WriteLine("No hay pedidos");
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
static void MostrarCaja(int pedidosTotales, double recaudacion, double pedidoMasBarato, double pedidoMasCaro, string nombrePedidoMasBarato, string nombrePedidoMasCaro)
{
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
        double mediaDinero = recaudacion / pedidosTotales;
        Console.WriteLine($"Pedidos totales: {pedidosTotales}");
        Console.WriteLine($"Recaudación: {recaudacion:F2}");
        Console.WriteLine($"Media dinero: {mediaDinero:F2}");
        Console.WriteLine($"Pedido más caro: {pedidoMasCaro:F2}");
        Console.WriteLine($"Cliente del pedido más caro: {nombrePedidoMasCaro}");
        Console.WriteLine($"Pedido más barato: {pedidoMasBarato:F2}");
        Console.WriteLine($"Cliente del pedido más barato: {nombrePedidoMasBarato}");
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

//Los extras se eligen escribiendo el nombre no el numero
#region ElegirExtras
static double ElegirExtras(Dictionary<string, double> extras, List<string> extrasSeleccionados)
{
    double precioExtras = 0;
    string opcionExtra;

    do
    {
        Console.WriteLine("Extras disponibles");

        foreach (string extra in extras.Keys)
        {
            Console.WriteLine($"{extra} --- {extras[extra]:F2} €");
        }

        Console.WriteLine("0. Salir");
        Console.Write("Escribe el nombre del extra: ");
        opcionExtra = Console.ReadLine()!;

        if (extras.ContainsKey(opcionExtra))
        {
            if (extrasSeleccionados.Contains(opcionExtra))
            {
                Console.WriteLine("Ya tienes este extra");
            }
            else
            {
                extrasSeleccionados.Add(opcionExtra);
                precioExtras += extras[opcionExtra];
                Console.WriteLine("Extra añadido");
            }
        }
        else if (opcionExtra != "0")
        {
            Console.WriteLine("Ese extra no existe");
        }
    } while (opcionExtra != "0");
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

static void ticketdelpedido(string nombreCliente, double precioPedido, double precioExtras, double precioDomicilio, double preciototal, double dineroEntregado, double cambio)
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
    Console.WriteLine($"Dinero entregado: {dineroEntregado:F2} €");
    Console.WriteLine($"Cambio: {cambio:F2} €");
}
#endregion
