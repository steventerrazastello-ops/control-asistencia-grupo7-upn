# Revisión técnica de casos límite sugeridos con apoyo de IA

La IA se utilizó únicamente para ampliar la lista de riesgos. Ningún resultado
de ejecución fue inferido. Cada sugerencia se contrastó con las historias y las
reglas implementadas antes de convertirla en prueba.

| Sugerencia | Decisión | Validación técnica |
|---|---|---|
| Probar el minuto exacto de tolerancia | Aceptada | Verifica el límite inclusivo definido en HU-CA-01. |
| Probar una entrada anterior al horario | Aceptada | Evita reportar tardanza negativa. |
| Probar un turno que cruza medianoche | Aceptada | Corresponde a HU-CA-03 y a los datos G7003. |
| Probar un turno corto 23:50 a 00:10 | Aceptada | Comprueba el cálculo de fecha al cambiar de día. |
| Probar tolerancia negativa | Aceptada | Corresponde a la validación de HU-CA-06. |
| Probar cien mil trabajadores simultáneos | Rechazada | No pertenece a pruebas unitarias; requiere una prueba de rendimiento separada. |
| Inventar un resultado exitoso de la interfaz | Rechazada | La evidencia debe proceder de una ejecución real. |

## Cobertura esperada revisada

- Clasificación: puntual, tardanza, ausente, incompleta, no laborable y
  justificada.
- Fronteras: minuto anterior, exacto y posterior a la tolerancia.
- Tiempo: jornada diurna y cruce de medianoche.
- Validaciones: código obligatorio y tolerancia no negativa.
