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
    /// The new text of a comment on a cost.
    /// </summary>
    public class ProjectCostCommentUpdateDto : ApiModel
    {

        /// <summary>
        /// The text that replaces the comment&#39;s, in Markdown format.
        ///
        /// Comments are formatted using [Markdown](https://www.markdownguide.org/) and users should be
        /// aware that HTML embedding is not permitted due to the risk of cross-site attacks and other
        /// embedding challenges.
        /// </summary>
        public string Text { get; set; }
    }
}
