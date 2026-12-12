using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AoenMusicPlayer.Core;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Networking;

namespace AoenMusicPlayer.UnityLayer;

public class MusicPlayer : MonoBehaviour
{
	public static MusicPlayer Instance;

	public NeteaseClient Client;

	public Sources Catalog;

	public Func<AudioMixerGroup> MixerGroup = () => (AudioMixerGroup)null;

	public readonly List<Track> Queue = new List<Track>();

	public RepeatMode Repeat;

	public bool MatchWordTimed = true;

	private AudioSource src;

	private int token;

	private long clipOffsetMs;

	private bool holdAfterLoad;

	private long holdPosMs;

	private float playingSince;

	private readonly Random rng = new Random();

	public long FollowOffsetMs;

	public long FollowAppOffsetMs;

	public string FollowSongId = "";

	public long FollowSyncMs = 1200L;

	public Action<string> FollowCommand = (string c) =>
	{
	};

	private long extPos;

	private float extAt;

	private bool extPlaying;

	public readonly List<LyricsHit> FollowHits = new List<LyricsHit>();

	private bool followSwap;

	private float loadStartedAt = -100f;

	private Track upNext;

	public static Func<string, string, string> T = (string zh, string en) => zh;

	public bool Analyse = true;

	private readonly float[] spectrum = new float[256];

	private float bassAvg;

	private float bassPeak = 1E-05f;

	public PlayState State { get; private set; }

	public string Message { get; private set; } = "";

	public Track Current { get; private set; }

	public SongUrl CurrentUrl { get; private set; }

	public Lyrics CurrentLyrics { get; private set; }

	public float LoadProgress { get; private set; }

	public int Index { get; private set; } = -1;

	public string LyricsSource { get; private set; } = "";

	public float Volume
	{
		get
		{
			if (!((Object)(object)src != (Object)null))
			{
				return 0.8f;
			}
			return src.volume;
		}
		set
		{
			if ((Object)(object)src != (Object)null)
			{
				src.volume = Mathf.Clamp01(value);
			}
		}
	}

	public bool IsActive
	{
		get
		{
			if (State != PlayState.Playing && State != PlayState.Paused)
			{
				return State == PlayState.Loading;
			}
			return true;
		}
	}

	public bool IsPlaying
	{
		get
		{
			if (State == PlayState.Playing)
			{
				if (!Following)
				{
					return src.isPlaying;
				}
				return true;
			}
			return false;
		}
	}

	public bool Following { get; private set; }

	public string FollowApp { get; private set; } = "";

	public long FollowClockMs => ExtNow;

	public bool OwnBusy
	{
		get
		{
			if (!Following)
			{
				if (State != PlayState.Playing)
				{
					return State == PlayState.Loading;
				}
				return true;
			}
			return false;
		}
	}

	private long ExtNow
	{
		get
		{
			if (!extPlaying)
			{
				return extPos;
			}
			return extPos + (long)((Time.unscaledTime - extAt) * 1000f);
		}
	}

	public int FollowPick { get; private set; }

	public bool FollowSearching { get; private set; }

	public long PositionMs
	{
		get
		{
			if (Following)
			{
				return Math.Max(0L, ExtNow + FollowOffsetMs + FollowAppOffsetMs);
			}
			if ((Object)(object)src == (Object)null || (Object)(object)src.clip == (Object)null || State == PlayState.Loading)
			{
				return 0L;
			}
			return (long)((double)src.timeSamples * 1000.0 / (double)src.clip.frequency) + clipOffsetMs;
		}
	}

	public long DurationMs
	{
		get
		{
			if (Current == null || Current.DurationMs <= 0)
			{
				if (!((Object)(object)src != (Object)null) || !((Object)(object)src.clip != (Object)null))
				{
					return 0L;
				}
				return (long)(src.clip.length * 1000f);
			}
			return Current.DurationMs;
		}
	}

	public float Bass { get; private set; }

	public event Action<Track> TrackChanged = (Track t) =>
	{
	};

	private void Awake()
	{
		Instance = this;
		src = ((Component)this).gameObject.AddComponent<AudioSource>();
		src.playOnAwake = false;
		src.loop = false;
		src.spatialBlend = 0f;
		src.ignoreListenerPause = true;
		src.priority = 0;
		src.volume = 0.8f;
	}

