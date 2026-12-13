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
    /// API methods related to ProjectCostHistory
    /// </summary>
    public interface IProjectCostHistoryClient
    {

        /// <summary>
        /// Retrieve the history of a cost, newest change first. Names are shown as they were when each
        /// change was made, so a unit, category, task or person renamed or deleted since still reads as it
        /// did. A closed Project&#39;s cost history can still be retrieved.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        Task<AstroResult<EntityHistoryDto[]>> RetrieveProjectCostHistory(Guid projectCostId);
    }
}
