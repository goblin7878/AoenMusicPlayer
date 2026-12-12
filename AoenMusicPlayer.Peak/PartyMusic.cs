using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using AoenMusicPlayer.Core;
using AoenMusicPlayer.UnityLayer;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Networking;

namespace AoenMusicPlayer.Peak;

internal class PartyMusic : MonoBehaviour
{
	private class Remote
	{
		public int Actor;

		public Track Track;

		public string Uid = "";

		public string Url = "";

		public long ClipOffset;

		public long Pos;

		public double At;

		public bool Playing;

		public float LastHeard;

		public float SenderRange;

		public bool VoiceOnly;

		public GameObject Go;

		public AudioSource Src;

		public bool Loading;

		public bool Failed;

		public bool Preview;

		public int Token;

		public long Now
		{
			get
			{
				if (!Playing)
				{
					return Pos;
				}
				return Pos + (long)((PhotonNetwork.Time - At) * 1000.0);
			}
		}

		public void Drop()
		{
			Token++;
			if ((Object)(object)Src != (Object)null && (Object)(object)Src.clip != (Object)null)
			{
				AudioClip clip = Src.clip;
				Src.clip = null;
				Object.Destroy((Object)(object)clip);
			}
			if ((Object)(object)Go != (Object)null)
			{
				Object.Destroy((Object)(object)Go);
			}
			Go = null;
			Src = null;
		}
	}

	private const byte EventCode = 177;

	private const string Magic = "IM1";

	internal bool Share = true;

	internal bool Listen = true;

	internal float ListenVolume = 0.7f;

	internal float Range = 45f;

	private bool followOurs;

	private int preferredActor = -1;

	private int followActor = -1;

	private string followUid = "";

	private List<Track> savedQueue;

	private int savedIndex = -1;

	private Track savedTrack;

	private long savedPosMs;

	internal Action<string> Log = (string s) =>
	{
	};

	private string sentUid = "";

	private bool sentPlaying;

	private bool sharing;

	private long sentPos;

	private double sentAt;

	private float nextBeat;

	private bool hooked;

	private readonly Dictionary<int, Remote> remotes = new Dictionary<int, Remote>();

	internal int Listening
	{
		get
		{
			int num = 0;
			foreach (Remote value in remotes.Values)
			{
				if ((Object)(object)value.Src != (Object)null && value.Src.isPlaying)
				{
					num++;
				}
			}
			return num;
		}
	}

