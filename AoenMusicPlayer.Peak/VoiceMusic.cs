using System;
using System.Reflection;
using HarmonyLib;
using AoenMusicPlayer.UnityLayer;
using POpusCodec.Enums;
using Photon.Pun;
using Photon.Voice;
using Photon.Voice.Unity;
using UnityEngine;

namespace AoenMusicPlayer.Peak;

internal class VoiceMusic : MonoBehaviour
{
	private sealed class MixShort : IProcessor<short>, IDisposable
	{
		private readonly int rate;

		private readonly int channels;

		private float[] tmp = new float[0];

		public MixShort(int rate, int channels)
		{
			this.rate = rate;
			this.channels = Math.Max(1, channels);
		}

		public short[] Process(short[] buf)
		{
			if (!mixing || buf == null)
			{
				return buf;
			}
			int num = buf.Length / channels;
			if (tmp.Length < num)
			{
				tmp = new float[num];
			}
			Pull(tmp, num, rate);
			bool micOpen = VoiceMusic.micOpen;
			float gain = VoiceMusic.gain;
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				float num3 = tmp[i] * gain * 32767f;
				for (int j = 0; j < channels; j++)
				{
					int num4 = i * channels + j;
					float num5 = (float)(micOpen ? buf[num4] : 0) + num3;
					if (num5 > 32767f)
					{
						num5 = 32767f;
					}
					else if (num5 < -32768f)
					{
						num5 = -32768f;
					}
					buf[num4] = (short)num5;
					float num6 = ((num5 < 0f) ? (0f - num5) : num5);
					if (num6 > num2)
					{
						num2 = num6;
					}
				}
			}
			OutPeak = Math.Max(OutPeak * 0.9f, num2 / 32767f);
			return buf;
		}

