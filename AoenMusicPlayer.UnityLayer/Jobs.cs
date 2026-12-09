using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public class Jobs : MonoBehaviour
{
	private static Jobs instance;

	private static readonly Queue<Action> mainQueue = new Queue<Action>();

	public static Action<string> Log = (string s) =>
	{
		Debug.Log((object)("[AoenMusicPlayer] " + s));
	};

	public static void Ensure(GameObject host)
	{
		if ((Object)(object)instance == (Object)null)
		{
			instance = host.AddComponent<Jobs>();
		}
	}

	public static void Run<T>(Func<T> work, Action<T> done, Action<Exception> fail = null)
	{
		ThreadPool.QueueUserWorkItem((object _) =>
		{
			T result = default;
			Exception error = null;
			try
			{
				result = work();
			}
			catch (Exception ex)
			{
				error = ex;
			}
			Post(() =>
			{
				if (error != null)
				{
					if (fail != null)
					{
						fail(error);
					}
					else
					{
						Log("job failed: " + error.GetType().Name + ": " + error.Message);
					}
				}
				else
				{
					done?.Invoke(result);
				}
			});
		});
	}

	public static void Post(Action a)
	{
		lock (mainQueue)
		{
			mainQueue.Enqueue(a);
		}
	}

	private void Update()
	{
		while (true)
		{
			Action action;
			lock (mainQueue)
			{
				if (mainQueue.Count == 0)
				{
					break;
				}
				action = mainQueue.Dequeue();
			}
			try
			{
				action();
			}
			catch (Exception ex)
			{
				Log("main-thread callback failed: " + ex);
			}
		}
	}
}
