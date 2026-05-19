using System.Net;
using System.Net.Sockets;

namespace OMTCaptureApp;

public partial class OMTCaptureMainPage : ContentPage
{
    private CameraView? _cameraView;
    private bool _isStreaming = false;
    private string _targetIp = "";
    
    // OMT default port
    private const int OmtPort = 5000;

    public OMTCaptureMainPage()
    {
        InitializeComponent();
        
        // Initialize camera preview
        SetupCamera();
    }

    private void SetupCamera()
    {
        _cameraView = new CameraView
        {
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill,
            IsAvailableChanged += OnCameraAvailabilityChanged
        };
        
        CameraContainer.Content = _cameraView;
    }

    private async void OnCameraAvailabilityChanged(object? sender, CameraAvailabilityChangedEventArgs e)
    {
        if (_cameraView != null && _cameraView.IsAvailable)
        {
            try
            {
                var cameras = await _cameraView.GetAvailableCamerasAsync();
                if (cameras.Count > 0)
                {
                    _cameraView.SelectedCamera = cameras[0];
                    await _cameraView.StartAsync();
                    StatusLabel.Text = "Cámara lista - Ingresa IP del PC";
                }
                else
                {
                    StatusLabel.Text = "No se encontró cámara";
                }
            }
            catch (Exception ex)
            {
                StatusLabel.Text = $"Error cámara: {ex.Message}";
            }
        }
    }

    private async void OnStartStopClicked(object? sender, EventArgs e)
    {
        if (_isStreaming)
        {
            // Stop streaming
            await StopOmtStream();
            StartStopButton.Text = "Iniciar OMT";
            StartStopButton.BackgroundColor = Colors.Green;
            _isStreaming = false;
            StatusLabel.Text = "Transmisión detenida";
        }
        else
        {
            // Validate IP
            _targetIp = IpEntry.Text?.Trim() ?? "";
            
            if (string.IsNullOrEmpty(_targetIp) || !IsValidIp(_targetIp))
            {
                await DisplayAlert("Error", "Por favor ingresa una IP válida del PC donde está vMix/OBS", "OK");
                return;
            }

            // Start streaming
            var success = await StartOmtStream(_targetIp);
            
            if (success)
            {
                StartStopButton.Text = "Detener OMT";
                StartStopButton.BackgroundColor = Colors.Red;
                _isStreaming = true;
                StatusLabel.Text = $"Transmitiendo a {_targetIp}:{OmtPort}";
            }
            else
            {
                await DisplayAlert("Error", "No se pudo iniciar la transmisión OMT. Verifica la conexión.", "OK");
            }
        }
    }

    private bool IsValidIp(string ip)
    {
        return IPAddress.TryParse(ip, out _);
    }

    private Task<bool> StartOmtStream(string targetIp)
    {
        // NOTA IMPORTANTE: 
        // Aquí es donde integrarías las librerías nativas de OMT (libomtnet.dll / libomt.so)
        // Como las librerías OMT oficiales son nativas y no están en NuGet,
        // necesitas:
        // 1. Descargar los binaries de https://github.com/openmediatransport
        // 2. Agregarlos como referencias nativas
        // 3. Usar P/Invoke para llamar a las funciones de envío OMT
        
        // Este es un ejemplo de cómo se estructuraría la llamada:
        /*
        var omtConfig = new OmtConfig
        {
            TargetIp = targetIp,
            Port = OmtPort,
            VideoWidth = 1920,
            VideoHeight = 1080,
            Fps = 30,
            Bitrate = 8000000 // 8 Mbps
        };
        
        // Inicializar encoder OMT
        OmtEncoder.Initialize(omtConfig);
        
        // Suscribirse a los frames de la cámara
        _cameraView!.FrameReceived += async (s, e) =>
        {
            if (_isStreaming)
            {
                var frameData = e.Frame; // Frame en formato NV12 o similar
                await OmtEncoder.SendFrameAsync(frameData);
            }
        };
        
        await OmtEncoder.StartAsync();
        */
        
        // Simulación para demostración (REEMPLAZAR con código real de OMT)
        Console.WriteLine($"[OMT] Iniciando stream a {targetIp}:{OmtPort}");
        Console.WriteLine("[OMT] NOTA: Debes integrar las librerías nativas de openmediatransport");
        
        return Task.FromResult(true);
    }

    private Task StopOmtStream()
    {
        // Detener encoder OMT
        /*
        OmtEncoder.Stop();
        OmtEncoder.Dispose();
        */
        
        Console.WriteLine("[OMT] Stream detenido");
        
        return Task.CompletedTask;
    }

    private async void OnSettingsClicked(object? sender, EventArgs e)
    {
        var result = await DisplayActionSheet("Configuración", "Cancelar", null, 
            "Resolución: 1920x1080", 
            "FPS: 30", 
            "Bitrate: 8 Mbps",
            "Formato: H.264");
        
        StatusLabel.Text = result != "Cancelar" ? $"Opción: {result}" : "Configuración cancelada";
    }
}