	internal bool AnyPlaying
	{
		get
		{
			float now = Time.unscaledTime;
			foreach (Remote value in remotes.Values)
			{
				if (value.Track != null && value.Playing && now - value.LastHeard <= 13f)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal sealed class TeammateOption
	{
		public int Actor;

		public string Name = "";

		public string Song = "";

		public bool HasSong;

		public bool Paused;
	}

	internal List<TeammateOption> Options()
	{
		List<TeammateOption> list = new List<TeammateOption>();
		try
		{
			Photon.Realtime.Player local = PhotonNetwork.LocalPlayer;
			Photon.Realtime.Player[] players = PhotonNetwork.PlayerList;
			if (players != null)
			{
				foreach (Photon.Realtime.Player p in players)
				{
					if (p == null || (local != null && p.ActorNumber == local.ActorNumber))
					{
						continue;
					}
					TeammateOption option = new TeammateOption
					{
						Actor = p.ActorNumber,
						Name = (string.IsNullOrEmpty(p.NickName) ? (Plugin.T("队友", "Teammate") + " " + p.ActorNumber) : p.NickName)
					};
					Remote r;
					if (remotes.TryGetValue(p.ActorNumber, out r) && r.Track != null && Time.unscaledTime - r.LastHeard <= 13f)
					{
						option.HasSong = true;
						option.Paused = !r.Playing;
						option.Song = r.Track.Name;
						if (!string.IsNullOrEmpty(r.Track.Artists))
						{
							option.Song += " - " + r.Track.Artists;
						}
					}
					list.Add(option);
				}
			}
		}
		catch
		{
		}
		list.Sort((TeammateOption a, TeammateOption b) => a.Actor.CompareTo(b.Actor));
		return list;
	}

	internal void ListenToActor(MusicPlayer player, int actor)
	{
		if (player == null)
		{
			return;
		}
		if (!(player.Following && Plugin.IsTeammateApp(player.FollowApp)))
		{
			SaveLocalState(player);
		}
		if (player.Following)
		{
			player.StopFollowing();
		}
		player.Stop();
		preferredActor = actor;
	}

	private void OnEnable()
	{
	}

	private void Hook()
	{
		if (!hooked && PhotonNetwork.NetworkingClient != null)
		{
			PhotonNetwork.NetworkingClient.EventReceived += OnEvent;
			hooked = true;
		}
	}

	private void OnDestroy()
	{
		if (hooked && PhotonNetwork.NetworkingClient != null)
		{
			PhotonNetwork.NetworkingClient.EventReceived -= OnEvent;
		}
		foreach (Remote value in remotes.Values)
		{
			value.Drop();
		}
		remotes.Clear();
	}

	private void Update()
	{
		Range = Plugin.RangeMeters;
		Hook();
		if (!PhotonNetwork.InRoom)
		{
			if (remotes.Count > 0)
			{
				foreach (Remote value in remotes.Values)
				{
					value.Drop();
				}
				remotes.Clear();
			}
			sharing = false;
			sentUid = "";
		}
		else
		{
			SendState();
			TickRemotes();
		}
		DriveLyrics();
	}

	private void SendState()
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (!Share || !((Object)(object)player != (Object)null) || player.Following || player.Current == null || player.CurrentUrl == null || (player.State != PlayState.Playing && player.State != PlayState.Paused))
		{
			if (sharing)
			{
				string why = (!Share) ? "share off" : (player == null ? "no player" : (player.Following ? "following" : (player.Current == null ? "no track" : (player.CurrentUrl == null ? "no url" : "not playing"))));
				Log("party share: stop (" + why + ")");
				Raise(new object[2] { "IM1", 0 });
				sharing = false;
				sentUid = "";
			}
			return;
		}
		Track current = player.Current;
		bool flag = player.State == PlayState.Playing;
		long positionMs = player.PositionMs;
		double time = PhotonNetwork.Time;
		long num = (sentPlaying ? (sentPos + (long)((time - sentAt) * 1000.0)) : sentPos);
		if (current.Uid != sentUid || flag != sentPlaying || Math.Abs(positionMs - num) > 1500 || !(Time.unscaledTime < nextBeat))
		{
			if (current.Uid != sentUid)
			{
				Log("party share: " + current);
			}
			Raise(Payload(player, time));
			sharing = true;
			sentUid = current.Uid;
			sentPlaying = flag;
			sentPos = positionMs;
			sentAt = time;
			nextBeat = Time.unscaledTime + 4f;
		}
	}

	internal static object[] Payload(MusicPlayer mp, double now)
	{
		Track current = mp.Current;
		_ = mp.CurrentUrl;
		return new object[19]
		{
			"IM1",
			1,
			current.Source,
			current.Id,
			current.Key,
			current.Key2,
			current.Key3,
			current.Name,
			current.Artists,
			current.Album,
			current.CoverUrl,
			current.DurationMs,
			"",
			0L,
			mp.State == PlayState.Playing,
			mp.PositionMs,
			now,
			Plugin.RangeMeters,
			Plugin.VoiceShare.Value
		};
	}

	private static void Raise(object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		try
		{
			PhotonNetwork.RaiseEvent((byte)177, (object)data, new RaiseEventOptions
			{
				Receivers = (ReceiverGroup)0
			}, SendOptions.SendReliable);
		}
		catch
		{
		}
	}

	internal AudioSource RemoteSource(int actor)
	{
		if (!remotes.TryGetValue(actor, out var value))
		{
			return null;
		}
		return value.Src;
	}

	internal bool HasRemote(int actor)
	{
		return remotes.ContainsKey(actor);
	}

	internal long RemoteNowMs(int actor)
	{
		if (!remotes.TryGetValue(actor, out var value))
		{
			return 0L;
		}
		return value.Now - value.ClipOffset;
	}

	private void OnEvent(EventData ev)
	{
		if (ev.Code == 177 && (PhotonNetwork.LocalPlayer == null || ev.Sender != PhotonNetwork.LocalPlayer.ActorNumber))
		{
			Handle(ev.Sender, ev.CustomData as object[]);
		}
	}

	internal void Handle(int actor, object[] d)
	{
		if (d == null || d.Length < 2 || !(d[0] is string text) || text != "IM1")
		{
			return;
		}
		try
		{
			if (Convert.ToInt32(d[1]) == 0)
			{
				if (remotes.TryGetValue(actor, out var value))
				{
					value.Drop();
					remotes.Remove(actor);
				}
			}
			else if (d.Length >= 17)
			{
				Track track = new Track
				{
					Source = (string)d[2],
					Id = Convert.ToInt64(d[3]),
					Key = (string)d[4],
					Key2 = (string)d[5],
					Key3 = (string)d[6],
					Name = (string)d[7],
					Artists = (string)d[8],
					Album = (string)d[9],
					CoverUrl = (string)d[10],
					DurationMs = Convert.ToInt64(d[11])
				};
				if (!remotes.TryGetValue(actor, out var value2))
				{
					value2 = new Remote
					{
						Actor = actor
					};
					remotes[actor] = value2;
				}
				value2.LastHeard = Time.unscaledTime;
				value2.Playing = (bool)d[14];
				value2.Pos = Convert.ToInt64(d[15]);
				value2.At = Convert.ToDouble(d[16]);
				value2.SenderRange = ((d.Length >= 18) ? Convert.ToSingle(d[17]) : 0f);
				value2.VoiceOnly = ((d.Length >= 19) && Convert.ToBoolean(d[18]));
				if (track.Uid != value2.Uid)
				{
					value2.Drop();
					value2.Uid = track.Uid;
					value2.Track = track;
					value2.Url = (string)d[12];
					value2.ClipOffset = Convert.ToInt64(d[13]);
					value2.Failed = false;
					Log("teammate " + actor + " plays " + track);
				}
			}
		}
		catch (Exception ex)
		{
			Log("party event: " + ex.Message);
		}
	}

	private void TickRemotes()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = null;
		MusicPlayer player = Plugin.Instance.Player;
		bool flag = (Object)(object)player != (Object)null && player.OwnBusy;
		foreach (Remote value in remotes.Values)
		{
			if (Time.unscaledTime - value.LastHeard > 13f)
			{
				(list ?? (list = new List<int>())).Add(value.Actor);
				continue;
			}
			if (!Listen)
			{
				if ((Object)(object)value.Go != (Object)null)
				{
					value.Drop();
				}
				continue;
			}
			// 对方通过游戏语音分享：声音由语音通道负责，这里只保留曲目/进度给歌词用
			if (value.VoiceOnly)
			{
				if ((Object)(object)value.Go != (Object)null)
				{
					value.Drop();
				}
				continue;
			}
			if ((Object)(object)value.Go == (Object)null && !value.Failed)
			{
				((MonoBehaviour)this).StartCoroutine(Load(value, ++value.Token));
			}
			if ((Object)(object)value.Src == (Object)null)
			{
				continue;
			}
			Character val = Find(value.Actor);
			bool havePos = (Object)(object)val != (Object)null;
			if (havePos)
			{
				value.Go.transform.position = val.Head;
			}
			float effectiveRange = Mathf.Max(Plugin.RangeMeters, value.SenderRange);
			value.Src.maxDistance = effectiveRange;
			value.Src.minDistance = 4f;
			value.Src.rolloffMode = ((effectiveRange <= 45.01f) ? AudioRolloffMode.Logarithmic : AudioRolloffMode.Linear);
			Camera cam = ((Plugin.Instance.World != null) ? Plugin.Instance.World.Camera : Camera.main);
			float dist = ((havePos && !((Object)(object)cam == (Object)null)) ? Vector3.Distance(((Component)cam).transform.position, value.Go.transform.position) : 0f);
			value.Src.volume = ((havePos && !((Object)(object)cam == (Object)null) && dist > effectiveRange) ? 0f : (ListenVolume * (flag ? 0.35f : 1f)));
			if ((Object)(object)value.Src.clip == (Object)null)
			{
				continue;
			}
			if (!value.Playing)
			{
				if (value.Src.isPlaying)
				{
					value.Src.Pause();
				}
				continue;
			}
			float num = (float)(value.Now - value.ClipOffset) / 1000f;
			if (num >= value.Src.clip.length - 0.1f)
			{
				if (value.Src.isPlaying)
				{
					value.Src.Stop();
				}
			}
			else if (!value.Src.isPlaying)
			{
				value.Src.time = Mathf.Max(0f, num);
				value.Src.Play();
			}
			else if (Mathf.Abs(value.Src.time - num) > 0.45f)
			{
				value.Src.time = Mathf.Max(0f, num);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			remotes[item].Drop();
			remotes.Remove(item);
		}
	}

	private void DriveLyrics()
	{
		MusicPlayer player = Plugin.Instance.Player;
		if ((Object)(object)player == (Object)null)
		{
			return;
		}
		// 死亡观战时不自动跟随队友，避免播放器被存活玩家的歌接管
		Character local = Character.localCharacter;
		if ((Object)(object)local != (Object)null && (Object)(object)local.data != (Object)null && local.data.dead)
		{
			StopOurs(player);
			return;
		}
		if (followOurs && (!player.Following || !Plugin.IsTeammateApp(player.FollowApp)))
		{
			ResetFollow(player);
		}
		bool enabled = Plugin.TeammateLyrics != null && Plugin.TeammateLyrics.Value && Plugin.HearTeammates.Value;
		// 本地有歌（含暂停）时不跟随；但正在跟随队友时 Current 是对方的歌，不能算本地有歌
		bool selfMusic = !player.Following && (player.Current != null || player.OwnBusy);
		bool otherFollow = player.Following && !followOurs;
		if (otherFollow)
		{
			SystemPlayer system = Plugin.Instance.System;
			if ((Object)(object)system == (Object)null || !system.AppPlaying)
			{
				player.StopFollowing();
				otherFollow = false;
			}
		}
		if (!enabled || selfMusic || otherFollow)
		{
			StopOurs(player);
			return;
		}
		Camera cam = ((Plugin.Instance.World != null) ? Plugin.Instance.World.Camera : null);
		if ((Object)(object)cam == (Object)null)
		{
			return;
		}
		Vector3 eye = ((Component)cam).transform.position;
		float now = Time.unscaledTime;
		Remote best = null;
		float bestDist = float.MaxValue;
		if (preferredActor >= 0)
		{
			Remote pick;
			if (remotes.TryGetValue(preferredActor, out pick) && pick.Track != null && now - pick.LastHeard <= 13f)
			{
				best = pick;
			}
		}
		else if (followOurs)
		{
			foreach (Remote value in remotes.Values)
			{
				if (value.Actor == followActor && value.Track != null && value.Track.Uid == followUid && now - value.LastHeard <= 13f)
				{
					Vector3? point = Point(value);
					if (point.HasValue && Vector3.Distance(eye, point.Value) > Effective(value) * 1.25f)
					{
						break;
					}
					best = value;
					break;
				}
			}
		}
		if (preferredActor < 0 && best == null)
		{
			foreach (Remote value2 in remotes.Values)
			{
				if (value2.Track == null || now - value2.LastHeard > 13f)
				{
					continue;
				}
				Vector3? point2 = Point(value2);
				if (point2.HasValue)
				{
					float num = Vector3.Distance(eye, point2.Value);
					if (!(num > Effective(value2)) && num < bestDist)
					{
						best = value2;
						bestDist = num;
					}
				}
			}
		}
		if (best == null)
		{
			StopOurs(player);
			return;
		}
		if (!followOurs || best.Actor != followActor || best.Track.Uid != followUid)
		{
			if (savedQueue == null && player.Queue.Count > 0)
			{
				savedQueue = new List<Track>(player.Queue);
				savedIndex = player.Index;
			}
			player.FollowAppOffsetMs = 0L;
			player.FollowSyncMs = 700L;
			player.FollowSongId = SongId(best.Track);
			player.Follow(Plugin.TeammateApp(best.Actor), best.Track, swapAllowed: true);
			player.FollowState(best.Playing, best.Now, force: true);
			followOurs = true;
			followActor = best.Actor;
			followUid = best.Track.Uid;
			Log("party lyrics: follow " + best.Actor + " " + best.Track + (best.VoiceOnly ? " (voice share)" : ""));
			return;
		}
		player.FollowState(best.Playing, best.Now, force: false);
	}

	private Vector3? Point(Remote r)
	{
		if (r.Src != null)
		{
			return r.Src.transform.position;
		}
		if (r.Go != null)
		{
			return r.Go.transform.position;
		}
		Character c = Find(r.Actor);
		return ((Object)(object)c != (Object)null) ? new Vector3?(c.Head) : ((Vector3?)null);
	}

	private float Effective(Remote r)
	{
		return Mathf.Max(Plugin.RangeMeters, r.SenderRange);
	}

	private static string SongId(Track t)
	{
		if (t == null)
		{
			return "";
		}
		if (string.IsNullOrEmpty(t.Source))
		{
			return (t.Id > 0) ? ("ncm:" + t.Id) : "";
		}
		if (t.Source == "qq")
		{
			return string.IsNullOrEmpty(t.Key) ? "" : ("qq:" + t.Key);
		}
		return "";
	}

	internal void SaveLocalState(MusicPlayer player)
	{
		if (player == null || player.Following)
		{
			return;
		}
		savedTrack = player.Current;
		savedPosMs = player.PositionMs;
		if (player.Queue.Count > 0)
		{
			savedQueue = new List<Track>(player.Queue);
			savedIndex = player.Index;
		}
		else
		{
			savedQueue = null;
			savedIndex = -1;
		}
	}

	private void RestoreSaved(MusicPlayer player)
	{
		List<Track> queue = savedQueue;
		int index = savedIndex;
		Track track = savedTrack;
		long pos = savedPosMs;
		savedQueue = null;
		savedIndex = -1;
		savedTrack = null;
		savedPosMs = 0L;
		if (player == null)
		{
			return;
		}
		if (queue != null && index >= 0 && index < queue.Count)
		{
			player.RestoreAndHold(queue, index, pos);
		}
		else if (track != null)
		{
			player.RestoreAndHold(new List<Track> { track }, 0, pos);
		}
	}

	internal void ExitTeammateListen(MusicPlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (player.Following)
		{
			player.StopFollowing();
		}
		followOurs = false;
		followActor = -1;
		followUid = "";
		preferredActor = -1;
		RestoreSaved(player);
	}

	private void StopOurs(MusicPlayer player)
	{
		if (followOurs)
		{
			Log("party lyrics: stop");
			if (player.Following)
			{
				player.StopFollowing();
			}
		}
		ResetFollow(player);
	}

	private void ResetFollow(MusicPlayer player)
	{
		if (player != null && player.OwnBusy)
		{
			preferredActor = -1;
		}
		bool wasFollowing = followOurs;
		// 只有真正退出一次跟随，且播放器空闲时，才恢复听队友前保存的歌曲（暂停在原进度）
		if (wasFollowing && player != null && !player.Following && !player.OwnBusy)
		{
			RestoreSaved(player);
		}
		else
		{
			savedQueue = null;
			savedIndex = -1;
			savedTrack = null;
			savedPosMs = 0L;
		}
		followOurs = false;
		followActor = -1;
		followUid = "";
	}

	private static Character Find(int actor)
	{
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if ((Object)(object)allCharacter != (Object)null && (Object)(object)((MonoBehaviourPun)allCharacter).photonView != (Object)null && ((MonoBehaviourPun)allCharacter).photonView.OwnerActorNr == actor)
			{
				return allCharacter;
			}
		}
		return null;
	}

	private IEnumerator Load(Remote r, int my)
	{
		r.Go = new GameObject("AoenMusicPlayer Teammate " + r.Actor);
		Object.DontDestroyOnLoad((Object)(object)r.Go);
		AudioSource val = r.Go.AddComponent<AudioSource>();
		val.playOnAwake = false;
		val.spatialBlend = 1f;
		val.rolloffMode = (AudioRolloffMode)1;
		val.minDistance = 4f;
		val.maxDistance = Range;
		val.dopplerLevel = 0f;
		val.spread = 60f;
		val.volume = ListenVolume;
		val.outputAudioMixerGroup = Plugin.Instance.Player.MixerGroup();
		r.Src = val;
		bool done = false;
		SongUrl got = null;
		Track song = r.Track;
		Jobs.Run(() => Plugin.Instance.Sources.GetSongUrl(song), (SongUrl u) =>
		{
			got = u;
			done = true;
		}, (Exception e) =>
		{
			Log("teammate song url failed: " + e.Message);
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
		if (my != r.Token)
		{
			yield break;
		}
		string url = ((got != null) ? got.Url : null);
		if (got != null)
		{
			r.ClipOffset = (got.Trial ? got.TrialStartMs : 0);
			r.Preview = got.Trial;
		}
		for (int attempt = 0; attempt < 1; attempt++)
		{
			if (string.IsNullOrEmpty(url))
			{
				break;
			}
			UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(url, (AudioType)13);
			try
			{
				DownloadHandlerAudioClip val2 = (DownloadHandlerAudioClip)req.downloadHandler;
				val2.streamAudio = false;
				val2.compressed = true;
				req.timeout = 60;
				yield return req.SendWebRequest();
				if (my != r.Token)
				{
					yield break;
				}
				if ((int)req.result != 1)
				{
					Log("teammate song download failed: " + req.error);
					continue;
				}
				AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
				if (!((Object)(object)clip == (Object)null))
				{
					if ((int)clip.loadState != 2)
					{
						clip.LoadAudioData();
					}
					float wait = 0f;
					while ((int)clip.loadState == 1 && wait < 10f)
					{
						wait += Time.unscaledDeltaTime;
						yield return null;
					}
					if (my != r.Token || (Object)(object)r.Src == (Object)null)
					{
						Object.Destroy((Object)(object)clip);
						yield break;
					}
					if ((int)clip.loadState == 2)
					{
						r.Src.clip = clip;
						Probe.Event("teammate_song", "preview", r.Preview);
						Log("teammate " + r.Actor + ": playing " + r.Track?.ToString() + " from their character" + (r.Preview ? " (preview only: this account has no VIP for it)" : ""));
						yield break;
					}
					Object.Destroy((Object)(object)clip);
				}
			}
			finally
			{
				((IDisposable)req)?.Dispose();
			}
		}
		r.Failed = true;
		Log("teammate " + r.Actor + ": could not play " + r.Track);
	}
}
