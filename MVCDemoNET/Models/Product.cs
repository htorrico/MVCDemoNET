using System.ComponentModel.DataAnnotations;

namespace MVCDemoNET.Models
{
    public class Product
    {
        
        public int ProductId { get; set; }
        public string Name { get; set; }        
        public decimal Price { get; set; }

        public bool Active { get; set; }
        //Llave foránea
        public Category Category { get; set; }
        public int CategoryId { get; set; }


    }
}
