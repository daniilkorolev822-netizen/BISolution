using BISolution.Infrastructure;
using BISolution.UseCases.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using MailKit.Net.Smtp;
using MimeKit;
using System.Text;

namespace BISolution.UseCases.Features
{
    public static class Reporter
    {
        public static void Send(string table, List<(string id, DateTime entryDate)> relevance)
        {
            Logger.WriteLine($"Отправка отчёта актуальности {table}");
            var email = ConfigurationHolder<EmailConfiguration>.Data;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("", email.Login));
            foreach (string destination in email.Destinations)
            {
                message.To.Add(new MailboxAddress("", destination));
            }

            const string style = "white-space:nowrap;border-collapse:collapse;color:black;font-consolas:consolas;text-align:center;padding: 10px";

            var body = new StringBuilder();

            body.AppendLine($"<table style = '{style}' cellspacing='0' cellpadding='2' bordercolor='black' border = '1' align = 'left'>");
            body.AppendLine("<tbody>");

            body.AppendLine("<tr bgcolor='#00cc00'>");
            body.AppendLine("<th>ID</th>");
            body.AppendLine("<th>Актуальная дата</th>");
            body.AppendLine("</tr>");

            foreach (var row in relevance)
            {
                var bgcolor = row.entryDate == relevance.Max(x => x.entryDate) ? "#4dff4d" : "#ff6666";
                body.AppendLine($"<tr bgcolor = '{bgcolor}'>");

                body.AppendLine($"<td padding-left: 10px align='left'>{row.id}</td>");

                body.AppendLine($"<td padding-left: 10px>{row.entryDate.ToString("dd.MM.yyyy")}</td>");

                body.AppendLine("</tr>");
            }

            body.AppendLine("</tbody>");
            ///

            message.Subject = $"Состояние выгрузки {table} (Сервисные отчёты Analytic Workspace)";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = body.ToString();
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.Connect(email.Server, email.Port, email.SSL);
                client.Authenticate(email.Login, email.Password);
                client.Send(message);
                client.Disconnect(true);
            }
        }
    }
}
