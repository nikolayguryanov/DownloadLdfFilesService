using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static downloadLDFFilesService.Heartbeat;

namespace RET_SabreFilesCopyForSOFI
{
    static class classLog
    {
        public static void Log(string s)
        {
            string currentPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

            string json = File.ReadAllText(@currentPath + "\\config.json");
            json = json.Replace(@"\", @"\\");
            Item config = JsonConvert.DeserializeObject<Item>(json);

            try
            {

                File.AppendAllText(config.logsPath + @"\Application Log.txt", s);
                s = "";


            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex);

            }

            if (File.Exists(config.logsPath + @"\Application Log.txt"))
            {
                FileInfo fileinf = new FileInfo(config.logsPath + @"\Application Log.txt");

                if (fileinf.Length >= config.maxSize)
                {
                    File.Move(config.logsPath + @"\Application Log.txt", config.logsPath + @"\log" + DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second + DateTime.Now.Millisecond + ".txt");
                    File.AppendAllText(config.logsPath + @"\Application Log.txt", "\r\n" + "History logs");
                }
            }
            int fileCount = Directory.GetFiles(config.logsPath).Length;
            foreach (string f in Directory.GetFiles(config.logsPath))
            {

                string fileName = Path.GetFileName(f);

                string substring = fileName.Substring(0, 3);
                DateTime creation = File.GetCreationTime(f);

                if ((substring == "log") & ((DateTime.Now - creation).Days > 60) & (fileCount > 60))//удалить старый лог файл если он старше 60 дней, начинается со слова log и в папке с логами больше 60 файлов
                {
                    File.Delete(f);
                }
            }
        }
    }
}
