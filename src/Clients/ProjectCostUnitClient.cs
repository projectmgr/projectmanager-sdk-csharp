/***
 * ProjectManager API for C#
 *
 * (c) ProjectManager.com, Inc.
 *
 * For the full copyright and license information, please view the LICENSE
 * file that was distributed with this source code.
 *
 * @author     ProjectManager.com <support@projectmanager.com>
 * @copyright  ProjectManager.com, Inc.
 * @link       https://github.com/projectmgr/projectmanager-sdk-csharp
 */



using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using ProjectManager.SDK.Interfaces;
using ProjectManager.SDK.Models;


namespace ProjectManager.SDK.Clients
{
    /// <summary>
    /// API methods related to ProjectCostUnit
    /// </summary>
    public class ProjectCostUnitClient : IProjectCostUnitClient
    {
        private readonly ProjectManagerClient _client;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProjectCostUnitClient(ProjectManagerClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Retrieves every cost unit in the workspace, ordered by name, with whether each is the
        /// default, the resource default (Hour) or a system unit (Each and Hour). A workspace is given
        /// its initial units the first time they are retrieved.
        /// </summary>
        public async Task<AstroResult<ProjectCostUnitDetailDto[]>> RetrieveProjectCostUnits()
        {
            var url = $"/api/data/project-costs/units";
            return await _client.Request<ProjectCostUnitDetailDto[]>(HttpMethod.Get, url, null);
        }

        /// <summary>
        /// Creates a cost unit in the workspace. Only Name is required, and it must not match another
        /// unit&#39;s name, ignoring case. A new unit isn&#39;t the default unless asked to be; making it the
        /// default takes the role from the unit that held it.
        /// </summary>
        /// <param name="body">The data used to create the unit</param>
        public async Task<AstroResult<ProjectCostUnitDetailDto>> CreateProjectCostUnit(ProjectCostUnitCreateDto body)
        {
            var url = $"/api/data/project-costs/units";
            return await _client.RequestWithBody<ProjectCostUnitDetailDto>(HttpMethod.Post, url, null, body);
        }

        /// <summary>
        /// Renames a cost unit, or makes it the default. Only the values sent are changed. Making a
        /// unit the default takes the role from the unit that held it; costs keep their units. Each and
        /// Hour can&#39;t be renamed, but either can be made the default.
        /// </summary>
        /// <param name="unitId">The unique identifier of the unit</param>
        /// <param name="body">The values to change</param>
        public async Task<AstroResult<ProjectCostUnitDetailDto>> UpdateProjectCostUnit(Guid unitId, ProjectCostUnitUpdateDto body)
        {
            var url = $"/api/data/project-costs/units/{unitId}";
            return await _client.RequestWithBody<ProjectCostUnitDetailDto>(HttpMethod.Put, url, null, body);
        }

        /// <summary>
        /// Deletes a cost unit. Every cost in it, on any Project, moves to the default unit. If the
        /// unit was the default, the role returns to Each and the costs move there. Each and Hour can&#39;t
        /// be deleted.
        /// </summary>
        /// <param name="unitId">The unique identifier of the unit</param>
        public async Task<AstroResult<string>> DeleteProjectCostUnit(Guid unitId)
        {
            var url = $"/api/data/project-costs/units/{unitId}";
            return await _client.Request<string>(HttpMethod.Delete, url, null);
        }
    }
}
