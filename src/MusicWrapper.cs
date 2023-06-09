using System.IO;
using SFML.Audio;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace MMXOnline;

public class MusicWrapper
{
	private Music music;

	public string musicPath;

	public float startPos;

	public float endPos;

	public string name;

	public bool debugLoop;

	private float _volume = 100f;

	private bool destroyed;

	public bool loop;

	public Point? musicSourcePos;

	public Actor musicSourceActor;

	public bool moveWithActor;

	public bool moveSnap;

	public float volume
	{
		get
		{
			return _volume;
		}
		set
		{
			_volume = value;
			updateVolume();
		}
	}

	public MusicWrapper()
	{
	}

	public MusicWrapper(string musicPath, double startPos, double endPos, bool loop = true)
	{
		this.musicPath = musicPath;
		this.loop = loop;
		music = new Music(musicPath);
		music.Loop = loop;
		name = Path.GetFileNameWithoutExtension(musicPath);
		this.startPos = (float)startPos;
		this.endPos = (float)endPos;
	}

	public MusicWrapper clone()
	{
		return new MusicWrapper(musicPath, startPos, endPos, loop);
	}

	public void play()
	{
		music?.Play();
	}

	public void pause(){
		music?.Pause();
	}

	public void stop()
	{
		music?.Stop();
	}

	public void update()
	{
		/*if (musicSourcePos != null) {
			DrawWrappers.DrawRect(
				musicSourcePos.Value.x - 5, musicSourcePos.Value.y - 5,
				musicSourcePos.Value.x + 5, musicSourcePos.Value.y + 5, false,
				new Color(178, 0, 216, 200), 1, ZIndex.HUD, true
			);
		}*/
		if (music == null)
		{
			return;
		}
		if (music.Loop && music.PlayingOffset.AsSeconds() > endPos)
		{
			music.PlayingOffset = Time.FromSeconds(startPos);
		}
		if (debugLoop)
		{
			Global.debugString1 = "music start: " + startPos;
			Global.debugString2 = "music end: " + endPos;
			if (Keyboard.IsKeyPressed(Keyboard.Key.Equal))
			{
				endPos += 0.001f;
			}
			if (Keyboard.IsKeyPressed(Keyboard.Key.Hyphen))
			{
				endPos -= 0.001f;
			}
			if (Keyboard.IsKeyPressed(Keyboard.Key.RBracket))
			{
				startPos += 0.001f;
			}
			if (Keyboard.IsKeyPressed(Keyboard.Key.LBracket))
			{
				startPos -= 0.001f;
			}
		}
	}

	public void setNearEnd()
	{
		if (music != null)
		{
			music.PlayingOffset = Time.FromSeconds(endPos - 1f);
			debugLoop = true;
		}
	}

	public void updateVolume()
	{
		if (music != null)
		{
			music.Volume = volume * Options.main.musicVolume;
		}
	}

	public void updateMusicSource()
	{
		if (musicSourceActor != null && moveWithActor)
		{
			if (musicSourceActor is Character chara && moveSnap) {
				musicSourcePos = chara.getCenterPos();
			} else {
				musicSourcePos = musicSourcePos.Value.add(musicSourceActor.deltaPos);
			}
		}
	}

	public void updateMusicSourceVolume(Point listenerPos)
	{
		float dist = (listenerPos.distanceTo(musicSourcePos.Value) - 75f) / 223f;
		dist = Helpers.clamp01(dist);
		volume = (1f - MathF.Pow(dist, 2)) * 100f;
	}

	public void destroy()
	{
		if (!destroyed)
		{
			destroyed = true;
			music?.Stop();
		}
	}
}
