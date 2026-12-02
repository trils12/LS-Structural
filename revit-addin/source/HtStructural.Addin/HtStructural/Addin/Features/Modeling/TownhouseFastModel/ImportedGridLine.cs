using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class ImportedGridLine
{
	[CompilerGenerated]
	private readonly DraftPoint oMflpckcsn9;

	[CompilerGenerated]
	private readonly DraftPoint RjOlpTGKDo4;

	[CompilerGenerated]
	private readonly ImportSourceKind UxQlp3KTevV;

	[CompilerGenerated]
	private readonly string rbOlpZUrggc;

	[CompilerGenerated]
	private readonly string CD2lpPe2dnI;

	internal static object UbpIXyQIRDX5xWHSmvX2;

	public DraftPoint Start
	{
		[CompilerGenerated]
		get
		{
			return oMflpckcsn9;
		}
	}

	public DraftPoint End
	{
		[CompilerGenerated]
		get
		{
			return RjOlpTGKDo4;
		}
	}

	public ImportSourceKind SourceKind
	{
		[CompilerGenerated]
		get
		{
			return UxQlp3KTevV;
		}
	}

	public string SourceName
	{
		[CompilerGenerated]
		get
		{
			return rbOlpZUrggc;
		}
	}

	public string LayerOrCategory
	{
		[CompilerGenerated]
		get
		{
			return CD2lpPe2dnI;
		}
	}

	public ImportedGridLine(DraftPoint draftPoint_2, DraftPoint draftPoint_3, ImportSourceKind importSourceKind_1, string string_2, string string_3)
	{
		oMflpckcsn9 = draftPoint_2;
		RjOlpTGKDo4 = draftPoint_3;
		UxQlp3KTevV = importSourceKind_1;
		rbOlpZUrggc = string_2;
		CD2lpPe2dnI = string_3;
	}

	internal static bool LGDoWJQIJUJynn6QClRN()
	{
		return UbpIXyQIRDX5xWHSmvX2 == null;
	}
}
