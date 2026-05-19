namespace OMTCaptureApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(MainPage), typeof(OMTCaptureMainPage));
		
		GoToAsync($"//{nameof(MainPage)}");
	}
}
