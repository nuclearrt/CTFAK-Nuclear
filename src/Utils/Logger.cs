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
			File.Delete("Latest.log");
			_writer = new StreamWriter("Latest.log", false, System.Text.Encoding.UTF8);
			_writer.AutoFlush = true;
		}

		public static void Log(string text, LogLevel level = LogLevel.Info)
		{
			OnLogged?.Invoke(text, level);
			_writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{level}] {text}");
		}
	}

	public enum LogLevel
	{
		Info,
		Warning,
		Error
	}
}
