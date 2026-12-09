using System.Collections.Generic;
using AoenMusicPlayer.UnityLayer;
using UnityEngine;
using UnityEngine.Audio;

namespace AoenMusicPlayer.Peak;

internal class Ducker : MonoBehaviour
{
	private readonly Dictionary<AudioSource, float> original = new Dictionary<AudioSource, float>();

	private readonly Dictionary<AudioSource, float> setByUs = new Dictionary<AudioSource, float>();

	private AudioSource[] sources = new AudioSource[0];

	private float nextScan;

	private float level = 1f;

	internal int Ducked => setByUs.Count;

	private void LateUpdate()
	{
		MusicPlayer instance = MusicPlayer.Instance;
		bool flag = Plugin.DuckMusic.Value && (Object)(object)instance != (Object)null && instance.IsPlaying;
		level = Mathf.MoveTowards(level, flag ? Plugin.DuckAmount.Value : 1f, Time.unscaledDeltaTime * 1.5f);
		AudioMixerGroup val = Plugin.FindMusicGroup();
		if (!flag && level >= 0.999f && setByUs.Count == 0)
		{
			return;
		}
		if (Time.unscaledTime > nextScan)
		{
			nextScan = Time.unscaledTime + 2.5f;
			sources = Object.FindObjectsByType<AudioSource>((FindObjectsSortMode)0);
		}
		AudioSource val2 = (((Object)(object)instance != (Object)null) ? ((Component)instance).GetComponent<AudioSource>() : null);
		AudioSource[] array = sources;
		foreach (AudioSource val3 in array)
		{
			if (!((Object)(object)val3 == (Object)null) && !((Object)(object)val3 == (Object)(object)val2) && !((Object)(object)val == (Object)null) && !((Object)(object)val3.outputAudioMixerGroup != (Object)(object)val))
			{
				if (!setByUs.TryGetValue(val3, out var value) || !Mathf.Approximately(value, val3.volume))
				{
					original[val3] = val3.volume;
				}
				if (level >= 0.999f)
				{
					val3.volume = original[val3];
					setByUs.Remove(val3);
					original.Remove(val3);
				}
				else
				{
					val3.volume = original[val3] * level;
					setByUs[val3] = val3.volume;
				}
			}
		}
	}
}
