using BISolution.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.UseCases.Features
{
    public static class Backuper
    {
        public static void BackupClickhouse(string directory)
        {
            Logger.WriteLine("Запуск полного резервного копирования таблиц ClickHouse");
            var pairs = ApplicationContext.StoragesPairs;

            Directory.CreateDirectory(directory);
            foreach (var pair in pairs)
            {
                pair.TargetExport($"{directory}/{pair.GetType().GetGenericArguments()[0]}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss")}.json");
            }
        }

        public static void BackupClickhouse(Type type, string file)
        {
            Logger.WriteLine($"Запуск резервного копирования таблиц ClickHouse {type.FullName}");
            var pairs = ApplicationContext.GetByType(type);
            foreach (var pair in pairs)
            {
                pair.TargetExport(file);
            }
        }

        public static void BackupClickhouse(string type, string file)
        {
            Logger.WriteLine($"Запуск резервного копирования таблиц ClickHouse {type}");
            var pairs = ApplicationContext.GetByType(type);
            foreach (var pair in pairs)
            {
                pair.TargetExport(file);
            }
        }

        public static void BackupExcel(string directory)
        {
            Logger.WriteLine("Запуск резервного копирования таблиц Excel");
            var pairs = ApplicationContext.StoragesPairs;
            foreach (var pair in pairs)
            {
                pair.SourcesExport($"{directory}/{pair.GetType().GetGenericArguments()[0]}.json");
            }
        }

        public static void BackupExcel(Type type, string file)
        {
            Logger.WriteLine($"Запуск резервного копирования таблиц Excel {type.FullName}");
            var pairs = ApplicationContext.GetByType(type);
            foreach (var pair in pairs)
            {
                pair.SourcesExport(file);
            }
        }

        public static void BackupExcel(string type, string file)
        {
            Logger.WriteLine($"Запуск резервного копирования таблиц Excel {type}");
            var pairs = ApplicationContext.GetByType(type);
            foreach (var pair in pairs)
            {
                pair.SourcesExport(file);
            }
        }
    }
}
