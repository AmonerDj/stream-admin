# Guía Rápida de Integración OMT

## Paso 1: Descargar Librerías Nativas de OMT

Las librerías de Open Media Transport son nativas y deben descargarse por separado:

```bash
# Visitar https://github.com/openmediatransport
# Descargar los binaries para tu plataforma
```

### Para Android:
- `libomt.so`
- `libomtnet.so`

Copiar a: `OMTCaptureApp/Resources/Android/lib/`

### Para iOS:
- `libomt.a`
- `libomtnet.a`

Copiar a: `OMTCaptureApp/Resources/iOS/`

## Paso 2: Crear Wrapper P/Invoke

Crea el archivo `Services/OmtNativeWrapper.cs`:

```csharp
using System.Runtime.InteropServices;

namespace OMTCaptureApp.Services;

public static class OmtNativeWrapper
{
    private const string LibOmtNet = "libomtnet";

    [DllImport(LibOmtNet)]
    public static extern int omt_initialize(string ip, int port, int width, int height, int fps, int bitrate);

    [DllImport(LibOmtNet)]
    public static extern int omt_send_video_frame(IntPtr frameData, int frameSize);

    [DllImport(LibOmtNet)]
    public static extern int omt_send_audio_frame(IntPtr audioData, int audioSize);

    [DllImport(LibOmtNet)]
    public static extern void omt_shutdown();

    [DllImport(LibOmtNet)]
    public static extern bool omt_is_connected();
}
```

## Paso 3: Actualizar OMTCaptureMainPage.xaml.cs

Reemplazar el método `StartOmtStream` con la implementación real:

```csharp
private async Task<bool> StartOmtStream(string targetIp)
{
    try
    {
        // Configuración OMT
        int width = 1920;
        int height = 1080;
        int fps = 30;
        int bitrate = 8000000; // 8 Mbps

        // Inicializar conexión OMT
        var result = OmtNativeWrapper.omt_initialize(targetIp, OmtPort, width, height, fps, bitrate);
        
        if (result != 0)
        {
            Console.WriteLine($"[OMT] Error al inicializar: {result}");
            return false;
        }

        // Suscribirse a frames de cámara
        if (_cameraView != null)
        {
            _cameraView.FrameReceived += async (s, e) =>
            {
                if (_isStreaming && e.Frame != null)
                {
                    // Enviar frame vía OMT
                    var framePtr = Marshal.AllocHGlobal(e.Frame.Length);
                    try
                    {
                        Marshal.Copy(e.Frame, 0, framePtr, e.Frame.Length);
                        OmtNativeWrapper.omt_send_video_frame(framePtr, e.Frame.Length);
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(framePtr);
                    }
                }
            };
        }

        Console.WriteLine($"[OMT] Stream iniciado a {targetIp}:{OmtPort}");
        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[OMT] Error: {ex.Message}");
        return false;
    }
}
```

## Paso 4: Verificar Conexión en tu PC

### En Windows:
```cmd
# Verificar IP
ipconfig

# Permitir puerto en firewall
netsh advfirewall firewall add rule name="OMT Port" dir=in action=allow protocol=TCP localport=5000
```

### En tu Teléfono:
1. Abrir app OMT Capture
2. Ingresar IP de tu PC (ej: 192.168.1.100)
3. Clic en "Iniciar OMT"

### En vMix/OBS:
1. Asegurar que el plugin OMT esté instalado
2. Agregar entrada "OMT Input"
3. Debería aparecer el stream de tu teléfono

## Troubleshooting

### Error DllNotFoundException
- Verificar que las librerías nativas estén en la carpeta correcta
- Verificar que el nombre en DllImport coincida con el archivo

### Error de Conexión
- Verificar firewall del PC
- Verificar que ambos dispositivos estén en la misma red
- Probar con ping desde el teléfono al PC

### Sin Video
- Verificar permisos de cámara
- Verificar que CameraView esté disponible
- Revisar logs de la aplicación

## Recursos

- GitHub OMT: https://github.com/openmediatransport
- Documentación: https://github.com/openmediatransport/docs
- Plugin vMix/OBS: https://github.com/openmediatransport/omtplugin
