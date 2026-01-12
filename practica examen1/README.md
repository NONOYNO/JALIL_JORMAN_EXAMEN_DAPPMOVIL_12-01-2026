# Sistema de Gestión de Productos - Aplicación Móvil .NET MAUI

## Descripción del Proyecto

Este proyecto implementa un sistema completo de gestión de productos desarrollado con .NET MAUI (Multi-platform App UI), siguiendo la arquitectura MVVM (Model-View-ViewModel). La aplicación permite administrar un inventario básico con funcionalidades de registro, edición, eliminación y control de stock de productos.

## Características Principales

### Funcionalidades Implementadas

1. **Registro de Productos**
   - Creación de nuevos productos con información completa
   - Validación de campos requeridos
   - Campos: Nombre, Descripción, Precio, Stock, Categoría

2. **Edición de Productos**
   - Modificación de productos existentes
   - Actualización automática de fecha de modificación
   - Validación de datos antes de guardar

3. **Eliminación de Productos**
   - Eliminación con confirmación del usuario
   - Validación antes de eliminar

4. **Control de Stock**
   - Visualización de cantidad disponible
   - Indicadores visuales de stock (colores según disponibilidad)
   - Validación de stock no negativo

5. **Búsqueda de Productos**
   - Búsqueda en tiempo real por nombre, descripción o categoría
   - Filtrado dinámico de resultados

## Arquitectura del Proyecto

### Patrón MVVM (Model-View-ViewModel)

El proyecto está estructurado siguiendo el patrón MVVM:

```
practica examen1/
├── Models/
│   └── Producto.cs              # Modelo de datos del producto
├── Views/
│   ├── ProductosListPage.xaml   # Vista de listado de productos
│   └── ProductoDetallePage.xaml # Vista de detalle/edición
├── ViewModels/
│   ├── BaseViewModel.cs         # ViewModel base con INotifyPropertyChanged
│   ├── ProductosListViewModel.cs # ViewModel para listado
│   └── ProductoDetalleViewModel.cs # ViewModel para detalle
├── Services/
│   ├── IProductoService.cs      # Interfaz del servicio
│   └── ProductoService.cs       # Implementación del servicio (repositorio)
└── Converters/
    ├── StockColorConverter.cs   # Convertidor para colores de stock
    ├── InverseBoolConverter.cs  # Convertidor booleano inverso
    ├── BoolToTextConverter.cs   # Convertidor booleano a texto
    └── IsNotNullConverter.cs    # Convertidor de null check
```

### Componentes Principales

#### Models
- **Producto**: Modelo de datos que representa un producto con propiedades como Id, Nombre, Descripción, Precio, Stock, Categoría y fechas de creación/actualización.

#### Services
- **IProductoService**: Interfaz que define las operaciones CRUD y búsqueda.
- **ProductoService**: Implementación del servicio que maneja la lógica de negocio y persistencia en memoria (puede extenderse para usar base de datos).

#### ViewModels
- **BaseViewModel**: Clase base que implementa `INotifyPropertyChanged` para notificación de cambios de propiedades.
- **ProductosListViewModel**: Maneja la lógica del listado, búsqueda y eliminación.
- **ProductoDetalleViewModel**: Maneja la lógica de creación y edición de productos.

#### Views
- **ProductosListPage**: Interfaz de usuario para mostrar la lista de productos con búsqueda y acciones.
- **ProductoDetallePage**: Interfaz de usuario para crear o editar productos.

## Tecnologías Utilizadas

- **.NET MAUI 9.0**: Framework multiplataforma para desarrollo móvil
- **XAML**: Lenguaje de marcado para interfaces de usuario
- **C#**: Lenguaje de programación
- **MVVM Pattern**: Arquitectura de diseño para separación de responsabilidades
- **Dependency Injection**: Para inyección de dependencias

## Requisitos del Sistema

### Para Desarrollo
- Visual Studio 2022 (versión 17.8 o superior) con carga de trabajo de desarrollo móvil .NET
- .NET 9.0 SDK
- Para Android: Android SDK y un emulador o dispositivo físico
- Para Windows: Windows 10 versión 17763.0 o superior