	public void Follow(string app, Track t, bool swapAllowed = false)
	{
		token++;
		((MonoBehaviour)this).StopAllCoroutines();
		src.Stop();
		DropClip();
		Following = true;
		FollowApp = app ?? "";
		Queue.Clear();
		Index = -1;
		Current = t;
		CurrentLyrics = null;
		CurrentUrl = null;
		LyricsSource = "";
		Message = "";
		clipOffsetMs = 0L;
		extPos = 0L;
		extAt = Time.unscaledTime;
		extPlaying = false;
		State = PlayState.Paused;
		followSwap = swapAllowed;
		TrackChanged(t);
		FindFollowLyrics();
	}

	public void Rematch()
	{
		if (Following && Current != null)
		{
			token++;
			FindFollowLyrics();
		}
	}

	private void FindFollowLyrics()
	{
		Track t = Current;
		int my = token;
		bool swap = followSwap;
		FollowHits.Clear();
		FollowPick = 0;
		FollowSearching = true;
		string title = t.Name;
		string artists = t.Artists;
		string album = t.Album;
		string songId = FollowSongId ?? "";
		long dur = t.DurationMs;
		Jobs.Run(() =>
		{
			LyricsHit exact = ById(songId, title, artists, album, dur);
			List<LyricsHit> list = LyricsSearch.FindAll(Catalog, title, artists, album, dur, (string s) =>
			{
				Jobs.Log(s);
			}, 8000, (List<LyricsHit> late) =>
			{
				Jobs.Post(() =>
				{
					LateHits(my, late);
				});
			});
			if (exact != null)
			{
				list.RemoveAll((LyricsHit h) => h.Source == exact.Source && h.Track != null && h.Track.Uid == exact.Track.Uid);
				list.Insert(0, exact);
				return new KeyValuePair<List<LyricsHit>, KeyValuePair<Lyrics, bool>>(list, new KeyValuePair<Lyrics, bool>(null, value: false));
			}
			bool flag = false;
			if (swap && artists.Length > 0 && (list.Count == 0 || list[0].Score < 75f))
			{
				List<LyricsHit> list2 = LyricsSearch.FindAll(Catalog, artists, title, album, dur, (string s) =>
				{
					Jobs.Log(s);
				});
				if (list2.Count > 0 && (list.Count == 0 || list2[0].Score > list[0].Score))
				{
					list = list2;
					flag = true;
				}
			}
			Lyrics key = null;
			if (MatchWordTimed && list.Count > 0 && !list[0].Lyrics.WordTimed)
			{
				Track track = list[0].Track;
				key = LyricsMatcher.FindWordTimed(Client, flag ? artists : title, flag ? title : artists, dur, (track.Source == "") ? track.Id : 0, list[0].Lyrics, (string s) =>
				{
					Jobs.Log(s);
				});
			}
			return new KeyValuePair<List<LyricsHit>, KeyValuePair<Lyrics, bool>>(list, new KeyValuePair<Lyrics, bool>(key, flag));
		}, (KeyValuePair<List<LyricsHit>, KeyValuePair<Lyrics, bool>> r) =>
		{
			if (my == token && Following)
			{
				FollowSearching = false;
				FollowHits.AddRange(r.Key);
				if (r.Value.Value)
				{
					string name = t.Name;
					t.Name = t.Artists;
					t.Artists = name;
				}
				ShowFollowHit(0, r.Value.Key);
				Jobs.Log("following " + t?.ToString() + ": lyrics " + ((CurrentLyrics == null) ? "none" : (CurrentLyrics.Lines.Count + " lines, " + LyricsSource)) + ((FollowHits.Count > 0) ? (", matched " + FollowHits[0].Track.Uid + ", " + FollowHits.Count + " version(s)") : ", no match"));
			}
		}, (Exception e) =>
		{
			if (my == token)
			{
				FollowSearching = false;
				Message = T("找歌词时出错：", "Lyrics lookup failed: ") + e.Message;
			}
			Jobs.Log("follow lyrics failed: " + e.Message);
		});
	}

