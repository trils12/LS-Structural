using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;

public class MultiMcdDetailingHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private List<McdViewItem> QFeUKJ9ChND;

	[CompilerGenerated]
	private AutoDimRebarMcdViewModel HDkUKD44g2h;

	internal static object uPYZp9wwoieYm06Sa78l;

	public List<McdViewItem> SelectedItems
	{
		[CompilerGenerated]
		get
		{
			return QFeUKJ9ChND;
		}
		[CompilerGenerated]
		set
		{
			QFeUKJ9ChND = value;
		}
	}

	public AutoDimRebarMcdViewModel ConfigViewModel
	{
		[CompilerGenerated]
		get
		{
			return HDkUKD44g2h;
		}
		[CompilerGenerated]
		set
		{
			HDkUKD44g2h = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (SelectedItems == null || SelectedItems.Count == 0 || ConfigViewModel == null)
		{
			return;
		}
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		AutoDimRebarMcdService autoDimRebarMcdService = new AutoDimRebarMcdService();
		int num = 0;
		int num2 = 0;
		Dictionary<string, AutoDimRebarMcdViewModel> dictionary = new Dictionary<string, AutoDimRebarMcdViewModel>();
		dictionary[ConfigViewModel.SelectedConfigName ?? "Default"] = ConfigViewModel;
		using (TransactionGroup transactionGroup = new TransactionGroup(document, "Multi MCD Detailing"))
		{
			transactionGroup.Start();
			foreach (McdViewItem selectedItem in SelectedItems)
			{
				try
				{
					View view = selectedItem.View;
					List<FamilyInstance> list = BeamSupportDetector.oeJUq1BkpOZ(document, view);
					if (list.Count != 0)
					{
						string text = selectedItem.SelectedConfigName;
						if (string.IsNullOrEmpty(text))
						{
							text = ConfigViewModel.SelectedConfigName ?? "Default";
						}
						if (!dictionary.TryGetValue(text, out var value))
						{
							value = new AutoDimRebarMcdViewModel(activeUIDocument, new List<FamilyInstance>());
							value.SelectedConfigName = text;
							value.C9tU1Hhfj99();
							dictionary[text] = value;
						}
						value.SelectedBeams = list;
						value.TargetView = view;
						value.SelectedTabIndex = 0;
						value.IsUseManualGeometry = false;
						value.SuppressSuccessMessage = true;
						value.IsClear2D = ConfigViewModel.IsClear2D;
						value.IsCreateMcnWithTag = ConfigViewModel.IsCreateMcnWithTag;
						if (value.IsClear2D)
						{
							autoDimRebarMcdService.tvbUuCKcZmL(document, view);
						}
						autoDimRebarMcdService.XCpUuUHBy3J(activeUIDocument, value);
						num++;
					}
					else
					{
						num2++;
					}
				}
				catch (Exception)
				{
					num2++;
				}
			}
			transactionGroup.Assimilate();
		}
		TaskDialog.Show("Hoàn tất", $"Đã chạy xong Multi MCD.\nThành công: {num} view\nThất bại/Bỏ qua: {num2} view");
	}

	public string GetName()
	{
		return "Multi MCD Detailing Handler";
	}

	internal static bool m6NGCTwwku15Yxikoa1m()
	{
		return uPYZp9wwoieYm06Sa78l == null;
	}
}
