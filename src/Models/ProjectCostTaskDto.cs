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



#pragma warning disable CS8618

using System;

namespace ProjectManager.SDK.Models
{

    /// <summary>
    /// The task a project cost belongs to.
    /// </summary>
    public class ProjectCostTaskDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the task.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The name of the task.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The task&#39;s short ID, unique within the workspace.
        /// </summary>
        public string ShortId { get; set; }

        /// <summary>
        /// The task&#39;s WBS number within its project, such as 1.2.3.
        /// </summary>
        public string Wbs { get; set; }
    }
}
