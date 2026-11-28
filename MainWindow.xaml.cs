using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace MonitorProduccion
{
    public partial class MainWindow : Window
    {
        // Cambia esta ruta por la carpeta real donde se genera monitor_data.json
        private readonly string _jsonPath = @"C:\Users\dell\Desktop\uploader\monitor_data.json";
        private readonly DispatcherTimer _timer;
        private int _ultimoMinutosAcumulados;

        public MainWindow()
        {
            InitializeComponent();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _timer.Tick += (_, _) => ActualizarPantalla();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PegarEnEsquinaInferiorDerecha();
            ActualizarPantalla();
            _timer.Start();
        }

        private void PegarEnEsquinaInferiorDerecha()
        {
            var workArea = SystemParameters.WorkArea;
            double margen = 12;

            Left = workArea.Right - Width - margen;
            Top = workArea.Bottom - Height - margen;
        }

        private void ActualizarPantalla()
        {
            int minutosAcumulados = LeerMinutosDesdeJson(_jsonPath);
            _ultimoMinutosAcumulados = minutosAcumulados;

            DateTime ahora = DateTime.Now;
            int minutosTranscurridosHoy = (ahora.Hour * 60) + ahora.Minute;

            double porcentaje = minutosTranscurridosHoy > 0
                ? (minutosAcumulados / (double)minutosTranscurridosHoy) * 100.0
                : 0.0;

            TxtMinutosAcumulados.Text = $"{minutosAcumulados} min";
            TxtTiempoTranscurrido.Text = $"{ahora.Hour:D2}h {ahora.Minute:D2}m ({minutosTranscurridosHoy} min)";
            TxtPorcentaje.Text = $"{porcentaje:F1}%";
        }

        private int LeerMinutosDesdeJson(string ruta)
        {
            if (!File.Exists(ruta))
                return _ultimoMinutosAcumulados;

            try
            {
                using var stream = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var doc = JsonDocument.Parse(stream);

                if (doc.RootElement.TryGetProperty("minutosAcumulados", out JsonElement prop) &&
                    prop.TryGetInt32(out int valor))
                {
                    return Math.Max(0, valor);
                }
            }
            catch (IOException)
            {
                // Archivo bloqueado momentáneamente mientras otro proceso escribe
            }
            catch (JsonException)
            {
                // JSON incompleto o en edición en ese instante
            }

            return _ultimoMinutosAcumulados;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
