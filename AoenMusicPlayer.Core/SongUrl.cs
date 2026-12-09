namespace AoenMusicPlayer.Core;

public sealed class SongUrl
{
	public string Url;

	public bool Trial;

	public long TrialStartMs;

	public long TrialEndMs;

	public string Type = "mp3";

	public int Bitrate;
}
