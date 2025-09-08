using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using log4net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using OfficeOpenXml;
using SnowSyncCore.CustomAttributes;
using SnowSyncCore.ViewModels;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.ServiceNow.UserSync;

namespace SnowSyncCore.Controllers
{
    public class UserSyncController : Controller
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        private IWebHostEnvironment _hostingEnvironment;

        public UserSyncController(IWebHostEnvironment env)
        {
            _hostingEnvironment = env;
        }

        public IActionResult Overview()
        {
            RemedyImportViewModel model = new RemedyImportViewModel();
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                List<SelectListItem> stageIdList = ctx.UserCoreStaging.Select(x => new SelectListItem { Text = x.StageId.ToString(), Value = x.StageId.ToString() }).Distinct().ToList();
                model.StageIdList = stageIdList;
            }
         
            return View(model);
        }

        [HttpPost]
        [DisableFormValueModelBinding]
        [RequestSizeLimit(10L * 1024L * 1024L * 1024L)] 
        [RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        public JsonResult RemedyUploader(CancellationToken cancellationToken)
        {
            RemedyImportViewModel model = new RemedyImportViewModel();

            var file = Request.Form.Files.First();

            string fileName = $"{_hostingEnvironment.WebRootPath}\\files\\{file.FileName}";
            using (FileStream fileStream = System.IO.File.Create(fileName))
            {
                //file.CopyToAsync(fileStream, cancellationToken);
                file.CopyTo(fileStream);
                fileStream.Flush();

                List<UserCoreStaging> remdeyUserStaging = new List<UserCoreStaging>();

                using (var package = new ExcelPackage(fileStream))
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    package.Load(fileStream);
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension.Rows;

                    List<string> ColumnNames = new List<string>();
                    for (int i = 1; i <= worksheet.Dimension.End.Column; i++)
                    {
                        ColumnNames.Add(worksheet.Cells[1, i].Value.ToString()); // 1 = First Row, i = Column Number
                    }

                    using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                    {
                        Guid stageId = Guid.NewGuid();

                        for (int row = 2; row <= rowCount; row++)
                        {
                            UserCoreStaging userCoreStaging = new UserCoreStaging();

                            userCoreStaging.Id = Guid.NewGuid();
                            userCoreStaging.StageId = stageId;
                            userCoreStaging.Source = EnumHelper.GetDescriptionFromEnum(UserCoreSourceEnum.Remedy);
                            userCoreStaging.Created = DateTime.Now;

                            int mandantIdx = ColumnNames.FindIndex(x => x == "Mandant") + 1;
                            userCoreStaging.Mandant = worksheet.Cells[row, mandantIdx].Value?.ToString().Trim();

                            int kumsNrIdx = ColumnNames.FindIndex(x => x == "KUMS_NR") + 1;
                            userCoreStaging.KumsNr = worksheet.Cells[row, kumsNrIdx].Value?.ToString().Trim();

                            int companyIdx = ColumnNames.FindIndex(x => x == "Firma_Upper") + 1;
                            userCoreStaging.Company = worksheet.Cells[row, companyIdx].Value?.ToString().Trim();

                            int subCompanyIdx = ColumnNames.FindIndex(x => x == "Sub_Firma") + 1;
                            userCoreStaging.SubCompany = worksheet.Cells[row, subCompanyIdx].Value?.ToString().Trim();

                            int lastNameIdx = ColumnNames.FindIndex(x => x == "Familienname") + 1;
                            var lastName = worksheet.Cells[row, lastNameIdx].Value?.ToString().Trim().ToLower();
                            if (lastName != null)
                            {
                                userCoreStaging.LastName = $"{char.ToUpper(lastName[0])}{lastName.Substring(1)}";
                            }

                            int firstNameIdx = ColumnNames.FindIndex(x => x == "Vorname") + 1;
                            var firstName = worksheet.Cells[row, firstNameIdx].Value?.ToString().Trim().ToLower();
                            if (firstName != null)
                            {
                                userCoreStaging.FirstName = $"{char.ToUpper(firstName[0])}{firstName.Substring(1)}";
                            }

                            int userNameIdx = ColumnNames.FindIndex(x => x == "Kennung") + 1;
                            userCoreStaging.UserName = worksheet.Cells[row, userNameIdx].Value?.ToString().Trim();

                            int departmentIdx = ColumnNames.FindIndex(x => x == "Abteilung") + 1;
                            userCoreStaging.Department = worksheet.Cells[row, departmentIdx].Value?.ToString().Trim();

                            int departmentNameIdx = ColumnNames.FindIndex(x => x == "Abteilungsbezeichnung") + 1;
                            userCoreStaging.DepartmentName = worksheet.Cells[row, departmentNameIdx].Value?.ToString().Trim();

                            int subDepartmentIdx = ColumnNames.FindIndex(x => x == "Unterabteilung") + 1;
                            userCoreStaging.SubDepartment = worksheet.Cells[row, subDepartmentIdx].Value?.ToString().Trim();

                            int corporateAccountIdx = ColumnNames.FindIndex(x => x == "Corporate Account") + 1;
                            userCoreStaging.CorporateAccount = worksheet.Cells[row, corporateAccountIdx].Value?.ToString().Trim();

                            int emailIdx = ColumnNames.FindIndex(x => x == "E-Mail") + 1;
                            userCoreStaging.Email = worksheet.Cells[row, emailIdx].Value?.ToString().Trim().ToLower();

                            int groupIdx = ColumnNames.FindIndex(x => x == "Gruppe") + 1;
                            userCoreStaging.Group = worksheet.Cells[row, groupIdx].Value?.ToString().Trim();

                            int countryCodeIdx = ColumnNames.FindIndex(x => x == "Ländercode") + 1;
                            userCoreStaging.CountryCode = worksheet.Cells[row, countryCodeIdx].Value?.ToString().Trim();

                            int mobileIdx = ColumnNames.FindIndex(x => x == "Mobil Telefon") + 1;
                            userCoreStaging.Mobile = worksheet.Cells[row, mobileIdx].Value?.ToString().Trim();

                            int phoneIdx = ColumnNames.FindIndex(x => x == "Telefon Nummer") + 1;
                            userCoreStaging.Phone = worksheet.Cells[row, phoneIdx].Value?.ToString().Trim();

                            int zipIdx = ColumnNames.FindIndex(x => x == "PLZ Standort") + 1;
                            userCoreStaging.Zip = worksheet.Cells[row, zipIdx].Value?.ToString().Trim();

                            int cityIdx = ColumnNames.FindIndex(x => x == "Ort Standort") + 1;
                            userCoreStaging.City = worksheet.Cells[row, cityIdx].Value?.ToString().Trim();

                            int streetIdx = ColumnNames.FindIndex(x => x == "Adresse Standort") + 1;
                            userCoreStaging.Street = worksheet.Cells[row, streetIdx].Value?.ToString().Trim();

                            int roleIdx = ColumnNames.FindIndex(x => x == "Rolle") + 1;
                            userCoreStaging.Role = worksheet.Cells[row, roleIdx].Value?.ToString().Trim();

                            int languageIdx = ColumnNames.FindIndex(x => x == "Sprache") + 1;
                            userCoreStaging.Language = worksheet.Cells[row, languageIdx].Value?.ToString().Trim();

                            int statusIdx = ColumnNames.FindIndex(x => x == "Status") + 1;
                            string status = worksheet.Cells[row, statusIdx].Value?.ToString().Trim();
                            if (!string.IsNullOrWhiteSpace(status))
                            {
                                userCoreStaging.Status = status.Equals("Aktiv");
                            }

                            int statusMandantIdx = ColumnNames.FindIndex(x => x == "Status Mandant") + 1;
                            string statusMandant = worksheet.Cells[row, statusMandantIdx].Value?.ToString().Trim();
                            if (!string.IsNullOrWhiteSpace(statusMandant))
                            {
                                userCoreStaging.StatusMandant = statusMandant.Equals("Aktiv");
                            }

                            int userClassifcicationIdx = ColumnNames.FindIndex(x => x == "User_Klassifizierung") + 1;
                            userCoreStaging.UserClassification = worksheet.Cells[row, userClassifcicationIdx].Value?.ToString().Trim();

                            ctx.UserCoreStaging.Add(userCoreStaging);

                        }

                        ctx.SaveChanges();

                        //load list
                        remdeyUserStaging = ctx.UserCoreStaging.Where(x => x.StageId == stageId).ToList();
                    }


                    model.RemedyUserList = remdeyUserStaging;
                    model.RemedyUserListTotalCount = remdeyUserStaging.Count;

                }
            }

            return new JsonResult(model);
        }

        public JsonResult LoadStaging(Guid stageId)
        {
            RemedyImportViewModel model = new RemedyImportViewModel();

            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                //load list
                var remdeyUserStaging = ctx.UserCoreStaging.Where(x => x.StageId == stageId).ToList();

                model.RemedyUserList = remdeyUserStaging;
                model.RemedyUserListTotalCount = remdeyUserStaging.Count;
            }
            return new JsonResult(model);
        }

        /// <summary>
        /// start imort remedy user to ServiceNOW instances
        /// </summary>
        /// <param name="userCoreList"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RemoveUserFromImport([FromBody] List<UserCoreStaging> userCoreList)
        {

            if (userCoreList == null || !userCoreList.Any())
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Cannot remove selected users from list because of empty Userlist.");
                return null;
            }

            UserSyncCore userSyncCore = new UserSyncCore();
            var remdeyUserStaging = userSyncCore.RemoveStagingUsers(userCoreList);

            RemedyImportViewModel model = new RemedyImportViewModel();
            model.RemedyUserList = remdeyUserStaging;
            model.RemedyUserListTotalCount = remdeyUserStaging.Count;

            return new JsonResult(model);

        }

        /// <summary>
        /// start import remedy user to ServiceNOW instances
        /// </summary>
        /// <param name="stageId"></param>
        /// <param name="snowInstances"></param>
        /// <returns></returns>
        public JsonResult PostRemedyUserGrid(Guid stageId, string snowInstances)
        {
            if (stageId == Guid.Empty || string.IsNullOrWhiteSpace(snowInstances))
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Cannot sync to ServiceNow because of empty stageId or empty snowinstances.");
                return null;
            }
            
            //parse
            List<UsedServiceNowInstances> usedServiceNowInstances = JsonConvert.DeserializeObject<List<UsedServiceNowInstances>>(snowInstances);
            
            UserSyncCore userSyncCore = new UserSyncCore();
            if (usedServiceNowInstances != null)
            {
                userSyncCore.ProcessRemedyUsers(stageId, usedServiceNowInstances);
            }
            
            return new JsonResult(null);

        }
        
        public JsonResult UpdateImportProcess(Guid stageId)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var userCoreList = ctx.UserCoreStaging.Where(u => u.StageId == stageId).ToList();

                RemedyImportViewModel model = new RemedyImportViewModel();

                model.RemedyUserList = userCoreList;
                model.RemedyUserListTotalCount = userCoreList.Count();

                return new JsonResult(model);
            }
        }

        /// <summary>
        /// start imort remedy user to ServiceNOW instances
        /// </summary>
        /// <param name="stageId"></param>
        /// <returns></returns>
        public JsonResult ClearStaging(Guid stageId)
        {
            if (stageId != Guid.Empty)
            {
                UserSyncCore userSyncCore = new UserSyncCore();
                userSyncCore.RemoveStagingUsers(stageId);
            }

            return new JsonResult(null);

        }
    }
}
