using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AoenMusicPlayer.Core;

public static class Http
{
	public const string Ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

	private static readonly Regex CookieSplit;

	static Http()
	{
		CookieSplit = new Regex(",(?=\\s*[A-Za-z0-9_\\-]+=)");
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		try
		{
			ServicePointManager.DefaultConnectionLimit = Math.Max(ServicePointManager.DefaultConnectionLimit, 24);
		}
		catch
		{
		}
	}

	public static HttpResult Send(string url, byte[] body = null, string contentType = null, string referer = null, string cookie = null, bool follow = true, string userAgent = null, Dictionary<string, string> headers = null)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = ((body == null) ? "GET" : "POST");
		httpWebRequest.UserAgent = userAgent ?? "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";
		if (referer != null)
		{
			httpWebRequest.Referer = referer;
		}
		httpWebRequest.Timeout = 12000;
		httpWebRequest.ReadWriteTimeout = 15000;
		httpWebRequest.AllowAutoRedirect = follow;
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		if (!string.IsNullOrEmpty(cookie))
		{
			httpWebRequest.Headers["Cookie"] = cookie;
		}
		if (headers != null)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				httpWebRequest.Headers[header.Key] = header.Value;
			}
		}
		if (body != null)
		{
			httpWebRequest.ContentType = contentType ?? "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = body.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(body, 0, body.Length);
		}
		HttpWebResponse httpWebResponse;
		try
		{
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		}
		catch (WebException ex) when (ex.Response is HttpWebResponse)
		{
			httpWebResponse = (HttpWebResponse)ex.Response;
		}
		using (httpWebResponse)
		{
			HttpResult httpResult = new HttpResult
			{
				Status = (int)httpWebResponse.StatusCode,
				Location = (httpWebResponse.Headers["Location"] ?? "")
			};
			string[] values = httpWebResponse.Headers.GetValues("Set-Cookie");
			if (values != null)
			{
				httpResult.SetCookies.AddRange(values);
			}
			else
			{
				string text = httpWebResponse.Headers["Set-Cookie"];
				if (!string.IsNullOrEmpty(text))
				{
					httpResult.SetCookies.AddRange(CookieSplit.Split(text));
				}
			}
			using (Stream stream2 = httpWebResponse.GetResponseStream())
			{
				using MemoryStream memoryStream = new MemoryStream();
				stream2?.CopyTo(memoryStream);
				httpResult.Body = memoryStream.ToArray();
			}
			return httpResult;
		}
	}

	public static string Get(string url, string referer = null, string cookie = null)
	{
		return Send(url, null, null, referer, cookie).Text;
	}

	public static string Form(IEnumerable<KeyValuePair<string, string>> values)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> value in values)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('&');
			}
			stringBuilder.Append(Uri.EscapeDataString(value.Key)).Append('=').Append(Uri.EscapeDataString(value.Value ?? ""));
		}
		return stringBuilder.ToString();
	}

	public static void Collect(Dictionary<string, string> jar, IEnumerable<string> setCookies)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>();
		foreach (string setCookie in setCookies)
		{
			string text = setCookie.Split(';', StringSplitOptions.None)[0];
			int num = text.IndexOf('=');
			if (num > 0)
			{
				string text2 = text.Substring(0, num).Trim();
				string text3 = text.Substring(num + 1).Trim();
				if (text3.Length == 0 || text3 == "\"\"")
				{
					list.Add(text2);
				}
				else
				{
					dictionary[text2] = text3;
				}
			}
		}
		foreach (string item in list)
		{
			if (!dictionary.ContainsKey(item))
			{
				jar.Remove(item);
			}
		}
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			jar[item2.Key] = item2.Value;
		}
	}

	public static string CookieHeader(Dictionary<string, string> jar)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in jar)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("; ");
			}
			stringBuilder.Append(item.Key).Append('=').Append(item.Value);
		}
		return stringBuilder.ToString();
	}

	public static string Md5(string s)
	{
		using MD5 mD = MD5.Create();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(s));
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}
}
