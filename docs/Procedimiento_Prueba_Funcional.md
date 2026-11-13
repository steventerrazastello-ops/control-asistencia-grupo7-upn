# Procedimiento de prueba funcional automatizada

## Identificación

- Caso: CP-CA-010.
- Flujo: procesar una jornada con tardanza.
- Aplicación: ControlAsistencia.App v3.0.1.
- Herramienta: Windows UI Automation mediante PowerShell.

## Justificación de la herramienta

Selenium WebDriver automatiza navegadores y no controla ventanas WPF. La
aplicación evaluada es WPF; por ello se utiliza la API nativa de automatización
de Windows. Los controles disponen de AutomationId estables y nombres
accesibles.

## Datos

| Campo | Valor |
|---|---|
| Trabajador | G7002 |
| Fecha | 2026-10-21 |
| Horario | 08:00 a 17:00 |
| Tolerancia | 10 minutos |
| Entrada | 08:12 |
| Salida | 17:00 |

## Pasos automatizados

1. Iniciar ControlAsistencia.App.
2. Esperar la ventana principal.
3. Localizar controles por AutomationId.
4. Completar los datos sintéticos.
5. Invocar Procesar asistencia.
6. Verificar estado Tardanza.
7. Verificar dos minutos de tardanza.
8. Guardar JSON, log y captura.
9. Cerrar la aplicación.

## Resultado esperado

La aplicación muestra Tardanza y Minutos de tardanza: 2.