	private LyricsHit ById(string songId, string title, string artists, string album, long dur)
	{
		if (string.IsNullOrEmpty(songId) || Catalog == null)
		{
			return null;
		}
		try
		{
			Track track = new Track
			{
				Name = title,
				Artists = artists,
				Album = album,
				DurationMs = dur
			};
			if (songId.StartsWith("ncm:") && long.TryParse(songId.Substring(4), out var result) && result > 0)
			{
				track.Source = "";
				track.Id = result;
			}
			else
			{
				if (!songId.StartsWith("qq:") || songId.Length <= 3)
				{
					return null;
				}
				track.Source = "qq";
				track.Key = songId.Substring(3);
			}
			Lyrics lyrics = Catalog.GetLyrics(track);
			Jobs.Log("lyrics by the player's own id " + songId + ": " + ((lyrics == null) ? "none" : (lyrics.Lines.Count + " lines")));
			return (lyrics == null) ? null : new LyricsHit
			{
				Lyrics = lyrics,
				Track = track,
				Source = track.Source,
				Score = 100f
			};
		}
		catch (Exception ex)
		{
			Jobs.Log("lyrics by id " + songId + " failed: " + ex.Message);
			return null;
		}
	}

	private void LateHits(int my, List<LyricsHit> all)
	{
		if (my == token && Following && !FollowSearching && all.Count != 0)
		{
			LyricsHit lyricsHit = ((FollowHits.Count > 0) ? FollowHits[FollowPick] : null);
			bool num = lyricsHit == null || (FollowPick == 0 && all[0] != lyricsHit && all[0].Rank > lyricsHit.Rank + 3f && LyricsSource != "matched-yrc");
			FollowHits.Clear();
			FollowHits.AddRange(all);
			if (num)
			{
				ShowFollowHit(0, null);
			}
			else
			{
				FollowPick = Math.Max(0, FollowHits.IndexOf(lyricsHit));
			}
		}
	}

	private void ShowFollowHit(int i, Lyrics wordTimed)
	{
		Track current = Current;
		if (FollowHits.Count == 0)
		{
			CurrentLyrics = null;
			LyricsSource = "";
			Message = T("没找到这首歌的歌词", "No lyrics found for this song");
			return;
		}
		FollowPick = (i % FollowHits.Count + FollowHits.Count) % FollowHits.Count;
		LyricsHit lyricsHit = FollowHits[FollowPick];
		CurrentLyrics = wordTimed ?? lyricsHit.Lyrics;
		LyricsSource = ((wordTimed != null) ? "matched-yrc" : lyricsHit.Tag);
		Message = "";
		Track track = lyricsHit.Track;
		if (current != null && track != null)
		{
			if (current.DurationMs <= 0)
			{
				current.DurationMs = track.DurationMs;
			}
			if (current.Album.Length == 0)
			{
				current.Album = track.Album;
			}
			if (!string.IsNullOrEmpty(track.CoverUrl) && current.CoverUrl != track.CoverUrl)
			{
				current.CoverUrl = track.CoverUrl;
				TrackChanged(current);
			}
		}
	}

	public bool NextFollowVersion()
	{
		if (!Following || FollowHits.Count < 2)
		{
			return false;
		}
		ShowFollowHit(FollowPick + 1, null);
		Jobs.Log("lyrics version " + (FollowPick + 1) + "/" + FollowHits.Count + ": " + FollowHits[FollowPick].Track?.ToString() + " (" + FollowHits[FollowPick].Tag + ")");
		return true;
	}

	public void FollowState(bool playing, long posMs, bool force)
	{
		if (Following)
		{
			bool flag = playing != extPlaying;
			long num = Math.Abs(posMs - ExtNow);
			if ((force | flag) || num >= FollowSyncMs)
			{
				extPos = ((force || num >= FollowSyncMs || !flag) ? posMs : ExtNow);
				extAt = Time.unscaledTime;
			}
			extPlaying = playing;
			State = (playing ? PlayState.Playing : PlayState.Paused);
		}
	}

	public void StopFollowing()
	{
		if (Following)
		{
			token++;
			Following = false;
			FollowApp = "";
			FollowHits.Clear();
			FollowSearching = false;
			State = PlayState.Stopped;
			Current = null;
			CurrentLyrics = null;
			CurrentUrl = null;
			Message = "";
			TrackChanged(null);
		}
	}

	public void PlayList(List<Track> list, int index)
	{
		Queue.Clear();
		Queue.AddRange(list);
		PlayIndex(index);
	}

