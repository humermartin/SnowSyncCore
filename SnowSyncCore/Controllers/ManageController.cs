using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using SnowSyncCoreRepository;
using SnowSyncCore.ViewModels.Manage;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.NotificationHelper;
using SnowSyncCoreRepository.Tam;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SnowSyncCore.Controllers
{
    public class ManageController : Controller
    {
      
        /// <summary>
        /// Load appsettings
        /// </summary>
        /// <param name="message"></param>
        /// <param name="messageClass"></param>
        /// <returns></returns>
        [Authorize(Roles = "Administrator")]
        public IActionResult Settings(string message, string messageClass)
        {
            AppSettingsViewModel model = new AppSettingsViewModel();

            AppSettingsModel appSettingsModel = new AppSettingsModel().GetAppSettingsModel();

            model.NotificationSettings = appSettingsModel.NotificationSettings;
            model.NotificationByType = appSettingsModel.NotificationByTypeSettings;
            model.SnowInstances = appSettingsModel.SnowInstances;
            model.TamCustomers = appSettingsModel.TamCustomers.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList();
            model.TamCustomers.Insert(0, new SelectListItem() { Value = "", Text = "" });
            model.TamCustomerIds = string.Join(",", appSettingsModel.TamCustomers.OrderBy(s => s.Id).Select(s => s.Id).ToArray());
            model.TamExcludedModelCategories = string.Join(",", appSettingsModel.TamExcludedModelCategories.ToArray());
            model.TamExcludedSoftwareModels = string.Join(",", appSettingsModel.TamExcludedSoftwareModels.ToArray());
            model.TamExcludedHardwareModels = string.Join(",", appSettingsModel.TamExcludedHardwareModels.ToArray());
            model.InterfaceMonitoring = appSettingsModel.InterfaceMonitoring;

            if (!string.IsNullOrWhiteSpace(message))
            {
                ViewBag.Message = message;
                ViewBag.MessageClass = messageClass;
            }
            return View(model);
        }

        /// <summary>
        /// Update Notification settings
        /// </summary>
        /// <param name="model"></param>
        [Authorize(Roles = "Administrator")]
        public IActionResult UpdateNotification(AppSettingsViewModel model)
        {
            if (model == null)
            {
                return NotFound();
            }

            string msg;
            string msgClass;

            try
            {
                NotificationHandler notificationHandler = new NotificationHandler();
                notificationHandler.UpdateNotificationChanges(model.NotificationSettings);
                msg = "Update successful.";
                msgClass = "alert alert-success";
            }
            catch (Exception e)
            {
                msg = $"Update failed. {e.Message}";
                msgClass = "alert alert-success";
            }
            

            return RedirectToAction("Settings", new { message = msg, messageClass = msgClass });

        }

        [Authorize(Roles = "Administrator")]
        public IActionResult UpdateNotificationByType(AppSettingsViewModel model)
        {
            if (model == null)
            {
                return NotFound();
            }

            string msg;
            string msgClass;

            try
            {
                NotificationHandler notificationHandler = new NotificationHandler();
                notificationHandler.UpdateNotificationByTypeChanges(model.NotificationByType);
                msg = "Update successful.";
                msgClass = "alert alert-success";
            }
            catch (Exception e)
            {
                msg = $"Update failed. {e.Message}";
                msgClass = "alert alert-success";
            }


            return RedirectToAction("Settings", new { message = msg, messageClass = msgClass });

        }

        /// <summary>
        /// Update import tab settings
        /// </summary>
        /// <param name="model"></param>
        [Authorize(Roles = "Administrator")]
        public IActionResult UpdateImportSettings(AppSettingsViewModel model)
        {
            if (model == null)
            {
                return NotFound();
            }

            //map properties
            AppSettingsModel appSettingsModel = new AppSettingsModel
            {
                SnowInstances = model.SnowInstances,
                InterfaceMonitoring = model.InterfaceMonitoring,
                CustomerMasterDataUpdate = model.CustomerMasterDataUpdate
            };

            //update settings
            string msg;
            string msgClass;
            try
            {
                appSettingsModel.UpdateAppSettings(appSettingsModel);
                msg = "Update successful.";
                msgClass = "alert alert-success";
            }
            catch (Exception e)
            {
                msg = $"Update failed. {e.Message}";
                msgClass = "alert alert-danger";
            }
            
            return RedirectToAction("Settings", new { message = msg, messageClass = msgClass });

        }

        /// <summary>
        /// Update TAM settings
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [Authorize(Roles = "Administrator")]
        public IActionResult UpdateTamSettings(AppSettingsViewModel model)
        {
            if (model == null)
            {
                return NotFound();
            }

            AppSettingsModel appSettingsModel = new AppSettingsModel().GetAppSettingsModel();

            if (model.TamCustomer > 0 && !appSettingsModel.TamCustomers.Select(s => s.Id).Contains(model.TamCustomer))
            {
                appSettingsModel.TamCustomers.Add(new TamCustomer {Id = model.TamCustomer, Name = string.Empty });
            }

            if (model.TamExcludedModelCategory > 0 && !appSettingsModel.TamExcludedModelCategories.Contains(model.TamExcludedModelCategory))
            {
                appSettingsModel.TamExcludedModelCategories.Add(model.TamExcludedModelCategory);
                appSettingsModel.TamExcludedModelCategories.Sort();
            }

            if (model.TamExcludedSoftwareModel > 0 && !appSettingsModel.TamExcludedSoftwareModels.Contains(model.TamExcludedSoftwareModel))
            {
                appSettingsModel.TamExcludedSoftwareModels.Add(model.TamExcludedSoftwareModel);
                appSettingsModel.TamExcludedSoftwareModels.Sort();
            }

            if (model.TamExcludedHardwareModel > 0 && !appSettingsModel.TamExcludedHardwareModels.Contains(model.TamExcludedHardwareModel))
            {
                appSettingsModel.TamExcludedHardwareModels.Add(model.TamExcludedHardwareModel);
                appSettingsModel.TamExcludedHardwareModels.Sort();
            }

            //update settings
            string msg;
            string msgClass;
            try
            {
                appSettingsModel.UpdateAppSettings(appSettingsModel);
                msg = "Update successful.";
                msgClass = "alert alert-success";
            }
            catch (Exception e)
            {
                msg = $"Update failed. {e.Message}";
                msgClass = "alert alert-danger";
            }

            return RedirectToAction("Settings", new { message = msg, messageClass = msgClass });

        }

        /// <summary>
        /// Get customer masterdata settings
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [Authorize(Roles = "Administrator")]
        public JsonResult GetMasterDataSettings(int customerId)
        {
            if (customerId > 0)
            {
                CustomerMasterDataUpdate customerMasterDataSettings = new AppSettingsModel().GetCustomerMasterDataSettings(customerId);

                return Json(customerMasterDataSettings);
            }
            
            return null;
        }
    }
}
