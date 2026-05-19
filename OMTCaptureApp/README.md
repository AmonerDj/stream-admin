# OMT Capture App - Aplicación Móvil para Open Media Transport

## Descripción
Aplicación .NET MAUI que permite capturar video y audio desde tu dispositivo móvil (Android/iOS) y enviarlo mediante el protocolo **OMT (Open Media Transport)** directamente a tu PC para ser recibido por **vMix** u **OBS Studio**.

## Arquitectura

```
┌─────────────────┐      OMT Protocol      ┌──────────────────┐
│   Tu Teléfono   │ ─────────────────────► │       Tu PC      │
│  (Android/iOS)  │     Red WiFi/LAN       │  (Windows/Linux) │
│                 │                        │                  │
│  OMTCaptureApp  │                        │  OMT Plugin      │
│  - Cámara       │                        │  para vMix/OBS   │
│  - Micrófono    │                        │                  │
│  - Encoder OMT  │                        │  vMix / OBS      │
└─────────────────┘                        └──────────────────┘
```

## Requisitos Previos

### En tu PC (Desarrollo):
1. **Visual Studio 2022** con las siguientes cargas de trabajo:
   - Desarrollo multiplataforma .NET
   - Desarrollo para Android (si usarás Android)
   - Desarrollo para iOS (si usarás iOS, requiere Mac)

2. **.NET 8 SDK** o superior

3. **Librerías nativas de OMT**:
   - Descargar de: https://github.com/openmediatransport
   - Específicamente: `libomtnet`, `libomt`

### En tu PC (Recepción):
1. **vMix** o **OBS Studio** instalado
2. **OMT Plugin** oficial instalado desde https://github.com/openmediatransport/omtplugin

### En tu Teléfono:
- Android 5.0 (API 21) o superior
- iOS 11.0 o superior
- Conectado a la misma red WiFi que tu PC

## Estructura del Proyecto

```
OMTCaptureApp/
├── OMTCaptureApp/
│   ├── App.xaml(.cs)              # Configuración principal
│   ├── AppShell.xaml(.cs)         # Navegación
│   ├── OMTCaptureMainPage.xaml(.cs)  # Página principal
│   ├── OMTCaptureApp.csproj       # Archivo de proyecto
│   ├── MauiProgram.cs             # Punto de entrada
│   └── Resources/                 # Recursos (imágenes, estilos, etc.)
└── README.md                      # Este archivo
```

## Instrucciones de Instalación

### Paso 1: Clonar y Abrir el Proyecto

```bash
cd OMTCaptureApp
```

Abrir `OMTCaptureApp.sln` en Visual Studio 2022.

### Paso 2: Integrar Librerías OMT Nativas

**IMPORTANTE**: Las librerías de Open Media Transport son nativas y deben integrarse manualmente:

1. Descargar los binaries desde https://github.com/openmediatransport
2. Copiar las librerías nativas:
   - Para Android: `libomt.so`, `libomtnet.so` → `Resources/Android/lib/`
   - Para iOS: `libomt.a`, `libomtnet.a` → `Resources/iOS/`

3. Crear una clase wrapper para P/Invoke:

```csharp
// OmtNativeWrapper.cs
public static class OmtNative
{
    private const string LibOmt = "libomt";
    private const string LibOmtNet = "libomtnet";

    [DllImport(LibOmtNet)]
    public static extern int omt_init(string ip, int port);

    [DllImport(LibOmtNet)]
    public static extern int omt_send_frame(IntPtr frameData, int size);

    [DllImport(LibOmtNet)]
    public static extern void omt_shutdown();
}
```

4. Actualizar `OMTCaptureMainPage.xaml.cs` para usar las librerías reales.

### Paso 3: Configurar Permisos

#### Android (`Platforms/Android/AndroidManifest.xml`):
```xml
<uses-permission android:name="android.permission.CAMERA" />
<uses-permission android:name="android.permission.RECORD_AUDIO" />
<uses-permission android:name="android.permission.INTERNET" />
<uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
```

#### iOS (`Info.plist`):
```xml
<key>NSCameraUsageDescription</key>
<string>Necesitamos acceso a la cámara para transmitir video</string>
<key>NSMicrophoneUsageDescription</key>
<string>Necesitamos acceso al micrófono para transmitir audio</string>
<key>NSLocalNetworkUsageDescription</key>
<string>Necesitamos acceso a la red local para enviar señal OMT</string>
```

