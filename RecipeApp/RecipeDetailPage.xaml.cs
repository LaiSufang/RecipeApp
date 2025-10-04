
namespace RecipeApp;

public partial class RecipeDetailPage : ContentPage
{
	public RecipeDetailPage(Recipe item)
	{
		InitializeComponent();
		RecipeImage.Source = item.ImageName;
		RecipeTitle.Text = item.RecipeName;
        LbCategory.Text = item.Category;
        LbDescription.Text = item.Description;
		LbPrepTime.Text = item.PrepTime;
		LbIngredients.Text = item.Ingredients.Trim();
		LbInstructions.Text = item.Instructions.Trim();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
	}
}