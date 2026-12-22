using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Sessions;

namespace MVCDemo03.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id , ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        // Only upcoming sessions can be edited
        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct: ct);
            if (session is null || session.StartDate <= DateTime.Now) return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers.OrderBy(t => t.Name));
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!await IsValidScheduleAsync(null, model.TrainerId!.Value, model.StartDate, model.EndDate, ct))
                return false;

            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            if (session is null || session.StartDate <= DateTime.Now) return false;
            if (!await IsValidScheduleAsync(id, model.TrainerId!.Value, model.StartDate, model.EndDate, ct))
                return false;

            _mapper.Map(model, session);
            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        // Only sessions that are not ongoing can be deleted
        public async Task<bool> RemoveSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return false;
            var now = DateTime.Now;
            if (session.StartDate <= now && session.EndDate > now) return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        // Trainer exists, start is in the future, end is after start, and the trainer is free in that time range
        private async Task<bool> IsValidScheduleAsync(int? sessionId, int trainerId, DateTime start, DateTime end, CancellationToken ct)
        {
            if (start <= DateTime.Now || end <= start) return false;
            if (!await _trainerRepository.AnyAsync(t => t.Id == trainerId, ct)) return false;
            bool overlaps = await _sessionRepository.AnyAsync(s => s.TrainerId == trainerId
                                                                  && s.Id != sessionId
                                                                  && s.StartDate < end
                                                                  && s.EndDate > start, ct);
            return !overlaps;
        }
    }
}
