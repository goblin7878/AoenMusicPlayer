using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AoenMusicPlayer.Peak;

internal class RowHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	internal CanvasGroup Acts;

	internal Func<bool> Picked;

	public void OnPointerEnter(PointerEventData e)
	{
		if ((Object)(object)Acts != (Object)null)
		{
			Acts.alpha = 1f;
		}
	}

	public void OnPointerExit(PointerEventData e)
	{
		if ((Object)(object)Acts != (Object)null && (Picked == null || !Picked()))
		{
			Acts.alpha = 0f;
		}
	}
}
