using System.Collections.Generic;

namespace AoenMusicPlayer.Core;

public sealed class Track
{
	public const string Netease = "";

	public const string Qq = "qq";

	public const string Kugou = "kg";

	public long Id;

	public string Source = "";

	public string Key = "";

	public string Key2 = "";

	public string Key3 = "";

	public long ClipStartMs;

	public long ClipEndMs;

	public string Name = "";

	public string Artists = "";

	public string Album = "";

	public string CoverUrl = "";

	public long DurationMs;

	public int Fee;

	public List<Track> Alts;

	public string Uid => Source + ":" + ((Key.Length > 0) ? Key : Id.ToString());

	public bool Vip
	{
		get
		{
			if (Fee != 1)
			{
				return Fee == 4;
			}
			return true;
		}
	}

	public override string ToString()
	{
		return Name + " - " + Artists;
	}
}
