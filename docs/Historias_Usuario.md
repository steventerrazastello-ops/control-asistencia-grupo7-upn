# Historias de usuario y criterios de aceptación

## HU-CA-01 Procesar jornada diurna

Como analista de Recursos Humanos, quiero procesar las marcaciones de una
jornada para conocer el estado de asistencia del trabajador.

**Criterios de aceptación**

- Dado un horario de 08:00 con 10 minutos de tolerancia, cuando la entrada sea
  08:09, entonces el resultado será Puntual y la tardanza será cero.
- Dado el mismo horario, cuando la entrada sea 08:12, entonces el resultado
  será Tardanza con dos minutos.
- Cuando no exista entrada, el resultado será Ausente.

## HU-CA-02 Detectar jornada incompleta

Como analista de Recursos Humanos, quiero identificar jornadas sin salida para
no contabilizar una duración que no está sustentada.

**Criterios de aceptación**

- Dada una entrada válida sin salida, cuando se procese la jornada, entonces el
  resultado será Incompleta y no se informarán minutos trabajados.

## HU-CA-03 Procesar turno nocturno

Como analista de Recursos Humanos, quiero procesar jornadas que cruzan
medianoche para obtener una duración correcta.

**Criterios de aceptación**

- Dado un turno de 22:00 a 06:00, cuando existan ambas marcaciones, entonces la
  duración será de 480 minutos.

## HU-CA-04 Reconocer día no laborable

Como responsable de asistencia, quiero reconocer feriados para evitar
clasificar como ausente a quien no debía laborar.

**Criterios de aceptación**

- Dado un feriado activo, cuando no existan marcaciones, entonces el resultado
  será NoLaborable.

## HU-CA-05 Aplicar justificación aprobada

Como responsable de asistencia, quiero aplicar una justificación aprobada para
distinguir una incidencia sustentada.

**Criterios de aceptación**

- Dada una jornada incompleta con justificación aprobada, cuando se procese,
  entonces el resultado será Justificada.

## HU-CA-06 Validar entradas

Como administrador, quiero rechazar datos inconsistentes para evitar resultados
engañosos.

**Criterios de aceptación**

- El código del trabajador será obligatorio.
- La tolerancia será un entero mayor o igual que cero.
- Las horas usarán el formato de 24 horas HH:mm.
