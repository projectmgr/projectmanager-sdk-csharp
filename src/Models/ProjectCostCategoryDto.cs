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
    /// A workspace category for project costs, such as Materials or Travel.
    /// </summary>
    public class ProjectCostCategoryDto : ApiModel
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
    }
}
