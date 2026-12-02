using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Snapping;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SnapResult
{
	[CompilerGenerated]
	private readonly CanvasSnapKind ohSloCP1sGU;

	[CompilerGenerated]
	private readonly DraftPoint UwBloilIjF3;

	[CompilerGenerated]
	private readonly double lZZloenmghN;

	[CompilerGenerated]
	private readonly string KQwlolTTrl2;

	internal static object UaaUqUQ2nLUin3TiaTGS;

	public CanvasSnapKind Kind
	{
		[CompilerGenerated]
		get
		{
			return ohSloCP1sGU;
		}
	}

	public DraftPoint Point
	{
		[CompilerGenerated]
		get
		{
			return UwBloilIjF3;
		}
	}

	public double DistancePixels
	{
		[CompilerGenerated]
		get
		{
			return lZZloenmghN;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return KQwlolTTrl2;
		}
	}

	public SnapResult(CanvasSnapKind canvasSnapKind_1, DraftPoint draftPoint_1, double double_1, string string_1 = "")
	{
		ohSloCP1sGU = canvasSnapKind_1;
		UwBloilIjF3 = draftPoint_1;
		lZZloenmghN = double_1;
		KQwlolTTrl2 = (string.IsNullOrEmpty(string_1) ? nyxloL1sQZx(canvasSnapKind_1) : string_1);
	}

	private static string nyxloL1sQZx(CanvasSnapKind canvasSnapKind_1)
	{
		return canvasSnapKind_1 switch
		{
			CanvasSnapKind.Ortho => "Trực giao", 
			CanvasSnapKind.Corner => "Góc mép", 
			CanvasSnapKind.Endpoint => "Đầu/Cuối", 
			CanvasSnapKind.Intersection => "Giao điểm", 
			CanvasSnapKind.Midpoint => "Trung điểm", 
			CanvasSnapKind.Edge => "Mép cạnh", 
			CanvasSnapKind.GridIntersection => "Giao trục", 
			CanvasSnapKind.Center => "Tâm", 
			CanvasSnapKind.Perpendicular => "Vuông góc", 
			CanvasSnapKind.NearestOnBeam => "Trên tim dầm", 
			CanvasSnapKind.GridLine => "Trên trục", 
			_ => "Bắt điểm", 
		};
	}

	internal static bool xQBH9JQ2s69W41nXHHP6()
	{
		return UaaUqUQ2nLUin3TiaTGS == null;
	}
}
