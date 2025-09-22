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

    public class TrainingController : Controller
    {

        ITrainingRepository trainingRepo;
        ITraineeRepository traineeRepo;
        // GET: TrainingController
        public TrainingController(ITrainingRepository Trepository, ITraineeRepository repository)
        {
            trainingRepo = Trepository;
            traineeRepo = repository;
        }
        public async Task<ActionResult > Index()
        {
            List<Training> training = await trainingRepo.GetAllTrainingsAsync();
            return View(training);
        }

        // GET: TrainingController/Details/5
        public async Task<ActionResult> Details(int tid)
        {
            Training training = await trainingRepo.GetTrainingAsync(tid);
            return View(training);
        }

        // GET: TrainingController/Create
        
        public ActionResult Create()
        {
            return View();
        }

        // POST: TrainingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async  Task<ActionResult> Create(Training training)
        {
            
                await trainingRepo.NewTrainingAsync(training);
                return RedirectToAction(nameof(Index));
           
        }

        // GET: TrainingController/Edit/5
        [Route("Training/Edit/{tid}")]
        public async Task<ActionResult> Edit(int tid)
        {
            Training training = await trainingRepo.GetTrainingAsync(tid);
            return View(training);
        }

        // POST: TrainingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Training/Edit/{tid}")]
        public async Task< ActionResult> Edit(int tid,Training training)
        {
            
                await trainingRepo.UpdateTrainingAsync(tid, training);
                return RedirectToAction(nameof(Index));
            
        }

        // GET: TrainingController/Delete/5

        [Route("Training/Delete/{tid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult > Delete(int tid)
        {
            Training training = await trainingRepo.GetTrainingAsync(tid);
            return View(training);
        }

        // POST: TrainingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Training/Delete/{tid}")]
        public async Task<ActionResult> Delete(int tid, IFormCollection collection)
        {
           
                await trainingRepo.DeleteTrainingAsync(tid);
                return RedirectToAction(nameof(Index));
           
        }
        public async Task<ActionResult> Trainings(int trainerid)
        {
            List<Training> training = await trainingRepo.GetAllTrainingsByTrainerAsync(trainerid);
            return View(training);
        }
        public async Task<ActionResult> Technologies(int techid)
        {
            List<Training> training = await trainingRepo.GetAllTechnologiesInTrainingAsync(techid);
            return View(training);
        }
        public async Task<ActionResult> Trainees(int tid, int eid)
        {
            List<Trainee> trainees = await traineeRepo.GetAllTraineesAsync();
            TempData["TrainingId"] = tid;
            TempData["EmpId"] = eid;
            return View(trainees);
        }
        public async Task<ActionResult> CreateTrainee(int tid, int eid)
        {
            Trainee trainee = new Trainee();
            trainee.TrainingId = tid;
            trainee.EmpId = eid;
            return View(trainee);
        }
        [HttpPost]
        public async Task<ActionResult> CreateTrainee(Trainee trainee)
        {
            await traineeRepo.NewTraineeAsync(trainee);
            return RedirectToAction("Trainees", new { tid = trainee.TrainingId, eid = trainee.EmpId });
        }

        public async Task<ActionResult> TraineeDetails(int tid, int eid)
        {
            Trainee trainee = await traineeRepo.GetTraineeAsync(tid, eid);
            return View(trainee);

        }
        [Route("Training/EditTrainee/{tid}/{eid}")]
        public async Task<ActionResult> EditTrainee(int tid, int eid)
        {
            Trainee trainee = await traineeRepo.GetTraineeAsync(tid, eid);
            return View(trainee);
        }
        [HttpPost]
        [Route("Training/EditTrainee/{tid}/{eid}")]
        public async Task<ActionResult> EditTrainee(int tid, int eid, Trainee trainee)
        {
            await traineeRepo.UpdateTraineeAsync(tid, eid, trainee);
            return RedirectToAction("Trainees", new { tid = trainee.TrainingId, eid = trainee.EmpId });
        }
        [Route("Training/DeleteTrainee/{tid}/{eid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteTrainee(int tid, int eid)
        {
            Trainee trainee = await traineeRepo.GetTraineeAsync(tid, eid);
            return View(trainee);
        }

        [HttpPost]
        [Route("Training/DeleteTrainee/{tid}/{eid}")]
        public async Task<ActionResult> DeleteTrainee(int tid, int eid, Trainee trainee)
        {
            await traineeRepo.DeleteTraineeAsync(tid, eid);
            return RedirectToAction("Trainees", new { tid = trainee.TrainingId, eid = trainee.EmpId });
        }

        public async Task<ActionResult> ByStatus(string status)
        {
            List<Trainee> statuss = await traineeRepo.GetTraineesByStatusAsync(status);
            return View(statuss);
        }

        public async Task<ActionResult> ByTraining(int tid)
        {
            List<Trainee> status1 = await traineeRepo.GetAllTrainingsByTraineeAsync(tid);
            return View(status1);
        }

        public async Task<ActionResult> ByEmployee(int eid)
        {
            List<Trainee> status1 = await traineeRepo.GetAllTraineesByEmployeeAsync(eid);
            return View(status1);
        }

    }
}

    

