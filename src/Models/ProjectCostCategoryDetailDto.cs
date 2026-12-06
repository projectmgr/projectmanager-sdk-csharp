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
    /// A workspace category for project costs, with the roles it holds in the workspace. Returned by
    /// the category endpoints for the category picker and editor; a cost&#39;s own category carries only
    /// its id, name and colour.
    /// </summary>
    public class ProjectCostCategoryDetailDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the category.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The name of the category.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The colour the category is shown in.
        ///
        /// For a list of values, see `ProjectCostCategoryColourValues`.
        /// </summary>
        public string Colour { get; set; }

        /// <summary>
        /// True if this is the category a cost gets when it&#39;s created without one. Exactly one
        /// category in the workspace is the default.
        /// </summary>
        public bool? IsDefault { get; set; }

        /// <summary>
        /// True if this is the category new resource costs get. Exactly one category in the workspace
        /// is the resource default.
        /// </summary>
        public bool? IsResourceDefault { get; set; }

        /// <summary>
        /// True for &quot;No Category&quot;, which every workspace has. It can&#39;t be renamed or deleted, but it
        /// can be given a colour and made the default or the resource default. A deleted category&#39;s
        /// costs, and any default it held, move to it.
        /// </summary>
        public bool? IsSystem { get; set; }
    }
}
