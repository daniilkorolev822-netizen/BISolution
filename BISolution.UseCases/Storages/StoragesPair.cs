using BISolution.Domain.Common;
using BISolution.UseCases.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BISolution.UseCases.Features;

namespace BISolution.UseCases.Common
{
    public class StoragesPair<T> : IStoragesPair where T : IEntity, new()
    {
        public List<ExcelStorage<T>> Sources { get; }

        public ClickhouseStorage<T> Target { get; }

        public StoragesPair(List<ExcelStorage<T>> sources, ClickhouseStorage<T> target)
        {
            Sources = sources;
            Target = target;
        }

        public void Synchronize()
        {
            var entities = new List<T>();
            foreach (var source in Sources)
            {
                entities.AddRange(source.Get());
            }

            var templates = entities.GroupBy(x => new { x.Id, x.PeriodId });
            foreach (var template in templates)
            {
                Target.Remove(template.Key.Id, template.Key.PeriodId);
            }
            Target.Set(entities);
            Reporter.Send(typeof(T).FullName, Target.GetRelevance());
        }

        public void SourcesExport(string path)
        {
            var entities = new List<T>();

            foreach (var source in Sources)
            {
                entities.AddRange(source.Get());
            }

            File.WriteAllText(path, EntityMapper<T>.ToJson(entities));
        }

        public void TargetExport(string path)
        {
            var entities = Target.Get();
            File.WriteAllText(path, EntityMapper<T>.ToJson(entities));
        }
    }
}
