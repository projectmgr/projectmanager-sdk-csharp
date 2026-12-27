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



using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectManager.SDK.Models;


namespace ProjectManager.SDK.Interfaces
{
    /// <summary>
    /// API methods related to ProjectCostComment
    /// </summary>
    public interface IProjectCostCommentClient
    {

        /// <summary>
        /// Retrieve every comment written about a cost, oldest first. A closed Project&#39;s cost comments
        /// can still be retrieved.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        Task<AstroResult<ProjectCostCommentDto[]>> RetrieveProjectCostComments(Guid projectCostId);

        /// <summary>
        /// Adds a Markdown-formatted comment to a cost.
        ///
        /// Comments are formatted using [Markdown](https://www.markdownguide.org/) and users should be
        /// aware that HTML embedding is not permitted due to the risk of cross-site attacks and other
        /// embedding challenges.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost being commented upon</param>
        /// <param name="body">The Markdown-formatted text of the comment</param>
        Task<AstroResult<ProjectCostCommentDto>> CreateProjectCostComment(Guid projectCostId, ProjectCostCommentCreateDto body);

        /// <summary>
        /// Replaces the text of a comment on a cost. Only the comment&#39;s author can change it.
        ///
        /// Comments are formatted using [Markdown](https://www.markdownguide.org/) and users should be
        /// aware that HTML embedding is not permitted due to the risk of cross-site attacks and other
        /// embedding challenges.
        /// </summary>
        /// <param name="commentId">The unique identifier of the comment</param>
        /// <param name="body">The new Markdown-formatted text of the comment</param>
        Task<AstroResult<string>> UpdateProjectCostComment(Guid commentId, ProjectCostCommentUpdateDto body);

        /// <summary>
        /// Removes a comment from a cost. Only the comment&#39;s author can remove it.
        /// </summary>
        /// <param name="commentId">The unique identifier of the comment</param>
        Task<AstroResult<string>> RemoveProjectCostComment(Guid commentId);

        /// <summary>
        /// Adds the user&#39;s emoji reaction to a comment on a cost, such as &quot;:thumbsup:&quot; to like it. Adding
        /// an emoji the user has already reacted with changes nothing.
        /// </summary>
        /// <param name="commentId">The unique identifier of the comment</param>
        /// <param name="body">The shortcode of the emoji, including its colons</param>
        Task<AstroResult<string>> AddProjectCostCommentEmoji(Guid commentId, EmojiDto body);

        /// <summary>
        /// Removes the user&#39;s emoji reaction from a comment on a cost. Removing an emoji the user hasn&#39;t
        /// reacted with changes nothing.
        /// </summary>
        /// <param name="commentId">The unique identifier of the comment</param>
        /// <param name="body">The shortcode of the emoji, including its colons</param>
        Task<AstroResult<string>> RemoveProjectCostCommentEmoji(Guid commentId, EmojiDto body);
    }
}
