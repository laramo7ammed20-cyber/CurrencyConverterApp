namespace CurrencyConverterApp.Models
{
   
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, decimal fromRate, decimal toRate);
    }
}