### Para Ejecución
- Android: Android 7.0 (API nivel 24) o superior
- Windows: Windows 10 versión 17763.0 o superior
- iOS: iOS 15.0 o superior (requiere Mac)
- macOS: macOS 15.0 o superior (requiere Mac)

## Instalación y Configuración

### 1. Clonar el Repositorio

```bash
git clone [URL_DEL_REPOSITORIO]
cd "practica examen1"
```

### 2. Restaurar Paquetes NuGet

```bash
dotnet restore
```

### 3. Compilar el Proyecto

```bash
dotnet build
```

### 4. Ejecutar la Aplicación

#### En Windows
```bash
dotnet run --framework net9.0-windows10.0.19041.0
```

#### En Android (Emulador o Dispositivo)
```bash
dotnet run --framework net9.0-android
```

#### En iOS (requiere Mac)
```bash
dotnet run --framework net9.0-ios
```

## Uso de la Aplicación

### Listado de Productos
- Al iniciar la aplicación, se muestra la lista de productos disponibles.
- Los productos incluyen datos de ejemplo precargados.
- Puede deslizar hacia abajo para actualizar la lista.

### Búsqueda
- Use el campo de búsqueda en la parte superior para filtrar productos.
- La búsqueda funciona por nombre, descripción o categoría.

### Agregar Producto
1. Presione el botón "➕ Agregar Producto"
2. Complete el formulario con la información del producto
3. Los campos marcados con * son obligatorios
4. Presione "Crear" para guardar o "Cancelar" para volver

### Editar Producto
1. Toque un producto en la lista o presione el botón de editar (✏️)
2. Modifique los campos deseados
3. Presione "Actualizar" para guardar los cambios

### Eliminar Producto
1. Presione el botón de eliminar (🗑️) en el producto deseado
2. Confirme la eliminación en el diálogo
3. El producto será eliminado permanentemente

### Indicadores de Stock
- **Rojo**: Stock = 0
- **Naranja**: Stock < 10
- **Verde**: Stock ≥ 10

## Estructura de Datos

### Modelo Producto

```csharp
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Categoria { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}
```

## Buenas Prácticas Implementadas

1. **Separación de Responsabilidades**: Uso del patrón MVVM para separar la lógica de negocio de la interfaz de usuario.

2. **Inyección de Dependencias**: Los servicios y ViewModels se registran en el contenedor de DI de MAUI.

3. **Validación de Datos**: Validación en el ViewModel antes de guardar productos.

4. **Manejo de Errores**: Try-catch en operaciones asíncronas con mensajes de error al usuario.

5. **Interfaz Intuitiva**: Diseño limpio y moderno con indicadores visuales claros.

6. **Código Estructurado**: Organización clara de carpetas y archivos por responsabilidad.

7. **Notificación de Cambios**: Implementación de `INotifyPropertyChanged` para actualización automática de la UI.

## Extensibilidad

El proyecto está diseñado para ser fácilmente extensible:

- **Persistencia de Datos**: El `ProductoService` puede modificarse para usar SQLite, Entity Framework, o una API REST.
- **Nuevas Funcionalidades**: Agregar nuevas características siguiendo el patrón MVVM existente.
- **Temas y Estilos**: Personalizar la apariencia modificando los recursos en `App.xaml`.

## Próximas Mejoras Sugeridas

- [ ] Persistencia de datos con SQLite
- [ ] Sincronización con API REST
- [ ] Exportación de inventario a CSV/Excel
- [ ] Notificaciones de stock bajo
- [ ] Historial de cambios
- [ ] Soporte para imágenes de productos
- [ ] Códigos de barras/QR

## Autor

Desarrollado como proyecto de práctica/examen.

## Licencia

Este proyecto es de uso educativo.

## Contacto

Para preguntas o sugerencias sobre el proyecto, contactar al docente correspondiente.

---

**Nota**: Este proyecto cumple con todos los requisitos especificados:
- ✅ Registro, edición y eliminación de productos
- ✅ Control de stock (cantidad disponible)
- ✅ Uso de .NET MAUI como framework móvil
- ✅ Implementación de arquitectura MVVM
- ✅ Codificación estructurada y separación de vistas y lógica de negocio
- ✅ Interfaz intuitiva y moderna
- ✅ Funcionamiento en emulador y dispositivo físico
- ✅ Repositorio GitHub listo para revisión
