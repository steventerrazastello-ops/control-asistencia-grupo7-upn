# Procedimiento de prueba funcional con Selenium IDE

## Objetivo

Validar el flujo principal **Procesar asistencia diaria** mediante la interfaz
web mínima del módulo Control de Asistencia y selectores HTML estables.

## Herramienta instalada

- Selenium IDE: `4.1.0-beta.3` (aplicación independiente oficial).
- Selenium SIDE Runner: `4.1.0-beta.3`.
- Navegador de ejecución: Google Chrome.
- Proyecto editable: `automation/selenium-ide/Control_Asistencia_G7.side`.

La guía del curso describe Selenium IDE como extensión del navegador. En la
distribución oficial vigente, Selenium IDE 4 se entrega como aplicación de
escritorio; el archivo `.side` sigue siendo el formato nativo del proyecto.

## Caso automatizado

- Identificador: `CP-CA-010`.
- Escenario: horario 08:00, tolerancia 10 minutos y entrada 08:12.
- Resultado esperado: `Tardanza`, `2` minutos y detalle correspondiente.
- Selectores: atributos `id`, conforme a la guía docente.

## Ejecución

Desde la raíz del repositorio:

```powershell
powershell -ExecutionPolicy Bypass -File .\automation\Run-SeleniumIDE.ps1
```

Para observar Chrome durante la ejecución, agregar `-Visible`.

## Evidencias

La carpeta `artifacts/selenium-ide` contiene el log paso a paso, el resultado
JSON del runner, el resumen de ejecución y la captura del resultado funcional.
