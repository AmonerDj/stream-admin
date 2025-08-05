#!/bin/bash

echo "🔧 Instalando panel admin autoinstalable..."

# 1. Verificar Node.js
if ! command -v node &> /dev/null; then
  echo "⚠️ Node.js no está instalado. Instalando..."
  curl -fsSL https://deb.nodesource.com/setup_18.x | sudo -E bash -
  sudo apt-get install -y nodejs
fi

# 2. Crear estructura
mkdir -p ~/stream-admin-panel/{backend/routes,backend/db,backend/logs,frontend}
cd ~/stream-admin-panel

# 3. Crear archivos backend
cat > backend/server.js << 'EOF'
const express = require('express');
const app = express();
const auditRoutes = require('./routes/audit');
app.use(express.json());
app.use('/api/audit', auditRoutes);
app.listen(3000, () => console.log('✅ Backend corriendo en puerto 3000'));
EOF

cat > backend/routes/audit.js << 'EOF'
const express = require('express');
const router = express.Router();
const bloqueos = require('../db/bloqueos');

router.post('/unblock', async (req, res) => {
  const { ip, adminUsername } = req.body;
  if (!ip || adminUsername !== 'rootmaster') {
    return res.status(400).json({ success: false });
  }

  const result = await bloqueos.unblock(ip, adminUsername);
  res.json(result);
});

module.exports = router;
EOF

cat > backend/db/bloqueos.js << 'EOF'
const fs = require('fs');
const path = require('path');
const logPath = path.join(__dirname, '../logs/audit.log');

let bloqueosActivos = [
  { ip: '192.168.1.45', tipo: 'bloqueo_temporal' }
];

module.exports = {
  unblock: async (ip, adminUsername) => {
    const index = bloqueosActivos.findIndex(b => b.ip === ip && b.tipo === 'bloqueo_temporal');
    if (index === -1) return { success: false };

    bloqueosActivos.splice(index, 1);
    const log = {
      adminUsername,
      action: 'desbloqueo_manual',
      timestamp: new Date().toISOString(),
      details: `Desbloqueo de IP ${ip} por ${adminUsername}`
    };
    fs.appendFileSync(logPath, JSON.stringify(log) + '\n');
    return { success: true };
  },
  getBloqueos: () => bloqueosActivos
};
EOF

# 4. Crear frontend
cat > frontend/index.html << 'EOF'
<!DOCTYPE html>
<html>
<head>
  <title>Panel Admin</title>
  <link rel="stylesheet" href="styles.css">
</head>
<body>
  <h2>Bloqueos activos</h2>
  <table id="bloqueos"></table>
  <script src="app.js"></script>
</body>
</html>
EOF

cat > frontend/app.js << 'EOF'
const bloqueos = [
  { ip: '192.168.1.45', tipo: 'bloqueo_temporal' }
];

const table = document.getElementById('bloqueos');
bloqueos.forEach(b => {
  const row = document.createElement('tr');
  row.innerHTML = `
    <td>${b.ip}</td>
    <td>${b.tipo}</td>
    <td><button onclick="desbloquear('${b.ip}')">Desbloquear</button></td>
  `;
  table.appendChild(row);
});

async function desbloquear(ip) {
  const res = await fetch('/api/audit/unblock', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ ip, adminUsername: 'rootmaster' })
  });
  const data = await res.json();
  const btn = event.target;
  btn.outerHTML = data.success ? '🟢 Desbloqueado' : '🔴 Error al desbloquear';
}
EOF

cat > frontend/styles.css << 'EOF'
body { font-family: sans-serif; padding: 20px; }
table { border-collapse: collapse; width: 100%; }
td { border: 1px solid #ccc; padding: 8px; }
button { padding: 5px 10px; }
EOF

# 5. Instalar dependencias
cd backend
npm init -y
npm install express

# 6. Configurar Nginx en puerto 2310
sudo apt-get install -y nginx
sudo tee /etc/nginx/sites-available/stream-admin << EOF
server {
  listen 2310;
  server_name localhost;

  location / {
    root /home/$USER/stream-admin-panel/frontend;
    index index.html;
  }

  location /api/ {
    proxy_pass http://localhost:3000/api/;
    proxy_http_version 1.1;
    proxy_set_header Upgrade \$http_upgrade;
    proxy_set_header Connection 'upgrade';
    proxy_set_header Host \$host;
    proxy_cache_bypass \$http_upgrade;
  }
}
EOF

sudo ln -s /etc/nginx/sites-available/stream-admin /etc/nginx/sites-enabled/
sudo nginx -t && sudo systemctl restart nginx

# 7. Iniciar backend
cd ~/stream-admin-panel/backend
nohup node server.js > backend.log 2>&1 &

echo "✅ Panel admin disponible en http://localhost:2310"
