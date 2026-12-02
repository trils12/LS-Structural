using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiChatSession
{
	[CompilerGenerated]
	private string uxjL7zpbPvU = Guid.NewGuid().ToString("N");

	[CompilerGenerated]
	private string LqvLOVnQMLX = "Cuoc tro chuyen moi";

	[CompilerGenerated]
	private DateTime q0nLOnQXhNf = DateTime.Now;

	[CompilerGenerated]
	private DateTime tFrLOs1kEEA = DateTime.Now;

	[CompilerGenerated]
	private List<AiStoredChatMessage> sCYLOHvFQbn = new List<AiStoredChatMessage>();

	internal static object AiEmMXw1qOSxsUXXPjhe;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return uxjL7zpbPvU;
		}
		[CompilerGenerated]
		set
		{
			uxjL7zpbPvU = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return LqvLOVnQMLX;
		}
		[CompilerGenerated]
		set
		{
			LqvLOVnQMLX = value;
		}
	}

	public DateTime CreatedAt
	{
		[CompilerGenerated]
		get
		{
			return q0nLOnQXhNf;
		}
		[CompilerGenerated]
		set
		{
			q0nLOnQXhNf = value;
		}
	}

	public DateTime UpdatedAt
	{
		[CompilerGenerated]
		get
		{
			return tFrLOs1kEEA;
		}
		[CompilerGenerated]
		set
		{
			tFrLOs1kEEA = value;
		}
	}

	public List<AiStoredChatMessage> Messages
	{
		[CompilerGenerated]
		get
		{
			return sCYLOHvFQbn;
		}
		[CompilerGenerated]
		set
		{
			sCYLOHvFQbn = value;
		}
	}

	[JsonIgnore]
	public string TimeDisplay
	{
		get
		{
			TimeSpan timeSpan = DateTime.Now - UpdatedAt;
			if (timeSpan.TotalMinutes >= 2.0)
			{
				if (timeSpan.TotalHours >= 1.0)
				{
					if (timeSpan.TotalDays >= 1.0)
					{
						if (timeSpan.TotalDays >= 30.0)
						{
							return UpdatedAt.ToString("dd/MM/yyyy");
						}
						return $"{(int)timeSpan.TotalDays}d";
					}
					return $"{(int)timeSpan.TotalHours} gio";
				}
				return $"{(int)timeSpan.TotalMinutes} phut";
			}
			return "Vua xong";
		}
	}

	[JsonIgnore]
	public string MessageCountDisplay => $"{Messages.Count} tin nhan";

	internal static bool ukcjsZw1gPAHQgyW4pNc()
	{
		return AiEmMXw1qOSxsUXXPjhe == null;
	}
}
