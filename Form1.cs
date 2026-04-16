using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;  // Добавлено для InvariantCulture

namespace AirportApp
{
    public partial class Form1 : Form
    {
        private List<Passenger> passengers = new List<Passenger>();

        public Form1()
        {
            InitializeComponent();

            // Подписка на события
            btnOpenFile.Click += BtnOpenFile_Click;
            btnAnalyze.Click += BtnAnalyze_Click;

            // Генерация тестового файла при первом запуске
            GenerateSampleFile();
        }

        private void GenerateSampleFile()
        {
            string filePath = "sample.txt";
            if (!File.Exists(filePath))
            {
                // Используем запятую для decimal в русской локали
                var sampleData = new List<string>
                {
                    "Иванов И.И.,2,25,5,A123,15/10/2023,14:30,2,5,Москва",
                    "Петров П.П.,1,10,0,B456,16/10/2023,09:00,1,0,Санкт-Петербург",
                    "Сидорова С.С.,3,35,0,A123,15/10/2023,14:30,2,5,Москва",
                    "Кузнецов К.К.,1,5,0,C789,17/10/2023,18:45,3,0,Екатеринбург",
                    "Васильева В.В.,2,30,0,B456,16/10/2023,09:00,1,0,Санкт-Петербург"
                };
                File.WriteAllLines(filePath, sampleData, Encoding.UTF8);  // UTF8 для русских символов
            }
        }

        private void LoadDataFromFile(string filePath)
        {
            passengers.Clear();
            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath, Encoding.UTF8);  // UTF8 для русских имён
                int loadedCount = 0;
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;  // Пропустить пустые строки

                    var parts = line.Split(',');
                    if (parts.Length == 8)
                    {
                        try
                        {
                            string name = parts[0].Trim();
                            int baggageCount = int.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                            double totalWeight = double.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                            string flightNumber = parts[3].Trim();
                            DateTime departureDate = DateTime.ParseExact(parts[4].Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            TimeSpan departureTime = TimeSpan.ParseExact(parts[5].Trim(), @"hh\:mm", CultureInfo.InvariantCulture);  // Явный ParseExact для времени
                            double flightHours = double.Parse(parts[6].Trim(), CultureInfo.InvariantCulture);
                            string destination = parts[7].Trim();

                            passengers.Add(new Passenger(name, baggageCount, totalWeight, flightNumber, departureDate, departureTime, flightHours, destination));
                            loadedCount++;
                        }
                        catch (Exception ex)
                        {
                            // Для отладки: покажем, какая строка не спарсилась (можно убрать в релизе)
                            MessageBox.Show($"Ошибка парсинга строки: '{line}'\nДетали: {ex.Message}\nПроверьте формат файла.", "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        // Если частей не 8, покажем предупреждение (для отладки)
                        if (!string.IsNullOrWhiteSpace(line))
                            MessageBox.Show($"Неверный формат строки (ожидается 8 частей): '{line}'", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                MessageBox.Show($"Загружено {loadedCount} пассажиров из файла '{Path.GetFileName(filePath)}'.");
            }
            else
            {
                MessageBox.Show("Файл не найден.");
            }
        }

        private void BtnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt",
                Title = "Выберите файл со списком пассажиров",
                InitialDirectory = Application.StartupPath  // Указываем начальную директорию (где sample.txt)
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadDataFromFile(openFileDialog.FileName);
            }
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            // Проверка на загруженные данные
            if (passengers.Count == 0)
            {
                MessageBox.Show("Загрузите данные сначала. Убедитесь, что файл выбран и имеет правильный формат.");
                return;
            }

            try
            {
                double n = double.Parse(txtWeight.Text, CultureInfo.InvariantCulture);  // Также invariant для ввода
                if (n < 0) throw new Exception("Вес должен быть неотрицательным");

                // Фильтрация пассажиров с весом багажа > N
                var filteredPassengers = passengers.Where(p => p.TotalWeight > n).ToList();
                lstResults.Items.Clear();
                foreach (var passenger in filteredPassengers)
                {
                    // Вычисление времени прибытия
                    DateTime departure = passenger.DepartureDate.Date.Add(passenger.DepartureTime);  // .Date для чистой даты
                    DateTime arrival = departure.AddHours(passenger.FlightHours);
                    string arrivalString = arrival.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

                    lstResults.Items.Add($"{passenger.Name}; {passenger.FlightNumber}; {passenger.Destination}; {arrivalString}");
                }

                if (filteredPassengers.Count == 0)
                {
                    lstResults.Items.Add("Нет пассажиров с багажом весом более " + n + " кг.");
                }
                else
                {
                    int count = filteredPassengers.Count;
                    string declinedWords = WordDecliner.Decline(count, WordDecliner.words_a);  // Например, "страниц"

                    lstResults.Items.Add($"Найдено {filteredPassengers.Count} {declinedWords}.");
                    

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка анализа: " + ex.Message + "\nПроверьте ввод веса (используйте точку для десятичных, например 20.5).");
            }
        }

        [Serializable]
        public class Passenger
        {
            public string Name { get; set; }
            public int BaggageCount { get; set; }
            public double TotalWeight { get; set; }
            public string FlightNumber { get; set; }
            public DateTime DepartureDate { get; set; }
            public TimeSpan DepartureTime { get; set; }
            public double FlightHours { get; set; }
            public string Destination { get; set; }

            public Passenger(string name, int baggageCount, double totalWeight, string flightNumber, DateTime departureDate, TimeSpan departureTime, double flightHours, string destination)
            {
                Name = name;
                BaggageCount = baggageCount;
                TotalWeight = totalWeight;
                FlightNumber = flightNumber;
                DepartureDate = departureDate;
                DepartureTime = departureTime;
                FlightHours = flightHours;
                Destination = destination;
            }

            public override string ToString()
            {
                return $"{Name}; {BaggageCount}; {TotalWeight}; {FlightNumber}; {DepartureDate:dd/MM/yyyy}; {DepartureTime:hh\\:mm}; {FlightHours}; {Destination}";
            }
        }
    }
}
