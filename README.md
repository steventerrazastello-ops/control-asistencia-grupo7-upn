# Control de Asistencia Grupo 7

Implementación académica aislada del caso de uso Procesar asistencia diaria.
No sustituye ni modifica el sistema SIGA legado ni sus datos productivos.

## Alcance

- Registrar datos sintéticos de una jornada.
- Aplicar horario y tolerancia.
- Clasificar puntualidad, tardanza, ausencia, jornada incompleta, feriado y
  justificación.
- Calcular correctamente jornadas que cruzan medianoche.
- Mantener identificadores accesibles para automatización WPF.

## Versiones

- v1.1.0: incremento funcional aproximado del 50 %.
- v3.0.0: caso de uso principal completado con turnos nocturnos,
  feriados y justificaciones.
- v3.0.1: versión verificada con pruebas unitarias y automatización funcional WPF.

## Tecnología

- C# y .NET 10.
- WPF para la aplicación de escritorio.
- MSTest para pruebas unitarias.
- Windows UI Automation para la prueba funcional nativa.

## Protección de datos

Todos los códigos, fechas y marcaciones incluidos son sintéticos y usan el
prefijo G7.
