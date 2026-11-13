# Análisis: del panel en Python a Angular + .NET

Fuentes: `CLAUDE.md` del panel, y el código de `panel-rodriguez-zapata` (`server.py`, `web/index.html`, `importar.py`, `exportar_excel.py`, `prueba.py`).
Regla: **no se descarta nada**. Cada función queda asignada a una capa del back y a una pantalla del front.

## 1. Contexto del negocio
- Servicios y Transportes Rodríguez Zapata S.A.S. (Girardota, Antioquia). Transporte de materiales en volqueta: 3 volquetas, 3 conductores, 3 administrativos. Moneda COP, zona horaria America/Bogota, interfaz en español.
- Usuarios: un administrador y una persona de contabilidad. **Los dos pueden hacer todo**, salvo que solo el administrador ve las cuentas, el historial y la actividad de la campana.
- La facturación electrónica se hace aparte en **Siigo Nube**: el panel registra el número y el valor de la factura, pero no calcula IVA ni retenciones.

## 2. Regla central del viaje (confirmada por el dueño)
Un **viaje** es una salida de **una** volqueta; si salen 3 volquetas, son 3 viajes.
- 1 viaje → **1 volqueta** (obligatoria).
- 1 viaje → **1 obra** (opcional: el panel permite "sin obra" y escribir el cliente).
- 1 viaje → **1 relación de facturación** (opcional: se llena al armar la relación).
- 1 viaje → **1 factura** (opcional: se llena al facturar).
- Una relación o una factura sí tienen **muchos** viajes.
- El cubo (m³) del viaje parte del cubo de la volqueta y se puede cambiar. `Total = round(m3 × valorM3)`.
- El viaje guarda también el **cliente**: es redundante cuando hay obra (la obra ya tiene cliente), pero hace falta cuando no hay obra.

El modelo ya creado cumple esto (cada referencia es un solo id).

## 3. Reparto por capas (arquitectura limpia)
| Capa | Responsabilidad | En el panel actual |
|---|---|---|
| Domain (.NET) | Entidades, DTOs, contratos | las 18 tablas ya creadas |
| Application (.NET) | Casos de uso, validaciones, reglas y cálculos | `saldo()`, `facturaEstado()`, `alertas()`, "pagar crea un gasto" |
| DAL (.NET) | EF Core y repositorios | `localDb` + SQLite |
| API (.NET) | Controllers, auth, archivos | `server.py` |
| Angular core | Auth, interceptores, guards, servicios HTTP | `postJSON`, `pedirLogin` |
| Angular shared | Componentes visuales reutilizables | `plate()`, `pill`, `money()`, `openForm`, `toast` |
| Angular features | Una carpeta por pantalla | las 11 vistas del menú |

**Regla clave:** el front solo muestra y captura. Todo estado derivado (vencida, por vencer, saldo, ganancia, alertas, KPIs) lo calcula el back y llega listo en el DTO. Hoy `index.html` mezcla negocio, cálculo y pantalla.

## 4. Inventario de funcionalidades

