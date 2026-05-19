const express = require('express');
const http = require('http');
const WebSocket = require('ws');
const path = require('path');

const app = express();
const server = http.createServer(app);
const wss = new WebSocket.Server({ server });

// Servir archivos estáticos
app.use(express.static('public'));

// Almacenar conexiones de clientes
const clients = new Set();

wss.on('connection', (ws) => {
  console.log('Cliente conectado');
  clients.add(ws);

  ws.on('message', (message) => {
    // Reenviar mensaje a todos los clientes (para sincronización)
    const data = JSON.parse(message);
    console.log('Mensaje recibido:', data.type);
    
    // Aquí se procesaría la señal de video/audio para enviar por NDI
    if (data.type === 'video_frame' || data.type === 'audio_data') {
      // En una implementación completa, aquí se usaría node-ndi
      // para enviar la señal como fuente NDI
      broadcastMessage(data);
    }
  });

  ws.on('close', () => {
    console.log('Cliente desconectado');
    clients.delete(ws);
  });
});

function broadcastMessage(data) {
  const message = JSON.stringify(data);
  clients.forEach((client) => {
    if (client.readyState === WebSocket.OPEN) {
      client.send(message);
    }
  });
}

const PORT = process.env.PORT || 3000;
server.listen(PORT, () => {
  console.log(`Servidor corriendo en http://localhost:${PORT}`);
  console.log('Abre el navegador para comenzar a enviar señal NDI');
});
