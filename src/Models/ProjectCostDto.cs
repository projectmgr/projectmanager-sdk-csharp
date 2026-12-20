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
    /// A cost on a Project: a planned or actual amount, optionally on one of the project&#39;s tasks.
    ///
    /// The related unit, category, task, person, tags, comments and files are given by id, or are
    /// left out. Each can be included in full as an expansion; an expansion that wasn&#39;t requested is
    /// left out of the response. The numbers of comments and files are always included.
    /// </summary>
    public class ProjectCostDto : ApiModel
    {

        /// <summary>
        /// The unique identifier of this cost.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// The unique identifier of the project this cost belongs to.
        /// </summary>
        public Guid? ProjectId { get; set; }

        /// <summary>
        /// Planned or Actual.
        ///
        /// For a list of values, see `ProjectCostTypeValues`.
        /// </summary>
        public string CostType { get; set; }

        /// <summary>
        /// ItemisedCost for a cost entered by a user, or ResourceCost for one that comes from a person&#39;s
        /// allocations or timesheets.
        ///
        /// For a list of values, see `ProjectCostSourceValues`.
        /// </summary>
        public string CostSource { get; set; }

        /// <summary>
        /// The name of this cost.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// A description of this cost, in Markdown. Empty when the cost has none.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// How many units this cost is for.
        /// </summary>
        public decimal? Quantity { get; set; }

        /// <summary>
        /// The unique identifier of the cost unit.
        /// </summary>
        public Guid? UnitId { get; set; }

        /// <summary>
        /// The cost of one unit.
        /// </summary>
        public decimal? UnitCost { get; set; }

        /// <summary>
        /// Quantity multiplied by Unit Cost, rounded to two decimal places.
        /// </summary>
        public decimal? TotalCost { get; set; }

        /// <summary>
        /// The unique identifier of the cost category.
        /// </summary>
        public Guid? CategoryId { get; set; }

        /// <summary>
        /// The unique identifier of the task this cost belongs to, or null for a cost on the project
        /// itself.
        /// </summary>
        public Guid? TaskId { get; set; }

        /// <summary>
        /// The unique identifier of the person this cost is for, if any.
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

        /// <summary>
        /// The unique identifier of the user who created this cost.
        /// </summary>
        public Guid? CreateBy { get; set; }

        /// <summary>
        /// When this cost was created.
        /// </summary>
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// The unique identifier of the user who last changed this cost.
        /// </summary>
        public Guid? ModifyBy { get; set; }

        /// <summary>
        /// When this cost was last changed.
        /// </summary>
        public DateTime? ModifyDate { get; set; }

        /// <summary>
        /// The number of comments on this cost. Always included, whether or not the comments are.
        /// </summary>
        public int? CommentCount { get; set; }

        /// <summary>
        /// The number of files attached to this cost. Always included, whether or not the files are.
        /// </summary>
        public int? FileCount { get; set; }

        /// <summary>
        /// The cost unit. Only included with the `unit` expansion.
        /// </summary>
        public ProjectCostUnitDto Unit { get; set; }

        /// <summary>
        /// The cost category. Only included with the `category` expansion.
        /// </summary>
        public ProjectCostCategoryDto Category { get; set; }

        /// <summary>
        /// The workspace tags on this cost, with their names and colors. Only included with the
        /// `tags` expansion.
        /// </summary>
        public ProjectCostTagDto[] Tags { get; set; }

        /// <summary>
        /// The files attached to this cost. Only included with the `files` expansion.
        /// </summary>
        public ProjectCostFileDto[] Files { get; set; }

        /// <summary>
        /// The comments on this cost, oldest first. Only included with the `comments` expansion.
        /// </summary>
        public ProjectCostCommentDto[] Comments { get; set; }

        /// <summary>
        /// The task this cost belongs to, if any. Only included with the `task` expansion.
        /// </summary>
        public ProjectCostTaskDto Task { get; set; }

        /// <summary>
        /// The person this cost is for, if any. Only included with the `resource` expansion.
        /// </summary>
        public ProjectCostResourceDto Resource { get; set; }
    }
}
