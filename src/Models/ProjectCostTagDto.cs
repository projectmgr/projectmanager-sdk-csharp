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
    /// A workspace Tag on a project cost. Each cost can have zero, one or many tags to help you
    /// classify it.
    /// </summary>
    public class ProjectCostTagDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the Tag.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The name of the Tag.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The color that will be used to represent this Tag visually, in HTML RGB syntax such as
        /// `#0088FF`.
        /// </summary>
        public string Color { get; set; }
    }
}
