using HRMSMVC.Data;
using HRMSMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;

namespace HRMSMVC.Controllers
{
    public class EmpController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment env;

        public EmpController(ApplicationDbContext dbcontext, IWebHostEnvironment environment)
        {
            db = dbcontext;
            env = environment;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddDept()
        {
            DepartmentCombine dc = new DepartmentCombine();

            dc.DepartmentList = db.Departments.ToList();
            dc.Departments = new Department();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(dc);
        }

        [HttpPost]
        public IActionResult AddDept(DepartmentCombine dept)
        {
            if (ModelState.IsValid)
            {
                bool exists = false;

                foreach (var item in db.Departments)
                {
                    if (item.Name == dept.Departments.Name)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    ViewBag.Exist = "Department already exists!";
                    dept.DepartmentList = db.Departments.ToList();
                    return View(dept);
                }
                dept.Departments.CreatedAt = DateTime.Now;
                db.Departments.Add(dept.Departments);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Department added successfully!";
                return RedirectToAction("AddDept");
            }
            dept.DepartmentList = db.Departments.ToList();
            TempData["ErrorMessage"] = "Failed to add Department";
            return View(dept);
        }

        public IActionResult DeleteEmp(int id)
        {
            var emp = db.Departments.Find(id);
            if (emp != null)
            {
                db.Departments.Remove(emp);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Department deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Employee not found";
            }
            return RedirectToAction("AddDept");
        }

        public IActionResult EditDept(int id)
        {
            DepartmentCombine obj = new DepartmentCombine();

            obj.Departments = db.Departments.Find(id);

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditDept(DepartmentCombine dept)
        {
            var existing = db.Departments.Find(dept.Departments.Id);

            if (existing != null)
            {
                existing.Name = dept.Departments.Name;
                existing.Status = dept.Departments.Status;
                existing.ModifyAt = DateTime.Now;

                db.Departments.Update(existing);
                db.SaveChanges();
                TempData["UpdateMessage"] = "Department updated successfully!";
                return RedirectToAction("AddDept");
            }
            TempData["ErrorMessage"] = "Failed to Update Department";
            return View(dept);
        }

        [HttpGet]
        public IActionResult AddRole()
        {
            RoleCombine rc = new RoleCombine();

            rc.RoleList = db.Roles.ToList();
            rc.Roles = new Role();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(rc);
        }

        [HttpPost]
        public IActionResult AddRole(RoleCombine role)
        {
            if (ModelState.IsValid)
            {
                role.Roles.CreatedAt = DateTime.Now;
                db.Roles.Add(role.Roles);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Role added successfully!";
                return RedirectToAction("AddRole");
            }
            role.RoleList = db.Roles.ToList();
            TempData["ErrorMessage"] = "Failed to Add role";
            return View(role);
        }

        public IActionResult DeleteRole(int id)
        {
            var r = db.Roles.Find(id);
            if (r != null)
            {
                db.Roles.Remove(r);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Role Deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Role not Found";
            }
            return RedirectToAction("AddRole");
        }

        public IActionResult EditRole(int id)
        {
            RoleCombine obj = new RoleCombine();

            obj.Roles = db.Roles.Find(id);

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditRole(RoleCombine role)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Roles.Find(role.Roles.RoleId);
                if (existing != null)
                {
                    existing.RoleName = role.Roles.RoleName;
                    existing.Status = role.Roles.Status;
                    existing.ModifyAt = DateTime.Now;
                    db.Roles.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Role Updated successfully!";
                    return RedirectToAction("AddRole");
                }
            }
            TempData["ErrorMessage"] = "Failed to update Role";
            return View(role);
        }

        [HttpGet]
        public IActionResult AddDesignation()
        {
            DesignationCombine dc = new DesignationCombine();

            dc.DesignationList = db.Designations.ToList();
            dc.Designations = new Designation();
            dc.DepartmentList = db.Departments.ToList();
            dc.EmployeeList = db.Employees.ToList();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(dc);
        }

        [HttpPost]
        public IActionResult AddDesignation(DesignationCombine desig)
        {
            if (ModelState.IsValid)
            {
                desig.Designations.CreatedAt = DateTime.Now;
                db.Designations.Add(desig.Designations);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Designation added successfully!";
                return RedirectToAction("AddDesignation");
            }
            desig.DesignationList = db.Designations.ToList();
            desig.DepartmentList = db.Departments.ToList();
            TempData["ErrorMessage"] = "Failed to add Designation";
            return View(desig);
        }

        public IActionResult DeleteDesignation(int id)
        {
            var d = db.Designations.Find(id);
            if (d != null)
            {
                db.Designations.Remove(d);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Designation deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Designation not found.";
            }
            return RedirectToAction("AddDesignation");
        }

        public IActionResult EditDesignation(int id)
        {
            DesignationCombine obj = new DesignationCombine();

            obj.Designations = db.Designations.Find(id);
            obj.DepartmentList = db.Departments.ToList();

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditDesignation(DesignationCombine desig)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Designations.Find(desig.Designations.DesignationId);
                if (existing != null)
                {
                    existing.DesignationName = desig.Designations.DesignationName;
                    existing.DepartmentId = desig.Designations.DepartmentId;
                    existing.Status = desig.Designations.Status;
                    existing.ModifyAt = DateTime.Now;
                    db.Designations.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Designation updated successfully!";
                    return RedirectToAction("AddDesignation");
                }
            }
            desig.DepartmentList = db.Departments.ToList();
            TempData["ErrorMessage"] = "Failed to update Designation";
            return View(desig);
        }


