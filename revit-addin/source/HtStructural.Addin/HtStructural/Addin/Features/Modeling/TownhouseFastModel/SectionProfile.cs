using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SectionProfile : IEquatable<SectionProfile>
{
	[CompilerGenerated]
	private readonly DraftSectionId vnZlqsER84C;

	[CompilerGenerated]
	private readonly string wE8lqHGtU2k;

	[CompilerGenerated]
	private readonly SectionShape WKnlqUBcl0q;

	[CompilerGenerated]
	private readonly SectionProfileUsage YJylqLulrYy;

	[CompilerGenerated]
	private readonly double NgSlqCUuT1s;

	[CompilerGenerated]
	private readonly double Ux4lqiP1vMQ;

	[CompilerGenerated]
	private readonly double bdvlqeKFpPp;

	[CompilerGenerated]
	private readonly string? j99lqlL9T7r;

	[CompilerGenerated]
	private string? g7OlqMKF8sD;

	internal static object OrG6kdQrA0voHQXGemlp;

	public DraftSectionId Id
	{
		[CompilerGenerated]
		get
		{
			return vnZlqsER84C;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return wE8lqHGtU2k;
		}
	}

	public SectionShape Shape
	{
		[CompilerGenerated]
		get
		{
			return WKnlqUBcl0q;
		}
	}

	public SectionProfileUsage Usage
	{
		[CompilerGenerated]
		get
		{
			return YJylqLulrYy;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return NgSlqCUuT1s;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return Ux4lqiP1vMQ;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return bdvlqeKFpPp;
		}
	}

	public string? MaterialKey
	{
		[CompilerGenerated]
		get
		{
			return j99lqlL9T7r;
		}
	}

	public string? FamilyName
	{
		[CompilerGenerated]
		get
		{
			return g7OlqMKF8sD;
		}
		[CompilerGenerated]
		set
		{
			g7OlqMKF8sD = value;
		}
	}

	public string DimensionsText
	{
		get
		{
			if (!(ThicknessMm <= 0.0))
			{
				if (WidthMm <= 0.0)
				{
					return $"h={ThicknessMm}";
				}
				return $"{WidthMm}x{DepthMm} (t={ThicknessMm})";
			}
			if (!(WidthMm <= 0.0))
			{
				return $"{WidthMm}x{DepthMm}";
			}
			return string.Empty;
		}
	}

	public string CategorySummary
	{
		get
		{
			if (Supports(StructuralElementCategory.Column))
			{
				return "Cột";
			}
			if (Supports(StructuralElementCategory.Beam))
			{
				return "Dầm";
			}
			if (!Supports(StructuralElementCategory.Slab))
			{
				if (!Supports(StructuralElementCategory.Wall))
				{
					if (Supports(StructuralElementCategory.Foundation))
					{
						return "Móng";
					}
					return "Khác";
				}
				return "Vách";
			}
			return "Sàn";
		}
	}

	public string DimensionsSummary => DimensionsText;

	public SectionProfile(DraftSectionId draftSectionId_1, string name, SectionShape sectionShape_1, SectionProfileUsage sectionProfileUsage_1, double double_3, double double_4, double double_5 = 0.0, string? string_3 = null, string? string_4 = null)
	{
		if (!draftSectionId_1.IsEmpty)
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				if (GeometryTolerance.G2algX6kZqh(double_3))
				{
					if (!GeometryTolerance.G2algX6kZqh(double_4))
					{
						throw new ArgumentOutOfRangeException("depthMm");
					}
					if (!GeometryTolerance.G2algX6kZqh(double_5))
					{
						throw new ArgumentOutOfRangeException("thicknessMm");
					}
					vnZlqsER84C = draftSectionId_1;
					wE8lqHGtU2k = name.Trim();
					WKnlqUBcl0q = sectionShape_1;
					YJylqLulrYy = sectionProfileUsage_1;
					NgSlqCUuT1s = double_3;
					Ux4lqiP1vMQ = double_4;
					bdvlqeKFpPp = double_5;
					j99lqlL9T7r = ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.Trim() : null);
					FamilyName = (string.IsNullOrWhiteSpace(string_4) ? null : string_4.Trim());
					return;
				}
				throw new ArgumentOutOfRangeException("widthMm");
			}
			throw new ArgumentException("Ten tiet dien khong duoc rong.", "name");
		}
		throw new ArgumentException("Section ID khong duoc rong.", "id");
	}

	public bool Supports(StructuralElementCategory category)
	{
		SectionProfileUsage sectionProfileUsage;
		switch (category)
		{
		case StructuralElementCategory.Foundation:
			sectionProfileUsage = SectionProfileUsage.Foundation;
			goto IL_0023;
		case StructuralElementCategory.Slab:
			sectionProfileUsage = SectionProfileUsage.Slab;
			goto IL_0023;
		case StructuralElementCategory.Beam:
			sectionProfileUsage = SectionProfileUsage.Beam;
			goto IL_0023;
		case StructuralElementCategory.Column:
			sectionProfileUsage = SectionProfileUsage.Column;
			goto IL_0023;
		case StructuralElementCategory.Wall:
			sectionProfileUsage = SectionProfileUsage.Wall;
			goto IL_0023;
		default:
			{
				return false;
			}
			IL_0023:
			return (Usage & sectionProfileUsage) == sectionProfileUsage;
		}
	}

	public bool Equals(SectionProfile? other)
	{
		if (other == null)
		{
			return false;
		}
		return Id == other.Id;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SectionProfile other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool itA1FTQrF9XVM1JodZyR()
	{
		return OrG6kdQrA0voHQXGemlp == null;
	}
}
