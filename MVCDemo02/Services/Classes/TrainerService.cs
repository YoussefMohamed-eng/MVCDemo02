using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Trainers;

namespace MVCDemo03.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, ISessionRepository sessionRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            // A trainer must be at least 18
            if (model.DateOfBirth > DateOnly.FromDateTime(DateTime.Today).AddYears(-18))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email || t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Now;
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(t => t.Id != id && (t.Email == model.Email || t.Phone == model.Phone), ct))
                return false;

            _mapper.Map(model, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;
            // The FK is Restrict, so any session (past or upcoming) blocks the delete
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
