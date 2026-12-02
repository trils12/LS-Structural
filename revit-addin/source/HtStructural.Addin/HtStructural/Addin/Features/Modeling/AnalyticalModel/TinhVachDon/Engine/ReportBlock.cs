using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class ReportBlock
{
	[CompilerGenerated]
	private string tesN9UHXaof;

	[CompilerGenerated]
	private string KUVN9LQmHJr;

	[CompilerGenerated]
	private List<string> KQTN9Cog8gj;

	[CompilerGenerated]
	private ReportTable jJiN9ixRysZ;

	[CompilerGenerated]
	private string xUxN9e1VSOp;

	private static object tXv7Aw6g4KhIb1CiedR3;

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return tesN9UHXaof;
		}
		[CompilerGenerated]
		set
		{
			tesN9UHXaof = value;
		}
	}

	public string ContentStr
	{
		[CompilerGenerated]
		get
		{
			return KUVN9LQmHJr;
		}
		[CompilerGenerated]
		set
		{
			KUVN9LQmHJr = value;
		}
	}

	public List<string> ContentList
	{
		[CompilerGenerated]
		get
		{
			return KQTN9Cog8gj;
		}
		[CompilerGenerated]
		set
		{
			KQTN9Cog8gj = value;
		}
	}

	public ReportTable ContentTable
	{
		[CompilerGenerated]
		get
		{
			return jJiN9ixRysZ;
		}
		[CompilerGenerated]
		set
		{
			jJiN9ixRysZ = value;
		}
	}

	public string Base64Image
	{
		[CompilerGenerated]
		get
		{
			return xUxN9e1VSOp;
		}
		[CompilerGenerated]
		set
		{
			xUxN9e1VSOp = value;
		}
	}

	public ReportBlock(string string_3, string string_4)
	{
		Kind = string_3;
		ContentStr = string_4;
	}

	public ReportBlock(string string_3, List<string> list_1)
	{
		Kind = string_3;
		ContentList = list_1;
	}

	public ReportBlock(string string_3, ReportTable reportTable_1)
	{
		Kind = string_3;
		ContentTable = reportTable_1;
	}

	public ReportBlock(string string_3, string string_4, string string_5)
	{
		Kind = string_3;
		ContentStr = string_4;
		Base64Image = string_5;
	}

	internal static bool giwvex6go8t80a6p1u6R()
	{
		return tXv7Aw6g4KhIb1CiedR3 == null;
	}
}
