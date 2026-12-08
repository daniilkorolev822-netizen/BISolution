using BISolution.UseCases.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;
using System;

namespace BISolution.UseCases
{
    public static class ApplicationContext
    {
        public static List<IStoragesPair> StoragesPairs { get; } = new();

        public static List<Type> StoragesTypes =>
            StoragesPairs.Select(x => x.GetType().GetGenericArguments()[0]).Distinct().ToList();
        public static List<IStoragesPair> GetByType(Type type) =>
            StoragesPairs.Where(x => x.GetType().GetGenericArguments()[0] == type).ToList();
        public static List<IStoragesPair> GetByType(string type) =>
            StoragesPairs.Where(x => x.GetType().GetGenericArguments()[0].FullName == type).ToList();


        static ApplicationContext()
        {
            //Добавляем связку продаж
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Pivstar.Sale>.Build(
        @"\\172.24.0.10\obmen\BI_Pivstar",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("PF") && !Path.GetFileNameWithoutExtension(s).StartsWith("PF_Dost") && !Path.GetFileNameWithoutExtension(s).StartsWith("PF_PDZ") && !Path.GetFileNameWithoutExtension(s).StartsWith("PF_Transport"),
        "agat1c.sales"
        )
    );
            //Добавляем связку затрат
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Pivstar.Expenditure>.Build(
        @"\\172.24.0.10\obmen\BI_Pivstar",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("ZT"),
        "agat1c.expenses"
        )
    );
            //Добавляем связку доставки
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Pivstar.Delivery>.Build(
        @"\\172.24.0.10\obmen\BI_Pivstar",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("PF_Dost"),
        "agat1c.deliveres_new"
        )
    );
            //Добавляем связку долгов
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Pivstar.Duty>.Build(
        @"\\172.24.0.10\obmen\BI_Pivstar",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("PF_PDZ"),
        "agat1c.debts"
        )
    );
            //Добавляем связку остатков ДИКК
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Dikk.Balance>.Build(
        @"\\172.24.0.10\obmen\BI_DiKK",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("Ost_Dikk"),
        "agat1c.balances_dikk"
        )
    );

            //Добавляем связку планов продаж ДИКК
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Dikk.Plan>.Build(
        @"\\172.24.0.10\obmen\BI_DiKK",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("Plan_Dikk"),
        "agat1c.sales_plan_dikk"
        )
    );

            //Добавляем связку продаж ДИКК
            StoragesPairs.Add(
    StoragesPairBuilder<Domain.Entities.Dikk.Sale>.Build(
        @"\\172.24.0.10\obmen\BI_DiKK",
        s => Path.GetFileNameWithoutExtension(s).StartsWith("Test_Dikk"),
        "agat1c.sales_dikk"
        )
    );

            //Добавляем связки по 200 ошибкам
            StoragesPairs.Add(StoragesPairBuilder<Domain.Entities.Pivstar.Report200>.Build(@"\\172.24.0.10\obmen\BI_Pivstar",
                s => Path.GetFileNameWithoutExtension(s).StartsWith("Report200"), "agat1c.report200"));

            //Добавляем связку по 08 отчёту
            StoragesPairs.Add(StoragesPairBuilder<Domain.Entities.Nestle.Report08>.Build(@"\\172.24.0.10\obmen\BI_Pivstar",
                s => Path.GetFileNameWithoutExtension(s).StartsWith("Report08"), "agat1c.report_08"));
        }
    }
}
