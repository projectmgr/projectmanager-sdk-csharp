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
    /// The data used to create a workspace unit of measure for project costs.
    ///
    /// Only Name is required. A new unit isn&#39;t the default unless asked to be.
    /// </summary>
    public class ProjectCostUnitCreateDto : ApiModel
    {

        /// <summary>
        /// The name of the unit, up to 50 characters. Required, and must not match the name of another
        /// unit in the workspace, ignoring case and surrounding spaces.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// True to make the new unit the default, the unit a cost gets when it&#39;s created without one.
        /// The unit that held the role loses it. Defaults to false.
        /// </summary>
        public bool? IsDefault { get; set; }
    }
}
