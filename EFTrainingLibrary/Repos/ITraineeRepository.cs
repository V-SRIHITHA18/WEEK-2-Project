using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFTrainingLibrary.Models;

namespace EFTrainingLibrary.Repos
{
    public interface ITraineeRepository
    {
        Task NewTraineeAsync(Trainee trainee);
        Task<Trainee >GetTraineeAsync(int traineeid, int eid);
        Task<List<Trainee>> GetAllTraineesAsync();
        Task UpdateTraineeAsync(int traineeid,int eid,Trainee trainee);
        Task DeleteTraineeAsync(int traineeid,int eid);
        Task<List<Trainee>> GetTraineesByStatusAsync(string status);
        Task<List<Trainee>> GetAllTrainingsByTraineeAsync(int trainingid);
        Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int eid);

    }
}
