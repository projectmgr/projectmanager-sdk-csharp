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
using System.Net.Http;
using System.Threading.Tasks;
using ProjectManager.SDK.Interfaces;
using ProjectManager.SDK.Models;


namespace ProjectManager.SDK.Clients
{
    /// <summary>
    /// API methods related to ProjectCostCategory
    /// </summary>
    public class ProjectCostCategoryClient : IProjectCostCategoryClient
    {
        private readonly ProjectManagerClient _client;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProjectCostCategoryClient(ProjectManagerClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Retrieves every cost category in the workspace, ordered by name, with whether each is the
        /// default, the resource default or No Category. A workspace is given its initial categories
        /// the first time they are retrieved.
        /// </summary>
        public async Task<AstroResult<ProjectCostCategoryDetailDto[]>> RetrieveProjectCostCategories()
        {
            var url = $"/api/data/project-costs/categories";
            return await _client.Request<ProjectCostCategoryDetailDto[]>(HttpMethod.Get, url, null);
        }

        /// <summary>
        /// Creates a cost category in the workspace. Only Name is required, and it must not match
        /// another category&#39;s name, ignoring case. A new category is grey and holds neither default
        /// unless asked to; making it a default takes the role from the category that held it.
        /// </summary>
        /// <param name="body">The data used to create the category</param>
        public async Task<AstroResult<ProjectCostCategoryDetailDto>> CreateProjectCostCategory(ProjectCostCategoryCreateDto body)
        {
            var url = $"/api/data/project-costs/categories";
            return await _client.RequestWithBody<ProjectCostCategoryDetailDto>(HttpMethod.Post, url, null, body);
        }

        /// <summary>
        /// Renames or recolours a cost category, or makes it the default or the resource default. Only
        /// the values sent are changed. Making a category a default takes the role from the category
        /// that held it; costs keep their categories. No Category can&#39;t be renamed, but can be
        /// recoloured and made either default.
        /// </summary>
        /// <param name="categoryId">The unique identifier of the category</param>
        /// <param name="body">The values to change</param>
        public async Task<AstroResult<ProjectCostCategoryDetailDto>> UpdateProjectCostCategory(Guid categoryId, ProjectCostCategoryUpdateDto body)
        {
            var url = $"/api/data/project-costs/categories/{categoryId}";
            return await _client.RequestWithBody<ProjectCostCategoryDetailDto>(HttpMethod.Put, url, null, body);
        }

        /// <summary>
        /// Deletes a cost category. Every cost in it, on any Project, moves to No Category, and so does
        /// the default or resource default if the category held one. No Category can&#39;t be deleted.
        /// </summary>
        /// <param name="categoryId">The unique identifier of the category</param>
        public async Task<AstroResult<string>> DeleteProjectCostCategory(Guid categoryId)
        {
            var url = $"/api/data/project-costs/categories/{categoryId}";
            return await _client.Request<string>(HttpMethod.Delete, url, null);
        }
    }
}
