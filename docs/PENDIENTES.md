# Hoja de ruta y pendientes

Segundo corte: 2026-11-13 (el primero fue el 2026-11-11). Este corte deja la aplicación completa para operar el negocio a mano y abre la etapa de pruebas del product owner y de preparación del despliegue. El panel de Python no se usa: se empieza de cero, los datos se cargan a mano desde el front nuevo y eso sirve de prueba real. Las reglas del negocio confirmadas por el dueño se respetan (están en `ANALISIS_FUNCIONALIDADES.md` y en los validadores); la forma de operar y las pantallas se diseñan para el usuario y no copian a Python.

## ANTES: lo que ya está hecho y verificado

### API (carpeta `ApiPanelRodriguezZapata`)
- 19 tablas con scripts manuales en `Database/`, 18 CRUD protegidos con `[Authorize]`, login con JWT de 15 minutos, registro, usuarios, roles, bloqueo por intentos y límite de peticiones.
- Códigos estables en los 401 (`token_missing`, `token_duplicated_bearer`, `token_expired`, `session_invalid`, `token_invalid`).
- CORS por configuración (`Cors:Origins`) y probado desde el navegador sin proxy.
- Correcciones de reglas: la violación de un índice único responde 400 en lugar de 500; los borrados con varios pasos van en una transacción y se revierten si algo falla.
- Fase 4, endpoints calculados de solo lectura (nada se guarda): `api/Dashboard`, `api/Result`, `api/Portfolio`, `api/Calendar`, `api/Alert`, `api/Search`. Verificados con datos sembrados de cifras conocidas.
- Importador opcional `--import-panel` (ver la referencia al final). Probado; no se amplía.

### Front (carpeta `PanelRodriguezZapataFront`)
- Estilo copiado del panel de Python: tema oscuro de vidrio, acento ámbar, fuentes Barlow, menú lateral de íconos, componente de íconos y botón de confirmar compartido.
- Cada página y componente tiene su `.ts`, `.html` y `.css`.
- Login, registro, inicio (vacío), mi cuenta (con teléfono), usuarios, clientes y obras con precios por m³.
- `API_URL` por ambiente (`src/environments`), aviso de sesión por causa del 401, locale es-CO.

## ANTES (2): lo hecho entre el 2026-11-11 y el 2026-11-13, verificado en el navegador

Resumen de lo que ya existe (el detalle está en los párrafos de abajo):
- **Operación:** volquetas con ficha completa, viajes, gastos, cuentas por pagar (con pago que crea su gasto y edición que lo mantiene al día), clientes, obras con precios, empresa con logo.
- **Facturación:** relaciones por cliente (crear, editar sin factura, borrar), factura de Siigo ligada a sus viajes, abonos, marcar pagada, Excel de la relación y un PDF por relación y por factura.
- **Lo calculado:** Inicio, Resultados, Cartera, Calendario, campana de alertas y buscador Ctrl+K.
- **Seguridad y cuentas:** cuentas creadas solo por dentro, roles y páginas en base de datos con permiso por página en la API, sesión de 15 minutos que se renueva con actividad y tope de 7 horas con aviso a los 2 minutos.
- **Forma de usar el panel:** avisos tipo toast, ventana de confirmación compartida, formularios de registros con clic en la fila (ver «Formularios de registros»).
- **Sin control de versiones** y **sin pruebas automáticas** todavía.

El bloque A empezó a avanzar (2026-11-12): las pantallas **Volquetas**, **Viajes** y **Gastos** están terminadas, conectadas al menú y a las rutas, el front compila y se verificaron en el navegador contra una API y una base temporales.
- **Volquetas:** ficha completa (datos básicos, vehículo, propietario, conductor), crear, editar, inactivar y eliminar; rechaza placas repetidas; si tiene movimientos el aviso sugiere inactivarla.
- **Viajes:** volumen sugerido desde el cubo de la volqueta, obras filtradas por cliente, precio automático desde la lista de precios de la obra (o manual), total calculado al momento, filtros por mes, volqueta y cliente con totales; un viaje ya facturado o en relación no se edita ni se borra.
- **Gastos:** volqueta o general, categoría, proveedor, obra; filtros por mes, volqueta y categoría con total.
- Todos los borrados usan el botón de doble clic; los mensajes de error de la API siguen en inglés (bloque G y bloque D).

**Cuentas por pagar (Por pagar):** lista con vencimiento (compra más plazo) y estado (vencida, por vencer en 7 días, pendiente, pagada), totales de "Debemos" y "Vencido", filtros y búsqueda, crear, editar y eliminar. "Pagar" usa el caso de uso nuevo de la API `POST api/AccountPayable/{id}/pay`, que en una sola transacción crea el gasto (categoría, proveedor, valor, volqueta y obra de la cuenta, con la fecha del pago), deja la cuenta pagada y guarda el `ExpenseId`; pagar dos veces da 400 y una cuenta inexistente 404. Pendiente de ese caso (bloque B, punto 4): editar una cuenta ya pagada también debería actualizar su gasto; hoy la pantalla no deja editarla.

**Ficha de volqueta** (ruta `/volquetas/:id`, botón "Ficha" en la lista): resumen y cinco secciones con crear, editar y eliminar, hechas con un componente reutilizable (`shared/ui/record-section`) configurado por sección: documentos (vigente, por vencer en 30 días, vencido), mantenimientos programados (al día, próximo si faltan 500 km o 15 días, vencido, según el kilometraje actual), llantas (se marca "Cambiar" si el estado es malo o el labrado baja de 1,6 mm; posiciones sugeridas según los ejes), operación mensual (un registro por mes; recorrido y km por galón calculados) y novedades. Los estados coinciden con los de `api/Alert`. Con el bloque B se añadió la sección de trabajos mecánicos (tipo, sistema, repuestos, taller, valor, actividad programada y «Registrar como gasto» solo al crear); las demás secciones de la ficha no se recargan solas al registrar un trabajo, hay que refrescar la página para ver el km y el programado nuevos.

