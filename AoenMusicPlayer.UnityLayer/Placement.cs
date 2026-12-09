using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public struct Placement
{
	public bool Valid;

	public bool Surface;

	public Vector3 Position;

	public Vector3 Normal;

	public Quaternion Rotation;

	public float Distance;

	public float WorldLineHeight;

	public Rect Viewport;

	public float Score;

	public float Occlusion;

	public float Overhang;

	public string Why;
}
