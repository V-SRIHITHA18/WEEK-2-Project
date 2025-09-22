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

    public class TrainerController : Controller
    {
        // GET: TrainerController
        ITrainerRepository trainerRepo;

        public TrainerController(ITrainerRepository repository)
        {
            trainerRepo = repository;
        }
        public async Task< ActionResult> Index()
        {
            List<Trainer> trainers = await trainerRepo.GetAllTrainersAsync();
            return View(trainers);
        }

        // GET: TrainerController/Details/5
        public async Task< ActionResult> Details(int trainerid)
        {
            Trainer trainer = await trainerRepo.GetTrainerAsync(trainerid);
            return View(trainer);
        }

        // GET: TrainerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TrainerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public  async Task<ActionResult> Create(Trainer trainer)
        {
            
                await trainerRepo.NewTrainerAsync(trainer);
                return RedirectToAction(nameof(Index));
          
        }

        // GET: TrainerController/Edit/5
        [Route("Trainer/Edit/{trainerid}")]
        public  async Task<ActionResult> Edit(int trainerid)
        {
            Trainer trainer = await trainerRepo.GetTrainerAsync(trainerid);
            return View(trainer);
        }

        // POST: TrainerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Trainer/Edit/{trainerid}")]
        public async Task< ActionResult> Edit(int trainerid, Trainer trainer)
        {
            
                await trainerRepo.UpdateTrainerAsync(trainerid, trainer);
                return RedirectToAction(nameof(Index));
            
        }

        // GET: TrainerController/Delete/5
        [Route("Trainer/Delete/{trainerid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int trainerid)
        {
            Trainer trainer = await trainerRepo.GetTrainerAsync(trainerid);
            return View(trainer);
        }

        // POST: TrainerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Trainer/Delete/{trainerid}")]
        public  async Task<ActionResult> Delete(int trainerid, IFormCollection collection)
        {
           
                await trainerRepo.DeleteTrainerAsync(trainerid);
                return RedirectToAction(nameof(Index));
            
        }
        public async Task<ActionResult> GetTrainersByType(string type)
        {
            List<Trainer> trainers = await trainerRepo.GetTrainersByTypeAsync(type);
            return View(trainers);
        }
    }
}
