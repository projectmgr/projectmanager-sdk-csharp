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
    /// A file attached to a project cost.
    /// </summary>
    public class ProjectCostFileDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the file.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The name of the file.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The address to download the file from.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// When the file was attached.
        /// </summary>
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// The type of the file.
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// A readable label for the type of the file.
        /// </summary>
        public string FileTypeLabel { get; set; }

        /// <summary>
        /// The size of the file, in bytes.
        /// </summary>
        public int? Size { get; set; }
    }
}
