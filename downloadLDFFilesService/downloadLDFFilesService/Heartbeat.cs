using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using RET_SabreFilesCopyForSOFI;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Timers;

namespace downloadLDFFilesService
{
    public class Heartbeat
    {
        private readonly Timer _timer;
        private readonly Timer timer_trigger;
        private bool trigger = false;
        private string json;
        private Item config;

        public Heartbeat()
        {
            string currentPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

            json = File.ReadAllText(@currentPath + "\\config.json");
            json = json.Replace(@"\", @"\\");
            config = JsonConvert.DeserializeObject<Item>(json);

            Console.WriteLine(config.time);
            _timer = new Timer(config.time) { AutoReset = true };
            _timer.Elapsed += timerElapsed;

            timer_trigger = new Timer(1000000) { AutoReset = true };
            timer_trigger.Elapsed += timer2Elapsed;
        }

        private void timer2Elapsed(object sender, ElapsedEventArgs e)
        {
            if (DateTime.Now.TimeOfDay >= new TimeSpan(9, 0, 0) && DateTime.Now.TimeOfDay < new TimeSpan(10, 0, 0) && !trigger)
            {
                trigger = true;
                classLog.Log("\n" + $"[{DateTime.Now}] Trigger is " + trigger.ToString());
            }
        }

        private async void timerElapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                DateTime t1 = DateTime.Parse($"{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day} {config.timeFrom}");
                DateTime t2 = DateTime.Parse($"{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day} {config.timeTo}");

                if ((DateTime.Now > t1) & (DateTime.Now < t2))
                {
                    classLog.Log("\n" + $"[{DateTime.Now}] Checking");

                    if (trigger == true)
                    {
                        string currentPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                        string dir = currentPath + @"\downloaded";
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }

                        var service = ChromeDriverService.CreateDefaultService();
                        service.HideCommandPromptWindow = true;

                        var options = new ChromeOptions();
                        options.AddArgument("--window-position=-32000,-32000");

                        json = File.ReadAllText("config.json");
                        json = json.Replace(@"\", @"\\");
                        config = JsonConvert.DeserializeObject<Item>(json);
                        config.pass = clsCryptography.Decrypt(config.pass);

                        options.AddUserProfilePreference("download.default_directory", dir);

                        IWebDriver driver = new ChromeDriver(service, options);
                        driver.Navigate().GoToUrl("https://" + config.login + ":" + config.pass + "@" + "arch.tch.ru/Carrier/146-2011/Daily/");

                        var query = driver.FindElements(By.TagName("a")).ToArray();
                        var Yesterday = DateTime.Now.AddDays(-1);

                        for (int i = 0; i < query.Length; i++)
                        {
                            string day = Yesterday.Day.ToString();
                            string month = Yesterday.Month.ToString();

                            if (Yesterday.Day < 10)
                                if (Yesterday.Day > 0)
                                    day = "0" + day;

                            if (Yesterday.Month < 10)
                                if (Yesterday.Month > 0)
                                    month = "0" + month;

                            if (query[i].GetAttribute("innerHTML").Contains(Yesterday.Year.ToString() + month + day))
                            {
                                query[i].Click();
                                classLog.Log("\n" + $"[{DateTime.Now}] Downloaded {query[i].GetAttribute("innerHTML")} to {dir}");

                                await Task.Delay(60000);
                                #region files sorting by folders

                                DateTime creation = File.GetLastWriteTime(dir + @"\" + query[i].GetAttribute("innerHTML"));

                                string path = config.pathToArchive + @"\" + creation.Year.ToString() + @"\" + creation.Month.ToString() + @"\" + creation.Day.ToString();

                                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                                try
                                {
                                    File.Copy(dir + @"\" + query[i].GetAttribute("innerHTML"), path + @"\" + query[i].GetAttribute("innerHTML"));
                                    classLog.Log("\n" + $"[{DateTime.Now}] Copied {query[i].GetAttribute("innerHTML")} to {config.pathToArchive}");

                                    try
                                    {
                                        File.Move(dir + @"\" + query[i].GetAttribute("innerHTML"), config.pathToSofi + @"\" + query[i].GetAttribute("innerHTML"));
                                        classLog.Log("\n" + $"[{DateTime.Now}] Transefered {query[i].GetAttribute("innerHTML")} to {config.pathToSofi}");
                                    }
                                    catch (IOException)
                                    {
                                        if (File.Exists(dir + @"\" + query[i].GetAttribute("innerHTML")))
                                            File.Delete(dir + @"\" + query[i].GetAttribute("innerHTML"));
                                    }
                                }
                                catch (Exception ex)
                                {
                                    classLog.Log("\r\n" + $"[{DateTime.Now}]: " + ex.ToString());
                                }
                                #endregion files sorting by folders

                            }
                        }
                        await Task.Delay(60000);
                        driver.Close();
                        driver.Quit();

                        trigger = false;
                    }
                    else
                    {
                        classLog.Log("\n" + $"[{DateTime.Now}] Already downloaded");
                    }
                }
            }
            catch (Exception ex)
            {
                classLog.Log("\n" + $"[{DateTime.Now}] {ex}");
            }
        }

        public void Start()
        {
            try
            {
                classLog.Log("\r\n" + $"[{DateTime.Now}]: " + " Service started");
            }
            catch (Exception exc)
            {
                Console.WriteLine(exc);
            }
            _timer.Start();
            timer_trigger.Start();
        }
        public void Stop()
        {
            try
            {
                classLog.Log("\r\n" + $"[{DateTime.Now}]: " + " Service stopped");
            }
            catch (Exception exc)
            {
                Console.WriteLine(exc);
            }
            _timer.Stop();
            timer_trigger.Stop();
        }

        public class Item
        {
            public string pathToSofi { get; set; }
            public string pathToArchive { get; set; }
            public int time { get; set; }
            public string logsPath { get; set; }
            public int maxSize { get; set; }
            public string timeFrom { get; set; }
            public string timeTo { get; set; }
            public string login { get; set; }
            public string pass { get; set; }
        }
    }
}
