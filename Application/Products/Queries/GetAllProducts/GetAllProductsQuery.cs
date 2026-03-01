using System.Collections.Generic;
using System.Linq;
using Application.Products.Dto;
using Application.Interfaces.Repositories;

namespace Application.Products.Queries.GetAllProducts
{
    public class GetAllProductsQuery : IGetAllProductsQuery
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsQuery(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IEnumerable<ProductDto> Execute()
        {
            return _productRepository.GetAll().Select(p => new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price });
        }
    }
}
