// ============================================================
//  Program.cs — Punto de entrada y demostración del sistema
//  Tienda de Mascotas con patrones de diseño SOLID
// ============================================================

using TiendaMascotas.Builder;
using TiendaMascotas.Clientes;
using TiendaMascotas.EmpresaCore;
using TiendaMascotas.FactoryMascotas;
using TiendaMascotas.Observer;
using TiendaMascotas.Pagos;
using TiendaMascotas.Productos;
using TiendaMascotas.Servicios;
using TiendaMascotas.SistemaCore;
using TiendaMascotas.Tienda;

// ── 1. Construcción de la jerarquía principal ──────────────
var gestorClientes  = new GestorClientes(new FactoryClienteImpl());
var gestorServicios = new GestorServicios();
var tienda          = new Tienda(gestorClientes, gestorServicios);
var sistema         = new Sistema(tienda);
var empresa         = new Empresa("PetWorld S.A.", sistema);

empresa.IniciarSistema();

// ── 2. Factory Method: crear mascotas ──────────────────────
Console.WriteLine("--- [Factory Method] Creación de mascotas ---");
var creadores = new CreadorMascota[]
{
    new CreadorPerro("Rex",    3),
    new CreadorGato("Michi",   2),
    new CreadorAve("Piolin",   1),
    new CreadorTortuga("Turbo",5),
    new CreadorHuron("Flash",  1),
};
var mascotas = creadores.Select(c => c.CrearMascota()).ToList();
foreach (var m in mascotas)
    Console.WriteLine($"  Creada: {m}");

// ── 3. Factory: registrar clientes (Observer auto-subscribe) ─
Console.WriteLine("\n--- [Factory + Observer] Registro de clientes ---");
var clienteAna  = tienda.RegistrarCliente("Ana García",  "555-0001");
var clienteLuis = tienda.RegistrarCliente("Luis Torres", "555-0002");

// Agregar mascotas a los clientes
clienteAna.AgregarMascota(mascotas[0]);   // Rex (Perro)
clienteAna.AgregarMascota(mascotas[1]);   // Michi (Gato)
clienteLuis.AgregarMascota(mascotas[2]);  // Piolin (Ave)

// ── 4. Builder: construir servicios ───────────────────────
Console.WriteLine("\n--- [Builder] Construcción de servicios ---");
var builderVet  = new BuilderServicioVeterinaria();
builderVet.SetMascota(mascotas[0]);
builderVet.SetPrecio(55.00);
var servicioVet = builderVet.Build();

var builderBano = new BuilderServicioBano();
builderBano.SetMascota(mascotas[1]);
var servicioBano = builderBano.Build();

// ── 5. Observer: GestorServicios notifica clientes ─────────
Console.WriteLine("\n--- [Observer] Notificando a clientes ---");
tienda.SolicitarServicio(servicioVet);
tienda.SolicitarServicio(servicioBano);

// ── 6. State: avanzar estados del servicio veterinario ──────
Console.WriteLine("\n--- [State] Avance de estados ---");
Console.WriteLine($"  Estado actual: {servicioVet.Estado.GetNombre()}");
servicioVet.EjecutarServicio();
Console.WriteLine($"  Estado actual: {servicioVet.Estado.GetNombre()}");
servicioVet.EjecutarServicio();
Console.WriteLine($"  Estado actual: {servicioVet.Estado.GetNombre()}");
servicioVet.EjecutarServicio(); // Finalizado — no más transiciones

// ── 7. Memento: guardar y restaurar estados ─────────────────
Console.WriteLine("\n--- [Memento] Guardado y restauración de estados ---");
sistema.RegistrarUltimoServicio(servicioVet);
sistema.GuardarEstado();
sistema.GuardarEstado();
sistema.Historial.MostrarHistorial();
sistema.RestaurarEstado();

// ── 8. Productos: catálogo ─────────────────────────────────
Console.WriteLine("\n--- Catálogo de Productos ---");
tienda.AgregarProducto(new Juguete("Pelota de goma",     5.99));
tienda.AgregarProducto(new Alimento("Croquetas premium", 22.50));
tienda.AgregarProducto(new Accesorio("Collar rojo",      12.00));
tienda.AgregarProducto(new Medicamento("Antiparasitario", 18.75));
tienda.MostrarProductos();

// ── 9. Strategy: métodos de pago ─────────────────────────
Console.WriteLine("\n--- [Strategy] Métodos de Pago ---");
double total = servicioVet.GetCosto() + servicioBano.GetCosto();
Console.WriteLine($"  Total a pagar: ${total:F2}");

IMetodoPago[] pagos =
{
    new PagoTarjeta(total, "Ana García", "1234567812345678"),
    new PagoEfectivo(total),
    new PagoTransferencia(total, "0011-0022-0033"),
};

foreach (var pago in pagos)
{
    bool ok = pago.Procesar(total);
    Console.WriteLine($"  Resultado: {(ok ? "✔ Aprobado" : "✘ Rechazado")}");
}

Console.WriteLine("\n✅ Demostración completada exitosamente.");
