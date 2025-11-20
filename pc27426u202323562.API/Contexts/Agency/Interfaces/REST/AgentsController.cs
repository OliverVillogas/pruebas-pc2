using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using pc27426u202323562.API.Contexts.Agency.Domain.Exceptions;
using pc27426u202323562.API.Contexts.Agency.Domain.Services;
using pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Resources;
using pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Transform;

namespace pc27426u202323562.API.Contexts.Agency.Interfaces.REST;

/// <summary>
///     REST API Controller for managing FinanSecure Agents.
/// </summary>
/// <remarks>
///     Author: Oliver Villogas Medina
/// </remarks>
[ApiController]
[Produces(MediaTypeNames.Application.Json)]
public class AgentsController(IAgentCommandService agentCommandService) : ControllerBase
{
    /// <summary>
    ///     Registers a new Agent in the system.
    /// </summary>
    /// <remarks>
    ///     Creates a new Agent, enforcing all FinanSecure business rules (R1, R4, R5).
    ///     The response includes the generated ID and AgentId.
    ///     Example Request:
    ///     POST /api/v1/agents
    ///     {
    ///     "representativeFirstName": "John",
    ///     "representativeLastName": "Doe",
    ///     "contactPhone": "+1 (555) 123-4567",
    ///     "contactEmail": "john.doe@finansecure.com",
    ///     "companyName": "Global Solutions Inc.",
    ///     "city": "Toronto",
    ///     "provinceOrState": "Ontario",
    ///     "countryOrRegion": "Canada"
    ///     }
    /// </remarks>
    /// <param name="resource">Agent creation data.</param>
    /// <returns>The created Agent resource with its generated ID.</returns>
    /// <response code="201">Success: Returns the created Agent resource (id and agentId generated).</response>
    /// <response code="400">Error: Invalid input data (e.g., Email/Phone format or missing required fields).</response>
    /// <response code="409">Error: Business rule violation (R1, R4, or R5).</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [Route("/api/v1/agents")]
    [ProducesResponseType(typeof(AgentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAgent([FromBody] CreateAgentResource resource)
    {
        try
        {
            var agent = await agentCommandService.Handle(
                CreateAgentCommandFromResourceAssembler.ToCommandFromResource(resource)
            );

            var agentResource = AgentResourceFromEntityAssembler.ToResourceFromEntity(agent);

            return StatusCode(StatusCodes.Status201Created, agentResource);
        }

        catch (DuplicateAgentContactException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (PhoneLimitExceededException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (RegionLimitExceededException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred while creating the Agent.", detail = ex.Message });
        }
    }
}