using Tabu.DTOs.Languages;

namespace Tabu.Services.Abstracts
{
    public interface ILanguageService
    {
        Task<IEnumerable<LanguageGetDto>> GetAllAsync();
        Task <LanguageGetDto>CetByCode(string code);
        Task CreateAsync(LanguageCreateDTO dto);
        Task DeleteAsync(string code);
        Task UpdateAsync(string code, LanguageUpdateDto dto);

    }
}