	public void PlayIndex(int index)
	{
		holdAfterLoad = false;
		holdPosMs = 0L;
		if (Queue.Count == 0)
		{
			return;
		}
		if (Following)
		{
			Following = false;
			FollowApp = "";
			if (extPlaying)
			{
				FollowCommand("pause");
			}
		}
		Index = (index % Queue.Count + Queue.Count) % Queue.Count;
		Track track = Queue[Index];
		if (State != PlayState.Loading || Current == null || !(Current.Uid == track.Uid) || !(Time.unscaledTime - loadStartedAt < 8f))
		{
			((MonoBehaviour)this).StopAllCoroutines();
			loadStartedAt = Time.unscaledTime;
			((MonoBehaviour)this).StartCoroutine(Load(track, ++token));
		}
	}

	// 恢复队列并加载指定歌曲，加载完成后停在给定进度（不自动播放）
	public void RestoreAndHold(List<Track> queue, int index, long posMs)
	{
		if (queue == null || index < 0 || index >= queue.Count)
		{
			return;
		}
		Stop();
		RestoreQueue(queue, index);
		PlayIndex(index);
		holdAfterLoad = true;
		holdPosMs = Math.Max(0L, posMs);
		if (Current == null)
		{
			Current = Queue[Index];
			State = PlayState.Loading;
		}
	}

	public void Next(bool auto = false)
	{
		if (Following)
		{
			FollowCommand("next");
		}
		else
		{
			if (Queue.Count == 0)
			{
				return;
			}
			if (auto && Repeat == RepeatMode.One)
			{
				PlayIndex(Index);
				return;
			}
			if (upNext != null)
			{
				int num = Queue.IndexOf(upNext);
				upNext = null;
				if (num >= 0 && num != Index)
				{
					PlayIndex(num);
					return;
				}
			}
			if (auto && Repeat == RepeatMode.Order && Index >= Queue.Count - 1)
			{
				Stop();
			}
			else if (Repeat == RepeatMode.Shuffle && Queue.Count > 1)
			{
				int num2;
				do
				{
					num2 = rng.Next(Queue.Count);
				}
				while (num2 == Index);
				PlayIndex(num2);
			}
			else
			{
				PlayIndex(Index + 1);
			}
		}
	}

	public void PlayNext(Track t)
	{
		if (Following || Queue.Count == 0 || Index < 0 || Current == null)
		{
			PlayList(new List<Track> { t }, 0);
		}
		else
		{
			if (Current.Uid == t.Uid)
			{
				return;
			}
			int num = Queue.FindIndex((Track x) => x.Uid == t.Uid);
			if (num >= 0)
			{
				Queue.RemoveAt(num);
				if (num < Index)
				{
					Index--;
				}
			}
			Queue.Insert(Mathf.Min(Index + 1, Queue.Count), t);
			upNext = t;
		}
	}

	public bool RemoveAt(int i)
	{
		if (i < 0 || i >= Queue.Count || i == Index)
		{
			return false;
		}
		if (upNext == Queue[i])
		{
			upNext = null;
		}
		Queue.RemoveAt(i);
		if (i < Index)
		{
			Index--;
		}
		return true;
	}

	public void Move(int from, int to)
	{
		if (from != to && from >= 0 && to >= 0 && from < Queue.Count && to < Queue.Count)
		{
			Track item = Queue[from];
			Queue.RemoveAt(from);
			Queue.Insert(to, item);
			if (Index == from)
			{
				Index = to;
			}
			else if (from < Index && to >= Index)
			{
				Index--;
			}
			else if (from > Index && to <= Index)
			{
				Index++;
			}
		}
	}

	public void KeepOnlyCurrent()
	{
		upNext = null;
		if (Current == null || Index < 0 || Index >= Queue.Count)
		{
			Queue.Clear();
			Index = -1;
			return;
		}
		Track item = Queue[Index];
		Queue.Clear();
		Queue.Add(item);
		Index = 0;
	}

	public void RestoreQueue(List<Track> list, int index)
	{
		Queue.Clear();
		Queue.AddRange(list);
		Index = Mathf.Clamp(index, -1, Queue.Count - 1);
	}

	public void Previous()
	{
		if (Following)
		{
			FollowCommand("prev");
		}
		else if (PositionMs - clipOffsetMs > 3000 && (Object)(object)src.clip != (Object)null)
		{
			Seek(clipOffsetMs);
		}
		else
		{
			PlayIndex(Index - 1);
		}
	}

