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
    /// The changes to make to a workspace category for project costs. Only the values sent change;
    /// anything left out keeps its current value.
    /// </summary>
    public class ProjectCostCategoryUpdateDto : ApiModel
    {

        /// <summary>
        /// The new name of the category, up to 250 characters. It must not match the name of another
        /// category in the workspace, ignoring case and surrounding spaces. &quot;No Category&quot; can&#39;t be
        /// renamed.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The colour the category is shown in.
        ///
        /// For a list of values, see `ProjectCostCategoryColourValues`.
        /// </summary>
        public string Colour { get; set; }

        /// <summary>
        /// True to make this category the default, the category a cost gets when it&#39;s created without
        /// one. The category that held the role loses it. False isn&#39;t accepted: the workspace always
        /// has a default, so the role is moved by making another category the default.
        /// </summary>
        public bool? IsDefault { get; set; }

        /// <summary>
        /// True to make this category the resource default, the category new resource costs get.
        /// Existing resource costs keep their category. The category that held the role loses it.
        /// False isn&#39;t accepted: the workspace always has a resource default, so the role is moved by
        /// making another category the resource default.
        /// </summary>
        public bool? IsResourceDefault { get; set; }
    }
}
