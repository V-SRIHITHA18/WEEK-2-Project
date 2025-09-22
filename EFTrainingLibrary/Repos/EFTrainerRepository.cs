using EFTrainingLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTrainingLibrary.Repos
{
    public class EFTrainerRepository : ITrainerRepository
    {
        ZelisTrainingDBContext ctx=new ZelisTrainingDBContext();
        public async Task DeleteTrainerAsync(int trainerid)
        {
            Trainer trainer2del = await GetTrainerAsync(trainerid);
            try
            {
                ctx.Trainers.Remove(trainer2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);

            }
        }

        public async Task<List<Trainer>> GetAllTrainersAsync()
        {
            List<Trainer> trainers = await ctx.Trainers.ToListAsync();
            return trainers;
        }

        public async  Task<List<Trainer>> GetTrainersByTypeAsync(string type)
        {
            try
            {
                List<Trainer> tech = await(from c in ctx.Trainers where c.TrainerType == type select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainer found based on type");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<Trainer> GetTrainerAsync(int trainerid)
        {
            try
            {
                Trainer trainer = await (from t in ctx.Trainers where t.TrainerId == trainerid select t).FirstAsync();
                return trainer;
            }
            catch
            {
                throw new TrainingException("no such trainer found");
            }

        }

        public async Task NewTrainerAsync(Trainer trainer)
        {
            try
            {
                await ctx.Trainers.AddAsync(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task UpdateTrainerAsync(int trainerid, Trainer trainer)
        {
            Trainer trainer2edit = await GetTrainerAsync(trainerid);
            trainer2edit.TrainerName = trainer.TrainerName;
            trainer2edit.TrainerType = trainer.TrainerType;
            trainer2edit.Email = trainer.Email;
            trainer2edit.Phone= trainer.Phone;


            try
            {
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
