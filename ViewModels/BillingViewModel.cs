using BillBlitz.Core;
using BillBlitz.Models;
using BillBlitz.Services;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.IO;

namespace BillBlitz.ViewModels
{
    public class BillingViewModel : ViewModelBase
    {
        private readonly AiService _aiService = new AiService();

        // UI Properties (omitted for brevity)
        private string _promptText; public string PromptText { get => _promptText; set { _promptText = value; OnPropertyChanged(); } }
        private bool _isBusy; public bool IsBusy { get => _isBusy; set { _isBusy = value; OnPropertyChanged(); } }
        public string InvoiceDate => DateTime.Now.ToString("dd-MMM-yyyy");
        public string InvoiceNumber => "INV-" + DateTime.Now.Ticks.ToString().Substring(12);
        private string _customerName = "Walk-in Customer"; public string CustomerName { get => _customerName; set { _customerName = value; OnPropertyChanged(); } }
        private string _customerPhone = ""; public string CustomerPhone { get => _customerPhone; set { _customerPhone = value; OnPropertyChanged(); } }
        public ObservableCollection<InvoiceItem> InvoiceItems { get; } = new ObservableCollection<InvoiceItem>();
        private double _subTotal; public double SubTotal { get => _subTotal; set { _subTotal = value; OnPropertyChanged(); } }
        private double _gstAmount; public double GstAmount { get => _gstAmount; set { _gstAmount = value; OnPropertyChanged(); } }
        private double _grandTotal; public double GrandTotal { get => _grandTotal; set { _grandTotal = value; OnPropertyChanged(); } }
        public ICommand GenerateCommand { get; }
        public ICommand PrintCommand { get; }
        public ICommand SavePdfCommand { get; }

        public BillingViewModel()
        {
            GenerateCommand = new RelayCommand(ExecuteGenerate);
            PrintCommand = new RelayCommand(ExecutePrint);
            SavePdfCommand = new RelayCommand(ExecuteSavePdf);
        }

        private async void ExecuteGenerate(object parameter)
        {
            if (string.IsNullOrWhiteSpace(PromptText)) return;

            IsBusy = true;
            InvoiceItems.Clear();

            var data = await _aiService.GenerateBillFromText(PromptText);

            if (data != null)
            {
                CustomerName = data.CustomerName;
                CustomerPhone = data.CustomerPhone;

                int sno = 1;
                double tempTotal = 0;

                foreach (var item in data.Items)
                {
                    item.SNo = sno++;
                    InvoiceItems.Add(item);
                    tempTotal += item.Total;
                }

                SubTotal = tempTotal;
                GstAmount = tempTotal * 0.18;
                GrandTotal = SubTotal + GstAmount;

                // 1. Update Local Dashboard (Triggers Sidebar Event)
                DataService.UpdateTotalSale(GrandTotal);

                // 2. NEW: Save to Supabase for Persistence (So it stays after logout)
                var invoiceModel = new InvoiceModel
                {
                    InvoiceNumber = InvoiceNumber,
                    CustomerName = CustomerName,
                    GrandTotal = GrandTotal,
                    CreatedAt = DateTime.UtcNow
                };

                // Fire and forget save (or await if you want to ensure it saves before printing)
                await SupabaseService.Instance.SaveInvoice(invoiceModel);
            }
            else
            {
                MessageBox.Show("Could not generate bill. Check if Ollama is running.");
            }

            IsBusy = false;
        }

        // ... existing code ...

        private void ExecutePrint(object parameter)
        {
            if (parameter is UIElement elementToPrint)
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(elementToPrint, "BillBlitz Invoice");
                }
            }
        }

        private void ExecuteSavePdf(object parameter)
        {
            if (parameter is UIElement elementToSave)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveDialog.FileName = $"Invoice-{DateTime.Now:yyyyMMdd-HHmm}.pdf";

                if (saveDialog.ShowDialog() == true)
                {
                    try
                    {
                        PdfDocument document = new PdfDocument();
                        PdfPage page = document.AddPage();
                        XGraphics gfx = XGraphics.FromPdfPage(page);

                        // Define Fonts (Standard XFontStyle members)
                        XFont fontTitle = new XFont("Arial", 16, XFontStyle.Bold);
                        XFont fontData = new XFont("Arial", 10, XFontStyle.Regular);

                        // Get data from live source
                        string companyName = CompanyStore.Instance.CompanyName;
                        string companyAddress = CompanyStore.Instance.Address;

                        // 2. Draw Header
                        gfx.DrawString($"INVOICE - {companyName}", fontTitle, XBrushes.DarkOrange,
                                        new XRect(40, 40, page.Width.Point - 80, 20), XStringFormats.TopLeft);
                        gfx.DrawString(companyAddress, fontData, XBrushes.Black, page.Width.Point - 400, 65);

                        // 3. Draw Customer & Date
                        int yPos = 110;
                        gfx.DrawString($"Bill To: {CustomerName}", fontData, XBrushes.Black, 40, yPos);
                        gfx.DrawString($"Date: {InvoiceDate}", fontData, XBrushes.Black, page.Width.Point - 100, yPos);
                        yPos += 30;

                        // 4. Draw Items Table (Simplified for PDFsharp)
                        double tableStart = 40;
                        double colWidth = 100;
                        double totalColStart = page.Width.Point - 140;

                        gfx.DrawString("Item", fontData, XBrushes.Black, tableStart, yPos);
                        gfx.DrawString("Qty", fontData, XBrushes.Black, tableStart + colWidth, yPos);
                        gfx.DrawString("Rate (₹)", fontData, XBrushes.Black, tableStart + colWidth * 2, yPos);
                        gfx.DrawString("Total (₹)", fontData, XBrushes.Black, totalColStart, yPos);
                        yPos += 15;
                        gfx.DrawLine(XPens.Gray, tableStart, yPos, page.Width.Point - 40, yPos);
                        yPos += 10;

                        foreach (var item in InvoiceItems)
                        {
                            gfx.DrawString(item.ItemName, fontData, XBrushes.Black, tableStart, yPos);
                            gfx.DrawString(item.Quantity.ToString(), fontData, XBrushes.Black, tableStart + colWidth, yPos);
                            gfx.DrawString($"{item.Rate:N2}", fontData, XBrushes.Black, tableStart + colWidth * 2, yPos);
                            gfx.DrawString($"{item.Total:N2}", fontData, XBrushes.Black, totalColStart, yPos);
                            yPos += 15;
                        }

                        // 5. Draw Totals
                        yPos += 30;
                        gfx.DrawString($"Sub Total: ₹{SubTotal:N2}", fontData, XBrushes.Black, page.Width.Point - 150, yPos);
                        yPos += 15;
                        gfx.DrawString($"GST (18%): ₹{GstAmount:N2}", fontData, XBrushes.Red, page.Width.Point - 150, yPos);
                        yPos += 20;
                        gfx.DrawString($"Grand Total: ₹{GrandTotal:N2}", new XFont("Arial", 12, XFontStyle.Bold), XBrushes.Black, page.Width.Point - 150, yPos);

                        // 6. Save the document
                        document.Save(saveDialog.FileName);

                        MessageBox.Show($"Invoice saved successfully to:\n{saveDialog.FileName}",
                                        "PDF Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving PDF: {ex.Message}",
                                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Cannot find the invoice element to save.", "Error");
            }
        }
    }
}