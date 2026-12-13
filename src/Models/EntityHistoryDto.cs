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
    /// One line of an item&#39;s change history: what changed, how, who changed it and when.
    /// </summary>
    public class EntityHistoryDto : ApiModel
    {

        /// <summary>
        /// The line&#39;s id, unique within one history. Lines worked out from events rather than stored,
        /// such as a project cost&#39;s, have negative ids.
        /// </summary>
        public int64? Id { get; set; }

        /// <summary>
        /// What changed: the field or part of the item, such as name, quantity or tag.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// How it changed, such as created, changed, added, removed, deleted or restored.
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// The values before and after the change.
        /// </summary>
        public HistoryDataDto Data { get; set; }

        /// <summary>
        /// The user who made the change.
        /// </summary>
        public HistoryUserDto Modifier { get; set; }

        /// <summary>
        /// When the change was made, in UTC.
        /// </summary>
        public DateTime? Date { get; set; }

        /// <summary>
        /// The application that made the change, when it was made through the API.
        /// </summary>
        public string ApplicationName { get; set; }

        /// <summary>
        /// The id of the API key that made the change, when it was made through the API.
        /// </summary>
        public Guid? TokenId { get; set; }

        /// <summary>
        /// The name of the API key that made the change, when it was made through the API.
        /// </summary>
        public string TokenName { get; set; }
    }
}
