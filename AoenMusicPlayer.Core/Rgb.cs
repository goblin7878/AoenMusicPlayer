namespace AoenMusicPlayer.Core;

public struct Rgb(float r, float g, float b)
{
	public float R = r;

	public float G = g;

	public float B = b;

	public override string ToString()
	{
		return "#" + ((int)(R * 255f)).ToString("X2") + ((int)(G * 255f)).ToString("X2") + ((int)(B * 255f)).ToString("X2");
	}
}
