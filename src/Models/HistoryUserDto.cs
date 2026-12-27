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
    /// The user who made a change in a history.
    /// </summary>
    public class HistoryUserDto : ApiModel
    {

        /// <summary>
        /// The user&#39;s resource id, or an empty id when the user can&#39;t be found.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Not set for a history; kept so the response keeps its existing fields.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The user&#39;s first name.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// The user&#39;s last name.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// The user&#39;s short display name.
        /// </summary>
        public string ShortName { get; set; }

        /// <summary>
        /// The user&#39;s initials, shown when they have no avatar.
        /// </summary>
        public string Initials { get; set; }

        /// <summary>
        /// The colour shown behind the user&#39;s initials, as a hex code.
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// The URL of the user&#39;s avatar image, if they have one.
        /// </summary>
        public string AvatarUrl { get; set; }

        /// <summary>
        /// Whether the user is active in the workspace.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Not set for a history; kept so the response keeps its existing fields.
        /// </summary>
        public Guid? ResourceId { get; set; }

        /// <summary>
        /// The id of the user who made the change, as recorded with it.
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Not set for a history; kept so the response keeps its existing fields.
        /// </summary>
        public decimal? PercentWork { get; set; }
    }
}
