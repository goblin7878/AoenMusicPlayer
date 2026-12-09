namespace AoenMusicPlayer.Core;

public sealed class LyricWord
{
	public long StartMs;

	public long DurMs;

	public string Text;

	public LyricWord(long start, long dur, string text)
	{
		StartMs = start;
		DurMs = dur;
		Text = text;
	}
}
