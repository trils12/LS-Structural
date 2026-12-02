using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class McpToolAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string RP5LatHKupq;

	[CompilerGenerated]
	private readonly string pfULazclEHP;

	[CompilerGenerated]
	private readonly string hr7LKVCmdju;

	[CompilerGenerated]
	private bool yHoLKnbwHT7;

	[CompilerGenerated]
	private string rSkLKs4BG5x;

	[CompilerGenerated]
	private bool YryLKHFomoY;

	internal static object BWtaXuw7SJpRdYu9vsyy;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return RP5LatHKupq;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return pfULazclEHP;
		}
	}

	public string SchemaJson
	{
		[CompilerGenerated]
		get
		{
			return hr7LKVCmdju;
		}
	}

	public bool RequiresTransaction
	{
		[CompilerGenerated]
		get
		{
			return yHoLKnbwHT7;
		}
		[CompilerGenerated]
		set
		{
			yHoLKnbwHT7 = value;
		}
	}

	public string WebScriptName
	{
		[CompilerGenerated]
		get
		{
			return rSkLKs4BG5x;
		}
		[CompilerGenerated]
		set
		{
			rSkLKs4BG5x = value;
		}
	}

	public bool HiddenFromLlm
	{
		[CompilerGenerated]
		get
		{
			return YryLKHFomoY;
		}
		[CompilerGenerated]
		set
		{
			YryLKHFomoY = value;
		}
	}

	public McpToolAttribute(string string_4, string string_5, string string_6)
	{
		RP5LatHKupq = string_4;
		pfULazclEHP = string_5;
		hr7LKVCmdju = string_6;
	}

	internal static bool KNMGNMw7WJFfhMjvyuLw()
	{
		return BWtaXuw7SJpRdYu9vsyy == null;
	}
}
