using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFTrainingLibrary.Models;

namespace EFTrainingLibrary.Repos
{
    public interface ITrainingRepository
    {
        Task NewTrainingAsync(Training training);
        Task<Training> GetTrainingAsync(int trainingid);
        Task<List<Training>> GetAllTrainingsAsync();
        Task UpdateTrainingAsync(int trainingid,Training training);
        Task DeleteTrainingAsync(int trainingid);
        Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerid);
        Task<List<Training>> GetAllTechnologiesInTrainingAsync(int techid);


    }
}
