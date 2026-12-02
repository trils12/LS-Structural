using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.HtTank.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.HtTank;

public sealed class HtTankHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private HtTankAction tl6e2nfYHw1;

	[CompilerGenerated]
	private string ac0e2syEF6d;

	[CompilerGenerated]
	private string pZxe2HuCIFX;

	[CompilerGenerated]
	private IList<TankDrawingPage> p8Je2UNCEKG;

	[CompilerGenerated]
	private bool tYme2LyXJhd;

	[CompilerGenerated]
	private string uyRe2CXQWTC = "KC-BE-";

	[CompilerGenerated]
	private TankDesignContext tPue2icdgvy;

	[CompilerGenerated]
	private Action<string> Q6Ce2evMxxQ;

	internal static object pLYrZvQNoHYR6nwqFVa6;

	public HtTankAction Mode
	{
		[CompilerGenerated]
		get
		{
			return tl6e2nfYHw1;
		}
		[CompilerGenerated]
		set
		{
			tl6e2nfYHw1 = value;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return ac0e2syEF6d;
		}
		[CompilerGenerated]
		set
		{
			ac0e2syEF6d = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return pZxe2HuCIFX;
		}
		[CompilerGenerated]
		set
		{
			pZxe2HuCIFX = value;
		}
	}

	public IList<TankDrawingPage> Pages
	{
		[CompilerGenerated]
		get
		{
			return p8Je2UNCEKG;
		}
		[CompilerGenerated]
		set
		{
			p8Je2UNCEKG = value;
		}
	}

	public bool ViewsOnly
	{
		[CompilerGenerated]
		get
		{
			return tYme2LyXJhd;
		}
		[CompilerGenerated]
		set
		{
			tYme2LyXJhd = value;
		}
	}

	public string SheetPrefix
	{
		[CompilerGenerated]
		get
		{
			return uyRe2CXQWTC;
		}
		[CompilerGenerated]
		set
		{
			uyRe2CXQWTC = value;
		}
	}

	public TankDesignContext ModelContext
	{
		[CompilerGenerated]
		get
		{
			return tPue2icdgvy;
		}
		[CompilerGenerated]
		set
		{
			tPue2icdgvy = value;
		}
	}

	public Action<string> OnDone
	{
		[CompilerGenerated]
		get
		{
			return Q6Ce2evMxxQ;
		}
		[CompilerGenerated]
		set
		{
			Q6Ce2evMxxQ = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		string obj;
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				obj = "Vui long mo mot Project Revit truoc khi thuc hien.";
			}
			else
			{
				obj = ((Mode == HtTankAction.BuildModel3D) ? CYFe2VtXNkC(activeUIDocument) : new TankDrawingExporter(activeUIDocument).Export(Code, Name, Pages, ViewsOnly, SheetPrefix));
			}
		}
		catch (Exception ex)
		{
			obj = "Loi: " + ex.Message;
		}
		OnDone?.Invoke(obj);
	}

	private string CYFe2VtXNkC(UIDocument uidocument_0)
	{
		if (ModelContext == null)
		{
			return "Chua co du lieu be.";
		}
		if (uidocument_0.Document.IsFamilyDocument)
		{
			return "Khong dung duoc trong moi truong Family.";
		}
		XYZ xyz_;
		try
		{
			SelectionPromptBanner.Show("Dung be 3D", "Chon diem dat goc trai-duoi mat trong be (cao do = mat day long be)");
			xyz_ = uidocument_0.Selection.PickPoint("Chon diem dat be (goc trai-duoi mat trong)");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return "Da huy dung be 3D.";
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		return TankRevitModeler.NP6eftcIShd(uidocument_0.Document, ModelContext, xyz_);
	}

	public string GetName()
	{
		return "HtTankHandler";
	}

	internal static bool zwtfneQNkmZA1Z5nxDAT()
	{
		return pLYrZvQNoHYR6nwqFVa6 == null;
	}
}
