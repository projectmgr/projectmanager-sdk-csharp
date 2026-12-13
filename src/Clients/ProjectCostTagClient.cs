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
    /// API methods related to ProjectCostTag
    /// </summary>
    public class ProjectCostTagClient : IProjectCostTagClient
    {
        private readonly ProjectManagerClient _client;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProjectCostTagClient(ProjectManagerClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Retrieve the Tags on a cost, by name. A closed Project&#39;s cost tags can still be retrieved.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        public async Task<AstroResult<ProjectCostTagDto[]>> RetrieveProjectCostTags(Guid projectCostId)
        {
            var url = $"/api/data/project-costs/{projectCostId}/tags";
            return await _client.Request<ProjectCostTagDto[]>(HttpMethod.Get, url, null);
        }

        /// <summary>
        /// Replaces the Tags on a cost with the Tags named. Names are matched with the workspace&#39;s Tags
        /// ignoring case, and a name the workspace doesn&#39;t have yet becomes a new Tag. An empty list
        /// removes every Tag from the cost.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The names of the Tags the cost should have</param>
        public async Task<AstroResult<ProjectCostTagDto[]>> ReplaceProjectCostTags(Guid projectCostId, NameDto[] body)
        {
            var url = $"/api/data/project-costs/{projectCostId}/tags";
            return await _client.RequestWithBody<ProjectCostTagDto[]>(HttpMethod.Post, url, null, body);
        }

        /// <summary>
        /// Adds the Tags named to a cost, keeping the Tags it already has. Names are matched with the
        /// workspace&#39;s Tags ignoring case, and a name the workspace doesn&#39;t have yet becomes a new Tag.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The names of the Tags to add</param>
        public async Task<AstroResult<ProjectCostTagDto[]>> AddProjectCostTags(Guid projectCostId, NameDto[] body)
        {
            var url = $"/api/data/project-costs/{projectCostId}/tags";
            return await _client.RequestWithBody<ProjectCostTagDto[]>(HttpMethod.Put, url, null, body);
        }

        /// <summary>
        /// Removes the Tags named from a cost. Names are matched ignoring case, and a name the cost
        /// doesn&#39;t have is ignored. The Tags themselves stay in the workspace.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The names of the Tags to remove</param>
        public async Task<AstroResult<ProjectCostTagDto[]>> RemoveProjectCostTags(Guid projectCostId, NameDto[] body)
        {
            var url = $"/api/data/project-costs/{projectCostId}/tags";
            return await _client.RequestWithBody<ProjectCostTagDto[]>(HttpMethod.Delete, url, null, body);
        }
    }
}
