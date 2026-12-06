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
    /// The values a history line records.
    /// </summary>
    public class HistoryDataDto : ApiModel
    {

        /// <summary>
        /// The value before the change, or null when there was none.
        /// </summary>
        public object From { get; set; }

        /// <summary>
        /// The value after the change, or null when there is none.
        /// </summary>
        public object To { get; set; }

        /// <summary>
        /// Extra detail some lines carry, such as the date of the project version a restore went back
        /// to.
        /// </summary>
        public object Type { get; set; }
    }
}
