using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

public class CommandSearchExecutionHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Type P6rn3ZwxKwm;

	internal static object ex3L2HhEMdC2JnXURG10;

	public Type CommandTypeToExecute
	{
		[CompilerGenerated]
		get
		{
			return P6rn3ZwxKwm;
		}
		[CompilerGenerated]
		set
		{
			P6rn3ZwxKwm = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (!(CommandTypeToExecute != null))
		{
			return;
		}
		try
		{
			LogHelper.Log("[ExecutionHandler] Attempting to execute " + CommandTypeToExecute.Name);
			if (Activator.CreateInstance(CommandTypeToExecute) is IExternalCommand externalCommand)
			{
				string message = string.Empty;
				ElementSet elements = new ElementSet();
				ExternalCommandData externalCommandData = Fkqn33kMVAT(uiapplication_0);
				if (externalCommandData != null)
				{
					LogHelper.Log("[ExecutionHandler] ExternalCommandData created. Executing...");
					externalCommand.Execute(externalCommandData, ref message, elements);
					LogHelper.Log("[ExecutionHandler] Execution finished.");
				}
				else
				{
					LogHelper.dJPnYzDI6v1("[ExecutionHandler] Failed to create ExternalCommandData.");
					TaskDialog.Show("Error", "Failed to initialize command data (Reflection failed).");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[ExecutionHandler] Execution Error", ex);
			TaskDialog.Show("Execution Error", "Failed to execute command: " + ex.Message);
		}
		finally
		{
			CommandTypeToExecute = null;
		}
	}

	public string GetName()
	{
		return "Command Search Execution Handler";
	}

	private ExternalCommandData Fkqn33kMVAT(UIApplication uiapplication_0)
	{
		try
		{
			ExternalCommandData externalCommandData = (ExternalCommandData)FormatterServices.GetUninitializedObject(typeof(ExternalCommandData));
			FieldInfo field = typeof(ExternalCommandData).GetField("m_application", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(externalCommandData, uiapplication_0);
			}
			else
			{
				PropertyInfo propertyInfo = typeof(ExternalCommandData).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((PropertyInfo p) => p.PropertyType == typeof(UIApplication));
				if (propertyInfo != null && propertyInfo.CanWrite)
				{
					propertyInfo.SetValue(externalCommandData, uiapplication_0);
				}
			}
			FieldInfo field2 = typeof(ExternalCommandData).GetField("m_journalData", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(externalCommandData, new Dictionary<string, string>());
			}
			FieldInfo field3 = typeof(ExternalCommandData).GetField("m_view", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field3 != null && uiapplication_0.ActiveUIDocument != null)
			{
				field3.SetValue(externalCommandData, uiapplication_0.ActiveUIDocument.ActiveView);
			}
			LogHelper.Log("[ExecutionHandler] Created ExternalCommandData using FormatterServices.");
			return externalCommandData;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[ExecutionHandler] Failed to create ExternalCommandData via FormatterServices.", ex);
			return null;
		}
	}

	internal static bool oHXYR6hE9Ba1Lte3Jrl4()
	{
		return ex3L2HhEMdC2JnXURG10 == null;
	}
}
