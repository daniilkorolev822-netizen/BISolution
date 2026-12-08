using BISolution.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.UseCases.Features
{
    public static class Synchronizer
    {
        public static void Synchronize()
        {
            Logger.WriteLine("Запуск полной синхронизации");
            var pairs = ApplicationContext.StoragesPairs;
            foreach (var pair in pairs)
            {
                pair.Synchronize();
            }
        }

        public static void Synchronize(Type type)
        {
            Logger.WriteLine($"Запуск синхронизации {type.FullName}");
            var pairs = ApplicationContext.GetByType(type);
            foreach (var pair in pairs)
            {
                pair.Synchronize();
            }
        }

        public static void Synchronize(string type)
        {
            Logger.WriteLine($"Запуск синхронизации {type}");
            var pairs = ApplicationContext.GetByType(type);
            foreach (var pair in pairs)
            {
                pair.Synchronize();
            }
        }
    }
}
