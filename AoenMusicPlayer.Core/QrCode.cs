using System;
using System.Collections.Generic;
using System.Text;

namespace AoenMusicPlayer.Core;

public static class QrCode
{
	private sealed class Builder
	{
		private readonly int ver;

		private readonly int size;

		private readonly bool[,] mod;

		private readonly bool[,] fn;

		public Builder(int ver)
		{
			this.ver = ver;
			size = ver * 4 + 17;
			mod = new bool[size, size];
			fn = new bool[size, size];
		}

		private void Set(int x, int y, bool dark)
		{
			mod[y, x] = dark;
			fn[y, x] = true;
		}

		public bool[,] Build(byte[] data)
		{
			List<int> data2 = AddEcc(DataBits(data));
			DrawFunctionPatterns();
			DrawCodewords(data2);
			int num = 0;
			long num2 = long.MaxValue;
			for (int i = 0; i < 8; i++)
			{
				ApplyMask(i);
				DrawFormat(i);
				long num3 = Penalty();
				if (num3 < num2)
				{
					num2 = num3;
					num = i;
				}
				ApplyMask(i);
			}
			ApplyMask(num);
			DrawFormat(num);
			return mod;
		}

		private List<int> DataBits(byte[] data)
		{
			List<bool> bits = new List<bool>();
			Append(4, 4);
			Append(data.Length, (ver < 10) ? 8 : 16);
			for (int i = 0; i < data.Length; i++)
			{
				Append(data[i], 8);
			}
			int num = DataCodewords(ver) * 8;
			Append(0, Math.Min(4, num - bits.Count));
			Append(0, (8 - bits.Count % 8) % 8);
			List<int> list = new List<int>();
			for (int j = 0; j < bits.Count; j += 8)
			{
				int num2 = 0;
				for (int k = 0; k < 8; k++)
				{
					num2 = (num2 << 1) | (bits[j + k] ? 1 : 0);
				}
				list.Add(num2);
			}
			int num3 = 236;
			while (list.Count < DataCodewords(ver))
			{
				list.Add(num3);
				num3 ^= 0xFD;
			}
			return list;
			void Append(int val, int len)
			{
				for (int num4 = len - 1; num4 >= 0; num4--)
				{
					bits.Add(((val >> num4) & 1) != 0);
				}
			}
		}

		private List<int> AddEcc(List<int> data)
		{
			int num = NumBlocks[ver];
			int num2 = EccPerBlock[ver];
			int num3 = RawModules(ver) / 8;
			int num4 = num - num3 % num;
			int num5 = num3 / num;
			int[] divisor = Divisor(num2);
			List<List<int>> list = new List<List<int>>();
			int num6 = 0;
			for (int i = 0; i < num; i++)
			{
				int num7 = num5 - num2 + ((i >= num4) ? 1 : 0);
				List<int> range = data.GetRange(num6, num7);
				num6 += num7;
				int[] collection = Remainder(range, divisor);
				if (i < num4)
				{
					range.Add(0);
				}
				range.AddRange(collection);
				list.Add(range);
			}
			List<int> list2 = new List<int>();
			for (int j = 0; j < list[0].Count; j++)
			{
				for (int k = 0; k < list.Count; k++)
				{
					if (j != num5 - num2 || k >= num4)
					{
						list2.Add(list[k][j]);
					}
				}
			}
			return list2;
		}

