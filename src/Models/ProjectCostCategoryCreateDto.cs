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
    /// The data used to create a workspace category for project costs.
    ///
    /// Only Name is required. A new category is grey and holds neither default unless asked to.
    /// </summary>
    public class ProjectCostCategoryCreateDto : ApiModel
    {

        /// <summary>
        /// The name of the category, up to 250 characters. Required, and must not match the name of
        /// another category in the workspace, ignoring case and surrounding spaces.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The colour the category is shown in. Defaults to Grey.
        ///
        /// For a list of values, see `ProjectCostCategoryColourValues`.
        /// </summary>
        public string Colour { get; set; }

        /// <summary>
        /// True to make the new category the default, the category a cost gets when it&#39;s created
        /// without one. The category that held the role loses it. Defaults to false.
        /// </summary>
        public bool? IsDefault { get; set; }

        /// <summary>
        /// True to make the new category the resource default, the category new resource costs get.
        /// The category that held the role loses it. Defaults to false.
        /// </summary>
        public bool? IsResourceDefault { get; set; }
    }
}
