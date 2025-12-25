using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CIFService.Common
{
    public static class FileUtils
    {
        private static Dictionary<string, string> ContentTypeList = new Dictionary<string, string>();

        public static string GetSuccessRes(string msg)
        {
            return GetResultStr("ok", msg);
        }

        public static string GetResultStr(string type, string msg)
        {
            return "{\"res\":\"" + type + "\",\"msg\":\"" + msg.Replace("\"", "\\\"") + "\"}";
        }

        public static string GetSuccessRes()
        {
            return GetSuccessRes("");
        }
        public static string GetErrorRes(string msg)
        {
            return GetResultStr("error", msg);
        }

        public static string MakeUniqueFilename(string filename)
        {
            return Guid.NewGuid() + "_" + filename;
        }
        public static string MakeUniqueFilename(string dir, string filename)
        {
            string ret = filename;
            int i = 0;
            while (File.Exists(Path.Combine(dir, ret)))
            {
                i++;
                ret = Path.GetFileNameWithoutExtension(filename) + " - Copy " + i +
                      Path.GetExtension(filename);
            }
            return ret;
        }

        public static string GenerateUniqueFileName(string documentLocation, string applicationName, string userIdentifier, string documentPath, string documentType, string documentName)
        {
            string filename = Guid.NewGuid().ToString("N");

            var filExtensionFromExistingDocument = Path.GetExtension(documentName);

            if (filExtensionFromExistingDocument != null && filExtensionFromExistingDocument.Count() != 0)
            {
                filename = String.Format("{0}-{1}", filename, documentName);
            }
            else
            {
                filename = String.Format("{0}-{1}", filename, documentName) + GenerateExtension(documentType);
            }
            if (!string.IsNullOrEmpty(documentPath))
            {
                filename = PrependToPath(documentPath, filename);
            }
            if (!string.IsNullOrEmpty(userIdentifier))
            {
                filename = PrependToPath(userIdentifier, filename);
            }
            if (!string.IsNullOrEmpty(applicationName))
            {
                filename = PrependToPath(applicationName, filename);
            }
            if (!string.IsNullOrEmpty(documentLocation))
            {
                filename = PrependToPath(documentLocation, filename);
            }
            return filename;
        }
        private static string PrependToPath(string stringToAdd, string originalString)
        {
            if (originalString.StartsWith("/"))
            {
                return stringToAdd + originalString;
            }
            else
            {
                return stringToAdd + @"/" + originalString;
            }
        }
        public static string GenerateExtension(string contentType)
        {
            string extension;
            if (ContentTypeList.TryGetValue(contentType, out extension))
            {
                return extension;
            }

            return string.Empty;
        }

        public static string FormatBytes(long bytes)
        {
            const int scale = 1024;
            string[] orders = { "GB", "MB", "KB", "Bytes" };
            var max = (long)Math.Pow(scale, orders.Length - 1);

            foreach (var order in orders)
            {
                if (bytes > max)
                    return string.Format("{0:##.##} {1}", decimal.Divide(bytes, max), order);

                max /= scale;
            }
            return "0 Bytes";
        }

        public static string EnsureCorrectFilename(string filename)
        {
            if (filename.Contains("/"))
                filename = filename.Substring(filename.LastIndexOf("/") + 1);

            return filename;
        }

	}
}
