using System;
using System.Globalization;
using System.IO;
//using GoogleAnalyticsTracker.Simple;

namespace MMXOnline;

public static class Logger
{
	public const string trackingId = "UA-177846150-1";

	//public static SimpleTracker tracker;

	public static double minSecondsBetweenLogs = 1.0;

	public const int maxLeeway = 4;

	public static DateTime? lastLogTime;

	public static int currentLeeway;

	public static void logException(Exception ex, bool isServer, string additionalDetails = "", bool forceLog = false)
	{
		/*
		if (ex.Message == null || !ex.Message.ToLower().Contains("unable to read data from the transport connection"))
		{
			string innerException = "";
			if (ex.InnerException != null)
			{
				innerException = "\nInner exception: " + ex.InnerException.Message + "\n" + ex.InnerException.StackTrace;
			}
			if (!string.IsNullOrEmpty(additionalDetails))
			{
				additionalDetails = "\nAdditional details: " + additionalDetails;
			}
			string server = string.Format(CultureInfo.InvariantCulture, "SERVER (v{0}): ", Global.version);
			string custom = "";
			Level level = Global.level;
			if ((level != null && level.levelData?.isCustomMap == true) || Global.checksum != Global.prodChecksum)
			{
				custom = " CUSTOM";
			}
			string client = string.Format(CultureInfo.InvariantCulture, "CLIENT (v{0}{1}): ", Global.version, custom);
			string errorMsg = ex.Message + "\n" + ex.StackTrace + innerException + additionalDetails;
			logEvent("error", (isServer ? server : client) + errorMsg, 0L, isServer, forceLog);
		}
		*/
	}

	public static void logEvent(string action, string label, long val = 0L, bool isServer = false, bool forceLog = false)
	{
		/*
		if (Global.debug)
		{
			return;
		}
		try
		{
			if (forceLog || !throttleLogging())
			{
				if (tracker == null)
				{
					string osPlatform = Environment.OSVersion.Platform.ToString();
					string osVersion = Environment.OSVersion.Version.ToString();
					string osVersionString = Environment.OSVersion.VersionString;
					SimpleTrackerEnvironment simpleTrackerEnvironment = new SimpleTrackerEnvironment(osPlatform, osVersion, osVersionString);
					AnalyticsSession session = new AnalyticsSession();
					tracker = new SimpleTracker("UA-177846150-1", session, simpleTrackerEnvironment);
				}
				tracker.TrackEventAsync("general", action, label, null, null, val);
			}
		}
		catch
		{
		}
		*/
	}

	public static string getMatchLabel(string selectedLevel, string gameMode)
	{
		return selectedLevel + ":" + gameMode;
	}

	public static bool throttleLogging()
	{
		if (!lastLogTime.HasValue)
		{
			lastLogTime = DateTime.Now;
		}
		else
		{
			double totalSeconds = (DateTime.Now - lastLogTime.Value).TotalSeconds;
			lastLogTime = DateTime.Now;
			if (totalSeconds < minSecondsBetweenLogs)
			{
				currentLeeway++;
				if (currentLeeway >= 4)
				{
					return true;
				}
			}
			else if (currentLeeway > 0)
			{
				currentLeeway--;
			}
		}
		return false;
	}

	public static void LogFatalException(Exception e)
	{
		string crashDump = e.Message + "\n\nStack Trace\n" + e.StackTrace;

		if (e.Data.Contains("UserMessage")) {
			crashDump += "\n\nExtra Info:" +
				e.Data["UserMessage"];
		}
		if (e.InnerException != null) {
			crashDump += "\n\nInner exception: "
				+ e.InnerException?.Message +
				"\n\nInner Stack Trace\n" +
				e.InnerException?.StackTrace;
		}
		Helpers.showMessageBox(crashDump, "Fatal Error!");

		if (e.Data.Contains("DataDump")) {
			crashDump += "\n\n" + e.Data["DataDump"];
		}
		try
		{
			if (!Directory.Exists(Global.writePath + "crashlogs"))
			{
				Directory.CreateDirectory(Global.writePath + "crashlogs");
			}
			string dateName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
			File.WriteAllText(Global.writePath + "crashlogs/" + dateName + ".txt", crashDump);
		}
		catch
		{
		}
	}
}
