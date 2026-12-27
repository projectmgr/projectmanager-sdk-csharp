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
    /// API methods related to ProjectCostFile
    /// </summary>
    public class ProjectCostFileClient : IProjectCostFileClient
    {
        private readonly ProjectManagerClient _client;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProjectCostFileClient(ProjectManagerClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Retrieve the files attached to a cost, oldest first. Files that have been deleted, or that
        /// failed the virus scan, are left out. A closed Project&#39;s cost files can still be retrieved.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        public async Task<AstroResult<ProjectCostFileDto[]>> RetrieveProjectCostFiles(Guid projectCostId)
        {
            var url = $"/api/data/project-costs/{projectCostId}/files";
            return await _client.Request<ProjectCostFileDto[]>(HttpMethod.Get, url, null);
        }

        /// <summary>
        /// Uploads a file and attaches it to a cost. The file is stored in the Project&#39;s default folder.
        ///
        /// When you upload a File, please allow a few moments for the File to be processed and verified.
        /// ProjectManager may reject File uploads that contain problems such as malware. Once a File has
        /// completed the upload process, you may retrieve it using the DownloadFile API.
        /// </summary>
        /// <param name="projectCostId">The unique identifier of the cost</param>
        /// <param name="fileName">The full path of a file to upload to the API</param>
        /// <param name="fileBytes">The contents of the file to upload as a `byte[]` array</param>
        public async Task<AstroResult<ProjectCostFileDto>> UploadProjectCostFile(Guid projectCostId, string fileName, byte[] fileBytes)
        {
            var url = $"/api/data/project-costs/{projectCostId}/files";
            return await _client.RequestWithFile<ProjectCostFileDto>(HttpMethod.Post, url, null, fileBytes, fileName);
        }
    }
}
