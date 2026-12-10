using Lab7.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab7.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly List<MenuItem> _menuItems = new()
        {
            new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
            new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
            new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
        };

        public IViewComponentResult Invoke()
        {
            var controller = ViewContext.RouteData.Values["controller"];
            var area = ViewContext.RouteData.Values["area"];

            foreach (var item in _menuItems)
            {
                var matchController = !item.IsPage && (controller?.Equals(item.Controller) ?? false);
                var matchArea = item.IsPage && (area?.Equals(item.Area) ?? false);
                if (matchController || matchArea)
                    item.Active = "active";
            }
            return View(_menuItems);
        }
    }
}