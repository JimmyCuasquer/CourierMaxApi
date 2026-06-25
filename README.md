# CourierMax Logística API

CourierMax es una solución backend moderna construida en **.NET 8** diseñada para automatizar la gestión del ciclo de vida de envíos, asignación inteligente de vehículos y conductores, y la generación de métricas operativas. Este sistema reemplaza de forma robusta los controles manuales basados en hojas de cálculo y Excel, eliminando errores de capacidad y retrasos operativos.

---

## 🛠️ Tecnologías Utilizadas

*   **Lenguaje de Programación:** C# (.NET 8 Web API)
*   **Documentación de API:** Swagger / OpenAPI
*   **Validación de Inputs:** FluentValidation (Pipeline declarativo)
*   **Pruebas Unitarias:** xUnit & FluentAssertions
*   **Manejo de Errores & Logging:** Middleware Centralizado de Excepciones con `ILogger` integrado en la consola de .NET.

---

## 📐 Arquitectura Elegida y Justificación

El proyecto sigue los principios de **Clean Architecture Simplificada** estructurada en capas por carpetas dentro del ensamblado principal:

```text
CourierMaxApi/
├── Controladores/   # Capa de Presentación (Exposición de Endpoints HTTP)
├── Modelos/         # Capa de Dominio (Entidades, DTOs de entrada y Enums)
├── Servicios/       # Capa de Aplicación (Lógica de negocio pura y algoritmos)
└── Middlewares/     # Capa Transversal (Manejo global de errores y filtros)
```

### Justificación de la Arquitectura y Decisiones de Diseño:
1. **Separación de Responsabilidades mediante DTOs:** Se implementó el patrón *Data Transfer Object* (`SolicitudCrearEnvio`). Esto garantiza que el cliente solo envíe los parámetros operativos requeridos por el **RF-01**. Los cálculos complejos de tarifas (**RF-04**), códigos de rastreo únicos de 8 dígitos (**RN-05**) y estados iniciales (`CREADO`) son computados por debajo de forma segura por el servidor.
2. **Desacoplamiento con Inversión de Control (IoC):** Los controladores dependen de la abstracción `IEnvioServicio` y no de la clase concreta. Esto permite que el sistema sea altamente escalable y facilita el intercambio de la base de datos simulada en memoria por un motor real (como SQL Server con Entity Framework Core) sin modificar los controladores.
3. **Validación Temprana (Fail-Fast):** Usando `FluentValidation`, los datos de entrada (como formatos de teléfono o rangos de peso) se evalúan antes de ejecutar cualquier lógica de asignación. Si el input es inválido, la petición se detiene inmediatamente con un `400 Bad Request`, protegiendo los recursos del sistema.
4. **Resiliencia Operativa:** El middleware global de excepciones encapsula cualquier falla de código inesperada, realiza un registro log en la consola y retorna un JSON estandarizado al cliente, manteniendo la API activa y segura 24/7.

---

## 🚀 Instrucciones para Ejecutar el Proyecto Localmente

### Prerrequisitos:
*   Tener instalado el SDK de **.NET 8.0** o superior.
*   Contar con un editor de código como **Visual Studio 2022** o **Visual Studio Code**.
*   Tener instalado Git en la maquina local

### Paso a paso:

1. **Clonar el repositorio o situarse en la carpeta raíz del proyecto:**

   ```bash
   * Comandos a usar:
   git clone git@github.com:JimmyCuasquer/CourierMaxApi.git
   cd CourierMaxApi
   ```

2. **Restaurar las dependencias de NuGet:**
   ```bash
   dotnet restore
   ```

3. **Limpiar y compilar la solución:**
   ```bash
   dotnet clean
   dotnet build
   ```

4. **Ejecutar las pruebas unitarias (Garantía de reglas de negocio):**
   ```bash
   dotnet test
   ```
   *(Nota: Para ejecutar las pruebas en Visual Studio desde la barra superior: `Prueba` ➡️ `Explorador de pruebas` ➡️ clic en el botón de **Play** verde).*

5. **Iniciar la API en el entorno local:**
   ```bash
   dotnet run
   ```

