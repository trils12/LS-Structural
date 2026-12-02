using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Management.TagDesigner.Models;

namespace HtStructural.Addin.Features.Management.TagDesigner;

public class TagLineItem : TagGeometryItem
{
	[CompilerGenerated]
	private Point atTLvU89oWJ;

	[CompilerGenerated]
	private Point D8sLvLldGWn;

	internal static object lmR7VfwSCcDC9DtJts4W;

	public Point StartPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return atTLvU89oWJ;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			atTLvU89oWJ = value;
		}
	}

	public Point EndPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return D8sLvLldGWn;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			D8sLvLldGWn = value;
		}
	}

	public TagLineItem()
	{
		GeometryType = TagGeometryType.Line;
	}

	internal static bool Ho8PuSwSi5h1lKnqPgkj()
	{
		return lmR7VfwSCcDC9DtJts4W == null;
	}
}
