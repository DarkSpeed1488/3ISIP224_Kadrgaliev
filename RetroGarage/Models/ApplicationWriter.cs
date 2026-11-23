using System;
using System.IO;
using System.Text;
namespace RetroGarage.Models;
public static class ApplicationWriter
{
    public static string Save(
        CarConfiguration configuration,
        string? outputDirectory = null)
    {
        string directory = outputDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"RetroGarage","Заявки");
        Directory.CreateDirectory(directory);
        string id = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "_" + Guid.NewGuid().ToString("N")[..6];
        string path = Path.Combine(directory, $"Заявка_{id}.txt");
        string text = $"""
            RETRO GARAGE — ЗАЯВКА
            Дата: {DateTime.Now:dd.MM.yyyy HH:mm}
            Модель: {configuration.SelectedModel.Name}
            Двигатель: {configuration.SelectedEngine.Name}
            Цвет: {configuration.SelectedColor.Name}
            Опции: {configuration.OptionsDescription}
            Базовая цена: {configuration.SelectedModel.Price:N0} ₽
            Доплата за двигатель: {configuration.SelectedEngine.Price:N0} ₽
            Доплата за цвет: {configuration.SelectedColor.Price:N0} ₽
            Дополнительные опции: {configuration.OptionsPrice:N0} ₽
            Итоговая стоимость: {configuration.TotalPrice:N0} ₽
            Первоначальный взнос: {configuration.DownPaymentPercent}%
            Сумма взноса: {configuration.DownPayment:N2} ₽
            Сумма кредита: {configuration.LoanAmount:N2} ₽
            Срок: {configuration.LoanMonths} мес.
            Ежемесячный платёж: {configuration.MonthlyPayment:N2} ₽
            Учебный расчёт без процентов:
            сумма кредита / срок.
            Имя: {configuration.CustomerName.Trim()}
            Телефон: {configuration.Phone}
            Email: {configuration.Email}
            Заявка сохранена локально.
            Передача в автосалон не выполняется.
            """;
        File.WriteAllText(path, text, new UTF8Encoding(true));
        return path;
    }
}