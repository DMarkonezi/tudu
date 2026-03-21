namespace api.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using api.DTOs.Subject;
    using api.Exceptions;
    using api.Models;
    using api.Repositories;

    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly ICategoryRepository _categoryRepository;

        public SubjectService(
            ISubjectRepository subjectRepository,
            ICategoryRepository categoryRepository)
        {
            _subjectRepository = subjectRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<SubjectDto> GetSubjectAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null)
                throw new NotFoundException("Subject not found");
            return MapToDto(subject);
        }

        public async Task<IEnumerable<SubjectDto>> GetSubjectsByCategoryAsync(int categoryId)
        {
            var subjects = await _subjectRepository.GetByCategoryAsync(categoryId);
            return subjects.Select(MapToDto).ToList();
        }

        public async Task<List<SubjectDto>> GetSubjectsByUserAsync(string userId)
        {
            var subjects = await _subjectRepository.GetByUserIdAsync(userId);
            return subjects.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<SubjectDto>> GetAllSubjectsAsync()
        {
            var subjects = await _subjectRepository.GetAllAsync();
            return subjects.Select(MapToDto).ToList();
        }

        public async Task<SubjectDto> CreateSubjectAsync(CreateSubjectRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new BadRequestException("Name is required");

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
                throw new NotFoundException("Category not found");

            var subject = new Subject
            {
                Name = request.Name,
                CategoryId = request.CategoryId
            };

            await _subjectRepository.AddAsync(subject);
            return MapToDto(subject);
        }

        public async Task UpdateSubjectAsync(int id, CreateSubjectRequest request)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null)
                throw new NotFoundException("Subject not found");

            if (!string.IsNullOrWhiteSpace(request.Name))
                subject.Name = request.Name;

            await _subjectRepository.UpdateAsync(subject);
        }

        public async Task DeleteSubjectAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null)
                throw new NotFoundException("Subject not found");

            await _subjectRepository.DeleteAsync(id);
        }

        private SubjectDto MapToDto(Subject subject)
        {
            return new SubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                CategoryId = subject.CategoryId
            };
        }
    }
}