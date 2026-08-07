using Microsoft.AspNetCore.Mvc;

namespace RealEstate_Dapper_UI.ViewComponents.Layout
{
    public class _DefaultPageHeaderComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke(string pageTitle, string breadcrumbActive)
        {
            ViewBag.PageTitle = pageTitle;
            ViewBag.BreadcrumbActive = breadcrumbActive;
            return View();
        }
    }
}
