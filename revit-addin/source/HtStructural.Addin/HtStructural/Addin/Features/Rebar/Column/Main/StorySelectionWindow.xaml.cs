using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public partial class StorySelectionWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private ObservableCollection<StorySelectionItem> p8Us6r8V69h;

	private bool a5Us6XUUXRv;

	internal static object oeyEgFwMMuyXxCnodL1u;

	public ObservableCollection<StorySelectionItem> Stories
	{
		[CompilerGenerated]
		get
		{
			return p8Us6r8V69h;
		}
		[CompilerGenerated]
		set
		{
			p8Us6r8V69h = value;
		}
	}

	public StorySelectionWindow(List<string> list_0, string string_0)
	{
		InitializeComponent();
		Stories = new ObservableCollection<StorySelectionItem>();
		foreach (string item in list_0)
		{
			bool flag = item == string_0;
			Stories.Add(new StorySelectionItem
			{
				Name = item,
				IsSelected = !flag,
				IsCurrent = flag
			});
		}
		DataContext = this;
	}

	private void NiCs6h2fVNT(object sender, RoutedEventArgs e)
	{
		foreach (StorySelectionItem story in Stories)
		{
			story.IsSelected = true;
		}
	}

	private void uvIs6wUQ39t(object sender, RoutedEventArgs e)
	{
		foreach (StorySelectionItem story in Stories)
		{
			story.IsSelected = false;
		}
	}

	private void M1fs6QdT7fH(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void kcgs66eIkFa(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool LqWQ9ewM99jdxQFfFOLC()
	{
		return oeyEgFwMMuyXxCnodL1u == null;
	}
}
