using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CurrencyConverterApp.Models;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Services
{
    public class ExchangeRateService
    {
        // استخدام SortedList لترتيب الأيام زمنياً بشكل تلقائي (متطلب صفحة 10)
        private SortedList<DateTime, ExchangeRateDay> _archive;

        public ExchangeRateService()
        {
            _archive = new SortedList<DateTime, ExchangeRateDay>();
        }

        // تحميل جميع الملفات الموجودة في مجلد Data عند تشغيل البرنامج
        public void LoadDefaultFiles()
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (Directory.Exists(dataFolder))
            {
                string[] files = Directory.GetFiles(dataFolder, "*.json");
                ImportFiles(files);
            }
        }

        // استيراد ملف أو مجموعة ملفات JSON والتحقق من صحتها
        public void ImportFiles(string[] filePaths)
        {
            foreach (string path in filePaths)
            {
                string jsonContent = File.ReadAllText(path);
                ExchangeRateDay dayData = JsonConvert.DeserializeObject<ExchangeRateDay>(jsonContent);

                ValidateDayData(dayData);

                // إضافة أو تحديث اليوم في الأرشيف
                _archive[dayData.Date.Date] = dayData;
            }
        }

        // التحقق من شروط صحة الملف المذكورة في صفحة 9
        private void ValidateDayData(ExchangeRateDay data)
        {
            if (data == null || data.Date == default(DateTime))
                throw new Exception("تنسيق التاريخ في الملف غير صحيح.");

            if (data.Rates == null || data.Rates.Count == 0)
                throw new Exception("الملف لا يحتوي على أسعار عملات.");

            if (!data.Rates.ContainsKey("USD") || data.Rates["USD"] != 1.0m)
                throw new Exception("يجب أن يحتوي الملف على عملة USD بسعر 1.0.");

            foreach (var rate in data.Rates)
            {
                if (rate.Value <= 0)
                    throw new Exception($"سعر العملة {rate.Key} يجب أن يكون موجباً.");
            }
        }

        // جلب جميع التواريخ المتاحة مرتبة
        public List<DateTime> GetAvailableDates()
        {
            return _archive.Keys.ToList();
        }

        // جلب بيانات يوم محدد
        public ExchangeRateDay GetRatesByDate(DateTime date)
        {
            if (_archive.ContainsKey(date.Date))
                return _archive[date.Date];
            return null;
        }

        // جلب أحدث يوم متوفر (لشاشة تحويل العملات)
        public ExchangeRateDay GetLatestDay()
        {
            if (_archive.Count == 0) return null;
            return _archive.Values.Last();
        }

        // جلب البيانات الواقعة بين تاريخين (لشاشة التحليل التاريخي)
        public List<ExchangeRateDay> GetRatesInRange(DateTime startDate, DateTime endDate)
        {
            return _archive.Values
                .Where(d => d.Date.Date >= startDate.Date && d.Date.Date <= endDate.Date)
                .ToList();
        }
    }
}
