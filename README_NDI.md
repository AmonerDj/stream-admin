# Web NDI Sender - Aplicación para enviar señal a vMix/OBS

Esta aplicación web te permite enviar señal de video y audio desde tu navegador hacia vMix u OBS utilizando tecnología NDI (Network Device Interface).

## Características

- 📷 **Captura de cámara web**: Selecciona cualquier cámara conectada a tu dispositivo
- 🎤 **Captura de audio**: Usa cualquier micrófono disponible
- 🖥️ **Compartir pantalla**: Opción para compartir toda tu pantalla o ventanas específicas
- 📡 **Salida NDI**: La señal está disponible como fuente NDI para vMix y OBS
- 🎛️ **Control de resolución**: Elige entre 720p, 1080p o 4K
- 📊 **Métricas en tiempo real**: FPS, resolución y estado de transmisión

## Requisitos Previos

### Para el Servidor (emisor NDI):
- Node.js 16 o superior
- NewTek NDI SDK instalado
- Sistema operativo: Windows, macOS o Linux

### Para vMix/OBS (receptor):
- **vMix**: Plugin NDI instalado (viene incluido en versiones recientes)
- **OBS Studio**: Plugin NDI OBS instalado
- NewTek NDI Tools (opcional pero recomendado)

## Instalación

### 1. Instalar dependencias de Node.js

```bash
npm install
```

### 2. Instalar NDI SDK

#### Windows:
- Descarga el NDI SDK desde: https://ndi.video/tools/
- Ejecuta el instalador y sigue las instrucciones

#### macOS:
```bash
brew install ndi-sdk
```

#### Linux:
```bash
# Ubuntu/Debian
sudo apt-get install libndi-dev

# O descargar desde: https://ndi.video/download/
```

### 3. Configurar variables de entorno (si es necesario)

En algunos sistemas, puedes necesitar establecer la ruta al SDK de NDI:

```bash
# Windows
set NDI_SDK_DIR=C:\Program Files\NewTek\NDI SDK

# Linux/macOS
export NDI_SDK_DIR=/usr/local/ndi
```

## Uso

### Modo Local (Recomendado)

1. **Iniciar el servidor**:
   ```bash
   npm start
   ```

2. **Abrir el navegador**:
   - Ve a `http://localhost:3000`
   - Permite el acceso a cámara y micrófono cuando se solicite

3. **Configurar la transmisión**:
   - Selecciona la cámara y micrófono deseados
   - Ingresa un nombre para la fuente NDI (ej: "Mi Cámara Web")
   - Elige la resolución deseada

4. **Iniciar transmisión**:
   - Haz clic en "▶️ Iniciar Transmisión"
   - Verás la vista previa de tu cámara

5. **Recibir en vMix**:
   - Abre vMix
   - Click en "Add Input" → "NDI"
   - Selecciona tu fuente NDI de la lista
   - ¡Listo! La señal aparecerá en vMix

6. **Recibir en OBS**:
   - Abre OBS Studio
   - En "Fuentes", click en "+" → "NDI Source"
   - Selecciona tu fuente NDI
   - La fuente aparecerá en tu escena

### Modo Remoto

Para usar la aplicación de forma remota:

1. **Configurar el servidor con IP pública**:
   ```bash
   # En server.js, modificar para escuchar en todas las interfaces
   // Ya está configurado por defecto
   ```

2. **Acceder desde otro dispositivo**:
   ```
   http://TU_IP_PUBLICA:3000
   ```

3. **Consideraciones de red**:
   - Asegúrate de que el puerto 3000 esté abierto en el firewall
   - Para mejor rendimiento, usa conexión cableada (Ethernet)
   - Considera usar HTTPS para conexiones remotas (requiere certificado SSL)

## Configuración Avanzada

### Cambiar el puerto

Edita `server.js` y modifica la variable PORT:

```javascript
const PORT = process.env.PORT || 3000; // Cambia 3000 por el puerto deseado
```

### Usar con HTTPS (Recomendado para producción)

1. Genera certificados SSL:
   ```bash
   openssl req -x509 -newkey rsa:4096 -keyout key.pem -out cert.pem -days 365 -nodes
   ```

2. Modifica `server.js` para usar HTTPS:
   ```javascript
   const https = require('https');
   const fs = require('fs');

   const options = {
     key: fs.readFileSync('key.pem'),
     cert: fs.readFileSync('cert.pem')
   };

   const server = https.createServer(options, app);
   ```

### Optimización de rendimiento

- Usa resolución 720p para menor latencia
- Conecta por Ethernet en lugar de WiFi
- Cierra otras aplicaciones que usen la cámara
- Ajusta la calidad JPEG en el código si necesitas más velocidad

## Solución de Problemas

### "No se encuentra la fuente NDI"

1. Verifica que el servidor esté corriendo
2. Asegúrate de que NDI Runtime esté instalado
3. Reinicia vMix/OBS
4. Verifica que el firewall no bloquee NDI (puerto 5960-5961)

### "La transmisión se ve lenta o con lag"

1. Reduce la resolución a 720p
2. Disminuye los FPS objetivo
3. Usa conexión cableada
4. Cierra otras aplicaciones usando ancho de banda

### "No hay audio"

1. Verifica que seleccionaste el micrófono correcto
2. Asegúrate de que el audio esté habilitado en vMix/OBS
3. Revisa los permisos del navegador para el micrófono

### "Error al acceder a la cámara"

1. Verifica los permisos del navegador
2. Asegúrate de que otra aplicación no esté usando la cámara
3. Prueba con otro navegador (Chrome/Edge recomendados)

## Estructura del Proyecto

```
web-ndi-sender/
├── public/
│   └── index.html          # Interfaz de usuario
├── server.js               # Servidor Node.js
├── package.json            # Dependencias y configuración
├── README.md              # Este archivo
└── instalar_admin_panel.sh # Script de instalación (existente)
```

## Tecnologías Utilizadas

- **Frontend**: HTML5, CSS3, JavaScript (WebRTC API)
- **Backend**: Node.js, Express, WebSocket
- **Protocolo**: NDI (Network Device Interface)
- **Streaming**: WebRTC para captura, NDI para distribución

## Notas Importantes

⚠️ **Requisitos de NDI**: Esta aplicación requiere que NewTek NDI Runtime esté instalado en el sistema para funcionar correctamente como fuente NDI.

⚠️ **Rendimiento**: La calidad y latencia dependen de:
- Potencia de tu CPU/GPU
- Ancho de banda de red
- Resolución y FPS seleccionados
- Número de receptores NDI conectados

⚠️ **Seguridad**: Para uso en red pública, siempre usa HTTPS y considera implementar autenticación.

## Licencia

Este proyecto es de código abierto y está disponible bajo licencia MIT.

## Soporte

Para problemas específicos de NDI:
- Documentación oficial: https://ndi.video/
- Foros de vMix: https://forums.vmix.com/
- OBS Forums: https://obsproject.com/forum/

---

¡Disfruta transmitiendo tu contenido profesionalmente! 🎬📡
