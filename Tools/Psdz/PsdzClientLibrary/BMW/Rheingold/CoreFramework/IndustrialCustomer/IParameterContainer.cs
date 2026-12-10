using System;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer
{
    public interface IParameterContainer
    {
        T GetValue<T>(string parameterName, T defaultValue);

        T GetObjectValue<T>(string parameterName, T defaultValue) where T : class;

        string GetStringValue(string parameterName);

        void AddValue(string key, object value, bool overwrite = true);

        void AddValue(Enum key, object value, bool overwrite = true);
    }
}