6. **Acceder a la interfaz de pruebas:**
   Abre tu navegador e ingresa a la URL provista por la consola utilizando el sufijo `/swagger` (Ejemplo: `https://localhost:7142/swagger` o `http://localhost:5142/swagger`).

---

## 📡 Ejemplos de Llamadas a la API (cURL)

A continuación se presentan los ejemplos de uso de los endpoints principales aplicando las reglas de negocio de CourierMax:

### 1. Crear un Envío
Este comando procesa el ejemplo del enunciado: un paquete frágil de 5 kg de Bogotá a Medellín por servicio Express. La API calculará automáticamente el total de **$40,950** por debajo.

```bash
ccurl -X 'POST' \
  'https://localhost:7275/api/v1/crearEnvio' \
  -H 'accept: */*' \
  -H 'Content-Type: application/json' \
  -d '{
  "nombreRemitente": "Almacenes Acme",
  "telefonoRemitente": "3154567890",
  "direccionRecogida": "Calle 72 #10-15, Bogotá",
  "nombreDestinatario": "Distribuidora Central",
  "telefonoDestinatario": "3004567890",
  "direccionEntrega": "Carrera 43A #5-20, Medellín",
  "pesoKg": 5,
  "largoCm": 20,
  "anchoCm": 20,
  "altoCm": 20,
  "tipoPaquete": 2,
  "tipoServicio": 1,
  "ciudadOrigen": "Bogotá",
  "ciudadDestino": "Medellín"
}'
```

### 2. Asignar un Conductor con Balanceo de Flota
Asigna un envío a un conductor específico. Reemplaza `{id}` con el identificador del envío generado en el paso anterior. El sistema validará la capacidad volumétrica y aplicará balanceo automático si hay otros camiones óptimos libres.

```bash
curl -X 'PATCH' \
  'https://localhost:7275/8545260a2254/asignarConductor' \
  -H 'accept: */*' \
  -H 'Content-Type: application/json' \
  -d '{
  "idConductor": "drv_juan",
  "idUsuario": "SISTEMA"
}'
```

### 3. Actualizar Estado o Cancelar con Motivo Obligatorio
Comando para realizar transiciones de estado. En caso de cancelar, exige un motivo mínimo de 5 caracteres y liberará de inmediato el peso y volumen del camión asignado.

```bash
curl -X 'PATCH' \
  'https://localhost:7275/8545260a2254/cambiarEstadoEnvio' \
  -H 'accept: */*' \
  -H 'Content-Type: application/json' \
  -d '{
  "estadoNuevo": "CANCELADO",
  "idUsuario": "SISTEMA",
  "motivo": "El cliente canceló la compra antes del despacho nacional"
}'
```

### 4. Consultar Envíos Atrasados - Alertas de SLA
Filtra los envíos que superaron sus días hábiles máximos de entrega. El algoritmo descuenta fines de semana y los **festivos de Colombia del año 2026**.

```bash
curl -X 'GET' \
  'https://localhost:7275/enviosAtrasados?fechaInicio=2026-06-24&fechaFin=2026-06-25' \
  -H 'accept: */*'
```

### 5. Reporte de Métricas de Eficiencia por Conductor
Consulta consolidada de rendimiento para sustitución de planillas manuales en Excel. Trae porcentajes de cumplimiento de SLA, tiempos promedio de entrega y pesos transportados.

```bash
curl -X 'GET' \
  'https://localhost:7275/api/v1/ConductoresControlador/drv_juan/metricasConductor' \
  -H 'accept: */*'
```

### 6. Consultar envios registrados
Consulta todos los envios registrados en la memoria del servidor local, tambien se puede filtrar por `codigoRastreo` que se asigna a cada envio al momento de crearse.
* Obtener todos los envios
```bash
curl -X 'GET' \
  'https://localhost:7275/consultarEnvios' \
  -H 'accept: */*'
```
* Con filtro `codigoRastreo`
```bash
curl -X 'GET' \
  'https://localhost:7275/consultarEnvios?codigoRastreo=CM-78965054' \
  -H 'accept: */*'
```