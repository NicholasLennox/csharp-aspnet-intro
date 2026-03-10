using System;

namespace MyAPI.Models
{
    /* 
    We place Product in a models folder, because it represents the domain. 
    Later, we will place DbContext in a Data folder, because it represents how the models are stored.
    In short:
    Models = what our system talks about
    Data   = how those things are stored
    */
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