### Paso 4: Compilar y Desplegar

#### Para Android:
1. Conectar dispositivo Android o iniciar emulador
2. En Visual Studio, seleccionar `OMTCaptureApp - Android`
3. Presionar F5 o clic en "Iniciar"

#### Para iOS (requiere Mac):
1. Conectar dispositivo iOS o iniciar simulador
2. En Visual Studio, seleccionar `OMTCaptureApp - iOS`
3. Presionar F5 o clic en "Iniciar"

## Uso de la Aplicación

### En tu Teléfono:

1. **Abrir la app** OMTCapture
2. **Verificar vista previa** de la cámara
3. **Ingresar IP** de tu PC (ej: `192.168.1.100`)
   - Para encontrar la IP de tu PC:
     - Windows: `cmd` → `ipconfig` → Buscar "Dirección IPv4"
     - Linux/Mac: `terminal` → `ifconfig` o `ip addr`
4. **Clic en "Iniciar OMT"**
5. El botón cambiará a rojo indicando que está transmitiendo

### En tu PC (vMix):

1. Abrir vMix
2. Clic en "Add Input" → "NDI" o "OMT Input" (según plugin)
3. Seleccionar el stream proveniente de tu teléfono
4. ¡Listo! Deberías ver la señal de tu teléfono

### En tu PC (OBS Studio):

1. Abrir OBS Studio
2. En "Fuentes", clic en "+" → "OMT Source" (según plugin)
3. Configurar la IP y puerto (por defecto 5000)
4. ¡Listo! Deberías ver la señal de tu teléfono

## Configuración Avanzada

### Ajustar Resolución y Bitrate

En `OMTCaptureMainPage.xaml.cs`, modificar:

```csharp
var omtConfig = new OmtConfig
{
    TargetIp = targetIp,
    Port = 5000,
    VideoWidth = 1920,      // 1280, 1920, 3840 (4K)
    VideoHeight = 1080,     // 720, 1080, 2160 (4K)
    Fps = 30,               // 24, 30, 60
    Bitrate = 8000000       // 4Mbps, 8Mbps, 16Mbps
};
```

### Modo Solo Audio

Si solo quieres transmitir audio:

```csharp
// Desactivar video
_cameraView?.StopAsync();

// Solo enviar audio
await OmtEncoder.SendAudioAsync(audioData);
```

## Solución de Problemas

### "No se encuentra la cámara"
- Verificar permisos de cámara en configuración del teléfono
- Reiniciar la aplicación

### "No se puede conectar al PC"
- Verificar que ambos dispositivos estén en la misma red WiFi
- Verificar firewall del PC (permitir puerto 5000)
- Verificar IP ingresada es correcta

### "La señal se corta"
- Mejorar señal WiFi
- Reducir bitrate o resolución
- Acercar teléfono al router

### vMix/OBS no detecta la señal
- Verificar que el plugin OMT esté correctamente instalado
- Reiniciar vMix/OBS después de instalar el plugin
- Verificar puerto configurado (por defecto 5000)

## Notas Importantes

1. **Latencia**: OMT está diseñado para baja latencia (<100ms en red local)
2. **Red**: Funciona mejor en red cableada (PC) + WiFi 5GHz (teléfono)
3. **Batería**: La transmisión consume batería, mantener conectado si es posible
4. **Calentamiento**: Es normal que el teléfono se caliente durante transmisión prolongada

## Recursos Adicionales

- **Repositorio Oficial OMT**: https://github.com/openmediatransport
- **Documentación OMT**: https://github.com/openmediatransport/docs
- **Plugin vMix/OBS**: https://github.com/openmediatransport/omtplugin
- **.NET MAUI Docs**: https://docs.microsoft.com/dotnet/maui/

## Licencia

Este proyecto es de código abierto bajo licencia MIT. Las librerías de OMT pueden tener su propia licencia, consultar https://github.com/openmediatransport para más detalles.

## Contribuciones

Las contribuciones son bienvenidas. Por favor:
1. Fork el repositorio
2. Crear rama para feature (`git checkout -b feature/NuevaFuncionalidad`)
3. Commit cambios (`git commit -m 'Agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/NuevaFuncionalidad`)
5. Abrir Pull Request

---

**Desarrollado con ❤️ para la comunidad de streaming**
