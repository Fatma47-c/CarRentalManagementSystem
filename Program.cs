using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace FinalProject
{
    class Car
    {
        public string Plate { get; set; }
        public string BrandModel { get; set; }
        public double DailyPrice { get; set; }
        public double HourlyPrice { get; set; }
        public string Category { get; set; }


        public Car(string plate, string brandModel, double dailyPrice, double hourlyPrice, string category)
        {
            Plate = plate;
            BrandModel = brandModel;
            DailyPrice = dailyPrice;
            HourlyPrice = hourlyPrice;
            Category = category;
        }
    }
    class Reservation
    {
        public int ReservationId { get; set; }
        public string CustomerName { get; set; }
        public string Plate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalPrice { get; set; }
        public bool IsCancelled { get; set; }


        public Reservation(int id, string customerName, string plate, DateTime start, DateTime end, double totalPrice)
        {
            ReservationId = id;
            CustomerName = customerName;
            Plate = plate;
            StartDate = start;
            EndDate = end;
            TotalPrice = totalPrice;
            IsCancelled = false;
        }
    }
    class DataStore
    {
        public List<Car> Cars { get; set; } = new List<Car>();
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }

    class RentalService
    {
        private List<Car> cars = new List<Car>();
        private List<Reservation> reservations = new List<Reservation>();
        private int nextReservationId = 1;
        public void AddCar(string plate, string brandModel, double dailyPrice, double hourlyPrice, string category)
        {
            if (cars.Any(c => c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Bu plakaya sahip bir araç zaten var.");
                return;
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                category = "Standard";
            }

            cars.Add(new Car(plate, brandModel, dailyPrice, hourlyPrice, category));
            Console.WriteLine("Araç eklendi.");
        }
        public void AddCarSilent(string plate, string brandModel, double dailyPrice, double hourlyPrice, string category)
        {
            if (!cars.Any(c => c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase)))
            {
                cars.Add(new Car(plate, brandModel, dailyPrice, hourlyPrice, category));
            }
        }
        public void EnsureDefaultCarsLoaded()
        {
            if (cars.Count == 0)
            {
                AddCarSilent("34EKN312", "Renault Clio", 900, 80, "Economy");
                AddCarSilent("16RST189", "Fiat Egea", 1000, 90, "Standard");
                AddCarSilent("47LGT456", "Hyundai i20", 850, 75, "Economy");
                AddCarSilent("34LAM650", "Lamborghini Huracán EVO", 18500, 1150, "Luxury");
                AddCarSilent("06ELT732", "BMW M5 Competition", 13000, 800, "Premium");
                AddCarSilent("35VIP010", "Audi RS7 Sportback", 13500, 820, "Premium");
                AddCarSilent("27DSR428", "Dacia Duster", 1300, 100, "SUV");
                AddCarSilent("65PRX580", "BMW 3.20", 2000, 150, "Premium");
                AddCarSilent("35SML447", "Toyota Yaris", 880, 70, "Economy");
                AddCarSilent("35VIP008", "Porsche 911 Carrera", 15000, 900, "Luxury");
                AddCarSilent("07MTR664", "Audi A3", 1800, 140, "Premium");
                AddCarSilent("34KRM672", "Honda Civic", 1200, 100, "Standard");
                AddCarSilent("01QSH389", "Nissan Qashqai", 1450, 110, "SUV");
            }
        }

        public void GetAllCars()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("Kayıtlı araç yok.");
                return;
            }

            Console.WriteLine(
                $"{"PLAKA",-12} | {"MODEL",-25} | {"GüNLüK",10} | {"SAATLiK",10} | {"KATEGORi",-10}");
            Console.WriteLine(new string('-', 85));

            foreach (var car in cars)
            {
                Console.ForegroundColor = GetColorForCategory(car.Category);

                Console.WriteLine(
                    $"{car.Plate,-12} | " +
                    $"{car.BrandModel,-25} | " +
                    $"{car.DailyPrice,10:F2} | " +
                    $"{car.HourlyPrice,10:F2} | " +
                    $"{car.Category,-10}");

                Console.ResetColor();
            }
        }

        public ConsoleColor GetColorForCategory(string category)
        {
            switch (category.ToLower())
            {
                case "economy": return ConsoleColor.Green;
                case "standard": return ConsoleColor.Gray;
                case "premium": return ConsoleColor.Cyan;
                case "luxury": return ConsoleColor.Yellow;
                case "suv": return ConsoleColor.Magenta;
                default: return ConsoleColor.White;
            }
        }
        public Car? GetCarByPlate(string plate)
        {
            return cars.FirstOrDefault(c =>
                c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
        }
        public void GetAllReservations()
        {
            if (reservations.Count == 0)
            {
                Console.WriteLine("Herhangi bir rezervasyon yok.");
                return;
            }

            Console.WriteLine(
                $"{"ID",-5} |  {"PLAKA",-10} | {"MUSTERI",-20} | {"BASLANGIC",-17} | {"BITIS",-17} | {"UCRET",10} | DURUM");
            Console.WriteLine(new string('-', 105));

            foreach (var r in reservations)
            {
                var car = GetCarByPlate(r.Plate);
                string category = car?.Category ?? "";
                Console.ForegroundColor = GetColorForCategory(category);

                string status = r.IsCancelled ? "Iptal" : "Aktif";

                Console.WriteLine(
                    $"{r.ReservationId,-5} {r.Plate,-10} | " +
                    $"{r.CustomerName,-20} | " +
                    $"{r.StartDate:dd.MM.yyyy HH:mm,-17} | " +
                    $"{r.EndDate:dd.MM.yyyy HH:mm,-17} | " +
                    $"{r.TotalPrice,10:F2} | {status}");

                Console.ResetColor();
            }
        }
        public void SaveDataToJson(string filePath)
        {
            try
            {
                var store = new DataStore
                {
                    Cars = cars,
                    Reservations = reservations
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(store, options);
                File.WriteAllText(filePath, json);
                Console.WriteLine("Veriler JSON dosyasına kaydedildi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Veriler kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        public void LoadDataFromJson(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Belirtilen JSON dosyası bulunamadı.");
                    return;
                }

                string json = File.ReadAllText(filePath);
                var store = JsonSerializer.Deserialize<DataStore>(json);

                if (store != null)
                {
                    cars = store.Cars ?? new List<Car>();
                    reservations = store.Reservations ?? new List<Reservation>();

                    if (reservations.Count > 0)
                    {
                        nextReservationId = reservations.Max(r => r.ReservationId) + 1;
                    }
                    else
                    {
                        nextReservationId = 1;
                    }

                    Console.WriteLine("Veriler JSON dosyasından yüklendi.");
                }
                else
                {
                    Console.WriteLine("JSON verisi okunamadı.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
        private double GetCategoryMultiplier(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return 1.0;

            string c = category.Trim().ToLowerInvariant();

            if (c == "economy")
                return 0.95;
            if (c == "suv")
                return 1.07;
            if (c == "premium")
                return 1.10;

            return 1.0;
        }
        public List<string> GetAvailableCars(DateTime start, DateTime end)
        {
            List<string> available = new List<string>();

            foreach (var car in cars)
            {
                if (IsCarAvailable(car.Plate, start, end))
                {
                    available.Add($"{car.Plate} - {car.BrandModel} ({car.Category})");
                }
            }

            return available;
        }

        public bool IsCarAvailable(string plate, DateTime start, DateTime end)
        {
            if (start >= end)
                return false;

            foreach (var r in reservations)
            {
                if (r.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase) && !r.IsCancelled)
                {
                    if (start < r.EndDate && end > r.StartDate)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public double GetCarDailyPrice(string plate)
        {
            var car = cars.FirstOrDefault(c => c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));

            if (car == null)
                return 0;

            return car.DailyPrice;
        }
        private double GetCarHourlyPrice(string plate)
        {
            var car = cars.FirstOrDefault(c => c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));

            if (car == null)
                return 0;

            return car.HourlyPrice;
        }
        public void AddReservation(string customer, string plate, DateTime start, DateTime end)
        {
            AddReservationDetailed(customer, plate, start, end, false);
        }

        public void AddReservationDetailed(string customer, string plate, DateTime start, DateTime end, bool hourly)
        {
            if (start >= end)
            {
                Console.WriteLine("Hatalı tarih aralığı.");
                return;
            }

            var car = cars.FirstOrDefault(c => c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (car == null)
            {
                Console.WriteLine("Bu plakaya sahip araç bulunamadı.");
                return;
            }

            if (!IsCarAvailable(plate, start, end))
            {
                Console.WriteLine("Araç bu tarihler arasında müsait değil.");
                return;
            }

            double price = CalculateReservationPrice(plate, start, end, hourly);
            if (price <= 0)
            {
                Console.WriteLine("Ücret hesaplanamadı.");
                return;
            }
            var reservation = new Reservation(nextReservationId, customer, plate, start, end, price);
            nextReservationId++;
            reservations.Add(reservation);

            Console.WriteLine("Rezervasyon eklendi.");
            Console.WriteLine($"ID: {reservation.ReservationId} | Müşteri: {customer} | Plaka: {plate} | Ücret: {price} TL");
        }

        public double CalculateReservationPrice(string plate, DateTime start, DateTime end)
        {
            return CalculateReservationPrice(plate, start, end, false); 
        }

        public double CalculateReservationPrice(string plate, DateTime start, DateTime end, bool isHourly)
        {
            var car = cars.FirstOrDefault(c => c.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (car == null)
                return 0;

            if (start >= end)
                return 0;

            TimeSpan diff = end - start;
            double basePrice;
            double units;

            if (isHourly)
            {
                basePrice = GetCarHourlyPrice(plate);
                if (basePrice <= 0)
                    return 0;

                units = Math.Ceiling(diff.TotalHours);
            }
            else
            {
                basePrice = GetCarDailyPrice(plate);
                if (basePrice <= 0)
                    return 0;

                units = Math.Ceiling(diff.TotalDays);
            }

            if (units <= 0)
                return 0;

            double multiplier = GetCategoryMultiplier(car.Category);
            return units * basePrice * multiplier;
        }

        public void CancelReservationByPlate(string plate)
        {
            bool found = false;

            foreach (var r in reservations)
            {
                if (r.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase) && !r.IsCancelled)
                {
                    r.IsCancelled = true;
                    found = true;
                }
            }

            if (found)
            {
                Console.WriteLine("Bu plakaya ait tüm aktif rezervasyonlar iptal edildi.");
            }
            else
            {
                Console.WriteLine("Bu plakaya ait aktif rezervasyon bulunamadı.");
            }
        }
        public void CancelReservationById(int reservationId)
        {
            var r = reservations.FirstOrDefault(x => x.ReservationId == reservationId && !x.IsCancelled);
            if (r == null)
            {
                Console.WriteLine("Bu ID'ye ait aktif rezervasyon bulunamadı.");
                return;
            }

            r.IsCancelled = true;
            Console.WriteLine("Rezervasyon iptal edildi.");
        }
        public double GetTotalIncome()
        {
            return reservations
                .Where(r => !r.IsCancelled)
                .Sum(r => r.TotalPrice);
        }

        public List<string> GetCustomerReservations(string customer)
        {
            List<string> result = new List<string>();

            var list = reservations
                .Where(r => r.CustomerName.Equals(customer, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.StartDate);

            foreach (var r in list)
            {
                string status = r.IsCancelled ? "İptal" : "Aktif";
                string text =
                    $"ID: {r.ReservationId} | Plaka: {r.Plate} | Başlangıç: {r.StartDate:dd.MM.yyyy HH:mm} | " +
                    $"Bitiş: {r.EndDate:dd.MM.yyyy HH:mm} | Ücret: {r.TotalPrice:F2} TL | Durum: {status}";
                result.Add(text);
            }

            return result;
        }

        public string GetMostRentedCar()
        {
            var active = reservations
                .Where(r => !r.IsCancelled)
                .ToList();

            if (active.Count == 0)
                return "Henüz aktif rezervasyon yok.";

            var group = active
                .GroupBy(r => r.Plate)
                .Select(g => new { Plate = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .First();

            return group.Plate;
        }
        public List<Reservation> SearchReservationByCustomer(string name)
        {
            return reservations
                .Where(r => r.CustomerName.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public List<Reservation> SearchReservationByPlate(string plate)
        {
            return reservations
                .Where(r => r.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Reservation> SearchReservationByDateRange(DateTime start, DateTime end)
        {
            return reservations
                .Where(r => !r.IsCancelled && start < r.EndDate && end > r.StartDate)
                .ToList();
        }
        public void ExportTotalIncome(string filePath)
        {
            try
            {
                double income = GetTotalIncome();
                string text = $"Toplam gelir: {income} TL{Environment.NewLine}Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}";
                File.WriteAllText(filePath, text);
                Console.WriteLine("Toplam gelir raporu dosyaya yazdırıldı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Rapor yazılırken hata oluştu: " + ex.Message);
            }
        }

        public void ExportCustomerReservations(string customer, string filePath)
        {
            try
            {
                var list = GetCustomerReservations(customer);
                if (list.Count == 0)
                {
                    File.WriteAllText(filePath, "Bu müşteriye ait rezervasyon bulunamadı.");
                }
                else
                {
                    File.WriteAllLines(filePath, list);
                }

                Console.WriteLine("Müşteri rezervasyon raporu dosyaya yazdırıldı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Rapor yazılırken hata oluştu: " + ex.Message);
            }
        }

        public void ExportMostRentedCar(string filePath)
        {
            try
            {
                string plate = GetMostRentedCar();
                File.WriteAllText(filePath, "En çok kiralanan araç: " + plate);
                Console.WriteLine("En çok kiralanan araç raporu dosyaya yazdırıldı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Rapor yazılırken hata oluştu: " + ex.Message);
            }
        }
    }
    class Program
    {
        static void WriteMenuOption(string key, string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"{key}. {text}");
            Console.ResetColor();
        }
        static void Main(string[] args)
        {
            RentalService service = new RentalService();
            string jsonPath = "rental_data.json";

            if (File.Exists(jsonPath))
            {
                service.LoadDataFromJson(jsonPath);
            }

            service.EnsureDefaultCarsLoaded();

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== CAR RENTAL SYSTEM =====");
                Console.ResetColor();

                WriteMenuOption("1", "Araç ekle", ConsoleColor.Green);
                WriteMenuOption("2", "Araçları listele", ConsoleColor.Green);
                WriteMenuOption("3", "Müsait araçları listele", ConsoleColor.Yellow);
                WriteMenuOption("4", "Rezervasyon ekle", ConsoleColor.Yellow);
                WriteMenuOption("5", "Rezervasyon iptal et (plaka)", ConsoleColor.Red);
                WriteMenuOption("6", "Rezervasyon iptal et (ID)", ConsoleColor.Red);
                WriteMenuOption("7", "Toplam geliri göster", ConsoleColor.Magenta);
                WriteMenuOption("8", "Müşteri rezervasyonlarını göster", ConsoleColor.Blue);
                WriteMenuOption("9", "En çok kiralanan aracı göster", ConsoleColor.Blue);
                WriteMenuOption("10", "Tüm rezervasyonları listele", ConsoleColor.DarkYellow);
                WriteMenuOption("11", "Rezervasyon arama", ConsoleColor.DarkCyan);
                WriteMenuOption("12", "Verileri JSON'a kaydet", ConsoleColor.DarkGreen);
                WriteMenuOption("13", "Verileri JSON'dan yükle", ConsoleColor.DarkGreen);
                WriteMenuOption("14", "Raporları dışarı aktar", ConsoleColor.DarkMagenta);
                WriteMenuOption("0", "Çıkış", ConsoleColor.DarkRed);

                Console.Write("\nSeçiminiz:");
                string input = Console.ReadLine()!;

                Console.WriteLine();

                switch (input)
                {
                    case "1": MenuAddCar(service); break;
                    case "2": service.GetAllCars(); break;
                    case "3": MenuListAvailableCars(service); break;
                    case "4": MenuAddReservation(service); break;
                    case "5": MenuCancelReservationByPlate(service); break;
                    case "6": MenuCancelReservationById(service); break;
                    case "7": Console.WriteLine($"Toplam gelir: {service.GetTotalIncome()} TL"); break;
                    case "8": MenuShowCustomerReservations(service); break;
                    case "9": Console.WriteLine("En çok kiralanan araç: " + service.GetMostRentedCar()); break;
                    case "10": service.GetAllReservations(); break;
                    case "11": MenuSearchReservations(service); break;
                    case "12": service.SaveDataToJson(jsonPath); break;
                    case "13":
                        service.LoadDataFromJson(jsonPath);
                        service.EnsureDefaultCarsLoaded();
                        break;
                    case "14": MenuExportReports(service); break;
                    case "0":
                        Console.WriteLine("Çıkış yapılıyor...");
                        return;
                }

                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
        }

        static void MenuAddCar(RentalService service)
            {
                Console.Write("Plaka: ");
                string plate = Console.ReadLine()!;

                Console.Write("Marka/Model: ");
                string brandModel = Console.ReadLine()!;

                Console.Write("Günlük fiyat: ");
                if (!double.TryParse(Console.ReadLine(), out double dailyPrice) || dailyPrice <= 0)
                {
                    Console.WriteLine("Geçersiz günlük fiyat.");
                    return;
                }

                Console.Write("Saatlik fiyat: ");
                if (!double.TryParse(Console.ReadLine(), out double hourlyPrice) || hourlyPrice <= 0)
                {
                    Console.WriteLine("Geçersiz saatlik fiyat.");
                    return;
                }

                Console.Write("Kategori (Economy / SUV / Premium / Standard/ Luxury): ");
                string category = Console.ReadLine() ?? "";

                service.AddCar(plate, brandModel, dailyPrice, hourlyPrice, category);
            }

            static void MenuListAvailableCars(RentalService service)
            {
                if (!ReadDateTimeRange(out DateTime bas, out DateTime bit))
                    return;

                List<string> available = service.GetAvailableCars(bas, bit);

                if (available.Count == 0)
                {
                    Console.WriteLine("Bu tarihler arasında müsait araç yok.");
                    return;
                }

                Console.WriteLine(
                    $"{"PLAKA",-12} | {"MODEL",-25} | {"GÜNLÜK",10} | {"SAATLİK",10} | {"KATEGORİ",-10}");
                Console.WriteLine(new string('-', 85));

                foreach (var item in available)
                {
                    string plate = item.Split('-')[0].Trim();
                    var car = service.GetCarByPlate(plate);

                    if (car == null) continue;

                    Console.ForegroundColor = service.GetColorForCategory(car.Category);

                    Console.WriteLine(
                        $"{car.Plate,-12} | " +
                        $"{car.BrandModel,-25} | " +
                        $"{car.DailyPrice,10:F2} | " +
                        $"{car.HourlyPrice,10:F2} | " +
                        $"{car.Category,-10}");

                    Console.ResetColor();
                }
            }
            static void MenuAddReservation(RentalService service)
            {

            Console.WriteLine("\n--- Araç Listesi ---");
            service.GetAllCars();
            Console.WriteLine();

            Console.Write("Müşteri adı: ");
                string customer = Console.ReadLine()!;

                Console.Write("Araç plakası: ");
                string plate = Console.ReadLine()!;

                if (!ReadDateTimeRange(out DateTime start, out DateTime end))
                    return;

                Console.Write("Saatlik mi? (E/H): ");
                string choice = Console.ReadLine()!;
                bool hourly = (choice != null && (choice.Equals("E", StringComparison.OrdinalIgnoreCase) ||
                                                  choice.Equals("EVET", StringComparison.OrdinalIgnoreCase)));

                service.AddReservationDetailed(customer, plate, start,end, hourly);
            }

            static void MenuCancelReservationByPlate(RentalService service)
            {
                Console.Write("İptal etmek istediğiniz aracın plakası: ");
                string plate = Console.ReadLine()!;

                service.CancelReservationByPlate(plate);
            }
            static void MenuCancelReservationById(RentalService service)
            {
                Console.Write("İptal etmek istediğiniz rezervasyon ID: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Geçersiz ID.");
                    return;
                }

                service.CancelReservationById(id);
            }

            static void MenuShowCustomerReservations(RentalService service)
            {
                Console.Write("Müşteri adı: ");
                string customer = Console.ReadLine()!;

                var list = service.GetCustomerReservations(customer);
                if (list.Count == 0)
                {
                    Console.WriteLine("Bu müşteriye ait rezervasyon bulunamadı.");
                    return;
                }

                Console.WriteLine("Rezervasyonlar:");
                foreach (var item in list)
                {
                    Console.WriteLine(item);
                }
            }

            static void MenuSearchReservations(RentalService service)
            {
                Console.WriteLine("1 - Müşteriye göre ara");
                Console.WriteLine("2 - Plakaya göre ara");
                Console.WriteLine("3 - Tarih aralığına göre ara");
                Console.Write("Seçiminiz: ");
                string input = Console.ReadLine()!;

                List<Reservation> result = new List<Reservation>();

                switch (input)
                {
                    case "1":
                        Console.Write("Müşteri adı: ");
                        string name = Console.ReadLine()!;
                        result = service.SearchReservationByCustomer(name);
                        break;
                    case "2":
                        Console.Write("Plaka: ");
                        string plate = Console.ReadLine()!;
                        result = service.SearchReservationByPlate(plate);
                        break;
                    case "3":
                        if (!ReadDateTimeRange(out DateTime start, out DateTime end))
                            return;
                        result = service.SearchReservationByDateRange(start,end);
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        return;
                }

                if (result.Count == 0)
                {
                    Console.WriteLine("Kriterlere uygun rezervasyon bulunamadı.");
                    return;
                }

                Console.WriteLine("Bulunan rezervasyonlar:");
                foreach (var r in result)
                {
                    string status = r.IsCancelled ? "İptal" : "Aktif";
                    Console.WriteLine(
                        $"ID: {r.ReservationId} | Müşteri: {r.CustomerName} | Plaka: {r.Plate} | " +
                        $"Başlangıç: {r.StartDate:dd.MM.yyyy HH:mm} | Bitiş: {r.EndDate:dd.MM.yyyy HH:mm} | " +
                        $"Ücret: {r.TotalPrice} TL | Durum: {status}");
                }
            }

            static void MenuExportReports(RentalService service)
            {
                Console.WriteLine("1 - Toplam gelir raporu (TXT)");
                Console.WriteLine("2 - Müşteri rezervasyon raporu (TXT)");
                Console.WriteLine("3 - En çok kiralanan araç raporu (TXT)");
                Console.Write("Seçiminiz: ");
                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        Console.Write("Dosya adı (örneğin: gelir.txt): ");
                        service.ExportTotalIncome(Console.ReadLine()!);
                        break;
                    case "2":
                        Console.Write("Müşteri adı: ");
                        string customer = Console.ReadLine()!;
                        Console.Write("Dosya adı (örneğin: musteriraporu.txt): ");
                        string path = Console.ReadLine()!;
                        service.ExportCustomerReservations(customer, path);
                        break;
                    case "3":
                        Console.Write("Dosya adı (örneğin: en_cok_kiralanan.txt): ");
                        service.ExportMostRentedCar(Console.ReadLine()!);
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            static bool ReadDateTimeRange(out DateTime finish, out DateTime end)
            {
                finish = DateTime.MinValue;
                end = DateTime.MinValue;

                Console.Write("Başlangıç tarihi (gg.AA.yyyy SS:dd) örn: 05.12.2025 10:00 : ");
                string startStr = Console.ReadLine()!;

                Console.Write("Bitiş tarihi (gg.AA.yyyy SS:dd) örn: 07.12.2025 18:30 : ");
                string endStr = Console.ReadLine()!;

                if (!DateTime.TryParseExact(startStr, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out finish))
                {
                    Console.WriteLine("Geçersiz başlangıç tarihi.");
                    return false;
                }

                if (!DateTime.TryParseExact(endStr, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out end))
                {
                    Console.WriteLine("Geçersiz bitiş tarihi.");
                    return false;
                }

                if (finish >= end)
                {
                    Console.WriteLine("Başlangıç tarihi, bitiş tarihinden önce olmalı.");
                    return false;
                }
                return true;
            }
        }
    }