	public void TogglePause()
	{
		if (Following)
		{
			FollowCommand("toggle");
			FollowState(!extPlaying, ExtNow, force: false);
		}
		else if (State == PlayState.Playing)
		{
			src.Pause();
			State = PlayState.Paused;
		}
		else if (State == PlayState.Paused)
		{
			src.UnPause();
			State = PlayState.Playing;
		}
	}

	public void Stop()
	{
		Following = false;
		FollowApp = "";
		token++;
		((MonoBehaviour)this).StopAllCoroutines();
		if ((Object)(object)src != (Object)null)
		{
			src.Stop();
			DropClip();
		}
		State = PlayState.Stopped;
		Current = null;
		CurrentLyrics = null;
		CurrentUrl = null;
		TrackChanged(null);
	}

	public void Seek(long songMs)
	{
		if (Following)
		{
			long num = Math.Max(0L, songMs - FollowOffsetMs - FollowAppOffsetMs);
			FollowCommand("seek " + num);
			extPos = num;
			extAt = Time.unscaledTime;
		}
		else if (!((Object)(object)src.clip == (Object)null))
		{
			int num2 = (int)(Mathf.Clamp((float)(songMs - clipOffsetMs) / 1000f, 0f, src.clip.length - 0.05f) * (float)src.clip.frequency);
			src.timeSamples = Mathf.Clamp(num2, 0, src.clip.samples - 1);
		}
	}

	private void DropClip()
	{
		AudioClip clip = src.clip;
		src.clip = null;
		if ((Object)(object)clip != (Object)null)
		{
			Object.Destroy((Object)(object)clip);
		}
	}