**Empresa** (ruta `/empresa`, solo administrador, ítem "Empresa" en el menú): un único registro; si no existe se muestra "Registrar la empresa" y si existe se edita (nunca duplica). Campos: nombre (obligatorio), NIT, ciudad, dirección, teléfonos, correo y logo. El logo se elige desde un archivo, se reduce a 400 px y se guarda como JPG en el mismo registro; se puede cambiar o quitar. Contabilidad no ve el ítem y, si escribe la dirección, vuelve a Inicio. Con esto el bloque A quedó completo y la sección de trabajos mecánicos de la ficha se hizo después con el bloque B.

**Relaciones** (ruta `/relaciones`): lista con número, cliente, fecha, periodo, cantidad de viajes, total y estado (Sin facturar, Facturada, Abonada, Pagada, con el número de la factura); filtro por cliente. «Nueva relación» abre una grilla fila por fila: cliente, fecha, periodo opcional y filas con fecha, volqueta, obra, tipo, material, recibo, remisión, m³ y precio. El volumen sale del cubo de la volqueta y el precio de la lista de la obra (o manual); el total se calcula al momento. Al guardar usa `POST api/BillingStatement/compose` (consecutivo por cliente, todo o nada). Borrar una relación sin factura borra también sus viajes; con factura queda bloqueado.

**Cartera** (ruta `/cartera`): KPIs (por cobrar, vencido, sin facturar, cobrado del mes), lista de facturas con abonado, saldo y estado (pendiente, vencida, pagada) con filtro y búsqueda. «Registrar factura» elige cliente y marca relaciones o viajes sueltos sin factura; muestra el total antes de guardar y usa `POST api/Invoice/issue`. Por factura: Abonar (no supera el saldo), ver y quitar abonos (reabre la factura), Marcar pagada (registra el saldo como abono) y Eliminar (sus viajes y relaciones quedan sin facturar). Verificado el 2026-11-12 en el navegador contra una API y una base temporales, incluida la sección de trabajos mecánicos de la ficha.

**Inicio** (ruta `/inicio`): selector de mes; tarjetas de ingresos, gastos y utilidad con variación contra el mes anterior, viajes, por cobrar (con facturas vencidas) y por pagar (ambas enlazan a su pantalla); gráfico de barras propio (`shared/ui/bar-chart`, ingresos contra gastos) de los últimos 6 meses; mejores 5 clientes del año; tabla de volquetas del mes con enlace a su ficha; y alertas (facturas vencidas, cuentas por pagar, documentos, mantenimiento) con enlace. Usa `api/Dashboard` y `api/Alert`.

**Resultados** (ruta `/resultados`): año y, opcional, mes; tarjetas de ingresos, gastos, utilidad con margen y cobrado del año; gráfico y tabla por mes con comparación contra el mes anterior y totales; tabla por volqueta (viajes, m³, ingresos, gastos, utilidad, margen, km) y gastos por categoría con su porcentaje, ambas del año o del mes elegido; los gastos generales sin volqueta se muestran aparte. Usa `api/Result`. Verificado el 2026-11-12 en el navegador con datos de cuatro meses (cifras iguales a las de la API).

**Cuentas solo por dentro** (2026-11-12): se quitó el registro público (el endpoint `POST api/auth/register`, su caso de uso, la página `/registro`, el enlace del login y la opción `Auth:AllowRegistration`). Las cuentas las crea el admin desde Usuarios y la primera con `--create-user`. Antes el endpoint estaba apagado en producción y encendido en `appsettings.Development.json`.

**Una carpeta por tabla** (2026-11-12): en `Domain` y en `Application` cada tabla tiene su carpeta y su namespace. Se separaron `BillingStatementWorksites`, `InvoicePayments`, `TruckScheduledMaintenances`, `TruckTires` y `WorksitePrices`. Sin cambios de comportamiento; compila sin advertencias y se probó que la volqueta nueva sigue naciendo con 6 programados. Regla nueva en `.ai-style-rules.md`.

**Ventana emergente compartida** (2026-11-12): `core/dialog/dialog.service.ts` (confirmar y avisar) con un solo contenedor en el Shell (`shared/ui/dialog-host`, elemento `dialog` nativo: Esc y clic fuera cancelan). `ConfirmButton` ahora abre ese diálogo y reemplaza el doble clic en todas las pantallas y en `RecordSection`. Los 17 bloqueos de borrado de la API llevan el código `RELATED_RECORDS` en la respuesta 400 (`errorCode`) y un interceptor muestra el aviso «No se puede eliminar» con la entidad y la cantidad que lo impiden. Del bloque G queda el aviso con enlaces y alternativas, la consulta de dependientes y la decisión entidad por entidad.

**Roles y páginas en base de datos** (2026-11-12): cuatro tablas en el esquema `Accounts`, creadas a mano con SQL: `Role` (`IsSystem` marca al administrador: acceso total y protegido), `Page` (catálogo de páginas; `Route` es la clave y coincide con la ruta del front), `RolePermission` (rol y página) y `UserRole` (una cuenta puede tener varios roles; sus páginas son la suma de las de sus roles). Cada una tiene su carpeta en Domain, DAL y, donde hay casos de uso, en Application. Endpoints: `api/Role` (CRUD y `PUT {id}/pages` que reemplaza las páginas del rol), `api/Page` (CRUD; la ruta no se puede cambiar). Crear una página no da acceso a nadie: el admin la asigna a los roles. El administrador no necesita filas en `RolePermission`. El código de Angular y la ruta se siguen creando a mano.

