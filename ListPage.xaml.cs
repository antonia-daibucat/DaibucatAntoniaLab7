using DaibucatAntoniaLab7.Models;
namespace DaibucatAntoniaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
        this.BindingContext)
        {
            BindingContext = new Product()
        });
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    /* async void OnDeleteItemButtonClicked(object sender, EventArgs e)
     {
         var product = listView.SelectedItem as Product;
         await App.Database.DeleteProductAsync(product);
         listView.ItemsSource = await App.Database.GetProductsAsync();
     }*/
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button == null) return;

        var productToDelete = button.CommandParameter as Product;
        var shopList = (ShopList)this.BindingContext;

        if (productToDelete != null && shopList != null && shopList.ID != 0)
        {
            // g?sim obiectul ListProduct
            var listProductToDelete = await App.Database.FindListProductByIDsAsync(shopList.ID, productToDelete.ID);

            if (listProductToDelete != null)
            {
                // ?tergem doar din lista curenta
                await App.Database.DeleteListProductAsync(listProductToDelete);
                listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
            }
        }
    }


}
