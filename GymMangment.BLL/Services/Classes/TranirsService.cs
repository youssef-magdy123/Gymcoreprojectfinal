using GymMangment.BLL.Services.interfaces;
using GymMangment.BLL.viewmodels.TranerViewModel;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;
using System.Globalization;
using static GymMangment.DAL.Data.Models.GymUser;

namespace GymMangment.BLL.Services.Classes
{
    public class TranirsService : ITrainServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public TranirsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TrainerviewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            if (!trainers.Any()) return [];

            return trainers.Select(t => new TrainerviewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.phone,
                Specialties = t.specialstis.ToString(),
                DateOfBirth = t.Birthofdate.ToShortDateString(),
                Address = $"{t.Address.City}, {t.Address.Street}, {t.Address.BuildingNumber}"
            }).ToList();
        }

        public async Task<bool> CreateTrainerAsync(CreateTranierViewModel trainer, CancellationToken ct = default)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var emailExists = await trainerRepo.AnyAsync(t => t.Email == trainer.Email, ct);
            var phoneExists = await trainerRepo.AnyAsync(t => t.phone == trainer.Phone, ct);
            if (emailExists || phoneExists) return false;

            var trainerEntity = new Trainer
            {
                Name = trainer.Name,
                Email = trainer.Email,
                phone = trainer.Phone,
                Birthofdate = trainer.DateOfBirth,
                Gender = trainer.Gender,
                specialstis = trainer.Specialties,
                Address = new userAddress
                {
                    BuildingNumber = trainer.BuildingNumber.ToString(CultureInfo.InvariantCulture),
                    City = trainer.City,
                    Street = trainer.Street
                }
            };

            trainerRepo.Add(trainerEntity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<TrainerviewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().FirstOrDefaultAsync(t => t.Id == trainerId, ct);
            if (trainer == null) return null;

            return new TrainerviewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.phone,
                Specialties = trainer.specialstis.ToString(),
                DateOfBirth = trainer.Birthofdate.ToShortDateString(),
                Address = $"{trainer.Address.City}, {trainer.Address.Street}, {trainer.Address.BuildingNumber}"
            };
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().FirstOrDefaultAsync(t => t.Id == trainerId, ct);
            if (trainer == null) return null;

            _ = int.TryParse(trainer.Address?.BuildingNumber, NumberStyles.Integer, CultureInfo.InvariantCulture, out var buildingNumber);

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.phone,
                BuildingNumber = buildingNumber,
                City = trainer.Address?.City ?? string.Empty,
                Street = trainer.Address?.Street ?? string.Empty,
                Specialties = trainer.specialstis
            };
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel trainer, CancellationToken ct = default)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainerEntity = await trainerRepo.FirstOrDefaultAsync(t => t.Id == trainerId, ct);
            if (trainerEntity == null) return false;

            var emailExists = await trainerRepo.AnyAsync(t => t.Email == trainer.Email && t.Id != trainerId, ct);
            var phoneExists = await trainerRepo.AnyAsync(t => t.phone == trainer.Phone && t.Id != trainerId, ct);
            if (emailExists || phoneExists) return false;

            trainerEntity.Email = trainer.Email;
            trainerEntity.phone = trainer.Phone;
            trainerEntity.specialstis = trainer.Specialties;
            trainerEntity.Address.BuildingNumber = trainer.BuildingNumber.ToString(CultureInfo.InvariantCulture);
            trainerEntity.Address.City = trainer.City;
            trainerEntity.Address.Street = trainer.Street;
            trainerEntity.updatedat = DateTime.Now;

            trainerRepo.update(trainerEntity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await trainerRepo.GetbyidAsync(trainerId, ct);
            if (trainer == null) return false;

            var hasUpcomingSession = await _unitOfWork.GetRepository<Session>()
                .AnyAsync(s => s.trainerId == trainerId && s.startTime > DateTime.Now, ct);
            if (hasUpcomingSession) return false;

            trainerRepo.delete(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
    }
}
