using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

public sealed class NoteProjectGroup
{
	[CompilerGenerated]
	private string sfNL3UHMrt7;

	[CompilerGenerated]
	private readonly ObservableCollection<NoteReportGroup> ISVL3LsFg1M = new ObservableCollection<NoteReportGroup>();

	private static object vPpqySwIuXhyWst2PgGK;

	public string ProjectName
	{
		[CompilerGenerated]
		get
		{
			return sfNL3UHMrt7;
		}
		[CompilerGenerated]
		set
		{
			sfNL3UHMrt7 = value;
		}
	}

	public ObservableCollection<NoteReportGroup> Reports
	{
		[CompilerGenerated]
		get
		{
			return ISVL3LsFg1M;
		}
	}

	internal static bool CQivOOwI1MBoYfjxAaAe()
	{
		return vPpqySwIuXhyWst2PgGK == null;
	}
}
