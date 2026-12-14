using System;
using System.IO;

namespace CTFAK.Utils
{
	public static class Logger
	{
		public delegate void EventLogger(string log, LogLevel level);
		public static event EventLogger OnLogged;

		static StreamWriter _writer;
		static Logger()
		{
			try {
				string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NuclearRT", "Logs");
				Directory.CreateDirectory(directory);
				string filePath = Path.Combine(directory, "Latest.log");
				File.Delete(filePath);
				_writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8);
				_writer.AutoFlush = true;
			} catch (Exception ex) {
				Console.WriteLine($"Error initializing logger: {ex.Message}");
				_writer = null;
			}
		}

		public static void Log(string text, LogLevel level = LogLevel.Info)
		{
			OnLogged?.Invoke(text, level);
			_writer?.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{level}] {text}");
		}
	}

	public enum LogLevel
	{
		Info,
		Warning,
		Error
	}
}
