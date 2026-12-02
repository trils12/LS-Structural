using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

public class LanhToHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private LanhToViewModel Ku3l6wyf8By;

	internal static object p4ixBGQ6SoDgXoRrDv2O;

	public LanhToViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return Ku3l6wyf8By;
		}
		[CompilerGenerated]
		set
		{
			Ku3l6wyf8By = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ViewModel == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(uiapplication_0.ActiveUIDocument.Document, Strings.Common_Msg_CreateLanhTo);
		try
		{
			transaction.Start();
			ViewModel.xYZlrJlJiCt();
			transaction.Commit();
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			ViewModel.StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
	}

	public string GetName()
	{
		return "LanhToHandler";
	}

	internal static bool sQAQfaQ6WuYOM0t00UZE()
	{
		return p4ixBGQ6SoDgXoRrDv2O == null;
	}
}
