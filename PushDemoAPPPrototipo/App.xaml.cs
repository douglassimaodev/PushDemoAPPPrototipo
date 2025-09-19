using OneSignalSDK.DotNet;
using OneSignalSDK.DotNet.Core;


namespace PushDemoAPPPrototipo
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {

 
  // OneSignal Initialization
  OneSignalSDK.DotNet.OneSignal.Initialize("c2b97a70-5e60-4eef-8f9c-8b28af414a87");


            // RequestPermissionAsync will show the notification permission prompt.
            // We recommend removing the following code and instead using an In-App Message to prompt for notification permission (See step 5)

            OneSignal.Notifications.RequestPermissionAsync(true);

            return new Window(new AppShell());
        }
    }
}