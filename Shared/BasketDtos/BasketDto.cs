using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BasketDtos
{
    public record BasketDto
    {

        public string Id { get; init; }

        public IEnumerable<BasketItemDto> basketItems { get; init; }
        
    }
}
