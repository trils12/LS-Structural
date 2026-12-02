using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.Secondary;

public partial class SecondaryBeamDetailingWindow : BaseWindow, IComponentConnector
{
	private bool cVWswx3h3Oc;

	internal static object epMXJvwlk7Rj1jn9sLT8;

	public SecondaryBeamDetailingWindow()
	{
		InitializeComponent();
		((Selector)BeamDataGrid).SelectionChanged += NIwsw9hewPh;
	}

	private void NIwsw9hewPh(object sender, SelectionChangedEventArgs e)
	{
		if (DataContext is SecondaryBeamDetailingViewModel secondaryBeamDetailingViewModel2)
		{
			secondaryBeamDetailingViewModel2.DataGridSelectedItems = ((MultiSelector)BeamDataGrid).SelectedItems.Cast<SecondaryAltSecondaryBeamDetailingViewModel>().ToList();
		}
	}


	internal static bool Sbe5tEwlAM70TtUlPydP()
	{
		return epMXJvwlk7Rj1jn9sLT8 == null;
	}
}
