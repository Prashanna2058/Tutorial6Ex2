using System.Web.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class CampusController : Controller
    {
        // GET: /Campus/Overview
        public string Overview()
        {
            return "Our campus offers modern labs, libraries, student hubs, and support services.";
        }

        // GET: /Campus/Locations
        public string Locations()
        {
            return "Location of this Campus is Sydney, Australia.";
        }
    }
}
