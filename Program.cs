using System.Configuration;
using Sentry;

var app = new App();
app.InitializeSentry();

Console.WriteLine("Hello, World!");

class App
{
    public void InitializeSentry()
    {
        SentrySdk.Init(o =>
        {
            // Tells which project in Sentry to send events to:
            o.Dsn = ConfigurationManager.AppSettings.Get("SentryDSN");
            o.Environment = ConfigurationManager.AppSettings.Get("FooterAppName");
            o.ServerName = Environment.MachineName;
            o.Release = $"{typeof(App).Assembly.GetName().Version}";
            // Set this to true to see what the SentrySdk is doing:
            o.Debug = false;
        });

          SentrySdk.CaptureMessage("Bedrock - test message 1111");

        try
        {
            Int32.Parse("ABC");
        }
        catch(Exception e)
        {
            SentrySdk.CaptureException(e);
        }
                
    }
}
