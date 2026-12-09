using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AoenMusicPlayer.Peak;

internal class DragBar : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	internal Action<float> Changed;

	internal Action<float> Released;

	internal bool Dragging { get; private set; }

	internal float Value { get; private set; }

	private float At(PointerEventData e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = (RectTransform)((Component)this).transform;
		Vector2 val2 = default;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(val, e.position, e.pressEventCamera, out val2);
		float x = val2.x;
		Rect rect = val.rect;
		float num = x - rect.xMin;
		rect = val.rect;
		return Mathf.Clamp01(num / Mathf.Max(1f, rect.width));
	}

	public void OnPointerDown(PointerEventData e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)e.button == 0)
		{
			Dragging = true;
			Value = At(e);
			Changed?.Invoke(Value);
		}
	}

	public void OnDrag(PointerEventData e)
	{
		if (Dragging)
		{
			Value = At(e);
			Changed?.Invoke(Value);
		}
	}

	public void OnPointerUp(PointerEventData e)
	{
		if (Dragging)
		{
			Dragging = false;
			Released?.Invoke(Value);
		}
	}

	private void OnDisable()
	{
		Dragging = false;
	}
}
