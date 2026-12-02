using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.About;

public partial class AboutWindow : BaseWindow, IComponentConnector
{
	private bool jUu7w5ctDY = true;

	private bool FVO7Q00o5j;

	private static object exkBSAhOeQldFUmnkfMx;

	public AboutWindow()
	{
		InitializeComponent();
		DR47GixPVa();
		qid7vnnNOb();
	}

	private void qid7vnnNOb()
	{
		try
		{
			List<LanguageOption> list = new List<LanguageOption>();
			foreach (string item in LanguageManager.F6dN9P7cQ7())
			{
				list.Add(new LanguageOption
				{
					Code = item,
					DisplayName = LanguageManager.WBgNxb2AXa(item)
				});
			}
			((ItemsControl)LanguageComboBox).ItemsSource = list;
			LanguageOption languageOption = list.FirstOrDefault((LanguageOption l) => string.Equals(l.Code, LanguageManager.CurrentLanguage, StringComparison.OrdinalIgnoreCase));
			if (languageOption != null)
			{
				((Selector)LanguageComboBox).SelectedItem = languageOption;
			}
			jUu7w5ctDY = false;
		}
		catch (Exception)
		{
			jUu7w5ctDY = false;
		}
	}

	private void SmF7BOaLGa(object sender, SelectionChangedEventArgs e)
	{
		if (!jUu7w5ctDY && ((Selector)LanguageComboBox).SelectedItem is LanguageOption languageOption && LanguageManager.x2VNcRkV74(languageOption.Code))
		{
			MessageBox.Show(Strings.Localization_Msg_RestartRequired, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void DR47GixPVa()
	{
		try
		{
			string name = "HtStructural.Addin.version.txt";
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					string text = streamReader.ReadToEnd().Trim();
					if (!text.ToLower().StartsWith("v") && !text.ToLower().Contains("ht-v"))
					{
						text = "v" + text;
					}
					VersionText.Text = "Phiên bản hiện tại: " + text;
					return;
				}
			}
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			VersionText.Text = $"Phiên bản hiện tại: v{version.Major}.{version.Minor}.{version.Build}";
		}
		catch (Exception ex)
		{
			VersionText.Text = "Lỗi đọc phiên bản: " + ex.Message;
		}
	}

	private void UDq7hyHQ3S(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool Vjgu9IhOlkLx8QDdZMva()
	{
		return exkBSAhOeQldFUmnkfMx == null;
	}
}
