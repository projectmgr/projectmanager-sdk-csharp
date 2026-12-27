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
using System.Threading.Tasks;
using ProjectManager.SDK.Models;


namespace ProjectManager.SDK.Interfaces
{
    /// <summary>
    /// API methods related to ProjectCostTag
    /// </summary>
    public interface IProjectCostTagClient
    {

        /// <summary>
        /// Retrieve the Tags on a cost, by name. A closed Project&#39;s cost tags can still be retrieved.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        Task<AstroResult<ProjectCostTagDto[]>> RetrieveProjectCostTags(Guid projectCostId);

        /// <summary>
        /// Replaces the Tags on a cost with the Tags named. Names are matched with the workspace&#39;s Tags
        /// ignoring case, and a name the workspace doesn&#39;t have yet becomes a new Tag. An empty list
        /// removes every Tag from the cost.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The names of the Tags the cost should have</param>
        Task<AstroResult<ProjectCostTagDto[]>> ReplaceProjectCostTags(Guid projectCostId, NameDto[] body);

        /// <summary>
        /// Adds the Tags named to a cost, keeping the Tags it already has. Names are matched with the
        /// workspace&#39;s Tags ignoring case, and a name the workspace doesn&#39;t have yet becomes a new Tag.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The names of the Tags to add</param>
        Task<AstroResult<ProjectCostTagDto[]>> AddProjectCostTags(Guid projectCostId, NameDto[] body);

        /// <summary>
        /// Removes the Tags named from a cost. Names are matched ignoring case, and a name the cost
        /// doesn&#39;t have is ignored. The Tags themselves stay in the workspace.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="body">The names of the Tags to remove</param>
        Task<AstroResult<ProjectCostTagDto[]>> RemoveProjectCostTags(Guid projectCostId, NameDto[] body);
    }
}
