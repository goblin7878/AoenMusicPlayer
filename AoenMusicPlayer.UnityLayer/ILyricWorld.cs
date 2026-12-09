using System.Collections.Generic;
using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public interface ILyricWorld
{
	Camera Camera { get; }

	int ObstacleMask { get; }

	bool Climbing { get; }

	void CollectAvoid(List<Rect> hud, List<Rect> people);

	void CollectBodies(List<LyricText.Capsule> bodies);
}