Reglas en el back: `[PageAccess("ruta")]` en cada controller exige que alguno de los roles de la cuenta tenga esa página (admin siempre pasa). Con `ReadOpen = true` los GET quedan abiertos a cualquier cuenta con sesión; se usa en los catálogos que otras pantallas necesitan para sus listas (clientes, obras y sus precios, volquetas, viajes, relaciones y empresa). Portfolio acepta `cartera` o `relaciones`. Roles y páginas son de lectura abierta. Mi cuenta (`auth/me`, cambio de contraseña) solo pide sesión. Crear o editar una cuenta exige al menos un rol, y no se puede quitar el rol de administrador a la propia cuenta; cambiar los roles de alguien cierra sus sesiones. El token ya no lleva el rol; El login, `auth/me` y el cambio de contraseña devuelven un usuario de sesión mínimo (`id`, `email`, `fullName`, `phoneNumber`, `roles`); las páginas se piden aparte en `GET auth/permissions` y `isAdmin` ya no existe en ningún DTO. Un rol con cuentas, el de sistema y una página asignada no se pueden borrar (códigos `RELATED_RECORDS` y `PROTECTED_RECORD`). La consola `--create-user` recibe el nombre del rol (por defecto `Administrador`).

En el front: el menú y la guardia de rutas (`pageGuard`) salen de `user.pages` (Mi cuenta siempre abierta); Usuarios elige los roles con casillas. Verificado el 2026-11-12 con una base temporal: el admin ve todas las páginas, una cuenta con solo Inicio, Gastos y Mi cuenta ve ese menú, recibe 403 en el resto y la guardia la devuelve a Inicio.

Pantallas de admin (2026-11-12): **Roles y permisos** (/roles) lista los roles con su cantidad de cuentas y de páginas, crea, renombra y elimina roles, y edita las páginas de cada rol con casillas (el administrador se muestra con todo marcado y bloqueado); **Páginas** (/paginas) es el catálogo: crea y edita nombre y descripción (la ruta no se cambia) y muestra qué roles tienen cada página. Ambas aparecen en el menú solo para quien tenga esas páginas. Verificadas en el navegador con una base temporal.

**Componentes compartidos nuevos** (2026-11-12): `layout/sidebar` (barra lateral del Shell, recibe el menú, el nombre y los roles de la cuenta y emite `logout`) y `shared/ui/multi-select` (desplegable con casillas, con el mismo estilo del panel, para elegir varios valores). **Usuarios** ahora usa un solo formulario: al hacer clic en una fila se carga arriba y el botón pasa de «Crear usuario» a «Guardar cambios» (el correo queda fijo, la contraseña se restablece desde la fila y aparece «Cuenta activa»); «Nuevo usuario» o «Cancelar» vuelven al modo de alta. Los roles se eligen en el desplegable.

**Excel de la relación** (2026-11-13): `GET api/BillingStatement/{id}/excel` genera el archivo con ClosedXML (dependencia de `Application`), con el formato del panel de Python: logo y datos de la empresa arriba, una tabla por obra con `# REMISIÓN` (material) y `# BOTADERO` (botadero), subtotales y `TOTAL RELACIÓN` con fórmulas. Nombre `RELACION_<n>_OBRA_<OBRA>_<dd-mm-aa>.xlsx` (con varias obras usa el nombre del cliente). El botón «Excel» está en cada fila de Relaciones. Ojo: ese endpoint vive en el controller de relaciones, que tiene los `GET` abiertos a cualquier cuenta con sesión (`ReadOpen`), igual que la lista de relaciones y de viajes.

**PDF de relaciones y facturas** (2026-11-13): un PDF por registro. Las tablas `Operations.BillingStatement` y `Finance.Invoice` tienen las columnas `PdfPath` (ruta relativa) y `PdfName` (nombre original); el script `ALTER` se corrió a mano. Los DTO solo exponen `hasPdf` y `pdfName`, nunca la ruta. El archivo va en `Pdfs:RootPath` (`C:\Pdfs` en desarrollo, variable de entorno en producción) dentro de `PdfsRelaciones/<yyyy-MM>/` o `PdfsFacturas/<yyyy-MM>/`, con nombre aleatorio; la carpeta del mes se crea sola con la hora de Bogotá. Endpoints `PUT/GET/DELETE api/BillingStatementPdf/{id}` (`[PageAccess("relaciones")]`) y `api/InvoicePdf/{id}` (`[PageAccess("cartera")]`), en controllers propios para no heredar la lectura abierta. Reglas: solo `.pdf`, la firma `%PDF-`, de 1 byte a 10 MB, límite de petición de 11 MB y política de peticiones `upload` (20 por minuto). Subir de nuevo reemplaza (guarda el nuevo, actualiza la base y borra el viejo); quitar y borrar la relación o la factura borran también el archivo, después de confirmar la transacción. Si la base falla, se borra el archivo nuevo; si el servidor cae justo entre una cosa y otra puede quedar un archivo suelto, nunca un registro apuntando a un archivo inexistente. Hay que respaldar la carpeta junto con la base, y el servidor necesita disco permanente. Front: componente `app-pdf-attachment` en Relaciones y Cartera (adjuntar, ver en pestaña nueva, reemplazar, quitar con confirmación).

