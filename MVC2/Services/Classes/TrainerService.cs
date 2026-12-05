using AutoMapper;
using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC2.Entities;
using MVC2.Repositories.Classes;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.TrainerViews;

namespace MVC2.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            var trainerViewModel =  _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerViewModel;

        }

        public async Task<TrainerDetailsViewModel?> GetTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null) return null;

            var trainerDetailsViewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return trainerDetailsViewModel;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(M => M.Phone == createTrainer.Phone)) return false;
            if (await _trainerRepository.AnyAsync(M => M.Email == createTrainer.Email)) return false;

            var trainer = _mapper.Map<Trainer>(createTrainer);
            return await _trainerRepository.AddAsync(trainer) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainersToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id);
            if (trainer is null) return null;

            var trainerViewModel = _mapper.Map<UpdateTrainerViewModel>(trainer);
            return trainerViewModel;
        }

        public async Task<bool> UpdateTrainerAsync(int id,UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, true,ct);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(T => T.Phone == updateTrainer.Phone && T.Id != id)) return false;
            if (await _trainerRepository.AnyAsync(T => T.Email == updateTrainer.Email && T.Id != id)) return false;
            
            _mapper.Map(updateTrainer, trainer);

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id,true,ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(T => T.Sessions.Count() > 0, ct)) return false;
            return await  _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
