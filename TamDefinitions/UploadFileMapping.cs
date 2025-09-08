using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml.Serialization;

namespace TamDefinitions
{
    /// <summary>
    /// Example XML
    /// <?xml version="1.0"?>
    /// <UploadFileMappingContainer xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
    ///     <Values>
    ///         <UploadFileMapping>
    ///             <OriginalFileName>t.txt</OriginalFileName>
    ///             <Id_benutzer>163173</Id_benutzer>
    ///             <FileName>3e31edac-35d5-4de6-980f-23946c2302ea</FileName>
    ///         </UploadFileMapping>
    ///         <UploadFileMapping>
    ///             <OriginalFileName>t.txt</OriginalFileName>
    ///             <Id_benutzer>163173</Id_benutzer>
    ///             <FileName>d872ee59-7e68-463a-a3ca-f3228c7b6928</FileName>
    ///         </UploadFileMapping>
    ///     </Values>
    /// </UploadFileMappingContainer>
    /// </summary>
    [Serializable()]
    public class UploadFileMappingContainer
    {
        private static XmlSerializer _serializer = new XmlSerializer(typeof(UploadFileMappingContainer));
        private List<UploadFileMapping> _list = new List<UploadFileMapping>();

        public List<UploadFileMapping> Values
        {
            get { return _list; }
            set { _list = value; }
        }

        public UploadFileMappingContainer()
        {
        }

        public void Add(UploadFileMapping value)
        {
            lock (this)
            {
                _list.Add(value);
            }
        }

        public bool Remove(UploadFileMapping value)
        {
            lock (this)
            {
                return _list.Remove(value);
            }
        }

        public String Serialize()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                _serializer.Serialize(ms, this);
                ms.Position = 0;
                StreamReader sr = new StreamReader(ms);
                return sr.ReadToEnd();
                //return Compression.Compress(value);
            }
        }

        public static UploadFileMappingContainer Deserialize(String data)
        {
            //string decompressed_value = Compression.Decompress(data);
            using (MemoryStream ms = new MemoryStream())
            {
                StreamWriter sw = new StreamWriter(ms);
                sw.Write(data);
                sw.Flush();
                return Deserialize(ms);
            }
        }

        public static UploadFileMappingContainer Deserialize(Stream stream)
        {
            if (stream != null && stream.CanRead)
            {
                stream.Position = 0;
                return _serializer.Deserialize(stream) as UploadFileMappingContainer;
            }
            return null;
        }
    }

    [Serializable()]
    public class UploadFileMapping
    {
        #region Fields
        private static XmlSerializer _serializer = new XmlSerializer(typeof(UploadFileMapping));
        #endregion
        #region Properties
        public String OriginalFileName { get; set; }
        public Int32 Id_benutzer { get; set; }
        
        [XmlIgnore()]
        public String FileExtension
        {
            get
            {
                if (!String.IsNullOrEmpty(OriginalFileName))
                {
                    return System.IO.Path.GetExtension(OriginalFileName);
                }
                return String.Empty;
            }
        }
        public Guid SubDirectory { get; set; }

        [XmlIgnore()]
        public String RelativeFilePath
        {
            get
            {
                return String.Format("{0}\\{1}", calculateRelativePath(), this.OriginalFileName);
            }
        }

        [XmlIgnore()]
        public String FullFileName
        {
            get
            {
                return calculateFullFilePath();
            }
        }
        #endregion

        public UploadFileMapping()
        {
        }

        public UploadFileMapping(int id_benutzer, string originalFileName)
        {
            this.Id_benutzer = id_benutzer;
            this.OriginalFileName = originalFileName;
            this.SubDirectory = Guid.NewGuid();
        }

        /// <summary>
        /// calculate the full file path in users upload directory
        /// </summary>
        /// <returns></returns>
        private string calculateFullFilePath()
        {
            string _path = calculateFullUploadDirectoryPath();
            return String.Format("{0}{1}", _path, this.OriginalFileName);
        }

        /// <summary>
        /// calculate the full upload directory
        /// </summary>
        /// <returns></returns>
        private string calculateFullUploadDirectoryPath()
        {
            string _relPath = calculateRelativePath();
            string _path = TamDefinitions.Properties.Settings.Default.FileUploadRootPath.TrimEnd("\\".ToCharArray()) + "\\" + _relPath;
            return _path;
        }

        /// <summary>
        /// calculate the UploadFile path and immediately create directory hierarchy for the file
        /// </summary>
        /// <returns></returns>
        public String CreateAndGetUploadFilePath()
        {
            DirectoryHelper.CreateUserFileUploadPath(Id_benutzer);
            string _path = calculateFullUploadDirectoryPath();
            if (!Directory.Exists(_path)) Directory.CreateDirectory(_path);
            return calculateFullFilePath();
        }

        private string calculateRelativePath()
        {
            string _relPath = DirectoryHelper.MapToUserFileUploadRootPath(Id_benutzer).TrimStart(".".ToCharArray()).TrimStart("\\".ToCharArray());
            _relPath += "\\" + this.SubDirectory.ToString() + "\\";
            return _relPath;
        }

        public String Serialize()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                _serializer.Serialize(ms, this);
                ms.Position = 0;
                StreamReader sr = new StreamReader(ms);
                return sr.ReadToEnd();
            }
        }

        public static UploadFileMapping Deserialize(String data)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                StreamWriter sw = new StreamWriter(ms);
                sw.Write(data);
                sw.Flush();
                return Deserialize(ms);
            }
        }

        public static UploadFileMapping Deserialize(Stream stream)
        {
            if (stream != null && stream.CanRead)
            {
                stream.Position = 0;
                return _serializer.Deserialize(stream) as UploadFileMapping;
            }
            return null;
        }
    }

    internal static class Compression
    {
        public static String Compress(String value)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                byte[] buffer = null;
                using (GZipStream zStream = new GZipStream(ms, CompressionLevel.Optimal, true))
                {
                    buffer = Encoding.Unicode.GetBytes(value);
                    zStream.Write(buffer, 0, buffer.Length);
                    zStream.Flush();
                }
                ms.Position = 0;
                buffer = ms.ToArray();
                return Convert.ToBase64String(buffer, Base64FormattingOptions.None);
            }
        }

        public static String Decompress(String value)
        {
            byte[] buffer = Convert.FromBase64String(value);
            using (MemoryStream ms = new MemoryStream())
            {
                using (MemoryStream tmp = new MemoryStream())
                {
                    ms.Write(buffer, 0, buffer.Length);
                    ms.Flush();
                    ms.Position = 0;
                    using (GZipStream zStream = new GZipStream(ms, CompressionMode.Decompress))
                    {
                        int count = 0;
                        do
                        {
                            buffer = new byte[1024];
                            count = zStream.Read(buffer, 0, 1024);
                            if (count > 0)
                            {
                                tmp.Write(buffer, 0, count);
                            }
                        } while (count > 0);
                        tmp.Flush();
                        buffer = tmp.ToArray();
                    }
                }
                return Encoding.Unicode.GetString(buffer);
            }
        }
    }
}
