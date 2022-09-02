using SFML.Audio;

namespace MMXOnline;

public class SoundBufferWrapper
{
	public SoundBuffer soundBuffer;

	public SoundPool soundPool;

	public int volume0To100 = 100;

	public bool isVoice;

	public int frameDelay;

	public string soundKey;

	public bool waitForExistingVoiceClipToEnd;

	public bool stopAllOtherVoiceClips;

	public int? charNum;

	public float volume => (float)volume0To100 / 100f;

	public SoundBufferWrapper(string fileName, string filePath, SoundPool soundPool)
	{
		soundKey = fileName;
		soundBuffer = new SoundBuffer(filePath);
		this.soundPool = soundPool;
		string[] pieces = filePath.Replace('\\', '/').Split('/');
		for (int i = 0; i < pieces.Length; i++)
		{
			string[] array = pieces[i].Split('.');
			foreach (string subpiece in array)
			{
				if (Helpers.parseFileDotParam(subpiece, 'v', out var v))
				{
					volume0To100 = v;
					continue;
				}
				if (Helpers.parseFileDotParam(subpiece, 'f', out var f))
				{
					frameDelay = f;
					continue;
				}
				if (Helpers.parseFileDotParam(subpiece, 'w', out var _))
				{
					waitForExistingVoiceClipToEnd = true;
					continue;
				}
				if (Helpers.parseFileDotParam(subpiece, 's', out var _))
				{
					stopAllOtherVoiceClips = true;
					continue;
				}
				switch (subpiece)
				{
				case "mmx":
					charNum = 0;
					break;
				case "zero":
					charNum = 1;
					break;
				case "vile":
					charNum = 2;
					break;
				case "axl":
					charNum = 3;
					break;
				case "sigma":
					charNum = 4;
					break;
				}
			}
		}
	}

	public Sound createSound()
	{
		if (soundPool == SoundPool.Regular)
		{
			return new Sound(Global.soundBuffers[soundKey].soundBuffer);
		}
		if (soundPool == SoundPool.Voice)
		{
			return new Sound(Global.voiceBuffers[soundKey].soundBuffer);
		}
		return new Sound(Global.charSoundBuffers[soundKey].soundBuffer);
	}
}
