using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AoenMusicPlayer.Peak;

internal class RowClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	internal Action Right;

	public void OnPointerClick(PointerEventData e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.button == 1 && Right != null)
		{
			Right();
		}
	}
}
