using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class BaseEntity<TKey> //Generic type parameter for the primary key type
       
    {
        public TKey Id { get; set; }
    }
}
