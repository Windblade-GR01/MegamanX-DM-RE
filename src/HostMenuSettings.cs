using System.Text.Json.Serialization;

namespace MMXOnline;

public class HostMenuSettings
{
	public int gameModeIndex;

	public int mapSizeIndex = 2;

	public string mapName;

	[JsonIgnore]
	public int? mapIndex;

	public int botCount;

	public int playTo = 20;

	public bool hidden {
		get{return true;}
	}

	public int netcodeModel;

	public int netcodeModelUnderPing = Global.defaultThresholdPing;

	public bool mirrored;

	public bool useLoadout;

	public bool isCustomMapPool;

	public bool useCustomMatchSettings;

	public int team;

	public int timeLimit;

	public bool fixedCamera;

	public bool disableHtSt;

	public bool disableVehicles;
}