**Campana de alertas y buscador** (2026-11-13): en el menú lateral hay dos botones nuevos, «Buscar (Ctrl+K)» y «Alertas» con el número de pendientes. Las alertas salen de `GET api/Alert` (facturas vencidas, cuentas por pagar próximas, documentos por vencer y mantenimientos; exige la página `inicio`, por eso la campana solo se muestra a quien la tenga) y se refrescan cada 5 minutos y al abrir el panel; cada una enlaza a su pantalla. El buscador es una ventana modal con campo combinado accesible (flechas, Enter, Esc y lector de pantalla): busca desde 2 letras con una espera de 250 ms y descarta respuestas viejas. `GET api/Search?q=` ahora recibe el usuario del token y omite los grupos de facturas (`cartera`), gastos (`gastos`) y cuentas por pagar (`por-pagar`) si la cuenta no tiene esa página; los grupos de catálogos (clientes, obras, volquetas, viajes, relaciones) siguen abiertos igual que sus `GET`, y el front además los oculta si la cuenta no tiene la página. Al elegir un resultado abre la pantalla del grupo (la ficha en el caso de volquetas); las pantallas todavía no resaltan el registro. `SearchController` es la excepción a la regla de `[PageAccess]` en cada controller: filtra por grupo dentro del handler.

**Formularios de registros** (2026-11-13): se unificó cómo se crea y se edita en las pantallas. Regla: el formulario corto va siempre visible arriba con un botón «Crear …»; la lista queda debajo y al hacer clic (o Enter) en una fila el formulario se llena y pasa a «Guardar cambios» con un «Cancelar»; no hay botón «Editar» en las filas. Pantallas con formulario siempre visible: Roles (la fila también muestra sus páginas a la derecha; el rol del sistema queda de solo lectura), Páginas, Clientes y Usuarios. Pantallas con formulario largo que sigue oculto y se abre con «Nuevo …» o al pulsar una fila: Volquetas, Obras, Gastos, Por pagar, Viajes y las 6 secciones de la ficha de volqueta (`RecordSection`). Al salir de una edición con cambios sin guardar (otra fila, «Nuevo …» o «Cancelar») se pide confirmación con `DialogService.discardChanges()`; en modo crear no se pregunta. La fila clicable es la directiva `appRowSelect` (`shared/ui/row-select`), que ignora los clics en botones, enlaces y campos de la fila, y sus estilos (`tr.clickable`, `tr.sel`) están en `styles.css`. Quedan fuera: Relaciones (formulario de filas), Cartera (emitir factura y abonar), Empresa y Mi cuenta (un solo registro) y las pantallas de solo lectura.

**Servicio de correos** (2026-11-13): `IEmailService.SendAsync(to, subject, template, values)` en `Application/IServices` es la única puerta que usan los casos de uso; `EmailService` lee `EmailTemplates/<nombre>.html`, reemplaza los marcadores `{{nombre}}` (cada valor con `HtmlEncode`; un marcador sin valor lanza error) y entrega el mensaje a `IEmailSender`. El transporte es `GmailEmailSender` (`SmtpClient`, puerto 587 con TLS, cuenta de Gmail dedicada y contraseña de aplicación) o `ConsoleEmailSender` (solo desarrollo, cuando `Email:Password` está vacío; en otros ambientes sin contraseña la API no arranca). Configuración `Email` (`Host`, `Port`, `User`, `Password`, `FromName`) con `User` y `Password` en secretos. Las plantillas se copian al publicar con `<Content Include="EmailTemplates\**\*.html" CopyToOutputDirectory="PreserveNewest" />`. Prueba: `dotnet run -- --send-test-email <correo>`. Decisión: Gmail SMTP como arranque; cuando haya dominio propio se cambia solo `IEmailSender`.

**Confirmar correo y recuperar contraseña, back** (2026-11-13; el front también está hecho y compila: páginas `/recuperar`, `/restablecer` y `/confirmar-correo`, enlace «¿Olvidaste tu contraseña?» en el login, aviso de correo sin confirmar una vez por sesión y estado con botón de reenvío en Mi cuenta; falta probarlo en el navegador): `IAccountEmails` (implementada en `AccountEmails`) arma los tres correos con sus plantillas `ConfirmEmail`, `ResetPassword` y `PasswordChanged`, y los casos de uso solo la llaman. Los enlaces llevan un token firmado con la misma clave del JWT pero con otra audiencia por propósito (`PanelRodriguezZapataWeb:confirm-email` y `:password-recovery`), así que no sirve como sesión; lleva `sub`, `email` y `tv`. Vencen a las 24 horas (confirmar) y a los 30 minutos (recuperar). Los enlaces apuntan a `Frontend:BaseUrl` (obligatoria; fuera de desarrollo debe ser https o la API no arranca): `/confirmar-correo?token=` y `/restablecer?token=`. Endpoints en `AuthController`: `POST auth/request-email-confirmation` (con sesión; 204, 400 si ya está confirmado, 429 por reenvío antes de 1 minuto y 503 si el envío falla), `POST auth/confirm-email` (con sesión; el token debe ser de esa misma cuenta y correo; repetirlo es inofensivo), `POST auth/forgot-password` (público; responde siempre 204, exista o no la cuenta, y envía en segundo plano para que el tiempo de respuesta no revele nada; solo manda el correo si la cuenta existe, está activa y tiene el correo confirmado) y `POST auth/recover-password` (público; valida el token, que la versión de sesión coincida, la clave nueva de 8 a 100 caracteres y distinta del correo, cambia la contraseña, sube `TokenVersion`, limpia el bloqueo y avisa por correo). Un enlace de recuperación sirve una sola vez porque el cambio sube `TokenVersion`. Las cuentas nuevas reciben solas el correo de confirmación al crearse, y cambiar la contraseña desde Mi cuenta también envía el aviso «tu contraseña cambió». `emailConfirmed` ya viaja en el usuario de sesión (login, `auth/me` y cambio de contraseña). Los endpoints públicos y de reenvío usan el limitador `auth` (10 por minuto por IP) y hay un tiempo de espera de 1 minuto por cuenta y tipo de correo, guardado en memoria (se reinicia con la API). Si el envío falla no se rompe la operación principal: queda en el registro y el usuario puede reenviar. Probado con una base temporal y el transporte de consola: 36 comprobaciones, incluidas token manipulado, token de otro propósito, sesión usada como token, enlace reutilizado, sesiones cerradas tras recuperar y límite de peticiones. Falta: las páginas del front (`/recuperar`, `/restablecer`, `/confirmar-correo`), el aviso al entrar si el correo no está confirmado y el estado en Mi cuenta.

