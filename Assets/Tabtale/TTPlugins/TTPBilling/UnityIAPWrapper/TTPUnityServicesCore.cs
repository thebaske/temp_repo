using System.Threading.Tasks;

namespace Tabtale.TTPlugins.UnityIAPWrapper
{
    public class TTPUnityServicesCore { }
    
    public class UnityServices
    {
        public static async Task InitializeAsync(InitializationOptions initializationOptions) { }
    }

    public class InitializationOptions
    {
        public InitializationOptions SetEnvironmentName(string env)
        {
            return this;
        }
    }
}