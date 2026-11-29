using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Entities.Common
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; } = default!;
    }
}