**Sesión y renovación** (2026-11-13): `POST auth/refresh` (solo con sesión vigente) devuelve `{ token, expiresAt, sessionEndsAt }` nuevos; login y cambio de contraseña también devuelven `sessionEndsAt` (inicio de sesión + 7 h). Cada token lleva `sat` (inicio de la sesión) y el tope absoluto es `Jwt:MaxSessionHours` = 7 horas: pasado el tope, o si el token no trae `sat`, responde 401 `session_max_age`; el token nuevo nunca vence después del tope. Las revocaciones de siempre aplican igual (cerrar en todos los equipos, cambiar la contraseña, cambiar los roles o desactivar la cuenta dan 401 `session_invalid`) y el refresh no sube el `TokenVersion`. El front renueva solo con actividad: al hacer clic o teclear, si al token le quedan menos de 3 minutos pide uno nuevo (una sola renovación a la vez); sin actividad la sesión vence a los 15 minutos con el aviso «por inactividad». Varias pestañas comparten la sesión por el evento `storage`. **Avisos en el front** (2026-11-13): los mensajes de éxito y error salen como toasts arriba a la derecha (`ToastService` + `app-toast-host` en el Shell; éxito e info se cierran solos, el error se queda hasta cerrarlo); las pantallas ya no tienen banners propios, salvo el login, el error de carga de la ficha del camión y el error del formulario de usuarios. Cuando faltan 2 minutos para vencer, `app-session-warning` abre una ventana con cuenta regresiva y «Seguir conectado»; si el vencimiento es por el tope de 7 h solo avisa la hora de cierre con «Entendido». Probado en el navegador con una base temporal. Se corrigió además que `AuthController` no exigía sesión: `me`, `change-password` y `logout-all` respondían 500 con un token vencido o sin token; ahora dan 401.

Pendiente de roles: el paso 4 SQL (quitar `Accounts.User.Role`, hay que correrlo en cuanto se publique este código porque la columna es NOT NULL y el alta de cuentas fallaría); y decidir si Inicio también debe quedar siempre abierta como Mi cuenta.

Siguiente paso: lo que falta del bloque B (editar relación sin factura y editar cuenta pagada), el resto del bloque C (Calendario, campana de alertas y buscador Ctrl+K) y la carga de archivos que tienes pensada.

## AHORA: pruebas del product owner y camino a producción (desde el 2026-11-13)

**Correcciones del product owner (2026-11-13), etapa 1 hecha, falta probarla en el navegador:** botón × para cerrar los precios en Obras (3), «Buscar» arriba del menú lateral (11), la lista de viajes muestra «Relación n.º» o «Factura n.º» (9; `TripDTO` trae `BillingStatementNumber` e `InvoiceNumber` solo en la lista), Cartera muestra «Todas» por defecto (7) y los formularios de Gastos y Obras quedan siempre visibles (10; regla: hasta 7 campos, unas dos filas de pantalla; Volquetas, Viajes, Cuentas por pagar, Relaciones y emitir factura quedan ocultos tras su botón por ser más grandes). Etapa 2 hecha (punto 1, compila, falta probarla en el navegador): en Relaciones y en Viajes la obra es obligatoria y el material es una lista con los materiales de esa obra (deshabilitado hasta elegir la obra; al cambiar de obra se limpian material y precio); `core/input-rules.ts` aplica a toda la app que los campos numéricos no admitan letras ni signos, los de teléfono solo dígitos y símbolos de teléfono, y NIT y cédulas solo dígitos, puntos y guion. Etapa 3 hecha (puntos 2, 5 y 6; la API se probó con una base temporal, 28 comprobaciones, y el front compila pero no se probó en el navegador): se quitaron `FromDate` y `ToDate` de relaciones (entidad, DTO, comandos, validators, Excel e importador; el `ALTER` para borrar las columnas lo corres tú); `POST api/BillingStatement/merge` une relaciones del mismo cliente sin factura en la de menor número (mueve los viajes, rehace los vínculos con obras y borra las otras con su PDF) y en la lista se eligen con casillas; las cuentas por pagar se pagan completas o por cuotas con la tabla nueva `Finance.AccountPayablePayment` (cada cuota crea su gasto; la cuenta queda pagada cuando el saldo llega a cero; no se cambia el valor de una cuenta con cuotas; borrar el gasto de una cuota reabre la cuenta; el tablero suma el saldo). Etapa 4 hecha (puntos 4 y 8, probada con una base temporal): la API ya no arranca si `Pdfs:RootPath` está vacío o no se puede crear (un valor vacío en user-secrets pisa al de `appsettings`, y esa era la causa más probable del fallo al adjuntar); un manejador global convierte cualquier error no controlado en un 500 en JSON (`error` y `traceId`) y lo registra en la consola, en vez de dejar que el error llegue al depurador; `GET /health` responde 200 si la base contesta y 503 si no (para el monitoreo del VPS); el front muestra un mensaje en español para los errores 5xx. Sin confirmar: la causa exacta de las caídas, que dependen de la máquina de pruebas; si se repiten, la consola de la API ahora deja el error con su `traceId`.

