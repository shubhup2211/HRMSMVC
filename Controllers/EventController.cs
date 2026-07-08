using HRMSMVC.Data;
using HRMSMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRMSMVC.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext db;
        public EventController(ApplicationDbContext db) 
        { 
            this.db = db;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddEvent()
        {
            EventTypeCombine ev = new EventTypeCombine();

            ev.EventTypeList = db.EventTypes.ToList();
            ev.EventTypes = new EventType();

            ViewBag.Success = TempData["Success"];
            ViewBag.Delete = TempData["DeleteMsg"];
            ViewBag.DelError = TempData["DeleteError"];

            return View(ev);
        }

        [HttpPost]
        public IActionResult AddEvent(EventTypeCombine ec)
        {
            if (ModelState.IsValid) {

                db.EventTypes.Add(ec.EventTypes);
                db.SaveChanges();

                TempData["Success"] = "Event Added Successfully";
                return RedirectToAction("AddEvent");
            }

            ec.EventTypeList = db.EventTypes.ToList();
            return View(ec);
        }

        public IActionResult DeleteEvent(int id)
        { 
            var Del = db.EventTypes.Find(id);
            if (Del != null) 
            { 
                db.EventTypes.Remove(Del);
                db.SaveChanges();
                TempData["DeleteMsg"] = "Event Type Deleted Successfully";
            } else
            {
                TempData["DeleteError"] = "Error Occured while deleting Event";
            }
                return RedirectToAction("AddEvent");
        }

        public IActionResult AddEventList()
        {
            EventListCombine ec = new EventListCombine();
            ec.EventCLists = db.EventLists.ToList();
            ec.EventList = new EventList();
            ec.EventType = db.EventTypes.ToList();

            ViewBag.Success = TempData["Success"];
            ViewBag.Delete = TempData["DelListMsg"];
            ViewBag.DelListError = TempData["DelListMsg"];
            return View(ec);
        }

        [HttpPost]
        public IActionResult AddEventList(EventListCombine elc)
        {
            if (ModelState.IsValid)
            {
                db.EventLists.Add(elc.EventList);
                db.SaveChanges();

                TempData["Success"] = "Event Added Successfully";
                return RedirectToAction("AddEventList");
            }
            elc.EventCLists = db.EventLists.ToList() ;
            return View(elc);
        }


        public IActionResult EditEventList(int id)
        {
            EventListCombine elc = new EventListCombine();
            elc.EventList = db.EventLists.Find(id);
            elc.EventType = db.EventTypes.ToList();
            ViewBag.Success = TempData["Update"];
            return View(elc);
        }

        [HttpPost]
        public IActionResult EditEventList(EventListCombine evc)
        {
            db.EventLists.Update(evc.EventList); 
            db.SaveChanges();

            TempData["Update"] = "Event Updated Successfully";
            return RedirectToAction("AddEventList");
        }
        public IActionResult DeleteEventList(int id) 
        {
            var delEl = db.EventLists.Find(id);
            if (delEl != null)
            {
                db.EventLists.Remove(delEl);
                db.SaveChanges();
                TempData["DelListMsg"] = "Event Deleted Successfully";
            }
            else
            {
                TempData["DelListError"] = "Error Occured while deleting Event";
            }
            return RedirectToAction("AddEventList");
        }
    }
}
