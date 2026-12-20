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
    /// API methods related to ProjectCostHistory
    /// </summary>
    public class ProjectCostHistoryClient : IProjectCostHistoryClient
    {
        private readonly ProjectManagerClient _client;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProjectCostHistoryClient(ProjectManagerClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Retrieve the history of a cost, newest change first. Names are shown as they were when each
        /// change was made, so a unit, category, task or person renamed or deleted since still reads as it
        /// did. A closed Project&#39;s cost history can still be retrieved.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        public async Task<AstroResult<EntityHistoryDto[]>> RetrieveProjectCostHistory(Guid projectCostId)
        {
            var url = $"/api/data/project-costs/{projectCostId}/history";
            return await _client.Request<EntityHistoryDto[]>(HttpMethod.Get, url, null);
        }
    }
}