	private IEnumerator Load(Track t, int my)
	{
		src.Stop();
		DropClip();
		State = PlayState.Loading;
		LoadProgress = 0f;
		Message = "";
		Current = t;
		CurrentLyrics = null;
		CurrentUrl = null;
		clipOffsetMs = 0L;
		TrackChanged(t);
		LyricsSource = "";
		Jobs.Run(() =>
		{
			Lyrics lyrics = null;
			try
			{
				lyrics = Catalog.GetLyrics(t);
			}
			catch (Exception ex)
			{
				Jobs.Log("lyrics from " + Sources.Name(t.Source, chinese: false) + " failed: " + ex.Message);
				if (t.Source == "")
				{
					throw;
				}
			}
			if (lyrics != null && lyrics.Lines.Count == 0)
			{
				lyrics = null;
			}
			string text = ((t.Source == "qq") ? "qq" : ((t.Source == "kg") ? "kugou" : "netease"));
			string value = ((lyrics == null) ? "" : (text + (lyrics.WordTimed ? "-yrc" : "-lrc")));
			if (MatchWordTimed && (lyrics == null || !lyrics.WordTimed))
			{
				Lyrics lyrics2 = LyricsMatcher.FindWordTimed(Client, t.Name, t.Artists, t.DurationMs, (t.Source == "") ? t.Id : 0, lyrics, (string s) =>
				{
					Jobs.Log(s);
				});
				if (lyrics2 != null)
				{
					lyrics = lyrics2;
					value = "matched-yrc";
				}
			}
			return new KeyValuePair<Lyrics, string>(lyrics, value);
		}, (KeyValuePair<Lyrics, string> r) =>
		{
			if (my == token)
			{
				CurrentLyrics = r.Key;
				LyricsSource = r.Value;
				Probe.Event("lyrics", "src", SourceTag(t), "got", (r.Value.Length == 0) ? "none" : r.Value);
			}
		}, (Exception e) =>
		{
			Jobs.Log("lyrics failed for " + t.Uid + ": " + e.Message);
		});
		SongUrl url = null;
		bool done = false;
		Jobs.Run(() => Catalog.GetSongUrl(t), (SongUrl u) =>
		{
			url = u;
			done = true;
		}, (Exception e) =>
		{
			Jobs.Log("song url failed: " + e.Message);
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
		if (my != token)
		{
			yield break;
		}
		if (url == null)
		{
			if (Catalog.Expired(t.Source))
			{
				Fail(Sources.Name(t.Source) + " 的登录过期了：打开播放器，点右上角「重新登录」扫码", "Your " + Sources.Name(t.Source, chinese: false) + " login has expired: open the player and scan again");
			}
			else if (t.Source == "qq" && !Catalog.LoggedIn("qq"))
			{
				Fail("QQ音乐要先登录才能播放（搜索页选 QQ音乐 → 右上角扫码登录）", "QQ Music only plays for a logged-in account (pick QQ Music on the search page, then log in)");
			}
			else if (t.Source == "kg" && !Catalog.LoggedIn("kg"))
			{
				Fail("这首歌在酷狗要登录会员才能听", "This song needs a logged-in KuGou member");
			}
			else
			{
				Fail("这首歌放不了（可能需要会员或已下架）", "Can't play this song (VIP only or removed)");
			}
			yield break;
		}
		CurrentUrl = url;
		UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(url.Url, (AudioType)13);
		try
		{
			DownloadHandlerAudioClip val = (DownloadHandlerAudioClip)req.downloadHandler;
			val.streamAudio = false;
			val.compressed = true;
			req.timeout = 60;
			UnityWebRequestAsyncOperation op = req.SendWebRequest();
			while (!((AsyncOperation)op).isDone)
			{
				LoadProgress = req.downloadProgress;
				if (my != token)
				{
					req.Abort();
					yield break;
				}
				yield return null;
			}
			if (my != token)
			{
				yield break;
			}
			if ((int)req.result != 1)
			{
				Jobs.Log("download failed: " + ((object)req.result/*cast due to constrained. prefix*/).ToString() + ", " + req.error + "; " + DescribeDownload(req, url, t, withBytes: false));
				Fail("下载失败：" + req.error, "Download failed: " + req.error);
				yield break;
			}
			AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
			if ((Object)(object)clip == (Object)null)
			{
				Jobs.Log("decode failed (no clip): " + DescribeDownload(req, url, t, withBytes: true));
				Fail("音频解码失败", "Could not decode the audio");
				yield break;
			}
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
			if ((int)clip.loadState != 2)
			{
				Jobs.Log("decode failed (load state " + ((object)clip.loadState/*cast due to constrained. prefix*/).ToString() + " after " + wait.ToString("0.0") + " s, clip " + clip.length.ToString("0.0") + " s, " + clip.frequency + " Hz, " + clip.channels + " ch): " + DescribeDownload(req, url, t, withBytes: true));
				Fail("音频解码失败", "Could not decode the audio");
				Object.Destroy((Object)(object)clip);
				yield break;
			}
			((Object)clip).name = "AoenMusicPlayer " + t.Uid;
			src.outputAudioMixerGroup = MixerGroup();
			src.clip = clip;
			clipOffsetMs = (url.Trial ? url.TrialStartMs : 0);
			if (holdAfterLoad)
			{
				holdAfterLoad = false;
				float holdSec = Mathf.Clamp((float)holdPosMs / 1000f, 0f, Mathf.Max(0f, clip.length - 0.02f));
				// 先真正开始播放再定位、暂停，否则 AudioSource 仍处于 Stopped，点播放不会有反应
				src.Play();
				src.time = holdSec;
				src.Pause();
				playingSince = Time.unscaledTime;
				State = PlayState.Paused;
			}
			else
			{
				src.Play();
				playingSince = Time.unscaledTime;
				State = PlayState.Playing;
			}
			MusicPlayer musicPlayer = this;
			string message;
			if (url.Trial)
			{
				message = (Catalog.Expired(t.Source) ? Plugin_T("试听片段：" + Sources.Name(t.Source) + " 的登录过期了，重新扫码后才能听完整首", "Preview only: your " + Sources.Name(t.Source, chinese: false) + " login has expired, scan again for the full song") : Plugin_T("试听片段（需要会员才能听完整首）", "Preview only (full song needs VIP)"));
			}
			else
			{
				message = "";
			}
			musicPlayer.Message = message;
			Jobs.Log("playing " + t?.ToString() + (url.Trial ? " (trial)" : "") + ", " + clip.length.ToString("0.0") + " s, " + clip.frequency + " Hz, mixer " + (((Object)(object)src.outputAudioMixerGroup != (Object)null) ? ((Object)src.outputAudioMixerGroup).name : "none"));
			Probe.Event("play", "src", SourceTag(t), "trial", url.Trial, "len", (int)clip.length);
		}
		finally
		{
			((IDisposable)req)?.Dispose();
		}
	}

	private static string SourceTag(Track t)
	{
		if (t != null)
		{
			if (!(t.Source == "qq"))
			{
				if (!(t.Source == "kg"))
				{
					return "netease";
				}
				return "kugou";
			}
			return "qq";
		}
		return "";
	}

	private static string DescribeDownload(UnityWebRequest req, SongUrl url, Track t, bool withBytes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("src ").Append(SourceTag(t)).Append(", song ")
			.Append((t != null) ? t.Uid : "?");
		stringBuilder.Append(", asked type ").Append(url.Type).Append(", ")
			.Append(url.Bitrate)
			.Append(" bps")
			.Append(url.Trial ? ", trial" : "");
		try
		{
			Uri uri = new Uri(url.Url);
			stringBuilder.Append(", host ").Append(uri.Host).Append(", ext ")
				.Append(Path.GetExtension(uri.AbsolutePath));
		}
		catch
		{
			stringBuilder.Append(", bad link");
		}
		stringBuilder.Append(", http ").Append(req.responseCode);
		stringBuilder.Append(", content-type ").Append(req.GetResponseHeader("Content-Type") ?? "none");
		stringBuilder.Append(", content-length ").Append(req.GetResponseHeader("Content-Length") ?? "none");
		stringBuilder.Append(", got ").Append(req.downloadedBytes).Append(" bytes");
		if (withBytes)
		{
			try
			{
				byte[] data = req.downloadHandler.data;
				if (data == null)
				{
					stringBuilder.Append(", first bytes n/a");
				}
				else
				{
					int num = Math.Min(16, data.Length);
					stringBuilder.Append(", first bytes ").Append(BitConverter.ToString(data, 0, num));
					StringBuilder stringBuilder2 = new StringBuilder();
					for (int i = 0; i < num; i++)
					{
						stringBuilder2.Append((char)((data[i] >= 32 && data[i] < 127) ? data[i] : 46));
					}
					stringBuilder.Append(" \"").Append(stringBuilder2).Append('"');
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append(", first bytes n/a (").Append(ex.GetType().Name).Append(')');
			}
		}
		return stringBuilder.ToString();
	}

	private static string Plugin_T(string zh, string en)
	{
		return T(zh, en);
	}

	private void Fail(string zh, string en)
	{
		State = PlayState.Error;
		Message = T(zh, en);
		Jobs.Log("play failed: " + en + " (" + Current?.ToString() + ")");
		Probe.Event("play_fail", "src", SourceTag(Current), "why", en);
		int my = token;
		((MonoBehaviour)this).StartCoroutine(SkipLater(my));
	}

	private IEnumerator SkipLater(int my)
	{
		yield return (object)new WaitForSecondsRealtime(2.5f);
		if (my == token && State == PlayState.Error && Queue.Count > 1)
		{
			Next(auto: true);
		}
	}

	private void UpdateBass()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (!Analyse || State != PlayState.Playing || !src.isPlaying)
		{
			Bass = Mathf.MoveTowards(Bass, 0f, unscaledDeltaTime * 3f);
			return;
		}
		src.GetSpectrumData(spectrum, 0, (FFTWindow)3);
		float num = spectrum[1] + spectrum[2] + spectrum[3];
		bassPeak = Mathf.Max(new float[3]
		{
			num,
			bassPeak * Mathf.Exp((0f - unscaledDeltaTime) * 0.25f),
			1E-05f
		});
		bassAvg = Mathf.Lerp(bassAvg, num, 1f - Mathf.Exp((0f - unscaledDeltaTime) * 1.5f));
		float num2 = Mathf.Clamp01((num - bassAvg) / Mathf.Max(1E-05f, bassPeak - bassAvg));
		Bass = ((num2 > Bass) ? Mathf.Lerp(Bass, num2, 1f - Mathf.Exp((0f - unscaledDeltaTime) * 40f)) : (Bass * Mathf.Exp((0f - unscaledDeltaTime) * 5f)));
	}

	private void Update()
	{
		UpdateBass();
		if (!Following && State == PlayState.Playing && !((Object)(object)src.clip == (Object)null) && !src.isPlaying && Time.unscaledTime - playingSince > 1f && (src.timeSamples == 0 || src.timeSamples >= src.clip.samples - 2048))
		{
			Next(auto: true);
		}
	}
}
