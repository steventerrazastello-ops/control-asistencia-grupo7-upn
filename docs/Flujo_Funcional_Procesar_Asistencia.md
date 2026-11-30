# Flujo funcional: procesar asistencia diaria

## Identificación

| Elemento | Definición |
|---|---|
| Código | FF-CA-01 |
| Nombre | Procesar asistencia diaria |
| Actor principal | Analista de Recursos Humanos |
| Historia principal | HU-CA-01 Procesar jornada diurna |
| Historias relacionadas | HU-CA-02 a HU-CA-06 |
| Objetivo | Determinar el estado de una jornada a partir del horario, la tolerancia y las marcaciones |

## Historia de usuario

**Como** analista de Recursos Humanos, **quiero** procesar las marcaciones de
una jornada, **para** conocer el estado de asistencia del trabajador y los
minutos de tardanza y de trabajo que correspondan.

## Precondiciones

- La aplicación está disponible.
- El usuario dispone de un código sintético de trabajador.
- El horario y la tolerancia están definidos.
- Las horas usan el formato de 24 horas `HH:mm`.

## Flujo principal

1. El analista abre la interfaz de Control de Asistencia.
2. El sistema muestra el formulario de la jornada.
3. El analista registra el trabajador, la fecha, el horario, la tolerancia y
   las marcaciones de entrada y salida.
4. El analista selecciona, cuando corresponda, feriado o justificación
   aprobada.
5. El analista solicita procesar la asistencia.
6. El sistema valida los datos obligatorios y sus formatos.
7. El sistema resuelve la fecha operativa de las marcaciones, incluso cuando
   el turno cruza medianoche.
8. El sistema calcula la tardanza y la duración de la jornada.
9. El sistema presenta el estado, los minutos de tardanza, los minutos
   trabajados y el detalle del resultado.

## Flujos alternativos

| Condición | Resultado |
|---|---|
| No existe entrada | Ausente |
| Existe entrada, pero no salida | Incompleta |
| La fecha es feriado | No laborable |
| Existe justificación aprobada | Justificada |
| El horario cruza medianoche | Las marcaciones posteriores a medianoche se asignan al día siguiente |
| Los datos son inválidos | El sistema muestra un error de validación controlado |

## Criterios de aceptación del flujo principal

1. Dado un horario de `08:00`, una tolerancia de `10` minutos y una entrada a
   las `08:12`, cuando el analista procese la jornada, entonces el sistema
   mostrará `Tardanza` y `2` minutos.
2. Dado un turno de `22:00` a `06:00`, una entrada a las `22:00` y una salida a
   las `06:00`, cuando el analista procese la jornada, entonces el sistema
   mostrará `480` minutos trabajados.
3. Dado un dato obligatorio inválido, cuando el analista intente procesar la
   jornada, entonces el sistema mostrará un mensaje controlado y no calculará
   un resultado ambiguo.

## Prueba funcional automatizada

| Elemento | Valor |
|---|---|
| Caso | CP-CA-010 |
| Herramienta | Selenium IDE y Selenium SIDE Runner |
| Trabajador | G7002 |
| Horario | 08:00 a 17:00 |
| Tolerancia | 10 minutos |
| Entrada | 08:12 |
| Resultado esperado | Tardanza y 2 minutos |
| Resultado obtenido | Aprobado |

La automatización abre la interfaz web, ingresa los datos, procesa la jornada
y comprueba el estado, los minutos de tardanza y el mensaje de detalle.

## Trazabilidad

| Historia | Caso | Tipo | Evidencia |
|---|---|---|---|
| HU-CA-01 | CP-CA-010 | Funcional automatizada | `automation/selenium-ide/Control_Asistencia_G7.side` |
| HU-CA-03 | CP-CA-006 | Unitaria automatizada | Resultado de la suite MSTest |

