using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ExportModelEtabs;

public class ImportEtabsHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private EtabsExportData QXnmtSGHr49;

	[CompilerGenerated]
	private EtabsImportOptions kvImtWmaKJT;

	[CompilerGenerated]
	private EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr pySmt8WhbJC;

	[CompilerGenerated]
	private Action<EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr> Fr2mt5WSYnC;

	[CompilerGenerated]
	private bool vnsmtu1u4lY;

	internal static object UEFtAT6rC1cRayXUP6IK;

	public EtabsExportData ImportData
	{
		[CompilerGenerated]
		get
		{
			return QXnmtSGHr49;
		}
		[CompilerGenerated]
		set
		{
			QXnmtSGHr49 = value;
		}
	}

	public EtabsImportOptions Options
	{
		[CompilerGenerated]
		get
		{
			return kvImtWmaKJT;
		}
		[CompilerGenerated]
		set
		{
			kvImtWmaKJT = value;
		}
	}

	public EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr LastResult
	{
		[CompilerGenerated]
		get
		{
			return pySmt8WhbJC;
		}
		[CompilerGenerated]
		private set
		{
			pySmt8WhbJC = value;
		}
	}

	public Action<EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr> OnCompleted
	{
		[CompilerGenerated]
		get
		{
			return Fr2mt5WSYnC;
		}
		[CompilerGenerated]
		set
		{
			Fr2mt5WSYnC = value;
		}
	}

	public bool PreviewSectionsOnly
	{
		[CompilerGenerated]
		get
		{
			return vnsmtu1u4lY;
		}
		[CompilerGenerated]
		set
		{
			vnsmtu1u4lY = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			Document document = uiapplication_0.ActiveUIDocument?.Document;
			if (document == null)
			{
				LastResult = new EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr
				{
					Success = false,
					Errors = { "Khong co Document dang mo." }
				};
				OnCompleted?.Invoke(LastResult);
			}
			else if (ImportData != null)
			{
				EtabsModelImporter etabsModelImporter = new EtabsModelImporter();
				EtabsImportOptions etabsImportOptions = Options ?? new EtabsImportOptions();
				if (PreviewSectionsOnly)
				{
					LastResult = etabsModelImporter.PreviewSections(document, ImportData, etabsImportOptions);
				}
				else
				{
					LastResult = etabsModelImporter.sD4jVV1NBL6(document, ImportData, etabsImportOptions);
				}
				OnCompleted?.Invoke(LastResult);
			}
			else
			{
				LastResult = new EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr
				{
					Success = false,
					Errors = { "Chua doc du lieu tu ETABS." }
				};
				OnCompleted?.Invoke(LastResult);
			}
		}
		catch (Exception ex)
		{
			LastResult = new EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr
			{
				Success = false,
				Errors = { "Exception: " + ex.Message }
			};
			OnCompleted?.Invoke(LastResult);
		}
	}

	public string GetName()
	{
		return "ImportEtabsHandler";
	}

	internal static bool TfWln16rihmAS33G7cPv()
	{
		return UEFtAT6rC1cRayXUP6IK == null;
	}
}
