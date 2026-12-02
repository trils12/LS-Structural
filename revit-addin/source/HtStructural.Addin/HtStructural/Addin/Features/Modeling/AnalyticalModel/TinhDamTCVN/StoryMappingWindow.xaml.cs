using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Services;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public partial class StoryMappingWindow : BaseWindow, IComponentConnector
{
	private bool IDpjg5q6a6m;

	internal static object chFi346uThZg9JfIJ6Gd;

	public StoryMappingWindow(object object_2)
	{
		InitializeComponent();
		DataContext = object_2;
	}

	private void XTJjgWYFRri(object sender, RoutedEventArgs e)
	{
		try
		{
			StoryMappingGrid?.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
			dynamic dataContext = DataContext;
			if (dataContext != null)
			{
				List<StoryMapItem> list = new List<StoryMapItem>();
				foreach (dynamic item in dataContext.StoryMappings)
				{
					list.Add(item);
				}
				BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
				beamDetailingSettings.StoryMappings = list;
				BeamConfigRepository.c3enzbkihmH(beamDetailingSettings);
			}
		}
		catch
		{
		}
		DialogResult = true;
		Close();
	}

	private void sZ5jg8nXDuu(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool A1HJxL6u3J2hNUDHeuer()
	{
		return chFi346uThZg9JfIJ6Gd == null;
	}
}
