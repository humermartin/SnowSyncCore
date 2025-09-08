using log4net;
using System;
using System.Linq;
using System.Reflection;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.NotificationHelper;

namespace SnowSyncCoreRepository.ExceptionHandler
{
    /// <summary>
    /// custom exception handler
    /// </summary>
    public class ObjectNotFoundException : Exception
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);


        public ObjectNotFoundException()
        {

        }

        public ObjectNotFoundException(string subject, string message, NotificationHandler notificationHandler) : base(message)
        {

            notificationHandler.SendNotification(subject, message);
            Log.Error(message);
        }

        /// <summary>
        /// avoid retry already sent notification
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="message"></param>
        /// <param name="externalId"></param>
        /// <param name="mandantId"></param>
        /// <param name="objectType"></param>
        /// <param name="notificationHandler"></param>
        public ObjectNotFoundException(string subject, string message, int externalId, int mandantId, ExternalKeyStoreSourceEnum objectType, NotificationHandler notificationHandler) : base(message)
        {
            bool emailSendAllowedForType = true;
            switch (objectType)
            {
                case ExternalKeyStoreSourceEnum.A1_TAM_User:
                    if (!notificationHandler.NotificationByTypeSettings.MissingUser)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_InventarUserFailed:
                    if (!notificationHandler.NotificationByTypeSettings.MissingInventarUser)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_CostCenter:
                    if (!notificationHandler.NotificationByTypeSettings.MissingCostCenter)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_Location:
                    if (!notificationHandler.NotificationByTypeSettings.MissingLocation)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_Software:
                    if (!notificationHandler.NotificationByTypeSettings.MissingSoftware)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_Hardware:
                    if (!notificationHandler.NotificationByTypeSettings.MissingHardware)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_ProductType:
                    if (!notificationHandler.NotificationByTypeSettings.MissingProductType)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;

                case ExternalKeyStoreSourceEnum.A1_TAM_Stockroom:
                    if (!notificationHandler.NotificationByTypeSettings.MissingStockRom)
                    {
                        emailSendAllowedForType = false;
                    }
                    break;
            }

            if (!notificationHandler.NotificationHistoryExist(externalId, mandantId, objectType) && emailSendAllowedForType)
            {
                notificationHandler.SendNotification(subject, message);
                notificationHandler.AddToHistory(externalId, mandantId, EnumHelper.GetDescriptionFromEnum(objectType), message);
            }
            
            Log.Error(message);
        }
    }
}
