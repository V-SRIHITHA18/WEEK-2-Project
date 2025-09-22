using EFTrainingLibrary.Models;
using EFTrainingLibrary.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingMvcApp.Filters;

namespace TrainingMvcApp.Controllers
{
    [Authorize]
    [TypeFilter(typeof(CustomExceptionFilter))]
    public class TechnologyController : Controller
    {
        // GET: TechnologyController

        ITechnologyRepository technologyRepo;
        public TechnologyController(ITechnologyRepository repository)
        {
            technologyRepo = repository;
        }
        public async Task< ActionResult> Index()
        {
            List<Technology> tech = await technologyRepo.GetAllTechnologiesAsync();
            return View(tech);
        }

        // GET: TechnologyController/Details/5
        public async Task< ActionResult> Details(int techid)
        {
            Technology tech = await technologyRepo.GetTechnologyAsync(techid);
            return View(tech);
        }

        // GET: TechnologyController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TechnologyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Technology technology)
        {
            
                await technologyRepo.NewTechnologyAsync(technology);
                return RedirectToAction(nameof(Index));
           
        }

        // GET: TechnologyController/Edit/5
        [Route("Technology/Edit/{techid}")]
        public async Task< ActionResult> Edit(int techid)
        {
            Technology tech = await technologyRepo.GetTechnologyAsync(techid);
            return View(tech);
        }

        // POST: TechnologyController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Technology/Edit/{techid}")]
        public async Task<ActionResult> Edit(int techid, Technology technology)
        {
            
                await technologyRepo.UpdateTechnologyAsync(techid, technology);
                return RedirectToAction(nameof(Index));
            
            
        }

        // GET: TechnologyController/Delete/5
        [Route("Technology/Delete/{techid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int techid)
        {
            Technology tech = await technologyRepo.GetTechnologyAsync(techid);
            return View(tech);
        }

        // POST: TechnologyController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Technology/Delete/{techid}")]

        public async Task< ActionResult> Delete(int techid, IFormCollection collection)
        {
            
                await technologyRepo.DeleteTechnologyAsync(techid);
                return RedirectToAction(nameof(Index));
            
            
        }
        public async Task<ActionResult> GetTechnologiesByLevel(string level)
        {
            List<Technology> tech = await technologyRepo.GetTechnologiesByLevelAsync(level);
            return View(tech);
        }
    }
}
