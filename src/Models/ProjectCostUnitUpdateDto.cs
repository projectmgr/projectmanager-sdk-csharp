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
    /// The changes to make to a workspace unit of measure for project costs. Only the values sent
    /// change; anything left out keeps its current value.
    /// </summary>
    public class ProjectCostUnitUpdateDto : ApiModel
    {

        /// <summary>
        /// The new name of the unit, up to 50 characters. It must not match the name of another unit
        /// in the workspace, ignoring case and surrounding spaces. Each and Hour can&#39;t be renamed.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// True to make this unit the default, the unit a cost gets when it&#39;s created without one.
        /// The unit that held the role loses it. False isn&#39;t accepted: the workspace always has a
        /// default, so the role is moved by making another unit the default.
        /// </summary>
        public bool? IsDefault { get; set; }
    }
}
