using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeApp
{
    public class RecipeGroup: List<Recipe>
    {
        public string GroupName { get; set; }

        public RecipeGroup(string name, List<Recipe> recipes) : base(recipes)
        {
            GroupName = name;
        }
    }
}
