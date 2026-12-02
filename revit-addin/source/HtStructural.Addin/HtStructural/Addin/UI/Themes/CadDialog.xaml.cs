using System;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Windows;
using System.Windows.Baml2006;
using System.Windows.Markup;
using System.Xaml;

namespace HtStructural.Addin.UI.Themes;

public partial class CadDialog : ResourceDictionary, IComponentConnector
{
	private bool x1LlBEdlvR;

	private static object A5D6K1hI1f5ZcNuq1prH;

	public CadDialog()
	{
		if (!GEIlvfMEgP())
		{
			InitializeComponent();
		}
	}

	private bool GEIlvfMEgP()
	{
		try
		{
			Assembly assembly = typeof(CadDialog).Assembly;
			using (Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".g.resources"))
			{
				if (stream == null)
				{
					return false;
				}
				using ResourceReader resourceReader = new ResourceReader(stream);
				resourceReader.GetResourceData("htstructural/addin/ui/themes/caddialog.baml", out string _, out byte[] resourceData);
				if (resourceData == null || resourceData.Length <= 4)
				{
					return false;
				}
				using MemoryStream stream2 = new MemoryStream(resourceData, 4, resourceData.Length - 4);
				XamlReaderSettings xamlReaderSettings = new XamlReaderSettings
				{
					LocalAssembly = assembly
				};
				Baml2006Reader baml2006Reader = new Baml2006Reader(stream2, xamlReaderSettings);
				XamlObjectWriter xamlWriter = new XamlObjectWriter(settings: new XamlObjectWriterSettings
				{
					RootObjectInstance = this
				}, schemaContext: baml2006Reader.SchemaContext);
				XamlServices.Transform(baml2006Reader, xamlWriter);
			}
			return true;
		}
		catch (Exception)
		{
			Clear();
			MergedDictionaries.Clear();
			return false;
		}
	}

	internal static bool aHGAvChI7J3jnaiJ4hDJ()
	{
		return A5D6K1hI1f5ZcNuq1prH == null;
	}
}