### 4.1 Cuentas y seguridad
| # | Función | Detalle a conservar | Destino |
|---|---|---|---|
| A1 | Login | usuario sin distinguir mayúsculas; mismo tiempo de respuesta si no existe | Back: Auth |
| A2 | Sesión | sin "recordarme": 12 h de inactividad (se renueva con el uso); con "recordarme": 24 h | Back + interceptor/guard |
| A3 | Bloqueo | 5 intentos errados por IP o por cuenta → 5 min (429) | Back |
| A4 | Roles | `admin` y `contabilidad` | Back: policies · Front: guard |
| A5 | Cambiar contraseña | pide la actual; mín. 8 caracteres; distinta del usuario; cierra las otras sesiones | Back + Ajustes |
| A6 | Código de recuperación | un solo uso, `XXXX-XXXX-XXXX`, sin 0/O/1/I, se guarda solo su hash | Back + Ajustes |
| A7 | Recuperar contraseña | usuario + código + nueva; cierra todas las sesiones | Back + login |
| A8 | Cerrar sesión / en todos los equipos | | Back + Front |
| A9 | Admin restablece contraseña ajena | pide la del admin; cierra las sesiones de esa cuenta | Back + Ajustes |
| A10 | Historial (solo admin) | cada crear/editar (con antes y después)/borrar, logins (también fallidos), descargas, importación, cambios de clave | Back: `AuditLog` · Front: tabla |
| A11 | Validación de origen | hoy solo `localhost`; **hay que cambiarlo al publicar** | Back: CORS al origen del Angular |
| A12 | **Código para editar** | se valida en el navegador con un hash (el propio código lo marca como atajo); desbloquea 10 min | **Mover al servidor**: reconfirmar contraseña o permiso por rol |

### 4.2 Datos maestros
| # | Función | Reglas | Destino |
|---|---|---|---|
| M1 | Clientes | nombre único sin distinguir mayúsculas; no se borra con obras | Back (falta validar mayúsculas) |
| M2 | Obras | cliente obligatorio; activa/terminada; precios por m³ por material (sin repetidos, > 0) | Back listo |
| M3 | Estadísticas de obra | viajes del mes, facturado y gastos del año | Back: resumen |
| M4 | Datos de la empresa | razón social, NIT, dirección, ciudad, teléfonos, correo, logo (≤ 600 px) | Back listo |
| M5 | Listas fijas | categorías de gasto, materiales, documentos, sistemas, posiciones de llanta, plazo 30 días | Back: `/api/Catalogs` |

### 4.3 Operación
| # | Función | Reglas | Destino |
|---|---|---|---|
| V1 | Viaje: crear/editar/borrar | al elegir obra y material el precio se llena solo y se puede cambiar (`precioManual`); tipo `material` (remisión) o `botadero` (material "Tierra"); búsqueda de precio sin tildes ni mayúsculas | Back listo · Front con cálculo en vivo |
| V2 | Viaje en relación/factura | **Decidido: no se edita ni se borra suelto.** Para cambiarlo hay que editar la relación (si no tiene factura) o quitar la factura | Hecho en back (Update/Delete de `Trip`); la relación con factura también queda bloqueada |
| V3 | Lista de viajes | filtros de mes, volqueta y cliente; suma del filtro | Back: filtros de fecha |
| V4 | **Nueva relación** | se llena fila por fila como el Excel; número consecutivo **por cliente**; valida fecha, cubo y valor; **al guardar cada fila se crea como viaje** y se descarga el Excel; rollback si algo falla | Falta: caso de uso transaccional |
| V5 | Editar relación | solo sin factura; agrega, quita y corrige viajes | Falta en back |
| V6 | Borrar relación | bloqueada si tiene factura; **borra sus viajes** | Cascada hecha; falta bloqueo por factura |
| V7 | Registrar factura de Siigo | número único; crea la factura con la suma de los viajes y enlaza viajes y relación | Falta en back |
| V8 | Vista de relaciones | KPIs, resumen por obra, filtros; estados Sin facturar / Facturada / Abonada / Pagada | Back: resumen |
| V9 | **Excel de la relación** | encabezado con logo y datos de la empresa; tablas por obra (material = `# REMISIÓN`, botadero = `# BOTADERO`); subtotales y `TOTAL RELACIÓN`; archivo `RELACION_<n>_OBRA_<OBRA>_<dd-mm-aa>.xlsx` | Falta: generador Excel |

