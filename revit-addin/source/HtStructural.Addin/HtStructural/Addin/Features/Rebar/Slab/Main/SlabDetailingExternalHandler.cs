using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

internal sealed class SlabDetailingExternalHandler : IExternalEventHandler
{
	private readonly SlabDetailingViewModel ev0iYtrckhQ;

	private readonly string F7IiYzbkVbr;

	private readonly string gDLidVsfSlX;

	private readonly string LoAidnx7pQ0;

	private SlabDetailingExternalRequest OphidsydhNe;

	[CompilerGenerated]
	private Action<SlabDetailingExternalRequest, List<string>, Exception> jKoidHpRvm8;

	private static object cCmmlaQiRtuSXZApDuMY;

	public event Action<SlabDetailingExternalRequest, List<string>, Exception> Completed
	{
		[CompilerGenerated]
		add
		{
			Action<SlabDetailingExternalRequest, List<string>, Exception> action = jKoidHpRvm8;
			Action<SlabDetailingExternalRequest, List<string>, Exception> action2;
			do
			{
				action2 = action;
				Action<SlabDetailingExternalRequest, List<string>, Exception> value2 = (Action<SlabDetailingExternalRequest, List<string>, Exception>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref jKoidHpRvm8, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SlabDetailingExternalRequest, List<string>, Exception> action = jKoidHpRvm8;
			Action<SlabDetailingExternalRequest, List<string>, Exception> action2;
			do
			{
				action2 = action;
				Action<SlabDetailingExternalRequest, List<string>, Exception> value2 = (Action<SlabDetailingExternalRequest, List<string>, Exception>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref jKoidHpRvm8, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public SlabDetailingExternalHandler(SlabDetailingViewModel slabDetailingViewModel_1)
	{
		ev0iYtrckhQ = slabDetailingViewModel_1 ?? throw new ArgumentNullException("viewModel");
		Document doc = ev0iYtrckhQ.Doc;
		object obj;
		if (doc == null)
		{
			obj = null;
		}
		else
		{
			ProjectInfo projectInformation = doc.ProjectInformation;
			if (projectInformation == null)
			{
				obj = null;
			}
			else
			{
				obj = projectInformation.UniqueId;
				if (obj != null)
				{
					goto IL_0027;
				}
			}
		}
		obj = string.Empty;
		goto IL_0027;
		IL_0081:
		object obj2;
		LoAidnx7pQ0 = (string)obj2;
		return;
		IL_0039:
		object obj3;
		gDLidVsfSlX = (string)obj3;
		if (doc == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = doc.Title;
			if (obj2 != null)
			{
				goto IL_0081;
			}
		}
		obj2 = string.Empty;
		goto IL_0081;
		IL_0027:
		F7IiYzbkVbr = (string)obj;
		if (doc != null)
		{
			obj3 = doc.PathName;
			if (obj3 != null)
			{
				goto IL_0039;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_0039;
	}

	public bool wIliYYXEg0A(SlabDetailingExternalRequest slabDetailingExternalRequest_0)
	{
		if (slabDetailingExternalRequest_0 == SlabDetailingExternalRequest.None || OphidsydhNe != SlabDetailingExternalRequest.None)
		{
			return false;
		}
		OphidsydhNe = slabDetailingExternalRequest_0;
		return true;
	}

	public void CPHiYduPWgi()
	{
		OphidsydhNe = SlabDetailingExternalRequest.None;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		SlabDetailingExternalRequest ophidsydhNe = OphidsydhNe;
		OphidsydhNe = SlabDetailingExternalRequest.None;
		List<string> arg = null;
		Exception arg2 = null;
		try
		{
			if (!oGEiYpFcSJi(uiapplication_0?.ActiveUIDocument?.Document))
			{
				throw new InvalidOperationException("Tài liệu Revit hiện hành không còn là tài liệu đã mở tool thép sàn.");
			}
			switch (ophidsydhNe)
			{
			case SlabDetailingExternalRequest.CreateReinforcement:
				ev0iYtrckhQ.PhKHgo5OMtW();
				ev0iYtrckhQ.CreateReinforcement();
				break;
			case SlabDetailingExternalRequest.LoadRebarParameters:
				arg = ev0iYtrckhQ.GjeHgwJcBBJ();
				break;
			}
		}
		catch (Exception ex)
		{
			arg2 = ex;
		}
		try
		{
			jKoidHpRvm8?.Invoke(ophidsydhNe, arg, arg2);
		}
		catch
		{
		}
	}

	public string GetName()
	{
		return "HT-Structural Slab Detailing";
	}

	private bool oGEiYpFcSJi(Document document_0)
	{
		if (document_0 == null || !document_0.IsValidObject)
		{
			return false;
		}
		ProjectInfo projectInformation = document_0.ProjectInformation;
		object obj;
		if (projectInformation != null)
		{
			obj = projectInformation.UniqueId;
			if (obj != null)
			{
				goto IL_001e;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_001e;
		IL_001e:
		string a = (string)obj;
		if (string.IsNullOrWhiteSpace(F7IiYzbkVbr) || !string.Equals(a, F7IiYzbkVbr, StringComparison.Ordinal))
		{
			string pathName = document_0.PathName;
			if (string.IsNullOrWhiteSpace(pathName) || string.IsNullOrWhiteSpace(gDLidVsfSlX))
			{
				return string.Equals(document_0.Title, LoAidnx7pQ0, StringComparison.Ordinal);
			}
			return string.Equals(pathName, gDLidVsfSlX, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static bool XRcHukQiJHZtPYa0YVpm()
	{
		return cCmmlaQiRtuSXZApDuMY == null;
	}
}
