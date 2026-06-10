using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace TicketSystem.Api.Service
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task SendTicketEmail(
            string toEmail,
            string customerName,
            string eventTitle,
            DateTime eventDate,
            string venue,
            int orderId,
            int quantity,
            decimal totalPrice,
            string? selectedSeats)
        {
            var settings = _configuration.GetSection("EmailSettings");

            byte[] pdfBytes = GenerateTicketPdf(
                customerName,
                eventTitle,
                eventDate,
                venue,
                orderId,
                quantity,
                totalPrice,
                selectedSeats);

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                settings["SenderName"],
                settings["SenderEmail"]));

            message.To.Add(MailboxAddress.Parse(toEmail));

            message.Subject = $"Электронный билет №{orderId}";

            var builder = new BodyBuilder();

            builder.HtmlBody = $@"
                <h2>Электронный билет</h2>
                <p>Здравствуйте, {customerName}!</p>
                <p>Ваш билет успешно оформлен.</p>

                <p><b>Номер заказа:</b> {orderId}</p>
                <p><b>Мероприятие:</b> {eventTitle}</p>
                <p><b>Дата:</b> {eventDate:dd.MM.yyyy HH:mm}</p>
                <p><b>Площадка:</b> {venue}</p>
                <p><b>Количество билетов:</b> {quantity}</p>

                {(string.IsNullOrWhiteSpace(selectedSeats)
                    ? ""
                    : $"<p><b>Места:</b> {selectedSeats}</p>")}

                <p><b>Сумма:</b> {totalPrice} ₽</p>

                <hr/>
                <p>PDF-билет прикреплён к письму.</p>
            ";

            builder.Attachments.Add(
                $"Ticket_{orderId}.pdf",
                pdfBytes,
                ContentType.Parse("application/pdf"));

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                settings["SmtpServer"],
                int.Parse(settings["SmtpPort"]!),
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(
                settings["Username"],
                settings["Password"]);

            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }

        private byte[] GenerateTicketPdf(
            string customerName,
            string eventTitle,
            DateTime eventDate,
            string venue,
            int orderId,
            int quantity,
            decimal totalPrice,
            string? selectedSeats)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(16));

                    page.Header()
                        .Background("#731637")
                        .Padding(25)
                        .Column(column =>
                        {
                            column.Item().Text("Дворец культуры «Старт»")
                                .FontSize(28)
                                .Bold()
                                .FontColor(Colors.White);

                            column.Item().Text("Электронный билет")
                                .FontSize(18)
                                .FontColor("#E9E4E1");
                        });

                    page.Content()
                        .PaddingVertical(30)
                        .Column(column =>
                        {
                            column.Spacing(14);

                            column.Item().Text($"Билет №{orderId}")
                                .FontSize(30)
                                .Bold()
                                .FontColor("#731637");

                            column.Item().Text($"Мероприятие: {eventTitle}");
                            column.Item().Text($"Дата: {eventDate:dd.MM.yyyy HH:mm}");
                            column.Item().Text($"Площадка: {venue}");
                            column.Item().Text($"Покупатель: {customerName}");
                            column.Item().Text($"Количество билетов: {quantity}");

                            if (!string.IsNullOrWhiteSpace(selectedSeats))
                            {
                                column.Item().Text($"Места: {selectedSeats}");
                            }

                            column.Item().Text($"Сумма: {totalPrice} ₽")
                                .FontSize(22)
                                .Bold()
                                .FontColor("#00323C");

                            column.Item().PaddingTop(25).LineHorizontal(1);

                            column.Item().PaddingTop(20).Text("Предъявите данный билет при входе на мероприятие.")
                                .FontSize(15)
                                .FontColor("#47182E");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Спасибо за покупку!")
                        .FontSize(14)
                        .FontColor("#731637");
                });
            }).GeneratePdf();
        }
    }
}