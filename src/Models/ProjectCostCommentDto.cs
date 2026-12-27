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
    /// A comment on a cost. Comments are formatted using [Markdown](https://www.markdownguide.org/)
    /// and users should be aware that HTML embedding is not permitted due to the risk of cross-site
    /// attacks and other embedding challenges.
    /// </summary>
    public class ProjectCostCommentDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of the comment.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The text of the comment, in Markdown format.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// The unique identifier of the user who wrote the comment.
        /// </summary>
        public Guid? AuthorId { get; set; }

        /// <summary>
        /// The name of the user who wrote the comment, or null if they are no longer in the workspace.
        /// </summary>
        public string AuthorName { get; set; }

        /// <summary>
        /// When the comment was written.
        /// </summary>
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// When the comment&#39;s text was last changed; the same as the create date if it never has been.
        /// Emoji reactions don&#39;t change it.
        /// </summary>
        public DateTime? ModifyDate { get; set; }

        /// <summary>
        /// The emoji reactions to the comment, each with the users who reacted with it. Empty if there
        /// are none.
        /// </summary>
        public DiscussionEmoji[] Emoji { get; set; }
    }
}
