using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // يطبق الواجهة ICurrencyConverter (تطبيق لمبدأ تعدد الأشكال Polymorphism)
    public class CurrencyConverterService : ICurrencyConverter
    {
        public decimal Convert(decimal amount, decimal fromRate, decimal toRate)
        {
            // التحقق من صحة المدخلات (عدم السماح بمبلغ سالب أو سعر صفر)
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");

            if (fromRate <= 0 || toRate <= 0)
                throw new ArgumentException("أسعار الصرف يجب أن تكون أكبر من صفر.");

            // المعادلة المطلوبة في صفحة 5: المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)
            return amount * (toRate / fromRate);
        }
    }
}
