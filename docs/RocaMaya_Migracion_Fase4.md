# Roca Maya · Fase 4 de migración

El [shell](../SistemaRocaMaya/Views/ShellWindow.xaml) usa el ancho **disponible del área cliente** en DIP para distribuir el menú y el módulo activo. El encabezado de sesión se integra con el botón del menú. El título, el logotipo, los filtros y las acciones de cada módulo permanecen en su propia vista.

| Ancho disponible | Menú automático |
| --- | --- |
| Menos de 1000 DIP | 48 DIP, solo iconos. |
| De 1000 a menos de 1200 DIP | 160 DIP, con etiquetas. |
| Desde 1200 DIP | 184 DIP. El espacio adicional se asigna al módulo. |

El menú recuerda la preferencia manual mientras cambia el ancho. En el modo enfoque de Caja ocupa 0 DIP y sale del recorrido de teclado. F11 activa o desactiva ese modo en Caja y Esc lo desactiva. El mínimo nativo de ancho pasa de 1024 a 840 DIP para permitir un área cliente por debajo de 1000 DIP. Al contraer el menú, se recuperan los 184 DIP de diferencia entre el menú anterior de 232 DIP y el nuevo de 48 DIP. El objetivo de revisión sigue siendo una ventana de 1024×640 DIP.

El [diccionario del shell](../SistemaRocaMaya/Assets/ShellPresentation.xaml) usa el fondo institucional, filas de mínimo 32 DIP, etiquetas a 13 DIP, iconos a 20 DIP e indicador lateral de 3 DIP. Las etiquetas largas se ajustan en varias líneas. En el modo contraído, los módulos y la salida conservan nombres accesibles y tooltips. Las geometrías de Lucide 0.468.0 se incorporaron como recursos WPF con [sus avisos de licencia](../SistemaRocaMaya/Assets/Licenses/Lucide.txt), que se copian a la salida del proyecto.

## Flujos conservados

- Gerencia abre Ventas y mantiene 13 destinos en el orden existente. Empleado abre Caja y mantiene Caja, Crédito e Inventario.
- El shell sigue usando las nueve plantillas de módulo existentes y sincroniza una sola selección con la sección activa. Las cinco vistas contables comparten su ViewModel, e Inventario y Kardex PEPS mantienen su ruta compartida.
- Los comandos conservan los controles de acceso, de operación ocupada y de turno abierto. El cierre de sesión sigue gestionando la confirmación y el conteo al cerrar Caja.

## Verificación

- Compilación cruzada con SDK .NET 8.0.422 para Windows, cero advertencias y cero errores. Los recursos generados coinciden con los tokens y pasan las siete pruebas del generador.
- Se ejecutó el ViewModel del shell en .NET con dobles de autenticación, caja y módulos. Se comprobaron nueve anchos incluidos los límites, preferencia manual al redimensionar, modo enfoque, destinos por rol, navegación bloqueada y cierre de sesión con y sin caja abierta.
- Se cotejaron estáticamente las nueve plantillas, las rutas de navegación y cierre, los atajos y las referencias de recursos XAML. El contraste calculado es 11,88:1 para el texto normal, 6,57:1 para la selección y 4,84:1 para el anillo de foco sobre el fondo de hover.
- Queda pendiente abrir WPF en Windows para comprobar cambios de DPI y de monitor, navegación con teclado, modo enfoque, texto largo, menú con desplazamiento y conservación de las acciones de los módulos a 1024×640 DIP y en modo compacto.
