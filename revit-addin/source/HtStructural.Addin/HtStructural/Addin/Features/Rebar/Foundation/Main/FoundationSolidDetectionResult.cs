using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

public class FoundationSolidDetectionResult
{
	[CompilerGenerated]
	private readonly List<FoundationSolidInfo> XMdiNPsRdE6 = new List<FoundationSolidInfo>();

	[CompilerGenerated]
	private FoundationSolidInfo aJyiNRAXbi5;

	[CompilerGenerated]
	private FoundationDetectionMethod UQ3iNJatlGa;

	internal static object p8k92AQV9h6x1yD3q95D;

	public List<FoundationSolidInfo> Candidates
	{
		[CompilerGenerated]
		get
		{
			return XMdiNPsRdE6;
		}
	}

	public FoundationSolidInfo Selected
	{
		[CompilerGenerated]
		get
		{
			return aJyiNRAXbi5;
		}
		[CompilerGenerated]
		set
		{
			aJyiNRAXbi5 = value;
		}
	}

	public FoundationDetectionMethod Method
	{
		[CompilerGenerated]
		get
		{
			return UQ3iNJatlGa;
		}
		[CompilerGenerated]
		set
		{
			UQ3iNJatlGa = value;
		}
	}

	public string Description
	{
		get
		{
			if (Selected == null)
			{
				return "Không tách được khối đài - đang dùng BoundingBox của cả family.";
			}
			string text = Method switch
			{
				FoundationDetectionMethod.Material => "Theo vật liệu", 
				FoundationDetectionMethod.Geometry => "Tự động theo hình học", 
				FoundationDetectionMethod.Subcategory => "Theo Subcategory", 
				FoundationDetectionMethod.Manual => "Người dùng chọn", 
				FoundationDetectionMethod.SingleSolid => "Family chỉ có 1 khối", 
				_ => "Không xác định", 
			};
			return string.Format(CultureInfo.InvariantCulture, "{0} - Khối #{1} ({2:F0}x{3:F0}x{4:F0} mm, {5:F2} m³) / tổng {6} khối.", text, Selected.Index + 1, Selected.LengthMm, Selected.WidthMm, Selected.ThicknessMm, Selected.VolumeM3, Candidates.Count);
		}
	}

	internal static bool p9695JQVxFvciE6CXE86()
	{
		return p8k92AQV9h6x1yD3q95D == null;
	}
}
