using System.Collections.Generic;
using Application.Products.Dto;

namespace Application.Products.Queries.GetAllProducts
{
    public interface IGetAllProductsQuery
    {
        IEnumerable<ProductDto> Execute();
    }
}
