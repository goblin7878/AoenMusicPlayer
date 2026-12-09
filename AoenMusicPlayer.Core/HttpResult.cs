using System.Collections.Generic;
using System.Text;

namespace AoenMusicPlayer.Core;

public sealed class HttpResult
{
	public int Status;

	public byte[] Body = new byte[0];

	public string Location = "";

	public readonly List<string> SetCookies = new List<string>();

	public string Text => Encoding.UTF8.GetString(Body);
}
