# Roca Maya · Fase 5 de migración

Los ocho diálogos existentes de autorización, cobro, conteo de caja, abono y mantenimiento/selección adoptan [el diccionario de modales](../SistemaRocaMaya/Assets/DialogPresentation.xaml). Comparten superficie, título de 16 DIP, radio de 8 DIP, encabezado y pie fijos y botones de texto. Los formularios que podían cortar mensajes incorporan desplazamiento en el cuerpo. Las ventanas conservan su propietario, su barra y sombra nativas, sus dimensiones base y los logotipos que ya mostraban.

| Comportamiento | Aplicación en el lote |
| --- | --- |
| Validación en línea | `FieldFeedback` usa los tokens de borde y texto de error y notifica cambios al lector de pantalla cuando hay un consumidor. Se conservan los mensajes, las validaciones, los eventos y sus vínculos. |
| Confirmaciones bloqueantes | La ventana compartida sustituye los tres avisos existentes de vaciar venta, registrar crédito y cerrar sesión con caja abierta. Las acciones se identifican con texto explícito. Cancelar recibe el foco inicial y es la opción de Enter predeterminada. Esc y el cierre de la ventana cancelan. |
| Aviso persistente | Caja cerrada conserva su acción Abrir caja y muestra el estado sobre el overlay aprobado. Los controles detrás del aviso quedan inhabilitados también para teclado mientras la caja está cerrada. |
| Aviso temporal | En Clientes, la ficha que devuelve un guardado confirmado muestra un aviso de éxito durante tres segundos. El contador se pausa con puntero o foco dentro del aviso. Cerrar el aviso permite volver al control anterior cuando sigue disponible. Los errores permanecen visibles en línea. |
| Carga y vacío | Clientes distingue la carga, el catálogo vacío y la búsqueda sin coincidencias. Las confirmaciones y los formularios conservan la protección existente durante operaciones en curso. |

La presentación de confirmaciones no modifica la autorización, el cálculo, la persistencia ni los criterios de éxito. Después de cancelar un crédito se sigue limpiando el código de autorización. Al aceptar Contar caja se sigue abriendo el diálogo de conteo antes de cerrar. Los atajos de cobro existentes y los permisos de ficha conservan su comportamiento declarado. El aviso temporal se aplica solo al guardado confirmado desde el catálogo piloto.

## Verificación

- Compilación cruzada WPF con SDK .NET 8.0.422, cero errores y cero advertencias. Las siete pruebas del generador pasan.
- Se compararon los ocho XAML anteriores y nuevos para verificar nombres, bindings, validaciones declaradas, eventos de teclado, controles de solo lectura y acciones predeterminadas. Se verificaron las referencias de recursos y la configuración de cancelación de las nuevas confirmaciones.
- Queda pendiente probar en Windows el foco real y su retorno, Enter/Esc, recorridos Tab y Shift+Tab, cancelación y fallos con una base aislada, lector de pantalla y caducidad/pausa del aviso. Verificar los diálogos en varios DPI y mensajes largos.
