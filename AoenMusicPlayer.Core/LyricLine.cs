using System.Collections.Generic;

namespace AoenMusicPlayer.Core;

public sealed class LyricLine
{
	public long TimeMs;

	public long EndMs;

	public string Text;

	public List<LyricWord> Words;

	public string Translation;
}
