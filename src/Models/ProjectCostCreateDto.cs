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
    /// The data used to create an itemised cost on a Project.
    ///
    /// Only Name is required. Every other value has a default: Type is Planned, Quantity is 1,
    /// Unit Cost is 0, Date is today, and Unit and Category are the workspace&#39;s defaults. Tags,
    /// comments and files are added after the cost is created.
    /// </summary>
    public class ProjectCostCreateDto : ApiModel
    {

        /// <summary>
        /// Planned or Actual. Defaults to Planned.
        ///
        /// For a list of values, see `ProjectCostTypeValues`.
        /// </summary>
        public string CostType { get; set; }

        /// <summary>
        /// The name of this cost, up to 250 characters. Required.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// A description of this cost, in Markdown. It is stored exactly as sent.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// How many units this cost is for, from 0 to 99,999 with up to two decimal places.
        /// Defaults to 1.
        /// </summary>
        public decimal? Quantity { get; set; }

        /// <summary>
        /// The unique identifier of the cost unit. Defaults to the workspace&#39;s default unit.
        /// </summary>
        public Guid? UnitId { get; set; }

        /// <summary>
        /// The cost of one unit, from -90,000,000,000,000 to 90,000,000,000,000 with up to two decimal
        /// places. Defaults to 0. Quantity &#215; Unit Cost, rounded to two decimal places, must be within
        /// the same range.
        /// </summary>
        public decimal? UnitCost { get; set; }

        /// <summary>
        /// The unique identifier of the cost category. Defaults to the workspace&#39;s default category.
        /// </summary>
        public Guid? CategoryId { get; set; }

        /// <summary>
        /// The unique identifier of the task this cost belongs to. It must be a task in this project,
        /// which can be a summary task. Leave it empty for a cost on the project itself.
        /// </summary>
        public Guid? TaskId { get; set; }

        /// <summary>
        /// The unique identifier of the person this cost is for: any Resource in the workspace. It is
        /// a label only and doesn&#39;t change the unit cost.
        /// </summary>
        public Guid? ResourceId { get; set; }

        /// <summary>
        /// The date of this cost. Defaults to today.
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
