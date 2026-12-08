using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BISolution.UseCases.Common
{
    public static class EntityMapper<T> where T : IEntity, new()
    {
        public static List<T> FromExcelRows(List<List<string>> rows)
        {
            var result = new List<T>();
            var properties = typeof(T).GetProperties();

            foreach (var row in rows)
            {
                var obj = new T();
                foreach (var property in properties)
                {
                    int? column = property.GetCustomAttribute<ColumnValueAttribute>()?.Number;
                    if (column is null) continue;

                    try
                    {
                        if (string.IsNullOrEmpty(row[(int)column - 1]?.Replace(" ", "")))
                        {
                            if (property.PropertyType == typeof(int) || property.PropertyType == typeof(float) || property.PropertyType == typeof(double))
                                row[(int)column - 1] = 0.ToString();
                            else if (property.PropertyType == typeof(string))
                                row[(int)column - 1] = string.Empty;
                        }
                        //На всякий случай меняем точку на запятую
                        if (property.PropertyType == typeof(float) || property.PropertyType == typeof(double))
                        {
                            row[(int)column - 1] = row[(int)column - 1].Replace('.', ',');
                        }

                        //Логика для словарей?
                        if (property.PropertyType == typeof(Dictionary<string, string>))
                        {
                            var dictionary = JsonConvert.DeserializeObject<Dictionary<string,string>>(row[(int)column - 1]);
                            property.SetValue(obj, Convert.ChangeType(dictionary, property.PropertyType), null);
                            continue;
                        }

                        //Инициализируем свойство
                        property.SetValue(obj, Convert.ChangeType(row[(int)column - 1], property.PropertyType), null);
                    }
                    catch
                    {
                        var description = new StringBuilder();
                        foreach (var value in row)
                            description.AppendLine(value);
                        throw new Exception($"Косячное значение {property.PropertyType} {property.Name} : {row[(int)column - 1]}\n{description}");
                    }
                }
                result.Add(obj);
            }
            return result;
        }

        public static List<T> FromJson(string json)
        {
            return JsonConvert.DeserializeObject<List<T>>(json, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new SnakeCaseNamingStrategy()
                },
                Formatting = Formatting.Indented,
                DateFormatString = "yyyy-MM-dd"
            }) ?? new List<T>();
        }

        public static string ToJson(List<T> entities)
        {
            return JsonConvert.SerializeObject(entities, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new SnakeCaseNamingStrategy()
                },
                Formatting = Formatting.Indented,
                DateFormatString = "yyyy-MM-dd"
            });
        }
    }
}
