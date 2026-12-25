using AutoMapper;
using GymMangment.BLL.Common;
using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.SessionViewModel;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Data.Models.Enums;
using GymMangment.DAL.Repository.interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;

namespace GymMangment.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.GetRepository<Session>().GetAllAsync(ct: ct);
            if (!sessions.Any()) return [];

            var trainers = (await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct))
                .ToDictionary(t => t.Id, t => t.Name);
            var categories = (await _unitOfWork.GetRepository<Category>().GetAllAsync(ct: ct))
                .ToDictionary(c => c.Id, c => c.categoryName);
            var bookingsBySession = (await _unitOfWork.GetRepository<Booking>().GetAllAsync(ct: ct))
                .GroupBy(b => b.sessionId)
                .ToDictionary(g => g.Key, g => g.Count());

            return sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                Description = s.description,
                Capacity = s.capacity,
                StartDate = s.startTime,
                EndDate = s.endTime,
                TrainerName = trainers.GetValueOrDefault(s.trainerId, "Unknown"),
                CategoryName = categories.GetValueOrDefault(s.categoryId, "Unknown"),
                AvailableSlots = Math.Max(0, s.capacity - bookingsBySession.GetValueOrDefault(s.Id, 0))
            }).ToList();
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().FirstOrDefaultAsync(s => s.Id == sessionId, ct);
            if (session == null) return null;

            var trainer = await _unitOfWork.GetRepository<Trainer>().FirstOrDefaultAsync(t => t.Id == session.trainerId, ct);
            var category = await _unitOfWork.GetRepository<Category>().FirstOrDefaultAsync(c => c.Id == session.categoryId, ct);
            var bookingsCount = (await _unitOfWork.GetRepository<Booking>().GetAllAsync(ct: ct))
                .Count(b => b.sessionId == session.Id);

            return new SessionViewModel
            {
                Id = session.Id,
                Description = session.description,
                Capacity = session.capacity,
                StartDate = session.startTime,
                EndDate = session.endTime,
                TrainerName = trainer?.Name ?? "Unknown",
                CategoryName = category?.categoryName ?? "Unknown",
                AvailableSlots = Math.Max(0, session.capacity - bookingsCount)
            };
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel session, CancellationToken ct = default)
        {
            if (session.EndDate <= session.StartDate || session.StartDate < DateTime.Now)
                return false;

            var trainerExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(t => t.Id == session.TrainerId, ct);
            var categoryExists = await _unitOfWork.GetRepository<Category>().AnyAsync(c => c.Id == session.CategoryId, ct);
            if (!trainerExists || !categoryExists) return false;

            var sessionEntity = new Session
            {
                categoryId = session.CategoryId,
                trainerId = session.TrainerId,
                description = session.Description,
                capacity = session.Capacity,
                startTime = session.StartDate,
                endTime = session.EndDate
            };

            _unitOfWork.GetRepository<Session>().Add(sessionEntity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().FirstOrDefaultAsync(s => s.Id == sessionId, ct);
            if (session == null) return null;

            return new UpdateSessionViewModel
            {
                TrainerId = session.trainerId,
                Description = session.description,
                StartDate = session.startTime,
                EndDate = session.endTime
            };
        }

        public async Task<bool> UpdateSessionAsync(int sessionId, UpdateSessionViewModel session, CancellationToken ct = default)
        {
            var sessionRepo = _unitOfWork.GetRepository<Session>();
            var sessionEntity = await sessionRepo.FirstOrDefaultAsync(s => s.Id == sessionId, ct);
            if (sessionEntity == null) return false;

            // Cannot update a session that has already started
            if (sessionEntity.startTime <= DateTime.Now) return false;
            if (session.EndDate <= session.StartDate) return false;

            var trainerExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(t => t.Id == session.TrainerId, ct);
            if (!trainerExists) return false;

            sessionEntity.trainerId = session.TrainerId;
            sessionEntity.description = session.Description;
            sessionEntity.startTime = session.StartDate;
            sessionEntity.endTime = session.EndDate;
            sessionEntity.updatedat = DateTime.Now;

            sessionRepo.update(sessionEntity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var sessionRepo = _unitOfWork.GetRepository<Session>();
            var session = await sessionRepo.GetbyidAsync(sessionId, ct);
            if (session == null) return false;

            // Cannot delete an ongoing session or a session with bookings
            var isOngoing = session.startTime <= DateTime.Now && session.endTime > DateTime.Now;
            if (isOngoing) return false;

            var hasBookings = await _unitOfWork.GetRepository<Booking>().AnyAsync(b => b.sessionId == sessionId, ct);
            if (hasBookings) return false;

            sessionRepo.delete(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<Result> CreateSessionsAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate )
                return Result.Fail("End date must be after start date.");

            if (model.StartDate < DateTime.Now)
                return Result.Fail("Start date must be in the future.");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetbyidAsync(model.TrainerId, ct);
            if (trainer == null)
                return Result.NotFound("Trainer not found.");

            var category = await _unitOfWork.GetRepository<Category>().GetbyidAsync(model.CategoryId, ct);
            if (category == null)
                return Result.NotFound("Category not found.");

            var isValidSpecialty = TryMapCategoryToSpecialty(category.categoryName, out var categorySpecialty);
            if (!isValidSpecialty || trainer.specialstis != categorySpecialty)
                return Result.ValidationError("Trainer's specialty does not match the session category.");

            var session = _mapper.Map<Session>(model);
            _unitOfWork.GetRepository<Session>().Add(session);

            var afectedRows = await _unitOfWork.SaveChangesAsync(ct);
            return afectedRows > 0 ? Result.Ok() : Result.Fail("Failed to create session.", resultkind.Conflict);
        }

        private static bool TryMapCategoryToSpecialty(string categoryName, out specialstis specialty)
        {
            if (Enum.TryParse(categoryName, true, out specialty))
                return true;

            if (string.Equals(categoryName, "cardio", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(categoryName, "strength", StringComparison.OrdinalIgnoreCase))
            {
                specialty = specialstis.GeneralFitness;
                return true;
            }

            return false;
        }

        public async Task<IEnumerable<SessionSelectItemViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct: ct);
            return categories.Select(c => new SessionSelectItemViewModel
            {
                Id = c.Id,
                Name = c.categoryName
            }).ToList();
        }

        public async Task<IEnumerable<SessionSelectItemViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return trainers.Select(t => new SessionSelectItemViewModel
            {
                Id = t.Id,
                Name = t.Name
            }).ToList();
        }
    }
}
