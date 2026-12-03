using Microsoft.AspNetCore.Mvc;

namespace Web_Project.ViewComponents;

public sealed class NotificationsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
