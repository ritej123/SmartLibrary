using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioApp.Controllers
{
    [Authorize(Roles = "Lecteur")]
    public class LecteurController : Controller
    {
        public IActionResult Index() => View();
    }
}
