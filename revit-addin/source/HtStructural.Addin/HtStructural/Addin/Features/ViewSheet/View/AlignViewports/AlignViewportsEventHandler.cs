using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.ViewSheet.View.AlignViewports;

public class AlignViewportsEventHandler : IExternalEventHandler
{
	public enum ActionType
	{
		None,
		AlignLeft,
		AlignRight,
		AlignCenterH,
		AlignTop,
		AlignBottom,
		DistributeH,
		DistributeV,
		SetLabelOffset
	}

	[CompilerGenerated]
	private ActionType et0UDNxrpCU;

	[CompilerGenerated]
	private double YNbUDceGJIG = 50.0;

	[CompilerGenerated]
	private double i5TUDTuD2rj = 50.0;

	[CompilerGenerated]
	private double nDcUD3SePqQ;

	[CompilerGenerated]
	private double lHpUDZbxX3a = 30.0;

	[CompilerGenerated]
	private int T73UDPc6lda = 1;

	private static object AIVVnvwJZVaf0e0xcNv8;

	public ActionType CurrentAction
	{
		[CompilerGenerated]
		get
		{
			return et0UDNxrpCU;
		}
		[CompilerGenerated]
		set
		{
			et0UDNxrpCU = value;
		}
	}

	public double GapHMM
	{
		[CompilerGenerated]
		get
		{
			return YNbUDceGJIG;
		}
		[CompilerGenerated]
		set
		{
			YNbUDceGJIG = value;
		}
	}

	public double GapVMM
	{
		[CompilerGenerated]
		get
		{
			return i5TUDTuD2rj;
		}
		[CompilerGenerated]
		set
		{
			i5TUDTuD2rj = value;
		}
	}

	public double LabelOffsetXMM
	{
		[CompilerGenerated]
		get
		{
			return nDcUD3SePqQ;
		}
		[CompilerGenerated]
		set
		{
			nDcUD3SePqQ = value;
		}
	}

	public double LabelOffsetYMM
	{
		[CompilerGenerated]
		get
		{
			return lHpUDZbxX3a;
		}
		[CompilerGenerated]
		set
		{
			lHpUDZbxX3a = value;
		}
	}

	public int LabelAlign
	{
		[CompilerGenerated]
		get
		{
			return T73UDPc6lda;
		}
		[CompilerGenerated]
		set
		{
			T73UDPc6lda = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Document N1GZz39wEmE = activeUIDocument.Document;
			List<Viewport> list = (from id in activeUIDocument.Selection.GetElementIds()
				select N1GZz39wEmE.GetElement(id)).OfType<Viewport>().ToList();
			if (list.Count != 0)
			{
				switch (CurrentAction)
				{
				case ActionType.AlignCenterH:
					txiUDlQZlIV(N1GZz39wEmE, list);
					break;
				case ActionType.SetLabelOffset:
					I4GUDjHHgBV(N1GZz39wEmE, list);
					break;
				case ActionType.AlignTop:
					F9sUDMxce5k(N1GZz39wEmE, list);
					break;
				case ActionType.DistributeV:
					tYXUDmVempw(N1GZz39wEmE, list);
					break;
				case ActionType.AlignRight:
					cXsUDeGCbpU(N1GZz39wEmE, list);
					break;
				case ActionType.AlignBottom:
					o3HUD9mkR6J(N1GZz39wEmE, list);
					break;
				case ActionType.DistributeH:
					TBTUDxHjbjJ(N1GZz39wEmE, list);
					break;
				case ActionType.AlignLeft:
					n5wUDikkQHq(N1GZz39wEmE, list);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, ex.Message);
		}
	}

	public string GetName()
	{
		return "AlignViewportsEventHandler";
	}

	private void n5wUDikkQHq(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Align Left");
		transaction.Start();
		double num = list_0.Min((Viewport v) => v.GetBoxOutline().MinimumPoint.X);
		foreach (Viewport item in list_0)
		{
			Outline boxOutline = item.GetBoxOutline();
			double num2 = num - boxOutline.MinimumPoint.X;
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(boxCenter.X + num2, boxCenter.Y, boxCenter.Z));
		}
		transaction.Commit();
	}

