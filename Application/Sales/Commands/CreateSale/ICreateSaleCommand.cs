using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sales.Commands.CreateSale

{
    public interface ICreateSaleCommand
    {
        public void Execute(CreateSaleModel model);
    }
}