		public void Dispose()
		{
		}
	}

	private sealed class MixFloat : IProcessor<float>, IDisposable
	{
		private readonly int rate;

		private readonly int channels;

		private float[] tmp = new float[0];

		public MixFloat(int rate, int channels)
		{
			this.rate = rate;
			this.channels = Math.Max(1, channels);
		}

		public float[] Process(float[] buf)
		{
			if (!mixing || buf == null)
			{
				return buf;
			}
			int num = buf.Length / channels;
			if (tmp.Length < num)
			{
				tmp = new float[num];
			}
			Pull(tmp, num, rate);
			bool micOpen = VoiceMusic.micOpen;
			float gain = VoiceMusic.gain;
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				float num3 = tmp[i] * gain;
				for (int j = 0; j < channels; j++)
				{
					int num4 = i * channels + j;
					float num5 = (micOpen ? buf[num4] : 0f) + num3;
					if (num5 > 1f)
					{
						num5 = 1f;
					}
					else if (num5 < -1f)
					{
						num5 = -1f;
					}
					buf[num4] = num5;
					float num6 = ((num5 < 0f) ? (0f - num5) : num5);
					if (num6 > num2)
					{
						num2 = num6;
					}
				}
			}
			OutPeak = Math.Max(OutPeak * 0.9f, num2);
			return buf;
		}

		public void Dispose()
		{
		}
	}

	internal bool On;

	internal float Volume = 0.6f;

	internal Action<string> Log = (string s) =>
	{
	};

	internal static float OutPeak;

	private const int Size = 131072;

	private const int Mask = 131071;

	private static readonly float[] ring = new float[131072];

	private static long written;

	private static double readPos;

	private static bool primed;

	private static readonly object gate = new object();

	private static volatile bool mixing;

	private static volatile bool micOpen = true;

	private static volatile float gain = 0.6f;

	private static int outRate = 48000;

	private static readonly FieldInfo WantsToTransmit = AccessTools.Field(typeof(CharacterVoiceHandler), "transmitting");

	private static readonly FieldInfo Allowed = AccessTools.Field(typeof(CharacterVoiceHandler), "m_allowedToCommunicate");

	private static readonly FieldInfo VoiceField = AccessTools.Field(typeof(Recorder), "voice");

	private static readonly FieldInfo InputField = AccessTools.Field(typeof(Recorder), "inputSource");

	private CharacterVoiceHandler handler;

	private Recorder recorder;

	private static object hooked;

	private bool forced;

	private bool tuned;

	private SamplingRate keptRate;

	private int keptBitrate;

	private float nextLook;

	internal string Problem { get; private set; } = "";

	internal bool Sending => forced;

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (!mixing || channels <= 0)
		{
			return;
		}
		int num = data.Length / channels;
		lock (gate)
		{
			for (int i = 0; i < num; i++)
			{
				float num2 = 0f;
				int num3 = i * channels;
				for (int j = 0; j < channels; j++)
				{
					num2 += data[num3 + j];
				}
				ring[written & 0x1FFFF] = num2 / (float)channels;
				written++;
			}
		}
	}

	private static void Pull(float[] dst, int n, int rate)
	{
		double num = (double)outRate / (double)Math.Max(8000, rate);
		lock (gate)
		{
			double num2 = (double)written - readPos;
			if (num2 > (double)outRate * 0.4 || num2 < 0.0)
			{
				readPos = (double)written - (double)outRate * 0.12;
				num2 = (double)written - readPos;
			}
			if (!primed)
			{
				if (num2 < (double)outRate * 0.06)
				{
					Array.Clear(dst, 0, n);
					return;
				}
				primed = true;
			}
			for (int i = 0; i < n; i++)
			{
				long num3 = (long)readPos;
				if (num3 + 1 >= written || num3 < 0)
				{
					dst[i] = 0f;
					primed = false;
					continue;
				}
				float num4 = ring[num3 & 0x1FFFF];
				float num5 = ring[(num3 + 1) & 0x1FFFF];
				dst[i] = num4 + (num5 - num4) * (float)(readPos - (double)num3);
				readPos += num;
			}
		}
	}

	internal static void AddTo(LocalVoice voice, IAudioDesc desc, Action<string> log)
	{
		if (voice == null || voice == hooked)
		{
			return;
		}
		int rate = ((desc != null && desc.SamplingRate > 0) ? desc.SamplingRate : 48000);
		int channels = ((desc == null || desc.Channels <= 0) ? 1 : desc.Channels);
		LocalVoiceAudioShort val = (LocalVoiceAudioShort)(object)((voice is LocalVoiceAudioShort) ? voice : null);
		if (val != null)
		{
			((LocalVoiceFramed<short>)(object)val).AddPreProcessor(new IProcessor<short>[1]
			{
				new MixShort(rate, channels)
			});
		}
		else
		{
			LocalVoiceAudioFloat val2 = (LocalVoiceAudioFloat)(object)((voice is LocalVoiceAudioFloat) ? voice : null);
			if (val2 == null)
			{
				log?.Invoke("voice music: unknown voice type " + ((object)voice).GetType().Name);
				return;
			}
			((LocalVoiceFramed<float>)(object)val2).AddPreProcessor(new IProcessor<float>[1]
			{
				new MixFloat(rate, channels)
			});
		}
		hooked = voice;
		log?.Invoke("voice music: mixing into the " + ((object)voice).GetType().Name + " (" + rate + " Hz, " + channels + " ch)");
	}

	private void Find()
	{
		if (Time.unscaledTime < nextLook)
		{
			return;
		}
		nextLook = Time.unscaledTime + 1f;
		Character localCharacter = Character.localCharacter;
		CharacterVoiceHandler val = (((Object)(object)localCharacter != (Object)null) ? ((Component)localCharacter).GetComponentInChildren<CharacterVoiceHandler>(true) : null);
		if ((Object)(object)val == (Object)(object)handler && ((Object)(object)val == (Object)null || (Object)(object)recorder != (Object)null))
		{
			return;
		}
		handler = val;
		recorder = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Recorder>() : null);
		forced = false;
		tuned = false;
		if ((Object)(object)recorder == (Object)null)
		{
			return;
		}
		VoiceHook voiceHook = ((Component)recorder).GetComponent<VoiceHook>();
		if ((Object)(object)voiceHook == (Object)null)
		{
			voiceHook = ((Component)recorder).gameObject.AddComponent<VoiceHook>();
		}
		voiceHook.Log = Log;
		try
		{
			object obj = VoiceField?.GetValue(recorder);
			object voice = ((obj is LocalVoice) ? obj : null);
			object obj2 = InputField?.GetValue(recorder);
			AddTo((LocalVoice)voice, (IAudioDesc)((obj2 is IAudioDesc) ? obj2 : null), Log);
		}
		catch (Exception ex)
		{
			Log("voice music: " + ex.Message);
		}
	}

	private void LateUpdate()
	{
		gain = Mathf.Clamp(Volume, 0f, 1.5f);
		outRate = Mathf.Max(8000, AudioSettings.outputSampleRate);
		MusicPlayer instance = MusicPlayer.Instance;
		bool flag = On && (Object)(object)instance != (Object)null && !instance.Following && instance.State == PlayState.Playing && PhotonNetwork.InRoom;
		if (On || forced)
		{
			Find();
		}
		if ((Object)(object)handler == (Object)null || (Object)(object)recorder == (Object)null)
		{
			if (forced || mixing)
			{
				mixing = false;
				forced = false;
			}
			Problem = ((On & flag) ? "no voice chat in this game yet" : "");
			return;
		}
		bool flag2 = Allowed == null || (bool)Allowed.GetValue(handler);
		bool flag3 = WantsToTransmit == null || (bool)WantsToTransmit.GetValue(handler);
		if (flag & flag2)
		{
			if (!tuned)
			{
				Tune();
			}
			if (!forced)
			{
				lock (gate)
				{
					readPos = written;
					primed = false;
				}
				Log("voice music: sharing through voice chat");
			}
			forced = true;
			micOpen = flag3;
			mixing = true;
			if (!recorder.TransmitEnabled)
			{
				recorder.TransmitEnabled = true;
			}
			Problem = ((VoiceField?.GetValue(recorder) == hooked && hooked != null) ? "" : "voice chat is not recording");
		}
		else
		{
			if (forced)
			{
				forced = false;
				mixing = false;
				micOpen = true;
				recorder.TransmitEnabled = flag3 & flag2;
				Log("voice music: stopped");
			}
			Problem = ((flag && !flag2) ? "voice chat is not allowed on this account" : "");
			if (!On && tuned)
			{
				Untune();
			}
		}
	}

	private void Tune()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected I4, but got Unknown
		tuned = true;
		try
		{
			keptRate = recorder.SamplingRate;
			keptBitrate = recorder.Bitrate;
			bool flag = false;
			if ((int)recorder.SamplingRate != 48000)
			{
				recorder.SamplingRate = (SamplingRate)48000;
				flag = true;
			}
			if (recorder.Bitrate < 64000)
			{
				recorder.Bitrate = 64000;
				flag = true;
			}
			Log("voice music: recorder " + (int)keptRate + " Hz / " + keptBitrate + " bps" + (flag ? (" -> 48000 Hz / " + recorder.Bitrate + " bps") : " (left as it is)"));
			if (flag)
			{
				recorder.RestartRecording();
			}
		}
		catch (Exception ex)
		{
			Log("voice music: could not raise the voice quality: " + ex.Message);
		}
	}

	private void Untune()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected I4, but got Unknown
		tuned = false;
		try
		{
			if (!((Object)(object)recorder == (Object)null) && keptBitrate > 0)
			{
				bool num = recorder.SamplingRate != keptRate || recorder.Bitrate != keptBitrate;
				recorder.SamplingRate = keptRate;
				recorder.Bitrate = keptBitrate;
				if (num)
				{
					recorder.RestartRecording();
					Log("voice music: recorder back to " + (int)keptRate + " Hz / " + keptBitrate + " bps");
				}
			}
		}
		catch (Exception ex)
		{
			Log("voice music: " + ex.Message);
		}
	}

	private void OnDisable()
	{
		mixing = false;
		micOpen = true;
		if (forced && (Object)(object)recorder != (Object)null && (Object)(object)handler != (Object)null)
		{
			forced = false;
			try
			{
				recorder.TransmitEnabled = WantsToTransmit == null || (bool)WantsToTransmit.GetValue(handler);
			}
			catch
			{
			}
		}
	}
}
