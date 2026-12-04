# Propuesta: dividir `App.cs`

> **Estado:** propuesta, sin implementar.

## Diagnóstico

`INTG_FIRE_PANEL_AVENAR/App.cs` tiene **714 líneas**, unos **45 métodos** y **10 regiones**.

### Métodos que superan el límite de 20-30 líneas (`CLAUDE.md`)

| Método | Líneas |
|---|---|
| `ConfirmAndDeployIntegrationFiles` | 44 |
| `CopyFileToDirectory` | 41 |
| `ExportOpcFiles` | 33 |
| `StartMonitoring` | 32 |
| `StopService` | 31 |
| `ConfirmAndCreateObjectsInSecurOs` | 26 |
| `StopMarkAndRestartService` | 26 |

### Problema de fondo: responsabilidades mezcladas

El proyecto ya tiene capas (`L1_Domain`, `L2_Application`, `L3_Infrastructure`), pero `App.cs` concentra
responsabilidades de todas ellas. Cada región es una responsabilidad distinta:

| Región en `App.cs` | Debería ir en |
|---|---|
| Argumentos y elección del modo | `App.cs` (lo único que le corresponde) |
| Flujo de configuración inicial / crear objetos / monitoreo | Una clase por flujo |
| Exportación de archivos OPC | `L2_Application` |
| Copia de archivos a SecurOS | `L3_Infrastructure` |
| Detener, marcar y arrancar el servicio de Windows | `L3_Infrastructure` |
| Montaje del monitoreo y la cola STA | Flujo de monitoreo |
| Relectura del árbol en el RESET | `L2_Application` / flujo de monitoreo |
| Búsqueda y menú de servidores OPC | Interfaz de consola |
| Rutas de `Config\` y lectura de `App.config` | Clase de configuración |
| Preguntas s/n, `LogError` | Interfaz de consola |

### Código repetido

- **Pregunta "s/n"** (`ReadLine` + comparar con `"s"` / `"si"`): escrita **4 veces**.
- **`ddi_prefix`** se lee de `App.config` en **5 lugares**; el "prefijo limpio" (`TrimEnd('_').ToLower()`) se
  calcula **2 veces**.
- Los nombres de los archivos generados (`securos.{prefijo}.ddi`, etc.) se arman en dos métodos distintos
  (exportación y despliegue).

## Estructura propuesta

```
App.cs                                          ~70 líneas: validar argumentos → elegir modo → ejecutar flujo
Flows/InitialSetupFlow.cs                       descubrir OPC → exportar → desplegar → crear objetos
Flows/CreateSecurOsObjectsFlow.cs
Flows/MonitorFlow.cs                            montaje del monitoreo, cola STA, RESET
Console/ConsolePrompt.cs                        Confirm("¿...?"), menú de servidores, FlushInput
AppSettings.cs (o AppPaths)                     ddi_prefix, allowed_types, rutas de Config\, nombres de archivos generados
L3_Infrastructure/SecurOsServiceController.cs   detener / marcar DBI / arrancar
L3_Infrastructure/IntegrationFileDeployer.cs    copiar .ddi/.dbi/.integration.json
L2_Application/OpcTreeRefreshUseCase.cs         releer el árbol + comparación (hoy en App.cs)
```

## Cómo hacerlo

- **Cambio estructural puro**: mover y dividir sin alterar el comportamiento, en un commit propio.
- **Antes de ampliar el RESET** para que aplique cambios en SecurOS: esa funcionalidad añadirá otras 100-150
  líneas que, con la estructura actual, acabarían de nuevo en `App.cs`.
- Antes de empezar, hacer commit o descartar los cambios pendientes en `App.cs`, para no mezclarlos con la
  reestructuración.
- Verificar compilando y ejecutando los tres modos (`--initial-setup`, `--create-securos-objects` y monitoreo)
  antes y después, comparando la salida de consola.
