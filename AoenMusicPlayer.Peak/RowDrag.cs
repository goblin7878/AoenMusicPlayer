using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AoenMusicPlayer.Peak;

internal class RowDrag : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	internal int From;

	internal Action<float> Moved;

	internal Action<float> Dropped;

	public void OnBeginDrag(PointerEventData e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Moved?.Invoke(e.position.y);
	}

	public void OnDrag(PointerEventData e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Moved?.Invoke(e.position.y);
	}

	public void OnEndDrag(PointerEventData e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dropped?.Invoke(e.position.y);
	}
}
