using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AoenMusicPlayer.Core;

public sealed class StyleStore
{
	public readonly List<StyleProfile> User = new List<StyleProfile>();

	private readonly string file;

	public Action<string> Log = (string s) =>
	{
	};

	public StyleStore(string file)
	{
		this.file = file;
		Load();
	}

	public void Load()
	{
		User.Clear();
		try
		{
			if (string.IsNullOrEmpty(file) || !File.Exists(file))
			{
				return;
			}
			string[] array = File.ReadAllLines(file, Encoding.UTF8);
			for (int i = 0; i < array.Length; i++)
			{
				if (StyleCode.TryParse(array[i], out var profile, out var _))
				{
					profile.Name = UniqueName(profile.Name, null);
					User.Add(profile);
				}
			}
		}
		catch (Exception ex)
		{
			Log("styles: could not read " + file + ": " + ex.Message);
		}
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(file))
		{
			return;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(file);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			List<string> list = new List<string>();
			foreach (StyleProfile item in User)
			{
				list.Add(item.ToCode());
			}
			File.WriteAllLines(file, list.ToArray(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			Log("styles: could not write " + file + ": " + ex.Message);
		}
	}

	public StyleProfile Find(string name)
	{
		foreach (StyleProfile item in User)
		{
			if (item.Name == name)
			{
				return item;
			}
		}
		return null;
	}

	public string UniqueName(string wanted, StyleProfile self)
	{
		string text = StyleCode.CleanName(wanted);
		Func<string, bool> func = (string n) =>
		{
			foreach (StyleProfile item in User)
			{
				if (item != self && item.Name == n)
				{
					return true;
				}
			}
			StylePreset[] all = StylePresets.All;
			foreach (StylePreset stylePreset in all)
			{
				if (stylePreset.NameZh == n || stylePreset.NameEn == n)
				{
					return true;
				}
			}
			return false;
		};
		if (!func(text))
		{
			return text;
		}
		string text2 = text;
		int num = text2.LastIndexOf(' ');
		if (num > 0 && int.TryParse(text2.Substring(num + 1), out var _))
		{
			text2 = text2.Substring(0, num);
		}
		if (text2.Length > 20)
		{
			text2 = text2.Substring(0, 20).Trim();
		}
		int num2 = 2;
		while (func(text2 + " " + num2))
		{
			num2++;
		}
		return text2 + " " + num2;
	}

	public StyleProfile Add(StyleProfile p)
	{
		p.Name = UniqueName(p.Name, null);
		User.Add(p);
		Save();
		return p;
	}

	public void Remove(StyleProfile p)
	{
		if (User.Remove(p))
		{
			Save();
		}
	}

	public void Rename(StyleProfile p, string name)
	{
		p.Name = UniqueName(name, p);
		Save();
	}
}
