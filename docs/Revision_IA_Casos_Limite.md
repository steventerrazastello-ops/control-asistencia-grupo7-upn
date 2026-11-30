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
| Probar una entrada nocturna posterior a medianoche | Aceptada | Detectó que la tardanza debía calcularse en el día siguiente; se refactorizó la normalización temporal y se añadió una prueba. |
| Probar una ausencia con justificación aprobada | Aceptada | Verifica la rama de HU-CA-05 cuando no existe ninguna marcación. |
| Probar una jornada incompleta con tardanza | Aceptada | Confirma que el sistema conserva los minutos de tardanza aunque falte la salida. |
| Probar salida igual a entrada | Pendiente | Puede representar cero horas o una jornada de 24 horas; requiere una regla funcional antes de automatizarse. |
| Limitar jornadas mayores de 16 horas | Pendiente | Es un riesgo de integridad temporal, pero el límite permitido no está definido en los requisitos actuales. |
| Recorrer el formulario solo con teclado | Aceptada | Se valida como parte de la revisión de accesibilidad e inclusión de la Semana 7. |
| Probar cien mil trabajadores simultáneos | Rechazada | No pertenece a pruebas unitarias; requiere una prueba de rendimiento separada. |
| Inventar un resultado exitoso de la interfaz | Rechazada | La evidencia debe proceder de una ejecución real. |

## Cobertura esperada revisada

- Clasificación: puntual, tardanza, ausente, incompleta, no laborable y
  justificada.
- Fronteras: minuto anterior, exacto y posterior a la tolerancia.
- Tiempo: jornada diurna y cruce de medianoche.
- Validaciones: código obligatorio y tolerancia no negativa.
- Accesibilidad: navegación por teclado, etiquetas, contraste y comunicación de
  resultados.
