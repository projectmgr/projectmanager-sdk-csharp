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
    /// The person a project cost is for.
    /// </summary>
    public class ProjectCostResourceDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the Resource.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The Resource&#39;s display name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The Resource&#39;s first name.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// The Resource&#39;s last name.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// The Resource&#39;s short name.
        /// </summary>
        public string ShortName { get; set; }

        /// <summary>
        /// The Resource&#39;s initials, shown when there is no avatar.
        /// </summary>
        public string Initials { get; set; }

        /// <summary>
        /// The colour shown behind the Resource&#39;s initials.
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// The address of the Resource&#39;s avatar image.
        /// </summary>
        public string AvatarUrl { get; set; }

        /// <summary>
        /// The Resource&#39;s email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// False if the Resource has been deactivated.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
