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
    /// API methods related to ProjectCost
    /// </summary>
    public class ProjectCostClient : IProjectCostClient
    {
        private readonly ProjectManagerClient _client;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProjectCostClient(ProjectManagerClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Retrieve the costs of the specified Project: the costs entered on the Project and its Tasks,
        /// and the resource costs that come from people&#39;s allocations and timesheets. A closed Project&#39;s
        /// costs can still be retrieved. To retrieve the costs of one Task, filter by its `taskId`.
        ///
        /// Each cost carries the ids of its unit, category, Task and person, and its numbers of comments
        /// and files. The related objects themselves can be included with the `include` parameter.
        ///
        /// The `QueryProjectCosts` API uses Gridify-style querying. For a full description of query rules, see
        /// [Querying Tutorial](https://developer.projectmanager.com/getting-started/querying-tutorial).  When querying
        /// for costs, you can use filters, sorting, pagination, and you can also request additional
        /// data to be included in the API result.  The QueryProjectCosts API returns a maximum of 1000 results per
        /// request as a single page.  To retrieve all costs for a Project, you must fetch pages starting with the
        /// number 1 until a page has fewer costs than the page size.
        /// </summary>
        /// <param name="projectId">The unique identifier of the Project</param>
        /// <param name="filter">A Gridify formatted filter used to search by `name`, `costType`, `costSource`, `resourceId`, `costDate`, `categoryId`, `taskId`, `isBillable`, `isReimbursable` and/or `tagId`. `name` is matched case-insensitively. `costType` is `Planned` or `Actual`, and `costSource` is `ItemisedCost` or `ResourceCost`. `costDate` is a date in the form `yyyy-MM-dd`. `taskId` matches the costs on that Task; `taskId=null` matches the costs on the Project itself, and `taskId!=null` the costs on any Task. `tagId` matches costs that have that tag.</param>
        /// <param name="sort">A Gridify formatted ordering used to sort by `name`, `costType`, `costSource`, `costDate`, `quantity`, `unitCost`, `totalCost`, `unit.name`, `category.name`, `isBillable`, `isReimbursable`, `createDate`, `modifyDate` and/or `id`. Defaults to `costDate asc`. Costs that sort the same are always in order of `id`, so pages are stable.</param>
        /// <param name="include">A comma separated list of additional data to include in each result: `unit`, `category`, `tags`, `files`, `comments`, `task` and/or `resource`. Nothing is included by default. The numbers of comments and files are always included.</param>
        /// <param name="page">The page number to retrieve, starting at 1. Defaults to 1.</param>
        /// <param name="pageSize">The number of costs, no less than 1 or more than 1000, per page. Defaults to 1000.</param>
        public async Task<AstroResult<ProjectCostDto[]>> QueryProjectCosts(Guid projectId, string filter = null, string sort = null, string include = null, int? page = null, int? pageSize = null)
        {
            var url = $"/api/data/project-costs/projects/{projectId}";
            var options = new Dictionary<string, object>();
            if (filter != null) { options["filter"] = filter; }
            if (sort != null) { options["sort"] = sort; }
            if (include != null) { options["include"] = include; }
            if (page != null) { options["page"] = page; }
            if (pageSize != null) { options["pageSize"] = pageSize; }
            return await _client.Request<ProjectCostDto[]>(HttpMethod.Get, url, options);
        }

        /// <summary>
        /// Creates an itemised cost on the specified Project.
        ///
        /// Only Name is required. Type defaults to Planned, Quantity to 1, Unit Cost to 0, Date to today,
        /// and Unit and Category to the workspace&#39;s defaults. A cost can be on one of the Project&#39;s
        /// Tasks, a summary Task included, and can name a person in the workspace. Tags, comments and
        /// files are added once the cost exists. Requires edit access to the Project.
        ///
        /// The created cost is returned with every expansion: its unit, category, tags, files,
        /// comments, task and person.
        /// </summary>
        /// <param name="projectId">The unique identifier of the Project</param>
        /// <param name="body">The data used to create the cost</param>
        public async Task<AstroResult<ProjectCostDto>> CreateProjectCost(Guid projectId, ProjectCostCreateDto body)
        {
            var url = $"/api/data/project-costs/projects/{projectId}";
            return await _client.RequestWithBody<ProjectCostDto>(HttpMethod.Post, url, null, body);
        }

        /// <summary>
        /// Retrieves a single cost by its unique identifier: a cost entered on a Project or one of its
        /// Tasks, or a resource cost that comes from a person&#39;s allocations or timesheets. A cost on a
        /// closed Project can still be retrieved.
        ///
        /// The cost is returned with every expansion: its unit, category, tags, files, comments, task
        /// and person, and its numbers of comments and files.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        public async Task<AstroResult<ProjectCostDto>> RetrieveProjectCost(Guid projectCostId)
        {
            var url = $"/api/data/project-costs/{projectCostId}";
            return await _client.Request<ProjectCostDto>(HttpMethod.Get, url, null);
        }

        /// <summary>
        /// Updates a cost. On a resource cost, whose values come from its person&#39;s allocations or
        /// time, only the category, billable and reimbursable can be changed; any other value sent must
        /// be the one it already has.
        ///
        /// Only the values sent are changed; anything left out keeps its current value. Changing the
        /// Task moves the cost to another of its Project&#39;s Tasks, which can be a summary Task. Send
        /// the Task as null to move the cost to the Project itself, the person as null to remove them,
        /// and an empty description to remove it. A cost&#39;s type can&#39;t be changed, and its tags,
        /// comments and files are managed separately. Requires edit access to the cost&#39;s Project,
        /// which can&#39;t be closed.
        ///
        /// The updated cost is returned with every expansion: its unit, category, tags, files,
        /// comments, task and person.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The values to change</param>
        public async Task<AstroResult<ProjectCostDto>> UpdateProjectCost(Guid projectCostId, ProjectCostUpdateDto body)
        {
            var url = $"/api/data/project-costs/{projectCostId}";
            return await _client.RequestWithBody<ProjectCostDto>(HttpMethod.Put, url, null, body);
        }

        /// <summary>
        /// Deletes an itemised cost. Resource costs can&#39;t be deleted here: they come and go with
        /// people&#39;s allocations and timesheets.
        ///
        /// Restoring an earlier version of the Project brings a deleted cost back. Requires edit
        /// access to the cost&#39;s Project, which can&#39;t be closed.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        public async Task<AstroResult<string>> DeleteProjectCost(Guid projectCostId)
        {
            var url = $"/api/data/project-costs/{projectCostId}";
            return await _client.Request<string>(HttpMethod.Delete, url, null);
        }
    }
}
