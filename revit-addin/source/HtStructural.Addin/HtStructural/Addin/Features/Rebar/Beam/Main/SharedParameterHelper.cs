using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public static class SharedParameterHelper
{
	private const string GroupName = "HtStructural_Params";

	internal static object K6n1OrwsLRW7NaDPr8nx;

	private static string ORFnpda9oMJ()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = Path.Combine(text, "HT_Params.txt");
		if (!File.Exists(text2))
		{
			File.WriteAllText(text2, "", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		return text2;
	}

	public static Guid G0Anpps2yqT(object object_1)
	{
		using MD5 mD = MD5.Create();
		string s = "HtStructural.SharedParam." + ((string)(object_1 ?? "")).Trim().ToUpperInvariant();
		return new Guid(mD.ComputeHash(Encoding.UTF8.GetBytes(s)));
	}

	public static void yxWnptTeJ3m(Document document_0, string string_0, BuiltInCategory builtInCategory_0, ForgeTypeId forgeTypeId_0 = null)
	{
		string value = "Init";
		try
		{
			Category category = document_0.Settings.Categories.get_Item(builtInCategory_0);
			bool flag = false;
			value = "Check existing bindings";
			List<Tuple<Definition, ElementBinding>> list = new List<Tuple<Definition, ElementBinding>>();
			DefinitionBindingMapIterator definitionBindingMapIterator = document_0.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				if (definitionBindingMapIterator.Key != null && string.Equals(definitionBindingMapIterator.Key.Name, string_0, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(Tuple.Create(definitionBindingMapIterator.Key, definitionBindingMapIterator.Current as ElementBinding));
				}
			}
			foreach (Tuple<Definition, ElementBinding> item6 in list)
			{
				Definition item = item6.Item1;
				ElementBinding item2 = item6.Item2;
				flag = true;
				if (category == null || item2 == null || item2.Categories.Contains(category))
				{
					continue;
				}
				try
				{
					CategorySet categorySet = document_0.Application.Create.NewCategorySet();
					foreach (Category category4 in item2.Categories)
					{
						if (category4 != null)
						{
							categorySet.Insert(category4);
						}
					}
					categorySet.Insert(category);
					ElementBinding item3 = ((!(item2 is TypeBinding)) ? ((ElementBinding)document_0.Application.Create.NewInstanceBinding(categorySet)) : ((ElementBinding)document_0.Application.Create.NewTypeBinding(categorySet)));
					document_0.ParameterBindings.ReInsert(item, item3, GroupTypeId.IdentityData);
				}
				catch
				{
				}
			}
			value = "Check existing SharedParameterElements";
			foreach (SharedParameterElement item7 in (from SharedParameterElement e in new FilteredElementCollector(document_0).OfClass(typeof(SharedParameterElement))
				where e != null && e.IsValidObject && string.Equals(e.Name, string_0, StringComparison.OrdinalIgnoreCase)
				select e).ToList())
			{
				InternalDefinition internalDefinition = null;
				try
				{
					internalDefinition = item7.GetDefinition();
				}
				catch
				{
				}
				if (internalDefinition == null)
				{
					continue;
				}
				flag = true;
				ElementBinding elementBinding = null;
				try
				{
					elementBinding = ((DefinitionBindingMap)document_0.ParameterBindings).get_Item((Definition)internalDefinition) as ElementBinding;
				}
				catch
				{
				}
				if (elementBinding != null)
				{
					if (category == null || elementBinding.Categories.Contains(category))
					{
						continue;
					}
					try
					{
						CategorySet categorySet2 = document_0.Application.Create.NewCategorySet();
						foreach (Category category5 in elementBinding.Categories)
						{
							if (category5 != null)
							{
								categorySet2.Insert(category5);
							}
						}
						categorySet2.Insert(category);
						InstanceBinding item4 = document_0.Application.Create.NewInstanceBinding(categorySet2);
						document_0.ParameterBindings.ReInsert(internalDefinition, item4, GroupTypeId.IdentityData);
					}
					catch
					{
					}
				}
				else if (category != null)
				{
					XrmnpzC7hr9(document_0, string_0, item7.GuidValue, internalDefinition.GetDataType() ?? forgeTypeId_0 ?? SpecTypeId.String.Text, category);
				}
			}
			if (flag)
			{
				return;
			}
			value = "Resolve shared param file";
			Application application = document_0.Application;
			string sharedParametersFilename = application.SharedParametersFilename;
			bool flag2 = false;
			try
			{
				value = "Open persistent param file";
				string text = (application.SharedParametersFilename = ORFnpda9oMJ());
				flag2 = true;
				DefinitionFile definitionFile = application.OpenSharedParameterFile();
				if (definitionFile != null)
				{
					value = "Get/Create group";
					DefinitionGroup definitionGroup = QX6ntngctHB(definitionFile, "HtStructural_Params");
					if (definitionGroup == null)
					{
						TaskDialog.Show("HT Parameter", "Khong the tao group 'HtStructural_Params' trong file:\n" + definitionFile.Filename);
						return;
					}
					value = "Get/Create definition";
					Definition definition = VtkntsN9JE4(definitionGroup, string_0, forgeTypeId_0 ?? SpecTypeId.String.Text);
					if (definition != null)
					{
						value = "Bind parameter";
						CategorySet categorySet3 = application.Create.NewCategorySet();
						categorySet3.Insert(document_0.Settings.Categories.get_Item(builtInCategory_0));
						InstanceBinding item5 = application.Create.NewInstanceBinding(categorySet3);
						bool flag3;
						if (!(flag3 = document_0.ParameterBindings.Insert(definition, item5, GroupTypeId.IdentityData)))
						{
							flag3 = document_0.ParameterBindings.ReInsert(definition, item5, GroupTypeId.IdentityData);
						}
						if (!flag3)
						{
							TaskDialog.Show("HT Parameter", $"Khong the bind parameter '{string_0}' vao project.\nInsert va ReInsert deu that bai.\nFile: {definitionFile.Filename}");
						}
					}
					else
					{
						TaskDialog.Show("HT Parameter", $"Khong the tao definition '{string_0}' trong group '{"HtStructural_Params"}'.");
					}
				}
				else
				{
					TaskDialog.Show("HT Parameter", "Khong the mo Shared Parameter File.\nFile: " + text);
				}
			}
			finally
			{
				if (flag2 && !string.IsNullOrEmpty(sharedParametersFilename))
				{
					try
					{
						application.SharedParametersFilename = sharedParametersFilename;
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Parameter - Error", $"Loi tao parameter '{string_0}' tai buoc: {value}\n\nError: {ex.Message}\n\nStack: {ex.StackTrace}");
		}
	}

	private static void XrmnpzC7hr9(Document document_0, string string_0, Guid guid_0, ForgeTypeId forgeTypeId_0, Category category_0)
	{
		Application application = document_0.Application;
		string sharedParametersFilename = application.SharedParametersFilename;
		bool flag = false;
		try
		{
			CategorySet categorySet = application.Create.NewCategorySet();
			categorySet.Insert(category_0);
			InstanceBinding item = application.Create.NewInstanceBinding(categorySet);
			string sharedParametersFilename2 = ORFnpda9oMJ();
			application.SharedParametersFilename = sharedParametersFilename2;
			flag = true;
			DefinitionFile definitionFile = application.OpenSharedParameterFile();
			if (definitionFile == null)
			{
				return;
			}
			string string_1 = "HtStructural_Guid_" + guid_0.ToString("N").Substring(0, 8);
			DefinitionGroup definitionGroup = QX6ntngctHB(definitionFile, string_1);
			if (definitionGroup != null)
			{
				Definition definition = VtkntsN9JE4(definitionGroup, string_0, forgeTypeId_0, guid_0);
				if (definition != null && !document_0.ParameterBindings.Insert(definition, item, GroupTypeId.IdentityData))
				{
					document_0.ParameterBindings.ReInsert(definition, item, GroupTypeId.IdentityData);
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (flag && !string.IsNullOrEmpty(sharedParametersFilename))
			{
				try
				{
					application.SharedParametersFilename = sharedParametersFilename;
				}
				catch
				{
				}
			}
		}
	}

	public static void stMntVMF4T7(Document document_0, string string_0, IEnumerable<BuiltInCategory> ienumerable_0, ForgeTypeId forgeTypeId_0 = null)
	{
		string value = "Init";
		try
		{
			value = "Check existing";
			DefinitionBindingMapIterator definitionBindingMapIterator = document_0.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				if (definitionBindingMapIterator.Key != null && string.Equals(definitionBindingMapIterator.Key.Name, string_0, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			value = "Resolve shared param file";
			Application application = document_0.Application;
			string sharedParametersFilename = application.SharedParametersFilename;
			bool flag = false;
			try
			{
				value = "Open persistent param file";
				string text = (application.SharedParametersFilename = ORFnpda9oMJ());
				flag = true;
				DefinitionFile definitionFile = application.OpenSharedParameterFile();
				if (definitionFile != null)
				{
					value = "Get/Create group";
					DefinitionGroup definitionGroup = QX6ntngctHB(definitionFile, "HtStructural_Params");
					if (definitionGroup != null)
					{
						value = "Get/Create definition";
						Definition definition = VtkntsN9JE4(definitionGroup, string_0, forgeTypeId_0 ?? SpecTypeId.String.Text);
						if (definition != null)
						{
							value = "Bind parameter";
							CategorySet categorySet = application.Create.NewCategorySet();
							foreach (BuiltInCategory item2 in ienumerable_0)
							{
								Category category = document_0.Settings.Categories.get_Item(item2);
								if (category != null)
								{
									categorySet.Insert(category);
								}
							}
							InstanceBinding item = application.Create.NewInstanceBinding(categorySet);
							bool flag2;
							if (!(flag2 = document_0.ParameterBindings.Insert(definition, item, GroupTypeId.IdentityData)))
							{
								flag2 = document_0.ParameterBindings.ReInsert(definition, item, GroupTypeId.IdentityData);
							}
							if (!flag2)
							{
								TaskDialog.Show("HT Parameter", $"Khong the bind parameter '{string_0}' vao project.\nInsert va ReInsert deu that bai.\nFile: {definitionFile.Filename}");
							}
						}
						else
						{
							TaskDialog.Show("HT Parameter", $"Khong the tao definition '{string_0}' trong group '{"HtStructural_Params"}'.");
						}
					}
					else
					{
						TaskDialog.Show("HT Parameter", "Khong the tao group 'HtStructural_Params' trong file:\n" + definitionFile.Filename);
					}
				}
				else
				{
					TaskDialog.Show("HT Parameter", "Khong the mo Shared Parameter File.\nFile: " + text);
				}
			}
			finally
			{
				if (flag && !string.IsNullOrEmpty(sharedParametersFilename))
				{
					try
					{
						application.SharedParametersFilename = sharedParametersFilename;
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Parameter - Error", $"Loi tao parameter '{string_0}' tai buoc: {value}\n\nError: {ex.Message}\n\nStack: {ex.StackTrace}");
		}
	}

	private static DefinitionGroup QX6ntngctHB(DefinitionFile definitionFile_0, string string_0)
	{
		DefinitionGroup definitionGroup = null;
		try
		{
			definitionGroup = definitionFile_0.Groups.get_Item(string_0);
		}
		catch (Exception)
		{
		}
		if (definitionGroup == null)
		{
			try
			{
				definitionGroup = definitionFile_0.Groups.Create(string_0);
			}
			catch (Exception)
			{
			}
			if (definitionGroup == null)
			{
				try
				{
					definitionGroup = definitionFile_0.Groups.get_Item(string_0);
				}
				catch
				{
				}
				return definitionGroup;
			}
			return definitionGroup;
		}
		return definitionGroup;
	}

	private static Definition VtkntsN9JE4(DefinitionGroup definitionGroup_0, string string_0, ForgeTypeId forgeTypeId_0, Guid? nullable_0 = null)
	{
		Definition definition = null;
		try
		{
			definition = definitionGroup_0.Definitions.get_Item(string_0);
		}
		catch (Exception)
		{
		}
		if (definition == null)
		{
			try
			{
				ExternalDefinitionCreationOptions externalDefinitionCreationOptions = new ExternalDefinitionCreationOptions(string_0, forgeTypeId_0);
				externalDefinitionCreationOptions.UserModifiable = true;
				externalDefinitionCreationOptions.GUID = nullable_0 ?? G0Anpps2yqT(string_0);
				definition = definitionGroup_0.Definitions.Create(externalDefinitionCreationOptions);
			}
			catch (Exception)
			{
			}
			if (definition == null)
			{
				try
				{
					definition = definitionGroup_0.Definitions.get_Item(string_0);
				}
				catch
				{
				}
				return definition;
			}
			return definition;
		}
		return definition;
	}

	internal static bool rPC0wIwsC0knLv7Es6fl()
	{
		return K6n1OrwsLRW7NaDPr8nx == null;
	}
}
