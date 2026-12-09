using System;
using Photon.Voice.Unity;
using UnityEngine;

namespace ImmersiveMusic.Peak;

internal class VoiceHook : MonoBehaviour
{
	internal Action<string> Log = (string s) =>
	{
	};

	private void PhotonVoiceCreated(PhotonVoiceCreatedParams p)
	{
		try
		{
			VoiceMusic.AddTo(p.Voice, p.AudioDesc, Log);
		}
		catch (Exception ex)
		{
			Log("voice music: " + ex.Message);
		}
	}
}
