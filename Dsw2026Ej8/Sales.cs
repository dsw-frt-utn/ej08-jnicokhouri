using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Sale
    {
        public decimal Amount { get; set; }

        // 'virtual' permite que las clases hijas lo cambien
        public virtual decimal CalculateTotal()
        {
            return Amount;
        }
    }

    public class RetailSale : Sale
    {
        // El minorista no tiene descuento
        public override decimal CalculateTotal()
        {
            return Amount;
        }
    }

    public class WholesaleSale : Sale
    {
        // El mayorista tiene 10% de descuento
        public override decimal CalculateTotal()
        {
            return Amount * 0.9m;
        }
    }
}
