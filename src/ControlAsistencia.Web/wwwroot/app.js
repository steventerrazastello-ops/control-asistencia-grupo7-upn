const form = document.querySelector("#attendance-form");
const submitButton = document.querySelector("#process-attendance");
const statusElement = document.querySelector("#result-status");
const lateMinutesElement = document.querySelector("#late-minutes");
const workedMinutesElement = document.querySelector("#worked-minutes");
const detailElement = document.querySelector("#result-detail");
const errorElement = document.querySelector("#result-error");
const resultPanel = document.querySelector("#result-panel");

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  errorElement.hidden = true;
  submitButton.disabled = true;
  submitButton.textContent = "Procesando…";
  resultPanel.setAttribute("aria-busy", "true");

  const data = new FormData(form);
  const payload = {
    workerCode: data.get("workerCode"),
    workDate: data.get("workDate"),
    scheduleStart: data.get("scheduleStart"),
    scheduleEnd: data.get("scheduleEnd"),
    toleranceMinutes: Number(data.get("toleranceMinutes")),
    entry: data.get("entry") || null,
    exit: data.get("exit") || null,
    isHoliday: data.get("isHoliday") === "on",
    hasApprovedJustification: data.get("hasApprovedJustification") === "on"
  };

  try {
    const response = await fetch("/api/asistencia/procesar", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });

    const result = await response.json();
    if (!response.ok) {
      throw new Error(result.error || "No fue posible procesar la asistencia.");
    }

    statusElement.textContent = result.status;
    lateMinutesElement.textContent = String(result.lateMinutes);
    workedMinutesElement.textContent = result.workedMinutes ?? "No disponible";
    detailElement.textContent = result.detail;
    resultPanel.focus();
  } catch (error) {
    statusElement.textContent = "Error de validación";
    lateMinutesElement.textContent = "-";
    workedMinutesElement.textContent = "-";
    detailElement.textContent = "Revisá los datos ingresados.";
    errorElement.textContent = error.message;
    errorElement.hidden = false;
    resultPanel.focus();
  } finally {
    submitButton.disabled = false;
    submitButton.textContent = "Procesar asistencia";
    resultPanel.setAttribute("aria-busy", "false");
  }
});