**Ejemplos y validaciones por campo (2026-11-13):** cada campo de texto de los formularios muestra un ejemplo (`placeholder`, p. ej. `correo@gmail.com`) y las volquetas y fichas lo toman de `hint` en su configuración; los campos con un valor inicial (valores, precios, plazo) no lo muestran. Los límites de longitud del back (`MaximumLength`) ahora también están en el front con `maxlength` (`max` en la configuración de volquetas); el teléfono de usuarios valida el mismo patrón del back; el back exige un correo válido (si no está vacío) en clientes, obras y empresa. Sin probar en el navegador.

**Estado:** el product owner prueba la aplicación. Su opinión define qué se cambia antes de publicar. La carga de Excel (importar) sigue en pausa y no bloquea la salida.

**Cómo se recoge la opinión:** el usuario relata lo que comente el product owner; cada comentario se anota en la tabla de abajo, se clasifica (error, cambio visual, cambio de regla del negocio o idea nueva) y se decide si entra antes de producción o queda para después.

**Guía de lo que conviene que revise el product owner:**
1. El ciclo completo: viaje, relación, Excel, factura, abono, marcar pagada y PDF adjunto.
2. Que las cifras de Inicio, Resultados y Cartera coincidan con lo que él espera.
3. Cuentas por pagar y gastos: pagar una cuenta, editar una ya pagada.
4. La ficha de la volqueta: documentos, mantenimientos, llantas y novedades.
5. Roles y permisos: entrar con una cuenta que tenga solo algunas páginas.
6. Calendario, campana de alertas y buscador (Ctrl+K).
7. Cómo se ve y se usa en celular y en tablet.
8. Los textos: nombres de pantallas, botones y avisos; qué le falta o le sobra.

**Comentarios del product owner** (se llena al recibirlos):

| Fecha | Comentario | Tipo | Decisión | Estado |
|---|---|---|---|---|
| | | | | |

**Camino a producción** (se empieza cuando el product owner apruebe; el servidor será un VPS con disco fijo):
1. **Control de versiones.** Hoy no hay: no se puede volver atrás ni comparar. `git init` en las dos carpetas, con `.gitignore` (bin, obj, `.vs`, `node_modules`, `dist`, secretos y `graphify-out` si se decide) y un primer commit que fije este corte.
2. **Script de instalación de la base.** Los scripts de `Role`, `Page`, `RolePermission`, `UserRole` (esquema `Accounts`), el borrado de `Accounts.User.Role` y las columnas `PdfPath` y `PdfName` se corrieron a mano desde el chat y no están en `Database/` (solo están `01`, `02` y `03`). Hay que consolidarlos en un orden único, junto con los datos iniciales: el rol Administrador (`IsSystem`) y las 15 páginas del catálogo. Acordar dónde guardarlos, porque la regla es no crear archivos SQL en el proyecto sin pedirlo.
3. **Configuración del servidor, por variables de entorno:** `ConnectionStrings:SqlConnection` (SQL Server real, no LocalDB), `Jwt:Key` (aleatoria, de 32 caracteres o más), `Pdfs:RootPath` (carpeta fuera de la aplicación, con permisos solo para el servicio), `Cors:Origins` con el dominio real. En el front, la URL real en `environment.ts`.
4. **Red:** HTTPS, cabeceras reenviadas detrás del proxy y el dominio.
5. **Primera cuenta:** con `--create-user` (rol Administrador); el resto desde Usuarios.
6. **Respaldos:** la base y la carpeta de PDFs, con una prueba de restauración.
7. **Seguridad:** decidir el token en cookie `HttpOnly` (bloque D, punto 3) y pasar la revisión con `ecc:security-review` antes de publicar.
8. **Pruebas automáticas mínimas** de las reglas críticas: facturas y abonos, permisos por página, borrados protegidos.
9. **Datos iniciales:** se empieza de cero y se cargan a mano clientes, obras con precios y volquetas.
10. **Después de salir:** registros (logs), forma de actualizar y quién responde si algo falla.

**Decisiones abiertas para producción:** dominio y proveedor del VPS, quién hace y revisa los respaldos, si el token pasa a cookie `HttpOnly` antes o después de salir, y cuándo se retoma el Excel de importación.

## DESPUÉS: hoja de ruta ordenada

Cada bloque termina con: compilar, verificar con datos de prueba, actualizar este documento. Las skills se cargan al empezar cada etapa.

### Bloque A. Cargar datos desde el front (prioridad 1)
Meta: poder registrar el negocio completo a mano.
1. ~~Volquetas, Viajes, Gastos~~ (hecho).
2. ~~Cuentas por pagar (pantalla)~~ (hecho 2026-11-12).
3. Ficha de volqueta: ~~documentos con vencimiento, mantenimientos programados, llantas, operación mensual y novedades~~ (hecho 2026-11-12); la sección de trabajos mecánicos quedó hecha con el bloque B (2026-11-12).
4. ~~Ajustes de datos de la empresa~~ (hecho 2026-11-12).
- Skills: `ecc:angular-developer`, `ecc:frontend-a11y`.

