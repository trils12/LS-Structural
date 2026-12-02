using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.TagDesigner;

public class TagLayoutModel
{
	[CompilerGenerated]
	private string jEHLvh05fWG = "HT_Custom_Tag";

	[CompilerGenerated]
	private string I2GLvwtaVhq = "Structural Framing";

	[CompilerGenerated]
	private string EG7LvQsCSKb = "OST_StructuralFramingTags";

	[CompilerGenerated]
	private string r4lLv6OaRWS = string.Empty;

	[CompilerGenerated]
	private List<TagGeometryItem> PHeLvrDO6GN = new List<TagGeometryItem>();

	private static object WlpImpwS3561JTtDhk4L;

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return jEHLvh05fWG;
		}
		[CompilerGenerated]
		set
		{
			jEHLvh05fWG = value;
		}
	}

	public string TargetCategoryName
	{
		[CompilerGenerated]
		get
		{
			return I2GLvwtaVhq;
		}
		[CompilerGenerated]
		set
		{
			I2GLvwtaVhq = value;
		}
	}

	public string TargetBuiltInCategoryName
	{
		[CompilerGenerated]
		get
		{
			return EG7LvQsCSKb;
		}
		[CompilerGenerated]
		set
		{
			EG7LvQsCSKb = value;
		}
	}

	public string SelectedTypeName
	{
		[CompilerGenerated]
		get
		{
			return r4lLv6OaRWS;
		}
		[CompilerGenerated]
		set
		{
			r4lLv6OaRWS = value;
		}
	}

	public List<TagGeometryItem> GeometryItems
	{
		[CompilerGenerated]
		get
		{
			return PHeLvrDO6GN;
		}
		[CompilerGenerated]
		set
		{
			PHeLvrDO6GN = value;
		}
	}

	public static TagLayoutModel mXFLvGatKmb(string string_4, string string_5)
	{
		return new TagLayoutModel
		{
			FamilyName = "HT_Tag_" + string_4.Replace(" ", ""),
			TargetCategoryName = string_4,
			TargetBuiltInCategoryName = string_5,
			GeometryItems = { (TagGeometryItem)new TagLabelItem
			{
				PositionX = 0.0,
				PositionY = 0.0,
				SampleText = "[Mark]",
				ParameterNames = new List<string> { "Mark" },
				FontSizeMm = 2.5,
				IsBold = true
			} }
		};
	}

	internal static bool zCF4mowSZ1EWjXu7Hv3t()
	{
		return WlpImpwS3561JTtDhk4L == null;
	}
}