        [HttpGet]
        public IActionResult AddManager()
        {
            ManagerCombine mc = new ManagerCombine();

            mc.ManagerList = db.Managers.ToList();
            mc.Managers = new Manager();
            mc.DepartmentList = db.Departments.ToList();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(mc);
        }

        [HttpPost]
        public IActionResult AddManager(ManagerCombine mgr)
        {
            if (ModelState.IsValid)
            {
                mgr.Managers.CreatedAt = DateTime.Now;
                db.Managers.Add(mgr.Managers);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Manager added successfully!";
                return RedirectToAction("AddManager");
            }
            mgr.ManagerList = db.Managers.ToList();
            mgr.DepartmentList = db.Departments.ToList();
            TempData["ErrorMessage"] = "Failed to add Manager";
            return View(mgr);
        }

        public IActionResult DeleteManager(int id)
        {
            var m = db.Managers.Find(id);
            if (m != null)
            {
                db.Managers.Remove(m);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Manager deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Manager not found";
            }
            return RedirectToAction("AddManager");
        }

        public IActionResult EditManager(int id)
        {
            ManagerCombine obj = new ManagerCombine();

            obj.Managers = db.Managers.Find(id);
            obj.DepartmentList = db.Departments.ToList();

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditManager(ManagerCombine mgr)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Managers.Find(mgr.Managers.ManagerId);
                if (existing != null)
                {
                    existing.ManagerName = mgr.Managers.ManagerName;
                    existing.DepartmentId = mgr.Managers.DepartmentId;
                    existing.Status = mgr.Managers.Status;
                    existing.ModifyAt = DateTime.Now;
                    db.Managers.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Manager updated successfully!";
                    return RedirectToAction("AddManager");
                }
            }
            mgr.DepartmentList = db.Departments.ToList();
            TempData["ErrorMessage"] = "Failed to update Manager";
            return View(mgr);
        }


        [HttpGet]
        public IActionResult AddEmployee()
        {
            EmployeeCombine ec = new EmployeeCombine();

            ec.EmployeeList = db.Employees.ToList();
            ec.Employees = new Employee();
            ec.RoleList = db.Roles.ToList();
            ec.ManagerList = db.Managers.ToList();
            ec.DepartmentList = db.Departments.ToList();
            ec.DesignationList = db.Designations.ToList();

            ViewBag.Success = TempData["SuccessMessage"];
            ViewBag.Delete = TempData["DeleteMessage"];
            ViewBag.Update = TempData["UpdateMessage"];
            return View(ec);
        }

        [HttpPost]
        public IActionResult AddEmployee(EmployeeCombine emp, IFormFile ProfilePhoto)
        {
            if (ModelState.IsValid)
            {
                emp.Employees.CreatedAt = DateTime.Now;
                if (ProfilePhoto != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfilePhoto.FileName);

                    string folder = Path.Combine(env.WebRootPath, "Uploads");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string filePath = Path.Combine(folder, fileName);

                    using (FileStream stream = new FileStream(filePath, FileMode.Create))
                    {
                        ProfilePhoto.CopyTo(stream);
                    }

                    emp.Employees.ProfilePhoto = "/uploads/" + fileName;
                }
                db.Employees.Add(emp.Employees);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Employee added successfully!";
                return RedirectToAction("AddEmployee");
            }
            emp.EmployeeList = db.Employees.ToList();
            emp.RoleList = db.Roles.ToList();
            emp.ManagerList = db.Managers.ToList();
            emp.DepartmentList = db.Departments.ToList();
            emp.DesignationList = db.Designations.ToList();
            TempData["ErrorMessage"] = "Failed to Add Employee";
            return View(emp);
        }

        public IActionResult DeleteEmployee(int id)
        {
            var e = db.Employees.Find(id);
            if (e != null)
            {
                db.Employees.Remove(e);
                db.SaveChanges();
                TempData["DeleteMessage"] = "Employee deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Employee not found";
            }
            return RedirectToAction("AddEmployee");
        }

        public IActionResult EditEmployee(int id)
        {
            EmployeeCombine obj = new EmployeeCombine();

            obj.Employees = db.Employees.Find(id);
            obj.RoleList = db.Roles.ToList();
            obj.ManagerList = db.Managers.ToList();
            obj.DepartmentList = db.Departments.ToList();
            obj.DesignationList = db.Designations.ToList();

            ViewBag.Success = TempData["UpdateMessage"];

            return View(obj);
        }

        [HttpPost]
        public IActionResult EditEmployee(EmployeeCombine emp, IFormFile ProfilePhoto)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Employees.Find(emp.Employees.EmployeeId);
                if (existing != null)
                {
                    if (ProfilePhoto != null)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfilePhoto.FileName);

                        string folder = Path.Combine(env.WebRootPath, "Uploads");

                        if (!Directory.Exists(folder))
                        {
                            Directory.CreateDirectory(folder);
                        }

                        string filePath = Path.Combine(folder, fileName);

                        using (FileStream stream = new FileStream(filePath, FileMode.Create))
                        {
                            ProfilePhoto.CopyTo(stream);
                        }

                        existing.ProfilePhoto = "/uploads/" + fileName;
                    }
                    existing.Name = emp.Employees.Name;
                    existing.Email = emp.Employees.Email;
                    existing.DesignationId = emp.Employees.DesignationId;
                    existing.ManagerId = emp.Employees.ManagerId;
                    existing.DOJ = emp.Employees.DOJ;
                    existing.Status = emp.Employees.Status;
                    existing.ModifyAt = DateTime.Now;
                    db.Employees.Update(existing);
                    db.SaveChanges();
                    TempData["UpdateMessage"] = "Employee updated successfully!";
                    return RedirectToAction("AddEmployee");
                }
            }
            emp.RoleList = db.Roles.ToList();
            emp.ManagerList = db.Managers.ToList();
            emp.DepartmentList = db.Departments.ToList();
            emp.DesignationList = db.Designations.ToList();
            TempData["ErrorMessage"] = "Failed to update Employee";
            return View(emp);
        }

        public IActionResult AddEvent()
        {
            EventTypeCombine ev = new EventTypeCombine();

            ev.EventTypeList = db.EventTypes.ToList();
            ev.EventTypes = new EventType();

            return View(ev);
        }
    }
}
