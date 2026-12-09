using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace AoenMusicPlayer.Peak;

[HarmonyPatch(typeof(GUIManager), "UpdateWindowStatus")]
internal static class PanelInputPatch
{
	private static readonly MethodInfo SetCursor = AccessTools.PropertySetter(typeof(GUIManager), "windowShowingCursor");

	private static readonly MethodInfo SetBlocking = AccessTools.PropertySetter(typeof(GUIManager), "windowBlockingInput");

	private static readonly MethodInfo GetBlocking = AccessTools.PropertyGetter(typeof(GUIManager), "windowBlockingInput");

	private static void Postfix(GUIManager __instance)
	{
		if (!((Object)(object)Plugin.Instance == (Object)null) && !((Object)(object)Plugin.Instance.Panel == (Object)null))
		{
			if (Plugin.Instance.Panel.Open)
			{
				Set(__instance);
			}
			else if (Plugin.Instance.Panel.WheelOpen)
			{
				SetCursor?.Invoke(__instance, new object[1] { true });
			}
		}
	}

	private static void Set(GUIManager g)
	{
		SetCursor?.Invoke(g, new object[1] { true });
		SetBlocking?.Invoke(g, new object[1] { true });
	}

	internal static void Apply()
	{
		if (!((Object)(object)GUIManager.instance == (Object)null))
		{
			if ((Object)(object)Plugin.Instance != (Object)null && (Object)(object)Plugin.Instance.Panel != (Object)null && !Plugin.Instance.Panel.Open && Plugin.Instance.Panel.WheelOpen)
			{
				SetCursor?.Invoke(GUIManager.instance, new object[1] { true });
			}
			else
			{
				Set(GUIManager.instance);
			}
		}
	}

	internal static bool Blocking()
	{
		if ((Object)(object)GUIManager.instance != (Object)null && GetBlocking != null)
		{
			return (bool)GetBlocking.Invoke(GUIManager.instance, null);
		}
		return false;
	}
}
