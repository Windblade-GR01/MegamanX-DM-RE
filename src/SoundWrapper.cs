using System.Linq;
using SFML.Audio;

namespace MMXOnline;

public class SoundWrapper
{
	public SoundBufferWrapper soundBuffer;

	public Sound sound;

	public Actor actor;

	public bool deleted;

	public SoundWrapper(SoundBufferWrapper soundBuffer, Actor actor)
	{
		this.soundBuffer = soundBuffer;
		this.actor = actor;
		sound = soundBuffer.createSound();
		Global.sounds.Add(this);
		update();
	}

	public void play()
	{
		if (deleted)
		{
			return;
		}
		if (soundBuffer.soundPool == SoundPool.Voice)
		{
			SoundWrapper existingVoice = Global.sounds.FirstOrDefault((SoundWrapper s) => s != this && s.actor == actor && s.soundBuffer.soundPool == SoundPool.Voice);
			if (existingVoice != null)
			{
				if (soundBuffer.waitForExistingVoiceClipToEnd)
				{
					return;
				}
				existingVoice.sound.Stop();
			}
		}
		sound.Play();
	}

	public void update()
	{
		if (!deleted)
		{
			if (actor != null && Global.level == null)
			{
				sound.Stop();
			}
			if (actor != null)
			{
				sound.Volume = actor.getSoundVolume() * soundBuffer.volume;
			}
			else
			{
				sound.Volume = 100f * Options.main.soundVolume;
			}
		}
	}
}
