using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.UseCases.Common
{
    public static class ConfigurationHolder<T> where T : new()
    {
        public static T Data { get; private set; }

        static ConfigurationHolder()
        {
            var path = @$"{Directory.GetCurrentDirectory()}\{typeof(T).Name}.json";
            if (File.Exists(path) == false)
            {
                var defaultJson = JsonConvert.SerializeObject(new T(), new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new SnakeCaseNamingStrategy()
                    }
                });
                File.WriteAllText(path, defaultJson);
                throw new Exception($"Не найден файл конфигурации {typeof(T).Name}.json. Был создан шаблон");
            }

            var json = File.ReadAllText(path);
            Data = JsonConvert.DeserializeObject<T>(json, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new SnakeCaseNamingStrategy()
                }
            });
        }
    }
}
