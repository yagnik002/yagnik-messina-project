using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;


namespace FileSystemWatcherExample
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> pathUrl = new List<string>()
            {
                 // need to add proper base path
                @"D:\FileSave\Studio"
            };
            foreach (var path in pathUrl)
            {
                MonitorDirectory(path);
            }
             
            Console.ReadKey();
        }

        private static void MonitorDirectory(string path)

        {

            FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(path, "*.*");

            fileSystemWatcher.Created += FileSystemWatcher_Created;

            fileSystemWatcher.Renamed += FileSystemWatcher_Renamed;

            fileSystemWatcher.Deleted += FileSystemWatcher_Deleted;

            fileSystemWatcher.EnableRaisingEvents = true;
            fileSystemWatcher.IncludeSubdirectories = true;

        }

        private static void FileSystemWatcher_Created(object sender, FileSystemEventArgs e)
        {

            FileInfo fi = new FileInfo(e.FullPath);
            if (string.IsNullOrEmpty( fi.Extension))
            {
                MonitorDirectory(e.FullPath);
            }
            else
            {
                if (fi.Extension.ToLower() == ".jpg" || fi.Extension.ToLower() == ".png")
                {
                    Console.WriteLine("File created: {0}", e.Name);
                    string lastFolderName = Path.GetFileName(Path.GetDirectoryName(e.FullPath));
                    var client = new RestClient("http://localhost:5268/api/database-forms/remove-background-singel-images/" + lastFolderName + "/" + e.Name);

                    RestRequest request = new RestRequest();
                    request.Method = Method.Get;

                    request.AddHeader("Content-Type", "application/json");


                    RestResponse response = client.Execute(request);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {

                    }
                }
            }
           

        }

        private static void FileSystemWatcher_Renamed(object sender, FileSystemEventArgs e)

        {

            Console.WriteLine("File renamed: {0}", e.Name);

        }

        private static void FileSystemWatcher_Deleted(object sender, FileSystemEventArgs e)

        {

            Console.WriteLine("File deleted: {0}", e.Name);

        }
    }
}
