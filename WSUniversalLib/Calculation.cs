using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (categoryId != 1 && categoryId != 2)
                return -1;

            if (supplierId != 1 && supplierId != 2)
                return -1;

            if (count <= 0 || price <= 0 || discount < 0 || discount > 100)
                return -1;

            float categoryCoefficient = 0;
            float supplierLoss = 0;

            if (categoryId == 1)
                categoryCoefficient = 2.3f;
            else if (categoryId == 2)
                categoryCoefficient = 4.5f;

            if (supplierId == 1)
                supplierLoss = 0.1f;
            else if (supplierId == 2)
                supplierLoss = 0.5f;

            float result = count * price * (1 - discount / 100) * categoryCoefficient;
            result = result / (1 - supplierLoss / 100);

            return (int)Math.Ceiling(result);
        }
    }
}
