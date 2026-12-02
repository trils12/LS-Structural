using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class SheetAnnotationLayer
{
	public AnnItemKind Kind;

	public int hwDT3L0Xrdm;

	public string Key = string.Empty;

	public string Text = string.Empty;

	public string EydT3CBATNP = string.Empty;

	public bool jHJT3ifqYgH;

	public double wwwT3eEkH4L;

	public double i9pT3lnsOQE;

	public double funT3Mrd7wt;

	public double jSgT39QiJI4;

	public Rect Box;

	public SceneDimension? Dim;

	public bool Horizontal;

	public bool mI5T3xeVVPP;

	public SceneLeader? iqmT3mtmJ3b;

	public SceneCircle? Oo3T3jnWQX6;

	public SceneText? K8PT3NoDEmF;

	[CompilerGenerated]
	private readonly List<ScenePolyline> UW0T3cIjrw6 = new List<ScenePolyline>();

	[CompilerGenerated]
	private readonly List<SceneLine> dLPT3TGpJ6C = new List<SceneLine>();

	private static object bfaR00rMar9btHJQs4dt;

	public List<ScenePolyline> TagPolys
	{
		[CompilerGenerated]
		get
		{
			return UW0T3cIjrw6;
		}
	}

	public List<SceneLine> ExtraLines
	{
		[CompilerGenerated]
		get
		{
			return dLPT3TGpJ6C;
		}
	}

	public void P7FT3U6AnGI(double double_4, double double_5)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		wwwT3eEkH4L += double_4;
		i9pT3lnsOQE += double_5;
		funT3Mrd7wt += double_4;
		jSgT39QiJI4 += double_5;
		Box = new Rect(Box.X + double_4, Box.Y + double_5, Box.Width, Box.Height);
	}

	internal static bool qGOaWurMKtQBPUPaDenx()
	{
		return bfaR00rMar9btHJQs4dt == null;
	}
}
