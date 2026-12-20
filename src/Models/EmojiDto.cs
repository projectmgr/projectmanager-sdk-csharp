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
    /// An emoji the user adds to or removes from a discussion comment as their reaction.
    /// </summary>
    public class EmojiDto : ApiModel
    {

        /// <summary>
        /// The emoji&#39;s shortcode, including its colons, for example &quot;:thumbsup:&quot;.
        /// </summary>
        public string Name { get; set; }
    }
}
