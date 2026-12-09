using System;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace AoenMusicPlayer.Core;

public static class NeteaseCrypto
{
	private const string PresetKey = "0CoJUm6Qyw8W8jud";

	private const string Iv = "0102030405060708";

	private const string Base62 = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

	private const string Modulus = "00e0b509f6259df8642dbc35662901477df22677ec152b5ff68ace615bb7b725152b3ab17a876aea8a5aa76d2e417629ec4ee341f56135fccf695280104e0312ecbda92557c93870114af6c9d05c4f7f0c3685b7a46bee255932575cce10b424d813cfe4875d3e82047b97ddef52741d546b8e289dc6935b3ece0462db0a22b8e7";

	private const string EapiKey = "e82ckenh8dichen8";

	private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

	private static byte[] Aes(byte[] data, string key, CipherMode mode, string iv)
	{
		using Aes aes = System.Security.Cryptography.Aes.Create();
		aes.Mode = mode;
		aes.Padding = PaddingMode.PKCS7;
		aes.Key = Encoding.ASCII.GetBytes(key);
		if (iv != null)
		{
			aes.IV = Encoding.ASCII.GetBytes(iv);
		}
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor();
		return cryptoTransform.TransformFinalBlock(data, 0, data.Length);
	}

	public static string RandomKey(int n = 16)
	{
		byte[] array = new byte[n];
		Rng.GetBytes(array);
		StringBuilder stringBuilder = new StringBuilder(n);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"[b % "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".Length]);
		}
		return stringBuilder.ToString();
	}

	public static string WeapiForm(string json, string secretKey = null)
	{
		string key = secretKey ?? RandomKey();
		string s = Convert.ToBase64String(Aes(Encoding.UTF8.GetBytes(json), "0CoJUm6Qyw8W8jud", CipherMode.CBC, "0102030405060708"));
		string stringToEscape = Convert.ToBase64String(Aes(Encoding.ASCII.GetBytes(s), key, CipherMode.CBC, "0102030405060708"));
		return "params=" + Uri.EscapeDataString(stringToEscape) + "&encSecKey=" + Rsa(key);
	}

	public static string Rsa(string key)
	{
		char[] array = key.ToCharArray();
		Array.Reverse(array);
		string text = ToHex(Encoding.ASCII.GetBytes(new string(array)), upper: false);
		return BigInteger.ModPow(BigInteger.Parse("0" + text, NumberStyles.HexNumber), modulus: BigInteger.Parse("00e0b509f6259df8642dbc35662901477df22677ec152b5ff68ace615bb7b725152b3ab17a876aea8a5aa76d2e417629ec4ee341f56135fccf695280104e0312ecbda92557c93870114af6c9d05c4f7f0c3685b7a46bee255932575cce10b424d813cfe4875d3e82047b97ddef52741d546b8e289dc6935b3ece0462db0a22b8e7", NumberStyles.HexNumber), exponent: 65537).ToString("x").TrimStart('0')
			.PadLeft(256, '0');
	}

	public static string EapiParams(string path, string json)
	{
		string text = Md5Hex("nobody" + path + "use" + json + "md5forencrypt");
		string s = path + "-36cd479b6b5-" + json + "-36cd479b6b5-" + text;
		return ToHex(Aes(Encoding.UTF8.GetBytes(s), "e82ckenh8dichen8", CipherMode.ECB, null), upper: true);
	}

	public static string Md5Hex(string s)
	{
		using MD5 mD = MD5.Create();
		return ToHex(mD.ComputeHash(Encoding.UTF8.GetBytes(s)), upper: false);
	}

	private static string ToHex(byte[] b, bool upper)
	{
		StringBuilder stringBuilder = new StringBuilder(b.Length * 2);
		string text = (upper ? "X2" : "x2");
		foreach (byte b2 in b)
		{
			stringBuilder.Append(b2.ToString(text));
		}
		return stringBuilder.ToString();
	}
}
