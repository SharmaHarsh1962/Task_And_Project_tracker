using System;
using System.IO;

namespace Task_And_Project_tracker
{
    public class FileLogger
    {
        private string _filePath;

        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Log(string message)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
    }
}