using System;
using System.Globalization;
//using GoogleAnalyticsTracker.Core.Interface;

namespace MMXOnline;

public class AnalyticsSession// : IAnalyticsSession
{
	public string GenerateCacheBuster()
	{
		return new Random((int)DateTime.UtcNow.Ticks).Next(100000000, 999999999).ToString(CultureInfo.InvariantCulture);
	}

	public string GenerateSessionId()
	{
		return Guid.NewGuid().ToString();
	}
}
