using EMS.DAL.Models;
using EMS.DAL.Repositories;
using EMS.Application.Contracts.Services;
using EMS.Application.Infrastructure.Exceptions;
using EMS.Application.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace EMS.Application.Services;

public sealed class SpeakerService(ISpeakerRepository speakers, IMemoryCache cache) : ISpeakerService
{
    private const string AllSpeakersCacheKey = "speakers:all";

    public async Task<SpeakerDto> AddAsync(CreateSpeakerRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new SpeakersDetails { SpeakerName = request.SpeakerName };
        await speakers.AddAsync(entity, cancellationToken);
        cache.Remove(AllSpeakersCacheKey);
        return new SpeakerDto(entity.SpeakerId, entity.SpeakerName);
    }

    public async Task DeleteAsync(Guid speakerId, CancellationToken cancellationToken = default)
    {
        if (await speakers.GetByIdAsync(speakerId, cancellationToken) is null)
            throw new NotFoundException("Speaker not found.");

        await speakers.DeleteAsync(speakerId, cancellationToken);
        cache.Remove(AllSpeakersCacheKey);
    }

    public async Task<IReadOnlyList<SpeakerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(AllSpeakersCacheKey, out IReadOnlyList<SpeakerDto>? cached) && cached is not null)
            return cached;

        var all = await speakers.GetAllAsync(cancellationToken);
        var dto = all
            .OrderBy(s => s.SpeakerName)
            .Select(s => new SpeakerDto(s.SpeakerId, s.SpeakerName))
            .ToList();

        cache.Set(AllSpeakersCacheKey, dto, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
        });

        return dto;
    }
}