		private void DrawFunctionPatterns()
		{
			for (int i = 0; i < size; i++)
			{
				Set(6, i, i % 2 == 0);
				Set(i, 6, i % 2 == 0);
			}
			Finder(3, 3);
			Finder(size - 4, 3);
			Finder(3, size - 4);
			int[] array = AlignmentPositions();
			int num = array.Length;
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					if ((j == 0 && k == 0) || (j == 0 && k == num - 1) || (j == num - 1 && k == 0))
					{
						continue;
					}
					for (int l = -2; l <= 2; l++)
					{
						for (int m = -2; m <= 2; m++)
						{
							Set(array[j] + m, array[k] + l, Math.Max(Math.Abs(m), Math.Abs(l)) != 1);
						}
					}
				}
			}
			DrawFormat(0);
			if (ver >= 7)
			{
				int num2 = ver;
				for (int n = 0; n < 12; n++)
				{
					num2 = (num2 << 1) ^ ((num2 >> 11) * 7973);
				}
				int num3 = (ver << 12) | num2;
				for (int num4 = 0; num4 < 18; num4++)
				{
					bool dark = ((num3 >> num4) & 1) != 0;
					int num5 = size - 11 + num4 % 3;
					int num6 = num4 / 3;
					Set(num5, num6, dark);
					Set(num6, num5, dark);
				}
			}
		}

		private void Finder(int x, int y)
		{
			for (int i = -4; i <= 4; i++)
			{
				for (int j = -4; j <= 4; j++)
				{
					int num = Math.Max(Math.Abs(j), Math.Abs(i));
					int num2 = x + j;
					int num3 = y + i;
					if (num2 >= 0 && num2 < size && num3 >= 0 && num3 < size)
					{
						Set(num2, num3, num != 2 && num != 4);
					}
				}
			}
		}

		private int[] AlignmentPositions()
		{
			if (ver == 1)
			{
				return new int[0];
			}
			int num = ver / 7 + 2;
			int num2 = (ver * 8 + num * 3 + 5) / (num * 4 - 4) * 2;
			int[] array = new int[num];
			array[0] = 6;
			int num3 = num - 1;
			int num4 = size - 7;
			while (num3 >= 1)
			{
				array[num3] = num4;
				num3--;
				num4 -= num2;
			}
			return array;
		}

		private void DrawFormat(int mask)
		{
			int num = 0 | mask;
			int num2 = num;
			for (int i = 0; i < 10; i++)
			{
				num2 = (num2 << 1) ^ ((num2 >> 9) * 1335);
			}
			int bits = ((num << 10) | num2) ^ 0x5412;
			for (int j = 0; j <= 5; j++)
			{
				Set(8, j, B(j));
			}
			Set(8, 7, B(6));
			Set(8, 8, B(7));
			Set(7, 8, B(8));
			for (int k = 9; k < 15; k++)
			{
				Set(14 - k, 8, B(k));
			}
			for (int l = 0; l < 8; l++)
			{
				Set(size - 1 - l, 8, B(l));
			}
			for (int m = 8; m < 15; m++)
			{
				Set(8, size - 15 + m, B(m));
			}
			Set(8, size - 8, dark: true);
			bool B(int num3)
			{
				return ((bits >> num3) & 1) != 0;
			}
		}

		private void DrawCodewords(List<int> data)
		{
			int num = 0;
			int num2 = data.Count * 8;
			for (int num3 = size - 1; num3 >= 1; num3 -= 2)
			{
				if (num3 == 6)
				{
					num3 = 5;
				}
				for (int i = 0; i < size; i++)
				{
					for (int j = 0; j < 2; j++)
					{
						int num4 = num3 - j;
						int num5 = ((((num3 + 1) & 2) == 0) ? (size - 1 - i) : i);
						if (!fn[num5, num4] && num < num2)
						{
							mod[num5, num4] = ((data[num >> 3] >> 7 - (num & 7)) & 1) != 0;
							num++;
						}
					}
				}
			}
		}

		private void ApplyMask(int m)
		{
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if (!fn[i, j] && m switch
					{
						0 => (j + i) % 2 == 0, 
						1 => i % 2 == 0, 
						2 => j % 3 == 0, 
						3 => (j + i) % 3 == 0, 
						4 => (j / 3 + i / 2) % 2 == 0, 
						5 => j * i % 2 + j * i % 3 == 0, 
						6 => (j * i % 2 + j * i % 3) % 2 == 0, 
						_ => ((j + i) % 2 + j * i % 3) % 2 == 0, 
					})
					{
						mod[i, j] = !mod[i, j];
					}
				}
			}
		}

		private long Penalty()
		{
			long num = 0L;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < size; j++)
				{
					int num2 = 1;
					for (int k = 1; k < size; k++)
					{
						bool flag = ((i == 0) ? mod[j, k] : mod[k, j]);
						bool flag2 = ((i == 0) ? mod[j, k - 1] : mod[k - 1, j]);
						if (flag == flag2)
						{
							num2++;
							if (num2 == 5)
							{
								num += 3;
							}
							else if (num2 > 5)
							{
								num++;
							}
						}
						else
						{
							num2 = 1;
						}
					}
				}
			}
			int num3 = 0;
			for (int l = 0; l < size; l++)
			{
				for (int m = 0; m < size; m++)
				{
					if (mod[l, m])
					{
						num3++;
					}
					if (m < size - 1 && l < size - 1 && mod[l, m] == mod[l, m + 1] && mod[l, m] == mod[l + 1, m] && mod[l, m] == mod[l + 1, m + 1])
					{
						num += 3;
					}
				}
			}
			int num4 = size * size;
			int val = (Math.Abs(num3 * 20 - num4 * 10) + num4 - 1) / num4 - 1;
			return num + Math.Max(0, val) * 10;
		}
	}

	private static readonly int[] EccPerBlock = new int[11]
	{
		-1, 10, 16, 26, 18, 24, 16, 18, 22, 22,
		26
	};

	private static readonly int[] NumBlocks = new int[11]
	{
		-1, 1, 1, 1, 2, 2, 4, 4, 4, 5,
		5
	};

	private const int FormatEcl = 0;

	public static bool[,] Encode(string text)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		int i;
		for (i = 1; i <= 10; i++)
		{
			int num = ((i < 10) ? 8 : 16);
			if (4 + num + bytes.Length * 8 <= DataCodewords(i) * 8)
			{
				break;
			}
		}
		if (i > 10)
		{
			throw new ArgumentException("text too long for a QR code here");
		}
		return new Builder(i).Build(bytes);
	}

	private static int RawModules(int ver)
	{
		int num = (16 * ver + 128) * ver + 64;
		if (ver >= 2)
		{
			int num2 = ver / 7 + 2;
			num -= (25 * num2 - 10) * num2 - 55;
			if (ver >= 7)
			{
				num -= 36;
			}
		}
		return num;
	}

	private static int DataCodewords(int ver)
	{
		return RawModules(ver) / 8 - EccPerBlock[ver] * NumBlocks[ver];
	}

	private static int Mul(int x, int y)
	{
		int num = 0;
		for (int num2 = 7; num2 >= 0; num2--)
		{
			num = (num << 1) ^ ((num >> 7) * 285);
			num ^= ((y >> num2) & 1) * x;
		}
		return num;
	}

	private static int[] Divisor(int degree)
	{
		int[] array = new int[degree];
		array[degree - 1] = 1;
		int num = 1;
		for (int i = 0; i < degree; i++)
		{
			for (int j = 0; j < degree; j++)
			{
				array[j] = Mul(array[j], num);
				if (j + 1 < degree)
				{
					array[j] ^= array[j + 1];
				}
			}
			num = Mul(num, 2);
		}
		return array;
	}

	private static int[] Remainder(List<int> data, int[] divisor)
	{
		int[] array = new int[divisor.Length];
		foreach (int datum in data)
		{
			int y = datum ^ array[0];
			Array.Copy(array, 1, array, 0, array.Length - 1);
			array[array.Length - 1] = 0;
			for (int i = 0; i < divisor.Length; i++)
			{
				array[i] ^= Mul(divisor[i], y);
			}
		}
		return array;
	}
}