### 4.4 Finanzas
| # | Función | Reglas | Destino |
|---|---|---|---|
| F1 | Gastos | volqueta o "General"; categoría; obra y proveedor opcionales | Back listo |
| F2 | Cartera | vence = emisión + 30 días; estados pagada / vencida / pendiente; KPIs (por cobrar, vencido, sin facturar, cobrado del mes) | Back: estado y KPIs |
| F3 | Abonos | no superan el saldo; al completar el valor queda **pagada**; quitar un abono la **reabre**; guarda quién lo registró | Falta campo `RecordedBy` y casos de uso |
| F4 | Marcar pagada | registra como abono el saldo que falta | Falta en back |
| F5 | Borrar factura | viajes y relación quedan sin factura | Desvinculación hecha |
| F6 | Cuentas por pagar | vence = fecha + plazo; estados pagada / vencida / por vencer (≤ 7 d) / pendiente; "a quién le debemos" | Back: estado y resumen |
| F7 | Pagar cuenta | **crea un gasto automático** y guarda su id | Falta en back |
| F8 | Editar cuenta pagada | también actualiza ese gasto | Falta en back |

### 4.5 Flota
| # | Función | Reglas | Destino |
|---|---|---|---|
| T1 | Lista de volquetas | ganancia del mes, ingresos, gastos, viajes, km y avisos | Back: resumen |
| T2 | Ficha técnica | ~30 datos del vehículo + conductor | Back listo |
| T3 | Volqueta nueva | nace con 6 mantenimientos programados por defecto | Falta en el handler |
| T4 | Borrado | si tiene viajes o gastos solo se marca **inactiva** | Bloqueo hecho |
| T5 | Vencimientos de documentos | vigente / por vencer (≤ 30 d) / vencido | Back: estado |
| T6 | Operación mensual | un registro por volqueta y mes; recorridos y km/galón | Falta único (volqueta, mes) |
| T7 | Trabajo mecánico | P/C; puede crear su gasto (categoría Mantenimiento, enlazado en ambos sentidos; se borra con él); **actualiza `kmActual` y la programación** | Falta en back |
| T8 | Programados | Vencido / Próximo (500 km o 15 días) / Al día / Sin programar | Back: estado |
| T9 | Llantas | posiciones según ejes (4x2 y 6x4); estado B/R/M; alerta si M o labrado < 1,6 mm | Back listo |
| T10 | Novedades | texto, fecha y autor | Back listo |

### 4.6 Pantallas calculadas
| # | Pantalla | Qué calcula | Destino |
|---|---|---|---|
| R1 | Inicio | ganancia, ingresos y gastos del mes con % frente al mes anterior; "nos deben" / "debemos"; gráfico de 6 meses; alertas; ganancia por volqueta; top 5 clientes del año | `GET /api/Dashboard?month=` |
| R2 | Resultados | por mes (ingresos, gastos, ganancia, margen, cobrado); por volqueta (viajes, m³, km, ganancia por km); categoría × volqueta | `GET /api/Reports/results` |
| R3 | Calendario | vencimientos de documentos, cobros y pagos + próximos 60 días | `GET /api/Calendar?month=` |
| R4 | Alertas | facturas vencidas (por **saldo**), pagos, documentos, mantenimientos y llantas | `GET /api/Alerts` |
| R5 | WhatsApp | enlaces `wa.me` con texto prellenado | Front (con datos del back) |
| R6 | Campana | pendientes + actividad reciente (solo admin ve la actividad) | Tabla `Activity` |
| R7 | Buscador Ctrl+K | sin tildes, varias palabras, resultados agrupados; lleva al registro y lo resalta | `GET /api/Search?q=` |

### 4.7 Archivos y Excel
| # | Función | Reglas | Destino |
|---|---|---|---|
| X1 | Soportes | JPG, PNG, WEBP o PDF; se verifica la **firma del archivo**; máx. 10 MB; solo con sesión; se borran con su registro; las fotos se reducen a ≤ 1600 px en el navegador; HEIC no se admite | Tabla `Attachment` + archivos |
| X2 | Exportar a Excel | 9 hojas elegibles; filtros de período, volqueta, cliente, obra y proveedor; contador previo; totales que se recalculan al filtrar | Falta: generador Excel |
| X3 | Importar desde Excel | plantilla; 6 hojas; **vista previa → confirmar**; no duplica (cliente y obra por nombre, factura por número, viaje por placa + fecha + recibo + remisión, gasto por fecha + placa + valor + descripción); errores por fila; ≤ 20.000 filas | Falta en back |
| X4 | Datos de ejemplo | marca `ejemplo` | No se migra |

