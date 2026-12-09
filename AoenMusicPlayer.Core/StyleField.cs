using System;
using System.Globalization;
using System.Reflection;

namespace AoenMusicPlayer.Core;

public sealed class StyleField
{
	public string Key;

	public string GroupZh;

	public string GroupEn;

	public string NameZh;

	public string NameEn;

	public string HintZh = "";

	public string HintEn = "";

	public float Min;

	public float Max;

	public float Step;

	public FieldUnit Unit;

	public bool Hex;

	public bool File;

	public string[] LabelsZh;

	public string[] LabelsEn;

	public Func<StyleProfile, bool> When;

	public FieldInfo Info;

	public Type Type => Info.FieldType;

	public bool IsNumber
	{
		get
		{
			if (!(Type == typeof(float)))
			{
				return Type == typeof(int);
			}
			return true;
		}
	}

	public object Get(StyleProfile p)
	{
		return Info.GetValue(p);
	}

	public void Set(StyleProfile p, object v)
	{
		Info.SetValue(p, v);
	}

	public bool Shown(StyleProfile p)
	{
		if (When != null)
		{
			return When(p);
		}
		return true;
	}

	public string Text(StyleProfile p)
	{
		object obj = Get(p);
		if (obj is float num)
		{
			return num.ToString("0.###", CultureInfo.InvariantCulture);
		}
		if (obj is bool)
		{
			if (!(bool)obj)
			{
				return "0";
			}
			return "1";
		}
		if (obj != null)
		{
			return obj.ToString();
		}
		return "";
	}

	public bool TryParse(string s, out object v)
	{
		v = null;
		s = (s ?? "").Trim();
		if (Type == typeof(float))
		{
			if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result))
			{
				return false;
			}
			v = Math.Max(Min, Math.Min(Max, result));
			return true;
		}
		if (Type == typeof(int))
		{
			if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				return false;
			}
			v = (int)Math.Max(Min, Math.Min(Max, result2));
			return true;
		}
		if (Type == typeof(bool))
		{
			switch (s.ToLowerInvariant())
			{
			case "1":
			case "true":
			case "on":
				v = true;
				return true;
			case "0":
			case "false":
			case "off":
				v = false;
				return true;
			default:
				return false;
			}
		}
		if (Type.IsEnum)
		{
			string[] names = Enum.GetNames(Type);
			foreach (string text in names)
			{
				if (string.Equals(text, s, StringComparison.OrdinalIgnoreCase))
				{
					v = Enum.Parse(Type, text);
					return true;
				}
			}
			return false;
		}
		if (Hex)
		{
			string text2 = StyleCode.CleanHex(s);
			if (text2 == null)
			{
				return false;
			}
			v = text2;
			return true;
		}
		v = StyleCode.CleanText(s, 60);
		return true;
	}

	public void Nudge(StyleProfile p, int dir)
	{
		object obj = Get(p);
		if (obj is bool flag)
		{
			Set(p, !flag);
		}
		else if (obj is float num)
		{
			double value = Math.Round((num + (float)dir * Step) / Step) * (double)Step;
			Set(p, (float)Math.Max(Min, Math.Min(Max, Math.Round(value, 4))));
		}
		else if (obj is int num2)
		{
			Set(p, (int)Math.Max(Min, Math.Min(Max, num2 + dir)));
		}
		else if (Type.IsEnum)
		{
			Array values = Enum.GetValues(Type);
			int num3 = Array.IndexOf(values, obj);
			Set(p, values.GetValue(((num3 + dir) % values.Length + values.Length) % values.Length));
		}
	}

	public string Show(StyleProfile p, bool zh)
	{
		object obj = Get(p);
		if (obj is bool)
		{
			if (!(bool)obj)
			{
				if (!zh)
				{
					return "off";
				}
				return "关";
			}
			if (!zh)
			{
				return "on";
			}
			return "开";
		}
		if (obj is float num)
		{
			return Unit switch
			{
				FieldUnit.Percent => Math.Round(num * 100f).ToString(CultureInfo.InvariantCulture) + "%", 
				FieldUnit.Em => num.ToString("0.00", CultureInfo.InvariantCulture) + (zh ? " 字高" : " em"), 
				FieldUnit.Spacing => ((num > 0f) ? "+" : "") + Math.Round(num).ToString(CultureInfo.InvariantCulture) + "%", 
				_ => num.ToString("0.00", CultureInfo.InvariantCulture), 
			};
		}
		if (obj is int num2)
		{
			if (num2 != 0 || Unit != FieldUnit.Layers)
			{
				return num2.ToString(CultureInfo.InvariantCulture);
			}
			if (!zh)
			{
				return "off";
			}
			return "关";
		}
		if (Type.IsEnum)
		{
			int num3 = Convert.ToInt32(obj);
			string[] array = (zh ? LabelsZh : LabelsEn);
			if (array == null || num3 < 0 || num3 >= array.Length)
			{
				return obj.ToString();
			}
			return array[num3];
		}
		string text = (obj as string) ?? "";
		if (!Hex)
		{
			if (text.Length != 0)
			{
				return text;
			}
			if (!zh)
			{
				return "none";
			}
			return "未选";
		}
		return "#" + text;
	}
}
