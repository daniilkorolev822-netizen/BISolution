using BISolution.UseCases.Storages;
using BISolution.Domain.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BISolution.UseCases.Common
{
    public static class StoragesPairBuilder<T> where T : IEntity, new()
    {
        public static StoragesPair<T> Build(string directory, Func<string, bool> predicate, string table)
        {
            var sources = new List<ExcelStorage<T>>();

            var files = Directory.EnumerateFiles(directory).Where(predicate);
            foreach (var file in files)
            {
                sources.Add(new ExcelStorage<T>(file));
            }

            var target = new ClickhouseStorage<T>(table);


            return new StoragesPair<T>(sources, target);
        }
    }
}
