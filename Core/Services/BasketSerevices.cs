using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Basket;
using Domain.Exceptions.BasketException;
using Services.Abstractions;
using Shared.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BasketSerevices(IBasketRepositry basketRepositry,IMapper Mapper) : IBasketServices
    {
        public async Task<bool> DeleteBasketAsync(string id)
          =>await basketRepositry.DeleteBasketAsync(id);

        public async Task<BasketDto?> GetBasketAsync(string id)
        {var basket=await basketRepositry.GetBasketAsync(id);
            return basket is null ? throw new BasketNotFoundException(id) : Mapper.Map<BasketDto>(basket);
        }

        public async Task<BasketDto?> UpdateBasketdTO(BasketDto basketDto)
        {

            var CustomerBasket = Mapper.Map<CustomerBasket>(basketDto);
            var UpdateBasket=await basketRepositry.UpdateBasketAsync(CustomerBasket);
            return UpdateBasket is null ? throw new Exception("We Can Not Update Basket") : Mapper.Map<BasketDto>(UpdateBasket);

          
        }
    }
}
