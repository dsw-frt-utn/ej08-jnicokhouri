using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema5
    {
        public decimal ObtenerImporteFinal(Sale sale)
        {
            // Gracias al polimorfismo, si 'sale' es WholesaleSale, 
            // se ejecutará el método con el 10% de descuento automáticamente.
            return sale.CalculateTotal();
        }
    }
}
