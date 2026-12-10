using Microsoft.AspNetCore.Mvc;

namespace Lab7.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View();
    }
}