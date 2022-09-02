using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace MMXOnline;

public class ReportedPlayer
{
	public string name;

	public string dataBlob;

	public List<string> chatHistory;

	public string timestamp;

	public string description;

	public ReportedPlayer()
	{
	}

	public ReportedPlayer(string name, string ipAddress, string deviceId)
	{
		this.name = name;
		string dataBlobJson = JsonConvert.SerializeObject(new ReportedPlayerDataBlob(name, ipAddress, deviceId));
		string encryptedBlob = "";
		if (!string.IsNullOrEmpty(Global.encryptionKey))
		{
			encryptedBlob = AesOperation.EncryptString(Global.encryptionKey, dataBlobJson);
		}
		dataBlob = encryptedBlob;
	}

	public string getFileName()
	{
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		string validFilename = new string(name.Where((char ch) => !invalidFileNameChars.Contains(ch)).ToArray());
		return "report_" + validFilename + ".txt";
	}
}
