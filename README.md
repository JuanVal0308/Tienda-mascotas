# 🐾 Tienda de Mascotas — Sistema OOP en C#

Sistema orientado a objetos para una tienda de mascotas, implementado en **C# .NET 8**, aplicando principios **SOLID** y los siguientes patrones de diseño:

| Patrón | Dónde se aplica |
|---|---|
| **Factory Method** | Creación de mascotas (`CreadorMascota` y subclases) |
| **Factory** | Creación de clientes (`IFactoryCliente`) |
| **Builder** | Construcción de servicios (`IServicioBuilder`) |
| **Observer** | Notificaciones a clientes (`GestorServicios` → `Cliente`) |
| **State** | Estados de un servicio (`Pendiente → En Proceso → Finalizado`) |
| **Memento** | Historial de estados (`ServicioMemento`, `HistorialServicio`) |
| **Strategy** | Métodos de pago (`PagoTarjeta`, `PagoEfectivo`, `PagoTransferencia`) |

---

## 📂 Estructura del proyecto

```
TiendaMascotas/
├── Empresa/          # Clase Empresa (punto de entrada del dominio)
├── Sistema/          # Coordinador + Historial (Memento)
├── Tienda/           # Tienda: orquesta clientes, servicios y productos
├── Clientes/         # Cliente (Observer) + GestorClientes (Factory)
├── Mascotas/         # IMascota + Perro, Gato, Ave, Tortuga, Hurón
├── FactoryMascotas/  # CreadorMascota abstracto + 5 creadores (Factory Method)
├── Productos/        # Producto base + Juguete, Alimento, Accesorio, Medicamento
├── Servicios/        # IServicio + 4 servicios concretos con State integrado
├── Builder/          # IServicioBuilder + builders para Veterinaria y Baño
├── Estado/           # IEstadoServicio + EstadoPendiente/EnProceso/Finalizado
├── Observer/         # IObserver, ISubject, GestorServicios
├── Pagos/            # IMetodoPago + PagoTarjeta/Efectivo/Transferencia
└── Program.cs        # Demo completa de todos los patrones
```

---

## 🚀 Cómo ejecutar

### Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/TU_USUARIO/TiendaMascotas.git
cd TiendaMascotas
dotnet build
dotnet run
```

---

## 🧩 Patrones de diseño

### Factory Method — Mascotas
`CreadorMascota` es una clase abstracta. Cada subclase (`CreadorPerro`, `CreadorGato`, etc.) decide qué tipo de `IMascota` instanciar.

### Factory — Clientes
`GestorClientes` delega la creación de `Cliente` a `IFactoryCliente`, desacoplando construcción de uso.

### Builder — Servicios
`IServicioBuilder` permite construir servicios paso a paso (`SetMascota`, `SetPrecio`, `Build`).

### Observer — Notificaciones
`GestorServicios` implementa `ISubject`. Los `Cliente` implementan `IObserver` y se suscriben automáticamente al registrarse.

### State — Estados del servicio
`ServicioBase` delega su comportamiento a `IEstadoServicio`. Avanza: `Pendiente → En Proceso → Finalizado`.

### Memento — Historial
`Sistema` guarda snapshots del estado de servicios en `HistorialServicio` usando `ServicioMemento`.

### Strategy — Pagos
El cliente elige entre `PagoTarjeta`, `PagoEfectivo` o `PagoTransferencia` en tiempo de ejecución.

---

## 📋 Principios SOLID aplicados

- **S** — Cada clase tiene una única responsabilidad.
- **O** — Abierto a extensión (Strategy, nuevos servicios) y cerrado a modificación.
- **L** — Las subclases sustituyen a sus bases sin romper el sistema.
- **I** — Interfaces pequeñas y específicas (`IObserver`, `IServicio`, `IMetodoPago`).
- **D** — Las clases de alto nivel dependen de abstracciones, no de implementaciones concretas.
