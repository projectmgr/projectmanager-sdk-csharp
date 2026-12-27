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
    /// The changes to make to an itemised cost.
    ///
    /// Only the values sent are changed; anything left out keeps its current value. The task and the
    /// person can be cleared by sending them as null, and the description by sending it empty. A
    /// cost&#39;s type can&#39;t be changed, and its tags, comments and files are managed separately.
    /// </summary>
    public class ProjectCostUpdateDto : ApiModel
    {

        /// <summary>
        /// The name of this cost, up to 250 characters. It can&#39;t be empty.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// A description of this cost, in Markdown. It is stored exactly as sent; send an empty
        /// description to remove it.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// How many units this cost is for, from 0 to 99,999 with up to two decimal places.
        /// </summary>
        public decimal? Quantity { get; set; }

        /// <summary>
        /// The unique identifier of the cost unit.
        /// </summary>
        public Guid? UnitId { get; set; }

        /// <summary>
        /// The cost of one unit, from -90,000,000,000,000 to 90,000,000,000,000 with up to two decimal
        /// places. Quantity &#215; Unit Cost, rounded to two decimal places, must be within the same range,
        /// with whichever of the two is not sent taken from the cost as it is.
        /// </summary>
        public decimal? UnitCost { get; set; }

        /// <summary>
        /// The unique identifier of the cost category.
        /// </summary>
        public Guid? CategoryId { get; set; }

        /// <summary>
        /// The unique identifier of the task this cost belongs to. It must be a task in the cost&#39;s
        /// project, which can be a summary task. Send null to move the cost to the project itself.
        /// </summary>
        public Guid? TaskId { get; set; }

        /// <summary>
        /// The unique identifier of the person this cost is for: any Resource in the workspace. It is
        /// a label only and doesn&#39;t change the unit cost. Send null to remove the person.
        /// </summary>
        public Guid? ResourceId { get; set; }

        /// <summary>
        /// The date of this cost.
        ///
        /// This is a date-only field stored as a string in ISO 8601 (YYYY-MM-DD) format.
        /// </summary>
        public string CostDate { get; set; }

        /// <summary>
        /// True if this cost can be billed to the customer.
        /// </summary>
        public bool? IsBillable { get; set; }

        /// <summary>
        /// True if this cost should be reimbursed to whoever paid it.
        /// </summary>
        public bool? IsReimbursable { get; set; }
    }
}
