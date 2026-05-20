// ============================================================
//  Program.cs — Punto de entrada (delgado)
//  Solo ensambla dependencias e invoca Controllers.
//  Capas: Domain | Application | Infrastructure | Presentation
// ============================================================

using TiendaMascotas.Application.UseCases;
using TiendaMascotas.Business.Events;
using TiendaMascotas.Business.Pagos;
using TiendaMascotas.Business.Productos;
using TiendaMascotas.Technology.Cache;
using TiendaMascotas.Technology.Factories.Clientes;
using TiendaMascotas.Technology.Factories.Mascotas;
using TiendaMascotas.Technology.Patterns.Builder;
using TiendaMascotas.Technology.Patterns.Memento;
using TiendaMascotas.Technology.Patterns.Observer;
using TiendaMascotas.Technology.Repositories;
using TiendaMascotas.Presentation.Controllers;
using TiendaMascotas.Presentation.DTOs;

// ── Domain Events: suscripción de handlers ───────────────────
DomainEventPublisher.Subscribe(evt =>
    Console.WriteLine($"[DomainEvent] {evt.GetType().Name} @ {evt.OcurridoEn:HH:mm:ss}"));

// ── Infraestructura: repositorios, caché, observador ─────────
var clienteRepo    = new ClienteRepository();
var citaRepo       = new CitaRepository();
var ventaRepo      = new VentaRepository();
var mascotaRepo    = new MascotaRepository();
var gestorServicios = new GestorServicios();
var historial       = new HistorialServicio();
var cache           = new MemoryCacheService();

// ── Use Cases ─────────────────────────────────────────────────
var registrarClienteUC   = new RegistrarClienteUseCase(clienteRepo);
var agendarCitaUC        = new AgendarCitaUseCase(citaRepo);
var realizarVentaUC      = new RealizarVentaUseCase(ventaRepo);
var atenderMascotaUC     = new AtenderMascotaUseCase(new BuilderServicioVeterinaria());
var realizarBanoUC       = new RealizarBanoUseCase(new BuilderServicioBano());
var generarFacturaUC     = new GenerarFacturaUseCase(ventaRepo);
var guardarHistorialUC   = new GuardarHistorialUseCase(historial);
var notificarClientesUC  = new NotificarClientesUseCase(gestorServicios);

// ── Controllers (Presentation) ────────────────────────────────
var clienteCtrl  = new ClienteController(registrarClienteUC, cache);
var citaCtrl     = new CitaController(agendarCitaUC);
var ventaCtrl    = new VentaController(realizarVentaUC, generarFacturaUC);
var servicioCtrl = new ServicioController(atenderMascotaUC, realizarBanoUC, guardarHistorialUC);

// ──────────────────────────────────────────────────────────────
Console.WriteLine(new string('=', 52));
Console.WriteLine("  PetWorld S.A. — Sistema iniciado");
Console.WriteLine(new string('=', 52) + "\n");

// ── 1. Factory Method: crear mascotas ─────────────────────────
Console.WriteLine("══ [Factory Method] Creación de mascotas ══");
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
{
    Console.WriteLine($"  Creada: {m}");
    mascotaRepo.Guardar(m);
}

// ── 2. Registrar clientes via Controller (DTO → Use Case) ─────
Console.WriteLine("\n══ [Controller + Use Case] Registro de clientes ══");
var dtoAna  = new RegistrarClienteDto { Nombre = "Ana García",  Telefono = "555-0001" };
var dtoLuis = new RegistrarClienteDto { Nombre = "Luis Torres", Telefono = "555-0002" };

var resAna  = clienteCtrl.Registrar(dtoAna);
var resLuis = clienteCtrl.Registrar(dtoLuis);

// Recuperar aggregates para operaciones posteriores
var clienteAna  = clienteRepo.ObtenerPorId(resAna.Id)!;
var clienteLuis = clienteRepo.ObtenerPorId(resLuis.Id)!;

// Suscribir al Observer
gestorServicios.Attach(clienteAna);
gestorServicios.Attach(clienteLuis);

