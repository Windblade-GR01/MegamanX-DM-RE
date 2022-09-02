using System;
using Newtonsoft.Json;

namespace MMXOnline;

public class SavedMatchSettings
{
	public HostMenuSettings hostMenuSettings;

	public CustomMatchSettings customMatchSettings;

	public ExtraCpuCharData extraCpuCharData;

	public string configName;

	private static SavedMatchSettings _mainOffline;

	private static SavedMatchSettings _mainOnline;

	public static SavedMatchSettings mainOffline
	{
		get
		{
			if (_mainOffline == null)
			{
				_mainOffline = createMatchSettingsFromFile("matchSettingsOffline");
			}
			return _mainOffline;
		}
	}

	public static SavedMatchSettings mainOnline
	{
		get
		{
			if (_mainOnline == null)
			{
				_mainOnline = createMatchSettingsFromFile("matchSettingsOnline");
			}
			return _mainOnline;
		}
	}

	public SavedMatchSettings()
	{
		hostMenuSettings = new HostMenuSettings();
		customMatchSettings = new CustomMatchSettings();
		extraCpuCharData = new ExtraCpuCharData();
	}

	public static SavedMatchSettings createMatchSettingsFromFile(string fileName)
	{
		string text = Helpers.ReadFromFile(fileName + ".txt");
		if (string.IsNullOrEmpty(text))
		{
			return new SavedMatchSettings
			{
				configName = fileName
			};
		}
		try
		{
			SavedMatchSettings? savedMatchSettings = JsonConvert.DeserializeObject<SavedMatchSettings>(text);
			savedMatchSettings.configName = fileName;
			return savedMatchSettings;
		}
		catch
		{
			throw new Exception("Your matchSettings.txt file is corrupted, or does no longer work with this version. Please delete it and launch the game again.");
		}
	}

	public void saveToFile()
	{
		string text = JsonConvert.SerializeObject(this, Formatting.Indented);
		Helpers.WriteToFile(configName + ".txt", text);
	}
}
