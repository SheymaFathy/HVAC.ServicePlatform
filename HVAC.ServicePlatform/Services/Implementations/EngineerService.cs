using HVAC.ServicePlatform.Repositories.Interfaces;
using HVAC.ServicePlatform.Services.Interfaces;

public class EngineerService : IEngineerService
{
    private readonly IEngineerRepository _engineerRepo;

    public EngineerService(IEngineerRepository engineerRepo)
    {
        _engineerRepo = engineerRepo;
    }

    public async Task<int> GetEngineerIdByUserIdAsync(int userId)
    {
        var engineer = await _engineerRepo
            .GetByUserIdAsync(userId);

        if (engineer == null)
            throw new Exception("Engineer not found");

        return engineer.Id;
    }
}
