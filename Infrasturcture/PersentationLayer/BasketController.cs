using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Services.Abstractions;
using Shared.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PersentationLayer
{
    [ApiController]
    [Route("api/[controller]")]

    public class BasketController(IServicesManager servicesManager):ControllerBase
    {

        #region Get
        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(string id) 
        {
            var basket=await servicesManager.basketServices.GetBasketAsync(id);
            return Ok(basket);
        }
        #endregion

        #region Create /update
        [HttpPost]
        public async Task<ActionResult<BasketDto>> UpdateBasket(BasketDto basketDto) 
        {
            var basket = await servicesManager.basketServices.UpdateBasketdTO(basketDto);
            return Ok(basket);

            
        }





        #endregion

        #region Delete
        [HttpDelete("{id}")]        
        public async Task<ActionResult<BasketDto>> DeleteBasket(string id) 
        {
            await servicesManager.basketServices.DeleteBasketAsync(id); 
            return NoContent();
         

        }
        #endregion

    }
}
