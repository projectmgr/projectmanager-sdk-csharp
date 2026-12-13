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
    /// A workspace unit of measure for project costs, with the roles it holds in the workspace.
    /// Returned by the unit endpoints for the unit picker and editor; a cost&#39;s own unit carries only
    /// its id and name.
    /// </summary>
    public class ProjectCostUnitDetailDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the unit.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The name of the unit.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// True if this is the unit a cost gets when it&#39;s created without one. Exactly one unit in the
        /// workspace is the default.
        /// </summary>
        public bool? IsDefault { get; set; }

        /// <summary>
        /// True if this is the unit resource costs are measured in. Always Hour: the role can&#39;t be
        /// moved.
        /// </summary>
        public bool? IsResourceDefault { get; set; }

        /// <summary>
        /// True for Each and Hour, which every workspace has. They can&#39;t be renamed or deleted, but
        /// either can be made the default. When the unit holding the default is deleted, the role
        /// returns to Each.
        /// </summary>
        public bool? IsSystem { get; set; }
    }
}
