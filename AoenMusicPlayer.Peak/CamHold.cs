using UnityEngine;

namespace AoenMusicPlayer.Peak;

internal class CamHold : MonoBehaviour
{
	private static CamHold inst;

	private static CameraOverride ov;

	private static bool on;

	private static Vector3 pos;

	private static Quaternion rot;

	private static float fov = 70f;

	internal static void Set(Vector3 p, Quaternion r, float f)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)inst == (Object)null)
		{
			GameObject val = new GameObject("AoenMusicPlayer TestCam");
			Object.DontDestroyOnLoad((Object)val);
			ov = val.AddComponent<CameraOverride>();
			inst = val.AddComponent<CamHold>();
		}
		pos = p;
		rot = r;
		fov = f;
		on = true;
		Apply();
	}

	internal static void Release()
	{
		on = false;
		if ((Object)(object)MainCamera.instance != (Object)null)
		{
			MainCamera.instance.SetCameraOverride((CameraOverride)null);
		}
	}

	private static void Apply()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (on && !((Object)(object)ov == (Object)null) && !((Object)(object)MainCamera.instance == (Object)null))
		{
			((Component)ov).transform.SetPositionAndRotation(pos, rot);
			ov.fov = fov;
			MainCamera.instance.SetCameraOverride(ov);
		}
	}

	private void Update()
	{
		Apply();
	}

	private void LateUpdate()
	{
		Apply();
	}
}
