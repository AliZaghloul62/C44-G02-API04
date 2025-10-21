using AutoMapper;
using Domain.Contracts;
using Services.Abstractions;

namespace Services
{
    public class servicesManager : IServicesManager
    {
        private readonly Lazy<IProductServices> _productService;
        private readonly Lazy<IBasketServices> _basketService;


        public servicesManager(IUintOfWork unitOfWork, IMapper mapper, IBasketRepositry basketRepositry)

        {
            _productService = new Lazy<IProductServices>(() => new ProductServices(unitOfWork, mapper));
            _basketService = new Lazy<IBasketServices>(() => new BasketSerevices(basketRepositry, mapper));

        }

        public IProductServices productServices => _productService.Value;

        public IBasketServices basketServices => _basketService.Value;
    }
}