	private void cXsUDeGCbpU(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Align Right");
		transaction.Start();
		double num = list_0.Max((Viewport v) => v.GetBoxOutline().MaximumPoint.X);
		foreach (Viewport item in list_0)
		{
			Outline boxOutline = item.GetBoxOutline();
			double num2 = num - boxOutline.MaximumPoint.X;
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(boxCenter.X + num2, boxCenter.Y, boxCenter.Z));
		}
		transaction.Commit();
	}

	private void txiUDlQZlIV(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Align Center X");
		transaction.Start();
		double x = list_0.Average((Viewport v) => v.GetBoxCenter().X);
		foreach (Viewport item in list_0)
		{
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(x, boxCenter.Y, boxCenter.Z));
		}
		transaction.Commit();
	}

	private void F9sUDMxce5k(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Align Top");
		transaction.Start();
		double num = list_0.Max((Viewport v) => v.GetBoxOutline().MaximumPoint.Y);
		foreach (Viewport item in list_0)
		{
			Outline boxOutline = item.GetBoxOutline();
			double num2 = num - boxOutline.MaximumPoint.Y;
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(boxCenter.X, boxCenter.Y + num2, boxCenter.Z));
		}
		transaction.Commit();
	}

	private void o3HUD9mkR6J(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Align Bottom");
		transaction.Start();
		double num = list_0.Min((Viewport v) => v.GetBoxOutline().MinimumPoint.Y);
		foreach (Viewport item in list_0)
		{
			Outline boxOutline = item.GetBoxOutline();
			double num2 = num - boxOutline.MinimumPoint.Y;
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(boxCenter.X, boxCenter.Y + num2, boxCenter.Z));
		}
		transaction.Commit();
	}

	private void TBTUDxHjbjJ(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 3)
		{
			return;
		}
		double num = GapHMM / 304.8;
		using Transaction transaction = new Transaction(document_0, "Distribute Horizontal");
		transaction.Start();
		List<Viewport> list = list_0.OrderBy((Viewport v) => v.GetBoxCenter().X).ToList();
		double num2 = list[0].GetBoxOutline().MinimumPoint.X;
		foreach (Viewport item in list)
		{
			Outline boxOutline = item.GetBoxOutline();
			double num3 = boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X;
			double x = num2 + num3 / 2.0;
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(x, boxCenter.Y, boxCenter.Z));
			num2 += num3 + num;
		}
		transaction.Commit();
	}

	private void tYXUDmVempw(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count < 3)
		{
			return;
		}
		double num = GapVMM / 304.8;
		using Transaction transaction = new Transaction(document_0, "Distribute Vertical");
		transaction.Start();
		List<Viewport> list = list_0.OrderByDescending((Viewport v) => v.GetBoxCenter().Y).ToList();
		double num2 = list[0].GetBoxOutline().MaximumPoint.Y;
		foreach (Viewport item in list)
		{
			Outline boxOutline = item.GetBoxOutline();
			double num3 = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
			double y = num2 - num3 / 2.0;
			XYZ boxCenter = item.GetBoxCenter();
			item.SetBoxCenter(new XYZ(boxCenter.X, y, boxCenter.Z));
			num2 -= num3 + num;
		}
		transaction.Commit();
	}

	private void I4GUDjHHgBV(Document document_0, List<Viewport> list_0)
	{
		if (list_0.Count == 0)
		{
			return;
		}
		double num = LabelOffsetXMM / 304.8;
		double y = (0.0 - LabelOffsetYMM) / 304.8;
		int labelAlign = LabelAlign;
		double x;
		if (labelAlign != 0)
		{
			x = ((labelAlign != 2) ? 0.0 : num);
		}
		else
		{
			x = 0.0 - num;
		}
		using Transaction transaction = new Transaction(document_0, "Set Label Offset");
		transaction.Start();
		foreach (Viewport item in list_0)
		{
			try
			{
				item.LabelOffset = new XYZ(x, y, 0.0);
			}
			catch
			{
			}
		}
		transaction.Commit();
	}

	internal static bool vOChbXwJPkPU60d4roqH()
	{
		return AIVVnvwJZVaf0e0xcNv8 == null;
	}
}
