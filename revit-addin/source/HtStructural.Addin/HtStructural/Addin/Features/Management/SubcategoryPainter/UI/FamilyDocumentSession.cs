using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

using Family = Autodesk.Revit.DB.Family;

internal sealed class FamilyDocumentSession : IDisposable
{
	private readonly Dictionary<Document, Dictionary<string, Document>> ELsLh8kG1QW = new Dictionary<Document, Dictionary<string, Document>>();

	private readonly List<Document> CCtLh5Syk8V = new List<Document>();

	private static object T5MIH8wWZcwnBQ0hTaXP;

	internal Document Open(Document owner, Family family)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (family != null)
		{
			if (!ELsLh8kG1QW.TryGetValue(owner, out var value))
			{
				value = new Dictionary<string, Document>();
				ELsLh8kG1QW[owner] = value;
			}
			if (!value.TryGetValue(family.UniqueId, out var value2) || !value2.IsValidObject)
			{
				value2 = owner.EditFamily(family);
				if (value2 == null)
				{
					throw new InvalidOperationException("EditFamily tra ve null cho family '" + family.Name + "'.");
				}
				value[family.UniqueId] = value2;
				CCtLh5Syk8V.Add(value2);
				SubcategoryPainterLogger.Log("EditFamily: mo '" + family.Name + "' (owner: " + lQlLhWbF3cd(owner) + ")");
				return value2;
			}
			return value2;
		}
		throw new ArgumentNullException("family");
	}

	internal void jTaLhST1bDn(Document document_0)
	{
		if (document_0 == null)
		{
			return;
		}
		CCtLh5Syk8V.Remove(document_0);
		foreach (KeyValuePair<Document, Dictionary<string, Document>> item in ELsLh8kG1QW)
		{
			string text = null;
			foreach (KeyValuePair<string, Document> item2 in item.Value)
			{
				if (item2.Value == document_0)
				{
					text = item2.Key;
					break;
				}
			}
			if (text != null)
			{
				item.Value.Remove(text);
			}
		}
	}

	public void Dispose()
	{
		for (int num = CCtLh5Syk8V.Count - 1; num >= 0; num--)
		{
			Document document = CCtLh5Syk8V[num];
			try
			{
				if (document != null && document.IsValidObject)
				{
					document.Close(saveModified: false);
				}
			}
			catch (Exception ex)
			{
				SubcategoryPainterLogger.Error("Khong dong duoc tai lieu family tam", ex);
			}
		}
		CCtLh5Syk8V.Clear();
		ELsLh8kG1QW.Clear();
	}

	private static string lQlLhWbF3cd(Document document_0)
	{
		try
		{
			return document_0.Title;
		}
		catch
		{
			return "?";
		}
	}

	internal static bool HX9ZbBwWPx9Ln6c6xreR()
	{
		return T5MIH8wWZcwnBQ0hTaXP == null;
	}
}
