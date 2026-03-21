namespace api.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using api.DTOs.Subject;

    public interface ISubjectService
    {
        Task<SubjectDto> GetSubjectAsync(int id);
        Task<IEnumerable<SubjectDto>> GetSubjectsByCategoryAsync(int categoryId);
        Task<List<SubjectDto>> GetSubjectsByUserAsync(string userId);
        Task<IEnumerable<SubjectDto>> GetAllSubjectsAsync();
        Task<SubjectDto> CreateSubjectAsync(CreateSubjectRequest request);
        Task UpdateSubjectAsync(int id, CreateSubjectRequest request);
        Task DeleteSubjectAsync(int id);
    }
}