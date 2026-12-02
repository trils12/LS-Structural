using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary;

public sealed class ProfileCreationResult
{
	[CompilerGenerated]
	private ProfileDefinition I1PlnvK6Tco;

	[CompilerGenerated]
	private ProfileFamilyTypeResult BQvlnBllZur;

	[CompilerGenerated]
	private ProfileFamilyTypeResult JrFlnGXMpaB;

	[CompilerGenerated]
	private readonly List<string> LTslnhIkV4P = new List<string>();

	[CompilerGenerated]
	private string gHZlnwuYbgX = string.Empty;

	[CompilerGenerated]
	private bool QmQlnQASnGR;

	[CompilerGenerated]
	private string usjln69X7kH = string.Empty;

	[CompilerGenerated]
	private int bWAlnrsdfDU;

	private static object oDnPiCQb2ByW6u2bH0os;

	public ProfileDefinition Definition
	{
		[CompilerGenerated]
		get
		{
			return I1PlnvK6Tco;
		}
		[CompilerGenerated]
		set
		{
			I1PlnvK6Tco = value;
		}
	}

	public ProfileFamilyTypeResult Beam
	{
		[CompilerGenerated]
		get
		{
			return BQvlnBllZur;
		}
		[CompilerGenerated]
		set
		{
			BQvlnBllZur = value;
		}
	}

	public ProfileFamilyTypeResult Column
	{
		[CompilerGenerated]
		get
		{
			return JrFlnGXMpaB;
		}
		[CompilerGenerated]
		set
		{
			JrFlnGXMpaB = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return LTslnhIkV4P;
		}
	}

	public string LogPath
	{
		[CompilerGenerated]
		get
		{
			return gHZlnwuYbgX;
		}
		[CompilerGenerated]
		set
		{
			gHZlnwuYbgX = value;
		}
	}

	public bool PlacementRequested
	{
		[CompilerGenerated]
		get
		{
			return QmQlnQASnGR;
		}
		[CompilerGenerated]
		set
		{
			QmQlnQASnGR = value;
		}
	}

	public string PlacementTarget
	{
		[CompilerGenerated]
		get
		{
			return usjln69X7kH;
		}
		[CompilerGenerated]
		set
		{
			usjln69X7kH = value;
		}
	}

	public int PlacedInstanceCount
	{
		[CompilerGenerated]
		get
		{
			return bWAlnrsdfDU;
		}
		[CompilerGenerated]
		set
		{
			bWAlnrsdfDU = value;
		}
	}

	public bool HasAnyOutput
	{
		get
		{
			if ((Definition != null && !string.IsNullOrWhiteSpace(Definition.RfaPath)) || Beam != null)
			{
				return true;
			}
			return Column != null;
		}
	}

	public string MHrlnbcFnnx()
	{
		List<string> list = new List<string>();
		if (Beam != null)
		{
			list.Add(Beam.DisplayText);
		}
		if (Column != null)
		{
			list.Add(Column.DisplayText);
		}
		if (Definition != null && !string.IsNullOrWhiteSpace(Definition.RfaPath))
		{
			list.Add("Profile RFA: " + Definition.Name);
		}
		if (PlacementRequested)
		{
			list.Add((PlacedInstanceCount <= 0) ? ("Đã mở lệnh dựng " + PlacementTarget + "; nhấn ESC để kết thúc") : ("Đã dựng " + PlacedInstanceCount + " cấu kiện " + PlacementTarget));
		}
		if (Warnings.Count > 0)
		{
			list.Add("Cảnh báo: " + string.Join(" | ", Warnings.Where((string x) => !string.IsNullOrWhiteSpace(x))));
		}
		return string.Join(". ", list);
	}

	internal static bool WQs9PjQbfCPckbGbueve()
	{
		return oDnPiCQb2ByW6u2bH0os == null;
	}
}
