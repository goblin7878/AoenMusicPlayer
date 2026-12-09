using System;

namespace AoenMusicPlayer.Core;

public sealed class LyricsHit
{
	public Lyrics Lyrics;

	public Track Track;

	public string Source = "";

	public float Score;

	public string Tag
	{
		get
		{
			string text;
			if (Source == "qq")
			{
				text = "qq";
			}
			else if (Source == "kg")
			{
				text = "kugou";
			}
			else
			{
				text = ((Source == "lrclib") ? "lrclib" : "netease");
			}
			return text + ((Lyrics != null && Lyrics.WordTimed) ? "-yrc" : "-lrc");
		}
	}

	public float Rank => Score + ((Lyrics != null && Lyrics.WordTimed) ? 6f : 0f) + (LyricsSearch.HasTranslation(Lyrics) ? 1f : 0f) - ((Source == "lrclib") ? 2f : ((float)Array.IndexOf(Sources.Ids, Source) * 0.5f));
}
