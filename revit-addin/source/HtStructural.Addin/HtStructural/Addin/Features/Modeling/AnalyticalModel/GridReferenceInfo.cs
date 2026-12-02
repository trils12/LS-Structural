using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

public class GridReferenceInfo
{
	[CompilerGenerated]
	private Grid TGZnZrqtK0V;

	[CompilerGenerated]
	private Reference WBBnZXqlH0p;

	[CompilerGenerated]
	private Direction HKHnZ050wuC;

	[CompilerGenerated]
	private Line k3wnZ2lybfM;

	[CompilerGenerated]
	private bool bsNnZf1YVQv;

	[CompilerGenerated]
	private XYZ FXEnZINH86P = XYZ.Zero;

	[CompilerGenerated]
	private SimplePlane xPNnZyBRWSI;

	private int nqQnZSmPn2G;

	private object yYPnZW1YCIM;

	[CompilerGenerated]
	private View gdMnZ8kJQ1o;

	[CompilerGenerated]
	private Document wTTnZ5XCCvA;

	internal static object bEYMsAh49XjUyOFFbwBx;

	public Grid Grid
	{
		[CompilerGenerated]
		get
		{
			return TGZnZrqtK0V;
		}
		[CompilerGenerated]
		set
		{
			TGZnZrqtK0V = value;
		}
	}

	public Reference Reference
	{
		[CompilerGenerated]
		get
		{
			return WBBnZXqlH0p;
		}
		[CompilerGenerated]
		set
		{
			WBBnZXqlH0p = value;
		}
	}

	public Direction Direction
	{
		[CompilerGenerated]
		get
		{
			return HKHnZ050wuC;
		}
		[CompilerGenerated]
		set
		{
			HKHnZ050wuC = value;
		}
	}

	public Line Line
	{
		[CompilerGenerated]
		get
		{
			return k3wnZ2lybfM;
		}
		[CompilerGenerated]
		set
		{
			k3wnZ2lybfM = value;
		}
	}

	public bool IsLinear
	{
		[CompilerGenerated]
		get
		{
			return bsNnZf1YVQv;
		}
		[CompilerGenerated]
		set
		{
			bsNnZf1YVQv = value;
		}
	}

	public XYZ Direct
	{
		[CompilerGenerated]
		get
		{
			return FXEnZINH86P;
		}
		[CompilerGenerated]
		set
		{
			FXEnZINH86P = value;
		}
	}

	public SimplePlane Plane
	{
		[CompilerGenerated]
		get
		{
			return xPNnZyBRWSI;
		}
		[CompilerGenerated]
		set
		{
			xPNnZyBRWSI = value;
		}
	}

	public View View
	{
		[CompilerGenerated]
		get
		{
			return gdMnZ8kJQ1o;
		}
		[CompilerGenerated]
		set
		{
			gdMnZ8kJQ1o = value;
		}
	}

	private Document Document
	{
		[CompilerGenerated]
		get
		{
			return wTTnZ5XCCvA;
		}
		[CompilerGenerated]
		set
		{
			wTTnZ5XCCvA = value;
		}
	}

	public GridReferenceInfo(Grid grid_1, View view_1, Document document_1)
	{
		Document = document_1;
		if (view_1 != null)
		{
			View = view_1;
		}
		else
		{
			View = document_1.ActiveView;
		}
		Grid = grid_1;
		yYPnZW1YCIM = document_1.GetElement(grid_1.GetTypeId()) as GridType;
		if (yYPnZW1YCIM != null)
		{
			Parameter parameter = ((Element)yYPnZW1YCIM).LookupParameter("Center Segment");
			if (parameter != null && parameter.HasValue)
			{
				nqQnZSmPn2G = parameter.AsInteger();
				if (nqQnZSmPn2G != 0 && document_1.IsModifiable)
				{
					try
					{
						using (Transaction transaction = new Transaction(document_1, "Temp"))
						{
							transaction.Start();
							parameter.Set(0);
							transaction.Commit();
						}
						document_1.Regenerate();
					}
					catch
					{
					}
				}
			}
		}
		GetInfo();
	}

	public void TiEnZ6DwUIL()
	{
		if (yYPnZW1YCIM == null || Document == null)
		{
			return;
		}
		Parameter parameter = ((Element)yYPnZW1YCIM).LookupParameter("Center Segment");
		if (parameter != null && Document.IsModifiable)
		{
			try
			{
				parameter.Set(nqQnZSmPn2G);
			}
			catch
			{
			}
		}
	}

	private void GetInfo()
	{
		Line = Grid.Curve as Line;
		if (Line == null)
		{
			return;
		}
		XYZ xyz_ = CurveExtensions.Direction(Line);
		if (xyz_.qRLndZvBxFg(View.RightDirection))
		{
			Direction = Direction.Horizontal;
		}
		else if (xyz_.qRLndZvBxFg(View.UpDirection))
		{
			Direction = Direction.Vertical;
		}
		Reference = new Reference(Grid);
		Direct = Line.Direction;
		XYZ xyz_2 = Direct.CrossProduct(XYZ.BasisZ);
		if (!XYZ.IsWithinLengthLimits(Line.GetEndPoint(0)))
		{
			return;
		}
		try
		{
			Plane = SimplePlane.SCTndQGubtk(xyz_2, Line.Origin);
		}
		catch (Exception)
		{
		}
	}

	internal static bool J3V5AYh4xGcE7YDKZckn()
	{
		return bEYMsAh49XjUyOFFbwBx == null;
	}
}
