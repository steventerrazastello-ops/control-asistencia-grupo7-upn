# Control de Asistencia Grupo 7

Implementación académica aislada del caso de uso Procesar asistencia diaria.
No sustituye ni modifica el sistema SIGA legado ni sus datos productivos.

## Alcance

- Registrar datos sintéticos de una jornada.
- Aplicar horario y tolerancia.
- Clasificar puntualidad, tardanza, ausencia, jornada incompleta, feriado y
  justificación.
- Calcular correctamente jornadas que cruzan medianoche.
- Mantener selectores `id` estables para la automatización web.

## Versiones

- v1.1.0: incremento funcional aproximado del 50 %.
- v3.0.0: caso de uso principal completado con turnos nocturnos,
  feriados y justificaciones.
- v3.0.1: versión verificada con doce pruebas unitarias.
- v3.1.0: interfaz web mínima y prueba funcional automatizada con Selenium IDE.
- v3.2.0: refactorización temporal, cobertura ampliada y evaluación de
  accesibilidad con Lighthouse.

## Tecnología

- C# y .NET 10.
- WPF para la aplicación de escritorio.
- MSTest para pruebas unitarias.
- Selenium IDE 4.1.0-beta.3 para la prueba funcional web.

## Protección de datos

Todos los códigos, fechas y marcaciones incluidos son sintéticos y usan el
prefijo G7.

## Interfaz web para pruebas

Se agregó una interfaz web mínima que conserva el comportamiento de
`ControlAsistencia.Core`. Su objetivo es permitir la prueba funcional del flujo
principal con Selenium IDE sin alterar la aplicación WPF original.

Dirección local: `http://127.0.0.1:5087`.

El proyecto de Selenium IDE se encuentra en
`automation/selenium-ide/Control_Asistencia_G7.side`. La ejecución y las
evidencias se generan con:

```powershell
powershell -ExecutionPolicy Bypass -File .\automation\Run-SeleniumIDE.ps1
```

## Documentación funcional

- [Flujo funcional Procesar asistencia diaria](docs/Flujo_Funcional_Procesar_Asistencia.md)
- [Historias de usuario y criterios de aceptación](docs/Historias_Usuario.md)
- [Procedimiento de prueba funcional con Selenium IDE](docs/Procedimiento_Prueba_Selenium_IDE.md)
