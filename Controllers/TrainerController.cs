using HRMSMVC.Data;
using HRMSMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRMSMVC.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ApplicationDbContext db;
        public TrainerController(ApplicationDbContext dbcontext)
        {
            db = dbcontext;
        }

        public IActionResult Index()
        {
            return View();
        }

        // ====================== TRAINER ======================

        [HttpGet]
        public IActionResult AddTrainer()
        {
            TrainerCombine tc = new TrainerCombine();

            tc.TrainerList = db.Trainers.ToList();
            tc.Trainers = new Trainer();
            tc.RoleList = db.Roles.ToList();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(tc);
        }

        [HttpPost]
        public IActionResult AddTrainer(TrainerCombine trn)
        {
            if (ModelState.IsValid)
            {
                trn.Trainers.CreatedAt = DateTime.Now;
                db.Trainers.Add(trn.Trainers);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Trainer added successfully!";
                return RedirectToAction("AddTrainer");
            }
            trn.TrainerList = db.Trainers.ToList();
            trn.RoleList = db.Roles.ToList();
            TempData["ErrorMessage"] = "Failed to add Trainer";
            return View(trn);
        }

        public IActionResult DeleteTrainer(int id)
        {
            var t = db.Trainers.Find(id);
            if (t != null)
            {
                db.Trainers.Remove(t);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Trainer deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer not found";
            }
            return RedirectToAction("AddTrainer");
        }

        public IActionResult EditTrainer(int id)
        {
            TrainerCombine obj = new TrainerCombine();

            obj.Trainers = db.Trainers.Find(id);
            obj.RoleList = db.Roles.ToList();

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditTrainer(TrainerCombine trn)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Trainers.Find(trn.Trainers.TrainerId);
                if (existing != null)
                {
                    existing.FirstName = trn.Trainers.FirstName;
                    existing.LastName = trn.Trainers.LastName;
                    existing.PhoneNo = trn.Trainers.PhoneNo;
                    existing.Email = trn.Trainers.Email;
                    existing.RoleId = trn.Trainers.RoleId;
                    existing.Description = trn.Trainers.Description;
                    existing.Status = trn.Trainers.Status;
                    existing.ModifyAt = DateTime.Now;
                    db.Trainers.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Trainer updated successfully!";
                    return RedirectToAction("AddTrainer");
                }
            }
            trn.RoleList = db.Roles.ToList();
            TempData["ErrorMessage"] = "Failed to update Trainer";
            return View(trn);
        }

        // ====================== TRAINING TYPE ======================

        [HttpGet]
        public IActionResult AddTrainingType()
        {
            TrainingTypeCombine tc = new TrainingTypeCombine();

            tc.TrainingTypeList = db.TrainingTypes.ToList();
            tc.TrainingTypes = new TrainingType();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(tc);
        }

        [HttpPost]
        public IActionResult AddTrainingType(TrainingTypeCombine tt)
        {
            if (ModelState.IsValid)
            {
                tt.TrainingTypes.CreatedAt = DateTime.Now;
                db.TrainingTypes.Add(tt.TrainingTypes);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Training Type added successfully!";
                return RedirectToAction("AddTrainingType");
            }
            tt.TrainingTypeList = db.TrainingTypes.ToList();
            TempData["ErrorMessage"] = "Failed to add Training Type";
            return View(tt);
        }

        public IActionResult DeleteTrainingType(int id)
        {
            var t = db.TrainingTypes.Find(id);
            if (t != null)
            {
                db.TrainingTypes.Remove(t);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Training Type deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Training Type not found";
            }
            return RedirectToAction("AddTrainingType");
        }

        public IActionResult EditTrainingType(int id)
        {
            TrainingTypeCombine obj = new TrainingTypeCombine();

            obj.TrainingTypes = db.TrainingTypes.Find(id);

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditTrainingType(TrainingTypeCombine tt)
        {
            if (ModelState.IsValid)
            {
                var existing = db.TrainingTypes.Find(tt.TrainingTypes.TrainingTypeId);
                if (existing != null)
                {
                    existing.Type = tt.TrainingTypes.Type;
                    existing.Description = tt.TrainingTypes.Description;
                    existing.Status = tt.TrainingTypes.Status;
                    existing.ModifyAt = DateTime.Now;
                    db.TrainingTypes.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Training Type updated successfully!";
                    return RedirectToAction("AddTrainingType");
                }
            }
            TempData["ErrorMessage"] = "Failed to update Training Type";
            return View(tt);
        }

        // ====================== TRAINING (LIST) ======================

        [HttpGet]
        public IActionResult AddTraining()
        {
            TrainingCombine tc = new TrainingCombine();

            tc.TrainingList = db.Trainings.ToList();
            tc.Training = new Training();
            tc.TrainerList = db.Trainers.ToList();
            tc.TrainingTypeList = db.TrainingTypes.ToList();
            tc.EmployeeList = db.Employees.ToList();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(tc);
        }

        [HttpPost]
        public IActionResult AddTraining(TrainingCombine tr)
        {
            if (ModelState.IsValid)
            {
                tr.Training.CreatedAt = DateTime.Now;
                db.Trainings.Add(tr.Training);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Training added successfully!";
                return RedirectToAction("AddTraining");
            }
            tr.TrainingList = db.Trainings.ToList();
            tr.TrainerList = db.Trainers.ToList();
            tr.TrainingTypeList = db.TrainingTypes.ToList();
            tr.EmployeeList = db.Employees.ToList();
            TempData["ErrorMessage"] = "Failed to add Training";
            return View(tr);
        }

        public IActionResult DeleteTraining(int id)
        {
            var t = db.Trainings.Find(id);
            if (t != null)
            {
                db.Trainings.Remove(t);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Training deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Training not found";
            }
            return RedirectToAction("AddTraining");
        }

        public IActionResult EditTraining(int id)
        {
            TrainingCombine obj = new TrainingCombine();

            obj.Training = db.Trainings.Find(id);
            obj.TrainerList = db.Trainers.ToList();
            obj.TrainingTypeList = db.TrainingTypes.ToList();
            obj.EmployeeList = db.Employees.ToList();

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditTraining(TrainingCombine tr)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Trainings.Find(tr.Training.TrainingId);
                if (existing != null)
                {
                    existing.TrainerId = tr.Training.TrainerId;
                    existing.TrainingTypeId = tr.Training.TrainingTypeId;
                    existing.EmployeeId = tr.Training.EmployeeId;
                    existing.Description = tr.Training.Description;
                    existing.Status = tr.Training.Status;
                    existing.StartDate = tr.Training.StartDate;
                    existing.EndDate = tr.Training.EndDate;
                    existing.ModifyAt = DateTime.Now;
                    db.Trainings.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Training updated successfully!";
                    return RedirectToAction("AddTraining");
                }
            }
            tr.TrainerList = db.Trainers.ToList();
            tr.TrainingTypeList = db.TrainingTypes.ToList();
            tr.EmployeeList = db.Employees.ToList();
            TempData["ErrorMessage"] = "Failed to update Training";
            return View(tr);
        }
    }
}