// Agregar mascotas (solo a través del aggregate root)
clienteAna.AgregarMascota(mascotas[0]);   // Rex
clienteAna.AgregarMascota(mascotas[1]);   // Michi
clienteLuis.AgregarMascota(mascotas[2]);  // Piolin
clienteRepo.Guardar(clienteAna);
clienteRepo.Guardar(clienteLuis);

// ── 3. Citas via CitaController ───────────────────────────────
Console.WriteLine("\n══ [CitaController] Agendamiento de citas ══");
var dtoCita1 = new AgendarCitaDto
    { ClienteId = clienteAna.Id, Fecha = DateTime.Now.AddDays(1), Motivo = "Revisión anual" };
var dtoCita2 = new AgendarCitaDto
    { ClienteId = clienteLuis.Id, Fecha = DateTime.Now.AddDays(2), Motivo = "Vacunación" };

citaCtrl.Agendar(dtoCita1, clienteAna, mascotas[0]);
citaCtrl.Agendar(dtoCita2, clienteLuis, mascotas[2]);

var citas = citaRepo.ObtenerTodas();
Console.WriteLine($"\n  Citas registradas ({citas.Count}):");
foreach (var c in citas)
    Console.WriteLine($"  • {c}");

// ── 4. Servicios via ServicioController ───────────────────────
Console.WriteLine("\n══ [ServicioController] Builder + State ══");
var servicioVet  = servicioCtrl.AtenderMascota(mascotas[0], precio: 55.00);
var servicioBano = servicioCtrl.RealizarBano(mascotas[1]);

// ── 5. Notificaciones (Observer) ──────────────────────────────
Console.WriteLine("\n══ [NotificarClientesUseCase] Observer ══");
notificarClientesUC.Ejecutar("Vacunación Completa disponible");
notificarClientesUC.Ejecutar($"Servicio '{servicioVet.Nombre}' → {servicioVet.Estado.GetNombre()}");

// ── 6. Ventas via VentaController (Strategy) ──────────────────
Console.WriteLine("\n══ [VentaController] Strategy — Pagos ══");
var dtoVenta1 = new RealizarVentaDto
    { ClienteId = clienteAna.Id, NombreServicio = servicioVet.Nombre, MetodoPago = "PagoTarjeta" };
var dtoVenta2 = new RealizarVentaDto
    { ClienteId = clienteAna.Id, NombreServicio = servicioBano.Nombre, MetodoPago = "PagoEfectivo" };

ventaCtrl.ProcesarVenta(dtoVenta1, clienteAna, servicioVet,
    new PagoTarjeta(servicioVet.GetCosto(), "Ana García", "1234567812345678"));
ventaCtrl.ProcesarVenta(dtoVenta2, clienteAna, servicioBano,
    new PagoEfectivo(servicioBano.GetCosto()));

// ── 7. Historial (Memento) ────────────────────────────────────
Console.WriteLine("\n══ [GuardarHistorialUseCase] Memento ══");
servicioCtrl.MostrarHistorial();

// ── 8. Factura via VentaController ────────────────────────────
Console.WriteLine("\n══ [VentaController] Facturación ══");
ventaCtrl.MostrarFactura(clienteAna);

// ── 9. Catálogo de productos ──────────────────────────────────
Console.WriteLine("\n══ Catálogo de Productos ══");
var productos = new List<Producto>
{
    new Juguete("Pelota de goma", 5.99),
    new Alimento("Croquetas premium", 22.50),
    new Accesorio("Collar rojo", 12.00),
    new Medicamento("Antiparasitario", 18.75)
};
foreach (var p in productos)
    Console.WriteLine($"  {p}");

// ── 10. Demostrar caché ───────────────────────────────────────
Console.WriteLine("\n══ [Cache] Segunda consulta desde caché ══");
clienteCtrl.Registrar(dtoAna); // debe retornar desde caché

Console.WriteLine("\n✅ Demostración completada exitosamente.");