### 4.8 Experiencia de usuario
- Tema oscuro tipo "liquid glass" con acento amarillo `#f5b70f`. **No usar `filter: blur` animado ni `backdrop-filter` en las tarjetas** (se quitaron por rendimiento).
- Menú lateral con píldora animada, números que suben contando, entrada animada, respeto a `prefers-reduced-motion`.
- Botón flotante **"+ Agregar"**, diálogos de formulario, *toast*, confirmación de borrado con doble clic.
- Formato `es-CO`: COP sin decimales, fechas `dd/mm/aaaa` en pantalla y `AAAA-MM-DD` en datos.

## 5. Lo que el back actual NO cubre
**Correcciones al modelo ya creado**
1. `BillingStatement.Number` es único global; debe ser único **por cliente** (índice compuesto ClientId + Number).
2. `InvoicePayment` necesita `RecordedBy`.
3. Únicos que faltan: `MonthlyOperation` (TruckId, Month), `WorksitePrice` (WorksiteId, Material); `Client.Name` sin distinguir mayúsculas.
4. Tablas nuevas: `User`, `Session`, `AuditLog`, `Activity`, `Attachment`.
5. Los estados derivados no se guardan: se calculan en Application.

**Casos de uso que hoy viven en el navegador**: crear/editar relación con viajes (transaccional), registrar factura, abonar / quitar abono / marcar pagada, pagar cuenta (crea gasto), trabajo mecánico con gasto, `kmActual` y programación, crear volqueta con programados, bloqueo de borrado de relación con factura.

**Endpoints calculados**: Dashboard, Results, Calendar, Alerts, Search y los resúmenes de Obras, Relaciones, Cartera, Por pagar y Volquetas.

**Servicios**: autenticación y roles, auditoría, Excel (exportar, plantilla, importar, relación) y archivos adjuntos.

## 6. Preguntas abiertas
1. ~~Viaje con relación o factura~~ — **resuelto:** no editable ni borrable (aplicado en el back).
2. **Obra del viaje:** ¿sigue opcional (permitir "sin obra")?
3. **Código de edición:** ¿se reemplaza por reconfirmar la contraseña, por rol, o se elimina?
4. **Contraseñas:** las actuales son de 4 dígitos y el hash no es compatible con .NET: las 2 cuentas se recrean con mínimo 8 caracteres.
5. **Biblioteca visual de Angular:** Material, PrimeNG o componentes propios para conservar el diseño.
6. **Excel en .NET:** hoy se genera a mano; conviene ClosedXML o EPPlus (dependencia nueva).
7. **Soportes:** carpeta en disco (como hoy) o tabla con `varbinary`.

## 7. Orden de migración sugerido
0. Ajustes al modelo (sección 5, puntos 1–3) y script SQL.
1. Autenticación y roles (A1–A12).
2. Casos de uso de negocio (V2, V4–V7, F3–F8, T3, T7).
3. Endpoints calculados (R1–R4 y resúmenes).
4. Excel (X2, X3, V9) y archivos adjuntos (X1).
5. Auditoría, actividad y búsqueda.
6. Importador desde `panel.db` y conciliación de totales.
7. Front Angular: shell + login → datos maestros → viajes y relaciones → cartera, gastos y por pagar → flota → dashboard, resultados y calendario → ajustes.
8. Pruebas de paridad: portar los asserts de `prueba.py` a xUnit y comparar totales con los mismos datos.
