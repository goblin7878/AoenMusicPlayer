using System.Collections.Generic;

namespace ImmersiveMusic.Core;

public sealed class QrTicket
{
	public string Key = "";

	public string Url = "";

	public byte[] Png;

	public Dictionary<string, string> Jar = new Dictionary<string, string>();
}
