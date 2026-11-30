import { createServer } from "node:http";
import { readFile } from "node:fs/promises";
import { extname, join, normalize } from "node:path";
import { fileURLToPath } from "node:url";

const host = "127.0.0.1";
const port = 5087;
const automationDirectory = fileURLToPath(new URL(".", import.meta.url));
const webRoot = normalize(join(automationDirectory, "..", "..", "src", "ControlAsistencia.Web", "wwwroot"));

const contentTypes = {
  ".html": "text/html; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".js": "text/javascript; charset=utf-8"
};

function timeToMinutes(value) {
  const [hours, minutes] = value.split(":").map(Number);
  return hours * 60 + minutes;
}

function processAttendance(input) {
  const workerCode = String(input.workerCode ?? "").trim();
  if (!workerCode) {
    throw new Error("El código del trabajador es obligatorio.");
  }
  if (!Number.isInteger(input.toleranceMinutes) || input.toleranceMinutes < 0) {
    throw new Error("La tolerancia debe ser un número entero no negativo.");
  }
  if (input.isHoliday) {
    return { status: "NoLaborable", lateMinutes: 0, workedMinutes: null, detail: "La fecha está configurada como feriado." };
  }
  if (!input.entry) {
    return input.hasApprovedJustification
      ? { status: "Justificada", lateMinutes: 0, workedMinutes: null, detail: "La ausencia tiene una justificación aprobada." }
      : { status: "Ausente", lateMinutes: 0, workedMinutes: null, detail: "No existe marcación de entrada." };
  }

  const lateMinutes = Math.max(0, timeToMinutes(input.entry) - timeToMinutes(input.scheduleStart) - input.toleranceMinutes);
  if (!input.exit) {
    return input.hasApprovedJustification
      ? { status: "Justificada", lateMinutes, workedMinutes: null, detail: "La jornada incompleta tiene una justificación aprobada." }
      : { status: "Incompleta", lateMinutes, workedMinutes: null, detail: "Existe entrada, pero falta la marcación de salida." };
  }

  let workedMinutes = timeToMinutes(input.exit) - timeToMinutes(input.entry);
  if (workedMinutes <= 0) workedMinutes += 24 * 60;
  return lateMinutes === 0
    ? { status: "Puntual", lateMinutes, workedMinutes, detail: "Ingreso dentro de la tolerancia." }
    : { status: "Tardanza", lateMinutes, workedMinutes, detail: `Ingreso con ${lateMinutes} minuto(s) de tardanza.` };
}

async function readJson(request) {
  const chunks = [];
  for await (const chunk of request) chunks.push(chunk);
  return JSON.parse(Buffer.concat(chunks).toString("utf8"));
}

const server = createServer(async (request, response) => {
  try {
    const url = new URL(request.url ?? "/", `http://${host}:${port}`);
    if (request.method === "GET" && url.pathname === "/api/salud") {
      response.writeHead(200, { "Content-Type": "application/json; charset=utf-8" });
      response.end(JSON.stringify({ estado: "Disponible" }));
      return;
    }
    if (request.method === "POST" && url.pathname === "/api/asistencia/procesar") {
      const result = processAttendance(await readJson(request));
      response.writeHead(200, { "Content-Type": "application/json; charset=utf-8" });
      response.end(JSON.stringify(result));
      return;
    }

    const relativePath = url.pathname === "/" ? "index.html" : url.pathname.replace(/^\/+/, "");
    const filePath = normalize(join(webRoot, relativePath));
    if (!filePath.startsWith(webRoot)) {
      response.writeHead(403).end("Acceso denegado");
      return;
    }
    const content = await readFile(filePath);
    response.writeHead(200, { "Content-Type": contentTypes[extname(filePath)] ?? "application/octet-stream" });
    response.end(content);
  } catch (error) {
    const isApi = request.url?.startsWith("/api/");
    response.writeHead(isApi ? 400 : 404, { "Content-Type": "application/json; charset=utf-8" });
    response.end(JSON.stringify({ error: error.message }));
  }
});

server.listen(port, host, () => {
  console.log(`Servidor de pruebas disponible en http://${host}:${port}`);
});