### Bloque B. Fase 3: casos de uso de varios pasos en la API
Meta: operaciones que tocan varias tablas, cada una en una transacción.
1. Relación de facturación con sus viajes: ~~una sola llamada~~ (hecho 2026-11-12). `POST api/BillingStatement/compose` recibe cliente, fecha, rango opcional y la lista de viajes; en una transacción calcula el número consecutivo del cliente, crea la relación, sus viajes y las obras ligadas. Si una fila falla no se guarda nada (comprobado). **Editar una relación sin factura en la API: hecho 2026-11-13.** `PUT api/BillingStatement/{id}/compose` recibe fecha, rango y la lista completa de viajes: los que traen `id` se corrigen, los que no lo traen se crean con el cliente de la relación y los que ya no vienen se borran; se rehacen las obras ligadas, todo en una transacción. Responde 400 si la relación ya tiene factura, si un `id` no es de esa relación, si hay un `id` repetido o si la lista queda vacía, y 404 si no existe. Pantalla del front hecha y probada en el navegador: el botón «Editar» de cada relación sin factura abre el mismo formulario con sus viajes (cliente y número bloqueados; las filas quitadas se borran al guardar).
2. Factura de Siigo ligada a sus viajes y a la relación: ~~hecho~~ (2026-11-12). `POST api/Invoice/issue` recibe número, cliente, fecha, ids de relaciones y/o de viajes sueltos; valida que sean del cliente y no tengan factura, suma el total de los viajes, crea la factura pendiente y la enlaza con sus viajes y relaciones. Borrar una relación con factura ya estaba bloqueado.
3. Abonos: ~~hecho 2026-11-12~~. Crear o editar un abono no supera el saldo; al completar el valor la factura queda pagada; quitar un abono la reabre; `POST api/Invoice/{id}/mark-paid` registra el saldo que falta como abono; `RecordedBy` sale del token. Texto original: no superan el saldo; al completar el valor la factura queda pagada; quitar un abono la reabre; "marcar pagada" registra el saldo que falta; `RecordedBy` sale del token (la columna ya existe).
4. Pagar una cuenta por pagar: ~~crea el gasto automático y guarda su id~~ (hecho); ~~editar una cuenta pagada actualiza ese gasto~~ (hecho 2026-11-13): el `PUT` conserva `status`, `paidDate` y `expenseId` de una cuenta pagada (solo `paidDate` se puede corregir) y, en la misma transacción, copia al gasto ligado la volqueta, categoría, descripción, proveedor, valor, obra y la fecha de pago.
5. Trabajo mecánico: ~~crea su gasto de Mantenimiento enlazado y actualiza el kilometraje y la programación de la volqueta~~ (hecho 2026-11-12). `POST api/Maintenance` con `registerExpense` crea el gasto en la misma transacción; con `km` sube el de la volqueta si es mayor y, si `scheduledActivity` coincide con un programado de la volqueta, deja `lastKm = km` y `nextKm = km + intervalKm`. Editar sincroniza el gasto ligado (el vínculo lo conserva la entidad, el `PUT` no lo cambia) y borrar el trabajo borra su gasto.
6. Volqueta nueva: ~~nace con 6 mantenimientos programados~~ (hecho 2026-11-12, en una transacción).
7. El índice único (volqueta, mes) de la operación mensual ya existe en el script 01; no hay nada que hacer.
- Reglas: el valor del viaje y el total de la factura se guardan al crear; los viajes ya ligados no se editan ni se borran.
- Se escriben aquí las primeras pruebas automáticas (xUnit contra una LocalDB temporal).
- Skills: `ecc:dotnet-patterns`, `ecc:csharp-testing`, `ecc:tdd-workflow`, `ecc:code-review`.

### Bloque C. Pantallas de lo calculado
Meta: usar en el front los endpoints de la Fase 4 y los del bloque B.
1. ~~Inicio con resumen del mes y gráfico de barras (componente propio)~~ (hecho 2026-11-12).
2. ~~Resultados~~ (hecho 2026-11-12), ~~Cartera~~ (hecha 2026-11-12), ~~Calendario~~ (hecho 2026-11-13: cuadrícula del mes de lunes a domingo con documentos, cobros y pagos, navegación por mes, botón Hoy y lista de los próximos 60 días; probado en el navegador).
3. ~~Campana de alertas y buscador (Ctrl+K)~~ (hecho 2026-11-13).
4. ~~Relaciones y facturas (sobre el bloque B)~~ (hecho 2026-11-12). Excel de la relación y PDF adjunto: hechos 2026-11-13 (ver Referencia técnica).
- Endpoints que aún faltan en la API: resumen por volqueta, estados de documentos y de programados, estados de cuentas por pagar.

### Bloque D. Calidad y producción
1. `git init` en las dos carpetas con `.gitignore` (bin, obj, `.vs`, `node_modules`, secretos). Hoy no hay control de versiones.
2. Mensajes: la API queda en inglés y el front los traduce con un diccionario (poner el idioma de FluentValidation en inglés para que todo salga en el mismo idioma).
3. Token en cookie `HttpOnly`: login pone la cookie, JwtBearer la lee, CORS con credenciales sobre orígenes explícitos, protección CSRF, el front deja `localStorage`. Se conserva el encabezado `Authorization` para Swagger.
4. Despliegue: dominio real en `Cors:Origins`, URL real en `environment.ts`, `Jwt:Key` por variable de entorno, cabeceras reenviadas detrás de un proxy. Falta definir dónde se despliega.
5. Pruebas de componentes en el front.
- Skills: `ecc:security-review`, `ecc:git-workflow`, `ecc:deployment-patterns`.

### Bloque E. Fase 5: Excel, adjuntos y auditoría (sujeto a diseño)
- Excel: la exportación de la relación ya está hecha (2026-11-13). En pausa: exportar con filtros, e importar con vista previa y confirmar, sin duplicar, con errores por fila y tope de 20.000 filas.
- ~~Adjuntos de relaciones y facturas~~ (hecho 2026-11-13): un solo PDF por relación y por factura, guardado en una carpeta del servidor y no en la base. Las fotos y otros adjuntos quedan para después.
- Auditoría y actividad: tabla `AuditLog`, con un interceptor de `SaveChanges` que toma el usuario del token.

### Bloque F. Cuentas
- Código de recuperación de contraseña (un solo uso; solo se guarda su hash). El campo `RecoveryCodeHash` ya existe.
- Confirmación de correo y de teléfono: necesita un servicio de envío de correo que hoy no existe. Los campos ya existen sin uso.

