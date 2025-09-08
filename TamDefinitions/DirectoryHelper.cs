#region Usings

using System;
using System.Globalization;
using System.IO;

#endregion

namespace TamDefinitions
{
    public static class DirectoryHelper
    {
        private const char _backSlash = '\\';
        private const char _slash = '/';

        /// <summary>
        ///     Get the Relative Path to the FileUploadRootPath with the appropriate Sub Directory of the User Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>relative FileUploadRootPath</returns>
        public static String MapToUserFileUploadRootPath(int userId)
        {
            return string.Format("." + _backSlash + "{0}" + _backSlash, userId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        ///     create the UploadPath for this userId
        /// </summary>
        /// <param name="userId"></param>
        public static void CreateUserFileUploadPath(int userId)
        {
            string basePath = Properties.Settings.Default.FileUploadRootPath;
            basePath = basePath.TrimEnd(new[] {_backSlash}).TrimEnd(new[] {_slash}) + _backSlash;
            DirectoryInfo di = new DirectoryInfo(basePath);
            if (!di.Exists)
            {
                di.Create();
            }
            di = new DirectoryInfo(basePath + userId);
            if (!di.Exists)
            {
                di.Create();
            }
        }
    }
}