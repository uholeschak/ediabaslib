using System;
using System.Linq;
using System.Reflection;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Common
{
    public static class ReflectionHelper
    {
        public static Assembly LoadAssembly(string name, string version = "", string publicKey = "")
        {
            if (!string.IsNullOrEmpty(version))
            {
                name = name + ", Version=" + version;
            }
            if (!string.IsNullOrEmpty(publicKey))
            {
                name = name + ", PublicKeyToken=" + publicKey;
            }
            return Assembly.Load(name);
        }

        public static T Resolve<T>(Assembly assembly)
        {
            Type type = assembly.GetTypes().FirstOrDefault((Type t) => typeof(T).IsAssignableFrom(t) && !t.IsAbstract);
            return (T)assembly.CreateInstance(type.FullName);
        }

        public static object GetPropertyByPath(object instance, string path, char pathSeparator, bool instantiateProperties = true)
        {
            Type type = instance.GetType();
            object obj = instance;
            string[] array = path.Split(pathSeparator);
            foreach (string text in array)
            {
                PropertyInfo property = type.GetProperty(text);
                if (property != null)
                {
                    instance = property.GetValue(instance, null);
                    if (instantiateProperties && instance == null && obj != null)
                    {
                        instance = Activator.CreateInstance(property.PropertyType);
                        property.SetValue(obj, instance);
                    }
                    obj = instance;
                    type = property.PropertyType;
                    continue;
                }
                throw new Exception("Cannot process path: " + path + ", problem with property: " + text);
            }
            return instance;
        }
    }
}
