using System;
using System.Collections.Generic;

namespace AoenMusicPlayer.Core;

public static class Palette
{
	public static CoverColors Default()
	{
		CoverColors coverColors = new CoverColors();
		coverColors.Accent = new Rgb(1f, 0.78f, 0.45f);
		coverColors.Text = new Rgb(1f, 0.96f, 0.9f);
		coverColors.Highlight = new Rgb(1f, 1f, 1f);
		coverColors.Glow = new Rgb(1f, 0.78f, 0.45f);
		coverColors.Translation = new Rgb(0.86f, 0.84f, 0.78f);
		coverColors.FromCover = false;
		coverColors.Gradient = new Rgb[3]
		{
			new Rgb(1f, 0.9f, 0.58f),
			new Rgb(1f, 0.74f, 0.38f),
			new Rgb(1f, 0.56f, 0.36f)
		};
		return coverColors;
	}

	public static CoverColors FromPixels(byte[] rgba)
	{
		if (rgba == null || rgba.Length < 16)
		{
			return Default();
		}
		int[] array = new int[4096];
		long[] array2 = new long[4096];
		long[] array3 = new long[4096];
		long[] array4 = new long[4096];
		int num = 0;
		int num2 = Math.Max(1, rgba.Length / 4 / 4096) * 4;
		for (int i = 0; i + 3 < rgba.Length; i += num2)
		{
			if (rgba[i + 3] >= 128)
			{
				int num3 = rgba[i];
				int num4 = rgba[i + 1];
				int num5 = rgba[i + 2];
				int num6 = (num3 >> 4 << 8) | (num4 >> 4 << 4) | (num5 >> 4);
				array[num6]++;
				array2[num6] += num3;
				array3[num6] += num4;
				array4[num6] += num5;
				num++;
			}
		}
		if (num == 0)
		{
			return Default();
		}
		float num7 = float.MinValue;
		float num8 = 0f;
		float num9 = 0f;
		float num10 = 0f;
		float[] array5 = new float[4096];
		float[] array6 = new float[4096];
		float[] array7 = new float[4096];
		float[] array8 = new float[4096];
		for (int j = 0; j < 4096; j++)
		{
			array5[j] = float.MinValue;
			if (array[j] != 0)
			{
				float num11 = (float)array2[j] / (255f * (float)array[j]);
				float num12 = (float)array3[j] / (255f * (float)array[j]);
				float num13 = (float)array4[j] / (255f * (float)array[j]);
				ToHsv(num11, num12, num13, out var h, out var s, out var v);
				float num14 = Math.Max(num11, Math.Max(num12, num13)) - Math.Min(num11, Math.Min(num12, num13));
				float num15 = (float)Math.Sqrt((float)array[j] / (float)num);
				array5[j] = 3f * num15 + 1.6f * num14 - 0.8f * Math.Abs(v - 0.7f);
				array6[j] = h;
				array7[j] = s;
				array8[j] = v;
				if (array5[j] > num7)
				{
					num7 = array5[j];
					num8 = h;
					num9 = s;
					num10 = v;
				}
			}
		}
		if (num9 < 0.15f || num10 < 0.12f)
		{
			return Default();
		}
		List<float> list = new List<float> { num8 };
		List<float> list2 = new List<float> { num9 };
		while (list.Count < 3)
		{
			int num16 = -1;
			for (int k = 0; k < 4096; k++)
			{
				if (array[k] == 0 || array7[k] < 0.2f || array8[k] < 0.2f || array[k] < num / 150)
				{
					continue;
				}
				bool flag = true;
				foreach (float item in list)
				{
					float num17 = Math.Abs(array6[k] - item);
					if (Math.Min(num17, 1f - num17) < 0.07f)
					{
						flag = false;
					}
				}
				if (flag && (num16 < 0 || array5[k] > array5[num16]))
				{
					num16 = k;
				}
			}
			if (num16 < 0)
			{
				break;
			}
			list.Add(array6[num16]);
			list2.Add(array7[num16]);
		}
		Rgb[] array9 = new Rgb[3];
		if (list.Count == 1)
		{
			array9[0] = FromHsv(num8, Clamp(num9 * 0.6f, 0.36f, 0.5f), 1f);
			array9[1] = FromHsv(num8, Clamp(num9 * 0.8f, 0.5f, 0.64f), 1f);
			array9[2] = FromHsv(num8, Clamp(num9, 0.62f, 0.8f), 1f);
		}
		else
		{
			for (int l = 0; l < 3; l++)
			{
				int index = Math.Min(l, list.Count - 1);
				float num18 = ((list.Count == 2 && l == 1) ? 0.6f : 1f);
				array9[l] = FromHsv(list[index], Clamp(list2[index], 0.5f, 0.78f) * num18, 1f);
			}
		}
		if (list.Count == 2)
		{
			array9[2] = array9[1];
			array9[1] = Mix(array9[0], FromHsv(list[1], Clamp(list2[1], 0.5f, 0.78f), 1f), 0.5f);
			array9[2] = FromHsv(list[1], Clamp(list2[1], 0.5f, 0.78f), 1f);
		}
		return new CoverColors
		{
			Accent = FromHsv(num8, num9, Math.Max(num10, 0.6f)),
			Text = FromHsv(num8, Math.Min(num9, 0.22f), 1f),
			Highlight = FromHsv(num8, Math.Min(num9, 0.08f), 1f),
			Glow = FromHsv(num8, Clamp(num9, 0.55f, 0.9f), 1f),
			Translation = FromHsv(num8, Math.Min(num9, 0.15f), 0.88f),
			Gradient = array9,
			FromCover = true
		};
	}

	private static float Clamp(float x, float a, float b)
	{
		if (!(x < a))
		{
			if (!(x > b))
			{
				return x;
			}
			return b;
		}
		return a;
	}

	private static Rgb Mix(Rgb a, Rgb b, float t)
	{
		return new Rgb(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t);
	}

	public static void ToHsv(float r, float g, float b, out float h, out float s, out float v)
	{
		float num = Math.Max(r, Math.Max(g, b));
		float num2 = Math.Min(r, Math.Min(g, b));
		v = num;
		float num3 = num - num2;
		s = ((num <= 0f) ? 0f : (num3 / num));
		if (num3 <= 1E-05f)
		{
			h = 0f;
			return;
		}
		if (num == r)
		{
			h = (g - b) / num3 % 6f;
		}
		else if (num == g)
		{
			h = (b - r) / num3 + 2f;
		}
		else
		{
			h = (r - g) / num3 + 4f;
		}
		h /= 6f;
		if (h < 0f)
		{
			h++;
		}
	}

	public static Rgb FromHsv(float h, float s, float v)
	{
		float num = v * s;
		float num2 = num * (1f - Math.Abs(h * 6f % 2f - 1f));
		float num3 = v - num;
		float num4;
		float num5;
		float num6;
		switch ((int)(h * 6f) % 6)
		{
		case 0:
			num4 = num;
			num5 = num2;
			num6 = 0f;
			break;
		case 1:
			num4 = num2;
			num5 = num;
			num6 = 0f;
			break;
		case 2:
			num4 = 0f;
			num5 = num;
			num6 = num2;
			break;
		case 3:
			num4 = 0f;
			num5 = num2;
			num6 = num;
			break;
		case 4:
			num4 = num2;
			num5 = 0f;
			num6 = num;
			break;
		default:
			num4 = num;
			num5 = 0f;
			num6 = num2;
			break;
		}
		return new Rgb(num4 + num3, num5 + num3, num6 + num3);
	}
}
