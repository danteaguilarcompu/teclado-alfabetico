#!/usr/bin/env bash
# Arranca la app web en segundo plano, desacoplada de la terminal/sesion
# de postStart (setsid crea una sesion nueva para que el proceso sobreviva).
set -u
cd "$(dirname "$0")/TecladoAlfabeticoWeb" || exit 1

if curl -fsS http://127.0.0.1:8080/ >/dev/null 2>&1; then
  echo "La app ya estaba corriendo en el puerto 8080."
  exit 0
fi

# Limpia procesos anteriores colgados de esta app (si los hubiera)
pkill -f "TecladoAlfabeticoWeb" 2>/dev/null || true
sleep 1

echo "Arrancando Teclado Alfabetico (log en /tmp/teclado.log)..."
setsid nohup dotnet run --no-restore >>/tmp/teclado.log 2>&1 </dev/null &
echo $! > /tmp/teclado.pid

# Espera hasta ~90 s a que la app responda
for i in $(seq 1 45); do
  if curl -fsS http://127.0.0.1:8080/ >/dev/null 2>&1; then
    echo "OK: la app responde en http://127.0.0.1:8080 (puerto reenviado por Codespaces)"
    exit 0
  fi
  sleep 2
done

echo "AVISO: la app aun no responde; ultimo log:"
tail -n 30 /tmp/teclado.log 2>/dev/null || true
exit 0
