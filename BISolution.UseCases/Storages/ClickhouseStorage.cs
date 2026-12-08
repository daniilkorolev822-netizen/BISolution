using BISolution.UseCases.Common;
using BISolution.Domain.Common;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using BISolution.Infrastructure;
using System;
using Newtonsoft.Json.Linq;

namespace BISolution.UseCases.Storages
{
    public class ClickhouseStorage<T> where T : IEntity, new()
    {
        private string Table { get; }

        private  HttpClient Client { get; } 

        public ClickhouseStorage(string table)
        {
            Table = table;
            var clientHandler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; }
            };
            Client = new HttpClient(clientHandler);
        }

        public List<T> Get()
        {
            Logger.WriteLine("Получение данных из Clickhouse");
            using var request = new HttpRequestMessage(HttpMethod.Post,
                $"{ConfigurationHolder<ClickhouseConfiguration>.Data.Url}:{ConfigurationHolder<ClickhouseConfiguration>.Data.Port}");
            var sql = $"SELECT * FROM {Table} FORMAT JSONEachRow";
            request.Content = new StringContent(sql);

            request.Headers.Add("X-ClickHouse-User", ConfigurationHolder<ClickhouseConfiguration>.Data.Username);
            request.Headers.Add("X-ClickHouse-Key", ConfigurationHolder<ClickhouseConfiguration>.Data.Password);

            HttpResponseMessage response = Client.Send(request);

            if (response.IsSuccessStatusCode)
            {
                var json = response.Content.ReadAsStringAsync().Result;

                json = json.Replace("}", "},");
                json = "[" + json + "]";
                json = json.Replace(",]", "]");


                var result = EntityMapper<T>.FromJson(json);
                return result;
            }
            return new List<T>();
        }

        public void Remove(string id, int periodId)
        {
            Logger.WriteLine($"Удаление данных из Clickhouse {id} {periodId}");
            using var request = new HttpRequestMessage(HttpMethod.Post,
                $"{ConfigurationHolder<ClickhouseConfiguration>.Data.Url}:{ConfigurationHolder<ClickhouseConfiguration>.Data.Port}");

            request.Headers.Add("X-ClickHouse-User", ConfigurationHolder<ClickhouseConfiguration>.Data.Username);
            request.Headers.Add("X-ClickHouse-Key", ConfigurationHolder<ClickhouseConfiguration>.Data.Password);

            var sql = $"DELETE FROM {Table} WHERE id = '{id}' AND period_id = {periodId}";
            request.Content = new StringContent(sql);
            Client.Send(request);
        }

        public void Set(List<T> entities)
        {
            Logger.WriteLine($"Отправка данных в Clickhouse. Строк: {entities.Count}");
            var json = EntityMapper<T>.ToJson(entities);

            using var request = new HttpRequestMessage(HttpMethod.Post, 
                $"{ConfigurationHolder<ClickhouseConfiguration>.Data.Url}:{ConfigurationHolder<ClickhouseConfiguration>.Data.Port}/?query=INSERT INTO {Table} FORMAT JSONEachRow");

            request.Headers.Add("X-ClickHouse-User", ConfigurationHolder<ClickhouseConfiguration>.Data.Username);
            request.Headers.Add("X-ClickHouse-Key", ConfigurationHolder<ClickhouseConfiguration>.Data.Password);

            request.Content = new StringContent(json);
            Client.Send(request);
        }

        public List<(string id, DateTime entryDate)> GetRelevance()
        {
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, $"{ConfigurationHolder<ClickhouseConfiguration>.Data.Url}:{ConfigurationHolder<ClickhouseConfiguration>.Data.Port}");
            var sql = $"SELECT id, MAX(entry_date) as entry_date FROM {Table} GROUP BY id FORMAT JSON";
            request.Content = new StringContent(sql);

            request.Headers.Add("X-ClickHouse-User", ConfigurationHolder<ClickhouseConfiguration>.Data.Username);
            request.Headers.Add("X-ClickHouse-Key", ConfigurationHolder<ClickhouseConfiguration>.Data.Password);

            HttpResponseMessage response = Client.Send(request);
            
            var result = new List<(string id, DateTime entryDate)>();

            var jsonObject = JObject.Parse(response.Content.ReadAsStringAsync().Result);
            var entries = jsonObject.SelectToken("data").ToArray();

            foreach (var entry in entries)
            {
                var id = entry.SelectToken("id").ToString();
                var entryDate = DateTime.Parse(entry.SelectToken("entry_date").ToString());
                result.Add((id, entryDate));
            }

            return result;
        }
    }
}
