using Microsoft.AspNetCore.Mvc;

namespace TestMVCDemo.ViewComponents
{
    public class TestDemoViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var message = "Hello from ViewComponent in .NET 9!";
            return View("Default", message);
        }
    }
}
