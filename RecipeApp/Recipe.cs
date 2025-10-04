using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeApp
{
    public class Recipe
    {
        public string ImageName { get; set; }
        public string RecipeName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string PrepTime { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }
    }
}
