using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

public sealed class NoteReportGroup
{
	[CompilerGenerated]
	private string kgjL3eW86dB;

	[CompilerGenerated]
	private string e4sL3lSiu4Q;

	[CompilerGenerated]
	private readonly ObservableCollection<CoordinationNote> scTL3MpOgNb = new ObservableCollection<CoordinationNote>();

	private static object nYB2xgwIO8Tr0n4PkVwK;

	public string ProjectName
	{
		[CompilerGenerated]
		get
		{
			return kgjL3eW86dB;
		}
		[CompilerGenerated]
		set
		{
			kgjL3eW86dB = value;
		}
	}

	public string ReportName
	{
		[CompilerGenerated]
		get
		{
			return e4sL3lSiu4Q;
		}
		[CompilerGenerated]
		set
		{
			e4sL3lSiu4Q = value;
		}
	}

	public string DisplayName => ReportName + "  (" + Notes.Count + " ảnh)";

	public ObservableCollection<CoordinationNote> Notes
	{
		[CompilerGenerated]
		get
		{
			return scTL3MpOgNb;
		}
	}

	internal static bool ifhGqNwIq1NiRkYMk8SK()
	{
		return nYB2xgwIO8Tr0n4PkVwK == null;
	}
}
