using pc27426u202323562.API.Contexts.Agency.Domain.Commands;
using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;

namespace pc27426u202323562.API.Contexts.Agency.Domain.Services;

public interface IAgentCommandService
{
    Task<Agent> Handle(CreateAgentCommand command);
}