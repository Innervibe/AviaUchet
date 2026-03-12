using System.Text.Json;
using AviaUchet.Models;
using ZXing.Net.Maui;

namespace AviaUchet.Views
{
    public partial class QRScannerPage : ContentPage
    {
        /// <summary>
        /// ���� ��� �������������� ���������� ������������.
        /// </summary>
        private bool _isScanning = true;

        public QRScannerPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// ���������� ������� ����������� �����-����/QR-����.
        /// ������������� JSON �� QR-���� � ������� ������ �� �������� ����������.
        /// </summary>
        private async void BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            // ������������� ��������� ������������
            if (!_isScanning)
                return;

            _isScanning = false;

            var barcode = e.Results?.FirstOrDefault();
            if (barcode == null)
            {
                _isScanning = true;
                return;
            }

            string qrContent = barcode.Value;

            try
            {
                // ������������� JSON � ������ Passenger
                var passenger = JsonSerializer.Deserialize<Passenger>(qrContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (passenger == null)
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await DisplayAlert("������", "�� ������� ���������� ������ QR-����", "OK");
                        _isScanning = true;
                    });
                    return;
                }

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.GoToAsync($"..?Name={passenger.Name}&FlightNumber={passenger.FlightNumber}&SeatNumber={passenger.SeatNumber}");
                });
            }
            catch (JsonException)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await DisplayAlert("������", "QR-��� �� �������� ���������� ������ JSON", "OK");
                    _isScanning = true;
                });
            }
            catch (Exception ex)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await DisplayAlert("������", $"��������� ������: {ex.Message}", "OK");
                    _isScanning = true;
                });
            }
        }

        /// <summary>
        /// ���������� ������ ������.
        /// </summary>
        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        /// <summary>
        /// �������� ������������ ��� ��������� ��������.
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            _isScanning = true;
        }
    }
}