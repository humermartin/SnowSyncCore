using log4net;
using MailKit.Net.Smtp;
using MimeKit;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Reflection;
using MailKit.Security;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using SnowSyncCoreRepository.Constants;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Enums;

namespace SnowSyncCoreRepository.NotificationHelper
{
    public class NotificationHandler
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// Member which holds the notification settings
        /// </summary>
        public NotificationSettings NotificationSettings { get; set; }

        /// <summary>
        /// Member which holds the notification send by type settings
        /// </summary>
        public NotificationByType NotificationByTypeSettings { get; set; }

        /// <summary>
        /// constructor initialize notification settings
        /// </summary>
        public NotificationHandler()
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var notification = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppItsmNotification);

                NotificationSettings = JsonConvert.DeserializeObject<NotificationSettings>(notification?.Value);
                NotificationSettings.SmtpPassword = SnowConnector.Utils.Decryptdata(NotificationSettings.SmtpPassword);

                var notificationByType = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppNotificationByType);

                NotificationByTypeSettings = JsonConvert.DeserializeObject<NotificationByType>(notificationByType?.Value);
            }
        }

        /// <summary>
        /// send mail from asset-interface
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        public void SendNotification(string subject, string body)
        {
            try
            {
                if (NotificationSettings.MailSendEnabled)
                {
                    MimeMessage message = new MimeMessage();

                    MailboxAddress from = new MailboxAddress(NotificationSettings.MailBoxUserName, NotificationSettings.MailBoxSender);
                    message.From.Add(from);

                    IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                    string schemaChangeRecipientList = config.GetValue<string>("EmailRecipients");
                    List<MailboxAddress> mailBoxAdresses = new List<MailboxAddress>();
                    if (!string.IsNullOrWhiteSpace(schemaChangeRecipientList))
                    {
                        List<string> recipients = schemaChangeRecipientList.Split(';').ToList();

                        foreach (var recipient in recipients)
                        {
                            MailboxAddress mailboxAddress = new MailboxAddress(recipient);
                            mailBoxAdresses.Add(mailboxAddress);
                        }
                    }
                    else
                    {
                        MailboxAddress defaultRecipient = new MailboxAddress("Martin", "martin.humer@a1.at");
                        mailBoxAdresses.Add(defaultRecipient);
                    }

                    message.To.AddRange(mailBoxAdresses);

                    message.Subject = subject;

                    BodyBuilder bodyBuilder = new BodyBuilder
                    {
                        HtmlBody = body

                    };

                    message.Body = bodyBuilder.ToMessageBody();

                    SmtpClient client = new SmtpClient();
                    client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => { return true; };
                    client.Connect(NotificationSettings.MailServer, NotificationSettings.MailServerPort, SecureSocketOptions.StartTls);
                    client.Authenticate(NotificationSettings.SmtpUserName, NotificationSettings.SmtpPassword);

                    client.Send(message);
                    client.Disconnect(true);
                    client.Dispose();
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error sending mail. {ex.Message}, {ex.InnerException}");
            }
        }

        /// <summary>
        /// Update Notification changes
        /// </summary>
        /// <param name="notificationModel"></param>
        public void UpdateNotificationChanges(NotificationSettings notificationModel)
        {
            try
            {
                if (notificationModel != null)
                {
                    using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                    {
                        var notification = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppItsmNotification);

                        if (notification != null)
                        {
                            NotificationSettings notificationSettings = JsonConvert.DeserializeObject<NotificationSettings>(notification?.Value);

                            notificationSettings.MailSendEnabled = notificationModel.MailSendEnabled;
                            notificationSettings.MailServer = notificationModel.MailServer;
                            notificationSettings.MailServerPort = notificationModel.MailServerPort;
                            notificationSettings.UseSsl = notificationModel.UseSsl;
                            notificationSettings.MailBoxUserName = notificationModel.MailBoxUserName;
                            notificationSettings.MailBoxSender = notificationModel.MailBoxSender;
                            notificationSettings.SmtpUserName = notificationModel.SmtpUserName;
                            notificationSettings.SmtpPassword = SnowConnector.Utils.Encryptdata(notificationModel.SmtpPassword);

                            var serializedNotification = JsonConvert.SerializeObject(notificationSettings);

                            notification.Value = serializedNotification;

                            ctx.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}{ex.InnerException}");
            }
            
        }

        /// <summary>
        /// Update Notification changes
        /// </summary>
        /// <param name="notificationTypeModel"></param>
        public void UpdateNotificationByTypeChanges(NotificationByType notificationTypeModel)
        {
            try
            {
                if (notificationTypeModel != null)
                {
                    using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                    {
                        var notificationByType = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppNotificationByType);

                        if (notificationByType != null)
                        {
                            NotificationByType notificationByTypeSettings = JsonConvert.DeserializeObject<NotificationByType>(notificationByType?.Value);

                            notificationByTypeSettings.MissingUser = notificationTypeModel.MissingUser;
                            notificationByTypeSettings.MissingInventarUser = notificationTypeModel.MissingInventarUser;
                            notificationByTypeSettings.MissingCostCenter = notificationTypeModel.MissingCostCenter;
                            notificationByTypeSettings.MissingLocation = notificationTypeModel.MissingLocation;
                            notificationByTypeSettings.MissingSoftware = notificationTypeModel.MissingSoftware;
                            notificationByTypeSettings.MissingHardware = notificationTypeModel.MissingHardware;
                            notificationByTypeSettings.MissingProductType = notificationTypeModel.MissingProductType;
                            notificationByTypeSettings.MissingStockRom = notificationTypeModel.MissingStockRom;

                            var serializedNotification = JsonConvert.SerializeObject(notificationByTypeSettings);

                            notificationByType.Value = serializedNotification;

                            ctx.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}{ex.InnerException}");
            }

        }


        /// <summary>
        /// check if there is already a history entry found
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="mandantId"></param>
        /// <param name="objectType"></param>
        /// <returns></returns>
        public bool NotificationHistoryExist(int externalId, int mandantId, ExternalKeyStoreSourceEnum objectType)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var notification = ctx.NotificationHistory.FirstOrDefault(n => n.ExternalId == externalId && n.MandantId == mandantId && n.Object == EnumHelper.GetDescriptionFromEnum(objectType));

                if (notification != null)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// add new notification history
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="mandantId"></param>
        /// <param name="objectType"></param>
        /// <param name="message"></param>
        public void AddToHistory(int externalId, int mandantId, string objectType, string message)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var notification = ctx.NotificationHistory.FirstOrDefault(n => n.ExternalId == externalId && n.MandantId == mandantId && n.Object == objectType);

                if (notification == null)
                {
                    NotificationHistory notificationHistory = new NotificationHistory();
                    notificationHistory.Id = Guid.NewGuid();
                    notificationHistory.ExternalId = externalId;
                    notificationHistory.MandantId = mandantId;
                    notificationHistory.Object = objectType;
                    notificationHistory.Message = message;
                    notificationHistory.CreateTime = DateTime.Now;

                    ctx.NotificationHistory.Add(notificationHistory);
                    ctx.SaveChanges();

                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Add new entity to history with externalId:{externalId}, mandantId:{mandantId} and objectType:{objectType}");
                }
                else
                {
                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot add entity to history. There is already an entity found with externalId:{externalId}, mandantId:{mandantId} and objectType:{objectType}");
                }
            }
        }
    }
}
