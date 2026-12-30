using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverterApp.Services
{
    public class FavoritesService
    {
        // تخزين أزواج العملات في الذاكرة فقط باستخدام List و Tuple (متطلب صفحة 10)
        private List<Tuple<string, string>> _favorites;

        public FavoritesService()
        {
            _favorites = new List<Tuple<string, string>>();
        }

        // إضافة زوج جديد مع منع التكرار (متطلب صفحة 5 و 7)
        public bool AddFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrEmpty(fromCurrency) || string.IsNullOrEmpty(toCurrency))
                return false;

            // التحقق إذا كان الزوج موجوداً مسبقاً
            bool exists = _favorites.Any(f => f.Item1 == fromCurrency && f.Item2 == toCurrency);
            if (exists)
                return false;

            _favorites.Add(new Tuple<string, string>(fromCurrency, toCurrency));
            return true;
        }

        // حذف زوج محدد
        public void RemoveFavorite(string fromCurrency, string toCurrency)
        {
            var item = _favorites.FirstOrDefault(f => f.Item1 == fromCurrency && f.Item2 == toCurrency);
            if (item != null)
            {
                _favorites.Remove(item);
            }
        }

        // جلب جميع الأزواج المفضلة
        public List<Tuple<string, string>> GetAll()
        {
            return _favorites.ToList();
        }

        // مسح المفضلة بالكامل (يُستدعى عند تسجيل الخروج - متطلب صفحة 3)
        public void Clear()
        {
            _favorites.Clear();
        }
    }
}
