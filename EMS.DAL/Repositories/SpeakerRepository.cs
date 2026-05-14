using EMS.DAL.Data;
using EMS.DAL.Models;

namespace EMS.DAL.Repositories;

public class SpeakerRepository(EmsDbContext context) : Repository<SpeakersDetails>(context), ISpeakerRepository;
