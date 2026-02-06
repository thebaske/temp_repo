namespace _01_Scripts.GameDataSystemScripts
{
    public interface IReadScriptableValue
    {
        event System.Action ValueChanged;
        string GetValueAsString();
    }
}