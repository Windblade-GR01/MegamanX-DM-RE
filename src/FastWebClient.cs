using System;
using System.Net;

namespace MMXOnline;

public class FastWebClient : WebClient
{
	protected override WebRequest GetWebRequest(Uri uri)
	{
		WebRequest webRequest = base.GetWebRequest(uri);
		webRequest.Timeout = 10000;
		return webRequest;
	}
}
