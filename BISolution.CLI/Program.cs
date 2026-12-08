using BISolution.Infrastructure;
using System;
using System.Globalization;
using System.IO;
using System.Threading;

namespace BISolution.CLI
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("ru-RU");

            if (args.Length < 1)
                throw new Exception("Не указана команда");

            if (args.Length > 2)
                throw new Exception("Не может быть более 1 аргумента");

            if (args[0] == "synchronize")
            {
                if (args.Length > 1)
                {
                    var type = UseCases.ApplicationContext.GetByType(args[1]);
                    if (type.Count == 0) throw new Exception($"Не существует реализации для сущности {args[1]}");

                    UseCases.Features.Synchronizer.Synchronize(args[1]);
                }
                else
                {
                    UseCases.Features.Synchronizer.Synchronize();
                }
            }

            else if (args[0] == "backup")
            {
                if (args.Length > 1)
                {
                    var type = UseCases.ApplicationContext.GetByType(args[1]);
                    if (type.Count == 0) throw new Exception($"Не существует реализации для сущности {args[1]}");

                    UseCases.Features.Backuper.BackupClickhouse(args[1], $"{Directory.GetCurrentDirectory()}/backups/{args[1]}.json");
                }
                else
                {
                    UseCases.Features.Backuper.BackupClickhouse($"{Directory.GetCurrentDirectory()}/backups");
                }
            }

            else
            {
                throw new Exception($"Неизвестная команда {args[0]}");
            }

            Logger.Export(@$"logs\log_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss")}.txt");
        }
    }
}
