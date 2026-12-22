using System.Net;
using Word = DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Ksd.DAL.Entities;

namespace Ksd.BLL.Services;

public class ContractMailService
{
    private const string FromAddress = "viktor.fest.03@mail.ru";
    private const string Password = "h1u9b0qZRI4TGMBTU1bA";
    private const string SmtpHost = "smtp.mail.ru";
    private const int SmtpPort = 587;

    public string CreateAndSend(Order order)
    {
        var path = CreateFile(order);
        Send(order, path);
        return path;
    }

    private static string CreateFile(Order order)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "КСД", "Договоры");
        Directory.CreateDirectory(folder);

        var path = Path.Combine(folder, $"Договор_{order.Contract!.Number}.docx");

        using var doc = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
        var main = doc.AddMainDocumentPart();
        main.Document = new Word.Document(new Word.Body());
        var body = main.Document.Body!;

        Add(body, "ДОГОВОР НА ДОСТАВКУ ГРУЗА № " + order.Contract.Number, true);
        Add(body, "Дата: " + order.Contract.IssueDate.ToLocalTime().ToString("dd.MM.yyyy"));
        Add(body, "Клиент: " + order.Client.User.Fullname);
        Add(body, "Адрес доставки: " + order.DeliveryAddress);
        Add(body, "");

        foreach (var line in order.Lines)
        {
            Add(body, "Груз: " + line.Name);
            Add(body, "Тип: " + line.CargoType.Name);
            Add(body, "Цена товара: " + line.Price.ToString("N2") + " ₽");
            Add(body, "Наценка: " + line.Markup.ToString("N2") + " ₽");
            Add(body, "");
        }

        Add(body, "Скидка клиента: " + order.DiscountPercent.ToString("N2") + " %");
        Add(body, "Итого к оплате: " + order.TotalSum.ToString("N2") + " ₽", true);
        Add(body, "");
        Add(body, "Договор сформирован автоматически и передан клиенту.");

        main.Document.Save();
        return path;
    }

    private static void Add(Word.Body body, string text, bool bold = false)
    {
        var run = new Word.Run(new Word.Text(text) { Space = SpaceProcessingModeValues.Preserve });
        if (bold)
        {
            run.RunProperties = new Word.RunProperties(new Word.Bold());
        }

        body.Append(new Word.Paragraph(run));
    }

    private static void Send(Order order, string path)
    {
        var email = order.Client.Email;
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        using var message = new System.Net.Mail.MailMessage(FromAddress, email);
        message.Subject = "Договор на доставку № " + order.Contract!.Number;
        message.Body = "Копия договора во вложении.";
        message.Attachments.Add(new System.Net.Mail.Attachment(path));

        using var smtp = new System.Net.Mail.SmtpClient(SmtpHost, SmtpPort);
        smtp.EnableSsl = true;
        smtp.Credentials = new NetworkCredential(FromAddress, Password);
        smtp.Send(message);
    }
}