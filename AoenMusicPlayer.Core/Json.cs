using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AoenMusicPlayer.Core;

public static class Json
{
	public static object Parse(string text)
	{
		if (text == null)
		{
			return null;
		}
		int i = 0;
		return Value(text, ref i);
	}

	private static void Ws(string s, ref int i)
	{
		while (i < s.Length && char.IsWhiteSpace(s[i]))
		{
			i++;
		}
	}

	private static object Value(string s, ref int i)
	{
		Ws(s, ref i);
		if (i >= s.Length)
		{
			throw new FormatException("json: unexpected end");
		}
		switch (s[i])
		{
		case '{':
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			i++;
			Ws(s, ref i);
			if (i < s.Length && s[i] == '}')
			{
				i++;
				return dictionary;
			}
			while (true)
			{
				Ws(s, ref i);
				string key = Str(s, ref i);
				Ws(s, ref i);
				if (i >= s.Length || s[i] != ':')
				{
					throw new FormatException("json: ':' expected at " + i);
				}
				i++;
				dictionary[key] = Value(s, ref i);
				Ws(s, ref i);
				if (i >= s.Length || s[i] != ',')
				{
					break;
				}
				i++;
			}
			if (i < s.Length && s[i] == '}')
			{
				i++;
				return dictionary;
			}
			throw new FormatException("json: ',' or '}' expected at " + i);
		}
		case '[':
		{
			List<object> list = new List<object>();
			i++;
			Ws(s, ref i);
			if (i < s.Length && s[i] == ']')
			{
				i++;
				return list;
			}
			while (true)
			{
				list.Add(Value(s, ref i));
				Ws(s, ref i);
				if (i >= s.Length || s[i] != ',')
				{
					break;
				}
				i++;
			}
			if (i < s.Length && s[i] == ']')
			{
				i++;
				return list;
			}
			throw new FormatException("json: ',' or ']' expected at " + i);
		}
		case '"':
			return Str(s, ref i);
		default:
		{
			if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "true", 0, 4) == 0)
			{
				i += 4;
				return true;
			}
			if (s.Length - i >= 5 && string.CompareOrdinal(s, i, "false", 0, 5) == 0)
			{
				i += 5;
				return false;
			}
			if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "null", 0, 4) == 0)
			{
				i += 4;
				return null;
			}
			int num = i;
			while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0)
			{
				i++;
			}
			if (num == i)
			{
				throw new FormatException("json: bad value at " + i);
			}
			return double.Parse(s.Substring(num, i - num), NumberStyles.Float, CultureInfo.InvariantCulture);
		}
		}
	}

	private static string Str(string s, ref int i)
	{
		if (s[i] != '"')
		{
			throw new FormatException("json: string expected at " + i);
		}
		i++;
		StringBuilder stringBuilder = new StringBuilder();
		while (i < s.Length)
		{
			char c = s[i++];
			switch (c)
			{
			case '"':
				return stringBuilder.ToString();
			default:
				stringBuilder.Append(c);
				break;
			case '\\':
			{
				char c2 = s[i++];
				switch (c2)
				{
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				case 't':
					stringBuilder.Append('\t');
					break;
				case 'b':
					stringBuilder.Append('\b');
					break;
				case 'f':
					stringBuilder.Append('\f');
					break;
				case 'u':
					stringBuilder.Append((char)Convert.ToInt32(s.Substring(i, 4), 16));
					i += 4;
					break;
				default:
					stringBuilder.Append(c2);
					break;
				}
				break;
			}
			}
		}
		throw new FormatException("json: unterminated string");
	}

	public static string Write(object v)
	{
		StringBuilder stringBuilder = new StringBuilder();
		WriteTo(stringBuilder, v);
		return stringBuilder.ToString();
	}

	private static void WriteTo(StringBuilder sb, object v)
	{
		if (v != null)
		{
			if (!(v is string s))
			{
				if (!(v is bool flag))
				{
					if (!(v is int num))
					{
						if (!(v is long num2))
						{
							if (!(v is double num3))
							{
								if (!(v is float num4))
								{
									if (!(v is IDictionary<string, object> dictionary))
									{
										if (v is IEnumerable enumerable)
										{
											sb.Append('[');
											bool flag2 = true;
											foreach (object item in enumerable)
											{
												if (!flag2)
												{
													sb.Append(',');
												}
												flag2 = false;
												WriteTo(sb, item);
											}
											sb.Append(']');
										}
										else
										{
											Quote(sb, v.ToString());
										}
										return;
									}
									sb.Append('{');
									bool flag3 = true;
									foreach (KeyValuePair<string, object> item2 in dictionary)
									{
										if (!flag3)
										{
											sb.Append(',');
										}
										flag3 = false;
										Quote(sb, item2.Key);
										sb.Append(':');
										WriteTo(sb, item2.Value);
									}
									sb.Append('}');
								}
								else
								{
									sb.Append(num4.ToString("R", CultureInfo.InvariantCulture));
								}
							}
							else
							{
								sb.Append(num3.ToString("R", CultureInfo.InvariantCulture));
							}
						}
						else
						{
							sb.Append(num2.ToString(CultureInfo.InvariantCulture));
						}
					}
					else
					{
						sb.Append(num.ToString(CultureInfo.InvariantCulture));
					}
				}
				else
				{
					sb.Append(flag ? "true" : "false");
				}
			}
			else
			{
				Quote(sb, s);
			}
		}
		else
		{
			sb.Append("null");
		}
	}

	private static void Quote(StringBuilder sb, string s)
	{
		sb.Append('"');
		foreach (char c in s)
		{
			switch (c)
			{
			case '"':
				sb.Append("\\\"");
				continue;
			case '\\':
				sb.Append("\\\\");
				continue;
			case '\n':
				sb.Append("\\n");
				continue;
			case '\r':
				sb.Append("\\r");
				continue;
			case '\t':
				sb.Append("\\t");
				continue;
			}
			if (c < ' ')
			{
				StringBuilder stringBuilder = sb.Append("\\u");
				int num = c;
				stringBuilder.Append(num.ToString("x4"));
			}
			else
			{
				sb.Append(c);
			}
		}
		sb.Append('"');
	}

	public static Dictionary<string, object> Obj(object o, string key)
	{
		return Get(o, key) as Dictionary<string, object>;
	}

	public static List<object> Arr(object o, string key)
	{
		return Get(o, key) as List<object>;
	}

	public static object Get(object o, string key)
	{
		if (!(o is Dictionary<string, object> dictionary) || key == null || !dictionary.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static string Str(object o, string key)
	{
		object obj = Get(o, key);
		object obj2;
		if (obj != null)
		{
			obj2 = obj as string;
			if (obj2 == null)
			{
				return Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
		}
		else
		{
			obj2 = null;
		}
		return (string)obj2;
	}

	public static long Long(object o, string key, long def = 0L)
	{
		object obj = Get(o, key);
		if (obj is double num)
		{
			return (long)num;
		}
		if (obj is string s && long.TryParse(s, out var result))
		{
			return result;
		}
		return def;
	}

	public static bool Bool(object o, string key)
	{
		object obj = Get(o, key);
		bool flag = default;
		int num;
		if (obj is bool)
		{
			flag = (bool)obj;
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
	}

	public static object Path(object o, string path)
	{
		string[] array = path.Split('.', StringSplitOptions.None);
		foreach (string text in array)
		{
			if (o == null)
			{
				return null;
			}
			o = ((!(o is List<object> list) || !int.TryParse(text, out var result)) ? Get(o, text) : ((result >= 0 && result < list.Count) ? list[result] : null));
		}
		return o;
	}
}