### Bloque G. Política de borrado (pendiente de decidir y desarrollar)
Hoy cada entidad se comporta distinto y el front no lo explica. Estado actual, verificado en el código:
- **Se bloquea si hay dependientes** (hay que quitar o desvincular antes): Cliente (obras, viajes, relaciones, facturas), Obra (viajes, relaciones, gastos, cuentas por pagar), Volqueta (viajes, gastos, cuentas por pagar, documentos, mantenimientos, novedades, operación mensual) y Viaje ya ligado a relación o factura. El mensaje llega en inglés ("Cannot delete: it has N associated ... record(s)").
- **Borra o desvincula solo:** Volqueta borra sus programados y llantas; Obra borra sus precios; Factura borra sus abonos y deja sin factura a sus viajes y a su relación; Gasto desvincula sus mantenimientos y cuentas por pagar; **Relación borra sus viajes** (así lo hacía Python; es el caso más delicado porque elimina ingresos).
- **Front (actualizado 2026-11-12):** todo botón de eliminar usa `ConfirmButton`, que ahora abre la ventana compartida de confirmación; el bloqueo por registros relacionados se avisa en una ventana (texto antiguo: el botón compartido de doble clic ("Clic otra vez para eliminar", 3 segundos). Es por convención: nada obliga a una página nueva a usarlo, y el aviso no dice qué más se borrará.
Por hacer:
1. Decidir, entidad por entidad, entre bloquear, desvincular o borrar en cascada. Decisión abierta: ¿borrar una relación debe borrar sus viajes o dejarlos sin relación?
2. API: una consulta que diga qué depende de un registro (por ejemplo "tiene 3 obras y 12 viajes") para que el front lo muestre antes de intentar borrar.
3. Front: la confirmación debe decir qué se borrará o qué lo impide, con enlace a los dependientes, y los mensajes traducidos al español.
   - Ejemplo del aviso ideal al borrar una obra: "Esta obra tiene 4 viajes y 1 gasto, por eso no se puede eliminar. Para eliminarla, primero elimina esos registros."
   - Decir cuántos de esos dependientes están a su vez bloqueados (por ejemplo "3 de los 4 viajes ya están facturados"), para que no parezca que borrarlos basta.
   - Enlace que abra la lista de dependientes ya filtrada (por ejemplo Viajes de esa obra).
   - Proponer la alternativa que conserva el historial cuando existe (marcar la obra como terminada, la volqueta como inactiva).
4. Que el botón de confirmar sea la única forma de borrar (revisión o prueba que lo verifique).
5. Pruebas automáticas de cada regla de borrado.
- Skills: `ecc:dotnet-patterns`, `ecc:frontend-a11y`, `ecc:csharp-testing`.

## Decisiones
**Tomadas**
- Empezar de cero y cargar los datos a mano; no se migra nada salvo que el usuario lo pida.
- Mensajes de la API en inglés, traducidos en el front.
- El token irá en cookie `HttpOnly`.
- Lo calculado se calcula al pedirlo y no se guarda; lo contable (valor del viaje, total de factura) se guarda al crear el documento.

**Abiertas**
- Qué pasa al borrar una relación: ¿se borran sus viajes o quedan sin relación? (bloque G).
- Dónde se despliega.
- Diseño del Excel.
- Adjuntos de otras entidades (fotos, soportes de gastos): por decidir.

## Reglas de trabajo
- Seguir el patrón de cinemaback: capas `Domain` / `DAL` / `Application` / `API`; DTO dentro del handler; reglas dentro del validator; sin Mappers, sin clases de reglas, sin llaves foráneas; controllers delgados con `[Authorize]`; nombres en inglés.
- Cero comentarios en el código (C#, TypeScript, HTML, CSS, SQL).
- Los cambios de tabla van en scripts SQL numerados en `Database/`; el usuario los ejecuta. Nunca se toca la base real.
- Se verifica siempre con una base y una API temporales (LocalDB `PZTest`, base `PanelRZ_e2e`, puerto 5199) que se borran al terminar, incluidos los archivos `PanelRZ_e2e*.mdf` y `.ldf` de la carpeta del usuario. Nunca se detiene la API que el usuario tenga corriendo.
- Cargar la skill que corresponda al empezar cada etapa.
- Todo el front: cada página con su `.ts`, `.html` y `.css`.

## Referencia técnica
- **Cómo compilar sin molestar a Visual Studio:** `dotnet build ... -o <carpeta temporal>`; si la API del usuario está corriendo bloquea la carpeta `bin`.
- **Importador opcional:** desde la carpeta del proyecto de la API, con la cadena de conexión y `Jwt:Key` configuradas, `dotnet run -- --import-panel "C:\Users\matia\ReposVSCode\panel-rodriguez-zapata\datos\panel.db"`. Por defecto solo prueba y revierte; con `--apply` guarda; con `--include-examples` incluye lo marcado como ejemplo. No duplica al repetirse. En 23 de los 367 viajes de ejemplo el total difiere en 1 peso porque el panel de Python redondeaba con decimales de punto flotante y SQL redondea exacto.
- **Datos de ejemplo:** `panel-rodriguez-zapata\datos\semilla.json` (todo marcado `ejemplo: true`). La `panel.db` real solo tiene 2 clientes, 3 volquetas y la empresa.
- **Limpieza pendiente:** el `.csproj` de la API conserva una referencia a AutoMapper que ya no se usa; `gen.js` (generador del back, fuera del repositorio) quedó desactualizado y ya no es fuente de verdad.
- **Búsqueda (`api/Search`):** carga las tablas completas en memoria; si el volumen crece hay que pasarla a SQL.
- **Hoy, para trabajar:** reiniciar la API desde Visual Studio para que tome todos los cambios (códigos de los 401, middleware de únicos, transacciones, endpoints de la Fase 4, importador, paquete SQLite).
