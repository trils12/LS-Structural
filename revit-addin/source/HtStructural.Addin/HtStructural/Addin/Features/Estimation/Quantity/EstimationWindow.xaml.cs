#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Microsoft.Win32;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class EstimationWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication raYnNVMitVt;

	private readonly UIDocument MZEnNnUsEYJ;

	private readonly Document iuSnNsh35VC;

	private readonly EstimationHandler lQBnNHfNlQT;

	private readonly ExternalEvent WolnNUWBNLx;

	private readonly ObservableCollection<EstimationCategoryNode> zu5nNLQgMTc = new ObservableCollection<EstimationCategoryNode>();

	private readonly ObservableCollection<EstimationRow> RZxnNCDRw56 = new ObservableCollection<EstimationRow>();

	private CollectionViewSource xjrnNiuhPW7;

	private string lJfnNeEneCP;

	private int? Vs6nNlqsbT8;

	private int? n2YnNMbOQik;

	[CompilerGenerated]
	private ICommand Je1nN9I412X;

	[CompilerGenerated]
	private ICommand q4enNx0Y2nS;

	[CompilerGenerated]
	private ICommand gDYnNmM30jZ;

	[CompilerGenerated]
	private ICommand MF6nNjWpACo;

	[CompilerGenerated]
	private ICommand qONnNNJ42ei;

	private bool fyjnNcAFyeT;

	internal static object tsVSjqhKNdofe8iKf8TM;

	public ICommand EditRowCommand
	{
		[CompilerGenerated]
		get
		{
			return Je1nN9I412X;
		}
		[CompilerGenerated]
		private set
		{
			Je1nN9I412X = value;
		}
	}

	public ICommand DeleteRowCommand
	{
		[CompilerGenerated]
		get
		{
			return q4enNx0Y2nS;
		}
		[CompilerGenerated]
		private set
		{
			q4enNx0Y2nS = value;
		}
	}

	public ICommand AddWorkCodeCommand
	{
		[CompilerGenerated]
		get
		{
			return gDYnNmM30jZ;
		}
		[CompilerGenerated]
		private set
		{
			gDYnNmM30jZ = value;
		}
	}

	public ICommand DeleteWorkCodeCommand
	{
		[CompilerGenerated]
		get
		{
			return MF6nNjWpACo;
		}
		[CompilerGenerated]
		private set
		{
			MF6nNjWpACo = value;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return qONnNNJ42ei;
		}
		[CompilerGenerated]
		private set
		{
			qONnNNJ42ei = value;
		}
	}

	public EstimationWindow(UIApplication uiapplication_1, EstimationHandler estimationHandler_1, ExternalEvent externalEvent_1)
	{
		raYnNVMitVt = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		lQBnNHfNlQT = estimationHandler_1 ?? throw new ArgumentNullException("handler");
		WolnNUWBNLx = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		MZEnNnUsEYJ = raYnNVMitVt.ActiveUIDocument ?? throw new InvalidOperationException(Strings.Common_Msg_NoRevitDocOpen);
		iuSnNsh35VC = MZEnNnUsEYJ.Document;
		EditRowCommand = new SimpleCommand(dfhnjaH22YV);
		DeleteRowCommand = new SimpleCommand(LsnnjKVi9pB);
		AddWorkCodeCommand = new SimpleCommand(TYFnjEpdk4u);
		DeleteWorkCodeCommand = new SimpleCommand(twqnj4M1ckU);
		ExportExcelCommand = new SimpleCommand(PdNnjQCX1HI);
		InitializeComponent();
		DataContext = this;
		lJfnNeEneCP = iuSnNsh35VC.Title ?? "DefaultProject";
		EstimationDatabase.yDjsi7QTSel();
		EstimationDatabase.tHqsi1rXP9j(lJfnNeEneCP);
		M8onjXBf7Wk();
		((ItemsControl)categoryTreeView).ItemsSource = zu5nNLQgMTc;
		xjrnNiuhPW7 = new CollectionViewSource
		{
			Source = RZxnNCDRw56
		};
		((ItemsControl)componentsDataGrid).ItemsSource = (IEnumerable)xjrnNiuhPW7.View;
		NHVnjTqKlqO();
		Activated += wXlnjcLZKP6;
	}

	private void wXlnjcLZKP6(object sender, EventArgs e)
	{
		if (Vs6nNlqsbT8.HasValue)
		{
			((DispatcherObject)this).Dispatcher.InvokeAsync((Action)(() =>
			{
				vSmnjP7vIQn(Vs6nNlqsbT8.Value);
			}), (DispatcherPriority)4);
		}
	}

	private void NHVnjTqKlqO()
	{
		try
		{
			zu5nNLQgMTc.Clear();
			List<EstimationCategory> list = EstimationDatabase.mkMsia3UIOe(lJfnNeEneCP);
			foreach (EstimationCategory item in list)
			{
				EstimationCategoryNode estimationCategoryNode = new EstimationCategoryNode
				{
					Id = item.Id,
					Name = item.Name
				};
				foreach (EstimationWorkItem item2 in EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP, item.Id))
				{
					EstimationWorkItemNode estimationWorkItemNode2 = new EstimationWorkItemNode
					{
						Id = item2.Id,
						CategoryId = item.Id,
						Code = string.Empty,
						Name = item2.Name,
						WorkCodeId = item2.WorkCodeId
					};
					List<int?> list2 = (from c in EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, item2.Id)
						select c.WorkCodeId).Distinct().ToList();
					if (item2.WorkCodeId.HasValue && !list2.Contains(item2.WorkCodeId))
					{
						list2.Add(item2.WorkCodeId);
					}
					foreach (int? item3 in list2)
					{
						string code = string.Empty;
						string name = "Khác";
						if (item3.HasValue)
						{
							WorkCode workCode = EstimationDatabase.lPtseVaEfPW(item3.Value);
							if (workCode != null)
							{
								code = workCode.Code;
								name = workCode.Name;
							}
						}
						estimationWorkItemNode2.Children.Add(new WorkCodeNode
						{
							WorkCodeId = item3,
							Code = code,
							Name = name
						});
					}
					estimationCategoryNode.Children.Add(estimationWorkItemNode2);
				}
				zu5nNLQgMTc.Add(estimationCategoryNode);
			}
			statusTextBlock.Text = $"Đã tải {list.Count} hạng mục";
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			statusTextBlock.Text = Strings.Common_Msg_ErrorLoadingData;
		}
	}

	private void iyxnj3j3358(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		RZxnNCDRw56.Clear();
		Vs6nNlqsbT8 = null;
		((UIElement)addComponentButton).IsEnabled = false;
		((UIElement)addRowButton).IsEnabled = false;
		((UIElement)deleteRowButton).IsEnabled = false;
		((UIElement)editCategoryButton).IsEnabled = false;
		((UIElement)deleteCategoryButton).IsEnabled = false;
		((UIElement)editWorkItemButton).IsEnabled = false;
		((UIElement)deleteWorkItemButton).IsEnabled = false;
		if (!(e.NewValue is EstimationCategoryNode))
		{
			if (!(e.NewValue is EstimationWorkItemNode estimationWorkItemNode2))
			{
				if (e.NewValue is WorkCodeNode workCodeNode)
				{
					EstimationWorkItemNode estimationWorkItemNode3 = RvwnjZkfAoB(workCodeNode);
					if (estimationWorkItemNode3 != null)
					{
						Vs6nNlqsbT8 = estimationWorkItemNode3.Id;
						n2YnNMbOQik = workCodeNode.WorkCodeId;
						((UIElement)addComponentButton).IsEnabled = true;
						((UIElement)addRowButton).IsEnabled = true;
						((UIElement)deleteRowButton).IsEnabled = true;
						((UIElement)editWorkItemButton).IsEnabled = false;
						((UIElement)deleteWorkItemButton).IsEnabled = false;
						vSmnjP7vIQn(estimationWorkItemNode3.Id, workCodeNode.WorkCodeId, bool_2: true);
					}
				}
			}
			else
			{
				Vs6nNlqsbT8 = estimationWorkItemNode2.Id;
				n2YnNMbOQik = null;
				((UIElement)addComponentButton).IsEnabled = true;
				((UIElement)addRowButton).IsEnabled = true;
				((UIElement)deleteRowButton).IsEnabled = true;
				((UIElement)editWorkItemButton).IsEnabled = true;
				((UIElement)deleteWorkItemButton).IsEnabled = true;
				vSmnjP7vIQn(estimationWorkItemNode2.Id);
			}
		}
		else
		{
			((UIElement)editCategoryButton).IsEnabled = true;
			((UIElement)deleteCategoryButton).IsEnabled = true;
		}
	}

	private EstimationWorkItemNode RvwnjZkfAoB(WorkCodeNode v5eExUnN0k328QMrtc70_0)
	{
		foreach (EstimationCategoryNode item in zu5nNLQgMTc)
		{
			foreach (EstimationWorkItemNode child in item.Children)
			{
				if (child.Children.Contains(v5eExUnN0k328QMrtc70_0))
				{
					return child;
				}
			}
		}
		return null;
	}

	private void vSmnjP7vIQn(int int_0, int? nullable_2 = null, bool bool_2 = false)
	{
		try
		{
			RZxnNCDRw56.Clear();
			List<EstimationComponent> list = EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, int_0);
			cQ7njFvlamR(list);
			if (bool_2)
			{
				list = list.Where((EstimationComponent c) => c.WorkCodeId == nullable_2).ToList();
			}
			EstimationWorkItem estimationWorkItem2 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem w) => w.Id == int_0);
			if (estimationWorkItem2 == null)
			{
				return;
			}
			List<IGrouping<int?, EstimationComponent>> source = (from c in list
				group c by c.WorkCodeId).OrderBy((IGrouping<int?, EstimationComponent> g) =>
			{
				if (!g.Key.HasValue)
				{
					return "ZZZZ";
				}
				WorkCode workCode2 = EstimationDatabase.lPtseVaEfPW(g.Key.Value);
				object obj;
				if (workCode2 != null)
				{
					obj = workCode2.Code;
					if (obj != null)
					{
						goto IL_002e;
					}
				}
				else
				{
					obj = null;
				}
				obj = "ZZZZ";
				goto IL_002e;
				IL_002e:
				return (string)obj;
			}).ToList();
			List<int?> list2 = source.Select((IGrouping<int?, EstimationComponent> g) => g.Key).ToList();
			if (bool_2 && !list2.Contains(nullable_2))
			{
				list2.Add(nullable_2);
			}
			if (!bool_2 && estimationWorkItem2.WorkCodeId.HasValue && !list2.Contains(estimationWorkItem2.WorkCodeId.Value))
			{
				list2.Add(estimationWorkItem2.WorkCodeId);
			}
			foreach (int? O2FTdpBTDSd in list2)
			{
				IGrouping<int?, EstimationComponent> grouping = source.FirstOrDefault((IGrouping<int?, EstimationComponent> g) => g.Key == O2FTdpBTDSd);
				List<EstimationComponent> list3 = ((grouping == null) ? new List<EstimationComponent>() : grouping.ToList());
				string text = string.Empty;
				string workItemName = string.Empty;
				string text2 = estimationWorkItem2.Unit ?? string.Empty;
				if (O2FTdpBTDSd.HasValue)
				{
					WorkCode workCode = EstimationDatabase.lPtseVaEfPW(O2FTdpBTDSd.Value);
					if (workCode != null)
					{
						text = workCode.Code;
						workItemName = workCode.Name;
						text2 = workCode.Unit ?? text2;
					}
				}
				double volume = list3.Sum((EstimationComponent c) => c.Volume);
				if (!string.IsNullOrEmpty(text))
				{
					int id = ((!list3.Any()) ? (-1) : list3.First().Id);
					RZxnNCDRw56.Add(new EstimationRow
					{
						Id = id,
						WorkCodeId = O2FTdpBTDSd,
						WorkCode = text,
						WorkItemName = workItemName,
						Unit = text2,
						Quantity = list3.Count,
						Dimensions = string.Empty,
						PerPart = 0.0,
						Volume = volume,
						Mark = string.Empty,
						IsHeader = true
					});
				}
				foreach (EstimationComponent item in list3)
				{
					if (!(item.Mark == "DUMMY"))
					{
						double result = 0.0;
						double result2 = 0.0;
						double result3 = 0.0;
						double result4 = 0.0;
						double.TryParse(item.Length, out result);
						double.TryParse(item.Width, out result2);
						double.TryParse(item.Height, out result3);
						double.TryParse(item.Thickness, out result4);
						RZxnNCDRw56.Add(new EstimationRow
						{
							Id = item.Id,
							WorkCodeId = item.WorkCodeId,
							WorkCode = string.Empty,
							WorkItemName = item.Mark,
							Unit = text2,
							Quantity = item.Quantity,
							PerPart = item.PerPart,
							Volume = item.Volume,
							Mark = item.Mark,
							Length = result,
							Width = result2,
							Height = result3,
							Thickness = result4,
							IsHeader = false
						});
					}
				}
			}
			CollectionViewSource collectionViewSource = xjrnNiuhPW7;
			if (collectionViewSource != null)
			{
				collectionViewSource.View.Refresh();
			}
			uqunj1UfN8V();
			Y9injRpMEIU();
			statusTextBlock.Text = $"Đã tải {list.Count} cấu kiện";
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Y9injRpMEIU()
	{
	}

	private void tu1njJMhj6a(object sender, RoutedEventArgs e)
	{
		CategoryEditDialog categoryEditDialog = new CategoryEditDialog();
		if (categoryEditDialog.ShowDialog() == true)
		{
			EstimationCategory cyXFexnPkHKjtKUuoE4v_ = new EstimationCategory
			{
				Name = categoryEditDialog.CategoryName,
				Order = zu5nNLQgMTc.Count
			};
			EstimationDatabase.iBvsiK60n2a(lJfnNeEneCP, cyXFexnPkHKjtKUuoE4v_);
			NHVnjTqKlqO();
		}
	}

	private void M3LnjDachmk(object sender, RoutedEventArgs e)
	{
		if (((TreeView)categoryTreeView).SelectedItem is EstimationCategoryNode estimationCategoryNode)
		{
			CategoryEditDialog categoryEditDialog = new CategoryEditDialog();
			categoryEditDialog.CategoryName = estimationCategoryNode.Name;
			if (categoryEditDialog.ShowDialog() == true)
			{
				EstimationCategory cyXFexnPkHKjtKUuoE4v_ = new EstimationCategory
				{
					Id = estimationCategoryNode.Id,
					Name = categoryEditDialog.CategoryName,
					Order = estimationCategoryNode.Id
				};
				EstimationDatabase.wbqsiEqppLy(lJfnNeEneCP, cyXFexnPkHKjtKUuoE4v_);
				NHVnjTqKlqO();
			}
		}
	}

	private void yIxnjbZ3QBj(object sender, RoutedEventArgs e)
	{
		if (!(((TreeView)categoryTreeView).SelectedItem is EstimationCategoryNode estimationCategoryNode))
		{
			MessageBox.Show(Strings.Common_Msg_SelectCategoryBeforeAdd, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		WorkItemEditDialog workItemEditDialog = new WorkItemEditDialog(estimationCategoryNode.Id);
		if (workItemEditDialog.ShowDialog() == true)
		{
			EstimationWorkItem i8vLWDnR3EfWUxx2XklE_ = new EstimationWorkItem
			{
				CategoryId = estimationCategoryNode.Id,
				WorkCodeId = null,
				Name = workItemEditDialog.WorkItemName,
				Unit = string.Empty
			};
			int int_ = EstimationDatabase.yf9sikB8WmU(lJfnNeEneCP, i8vLWDnR3EfWUxx2XklE_);
			NHVnjTqKlqO();
			njunj86vFhI(int_, estimationCategoryNode.Id);
		}
	}

	private void ojanjvp2VQm(object sender, RoutedEventArgs e)
	{
		object selectedItem = ((TreeView)categoryTreeView).SelectedItem;
		EstimationWorkItemNode bX6Tdz2xOXs = selectedItem as EstimationWorkItemNode;
		if (bX6Tdz2xOXs == null)
		{
			return;
		}
		EstimationWorkItem estimationWorkItem2 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem w) => w.Id == bX6Tdz2xOXs.Id);
		if (estimationWorkItem2 != null)
		{
			WorkItemEditDialog workItemEditDialog = new WorkItemEditDialog(estimationWorkItem2.CategoryId, bool_3: true);
			workItemEditDialog.WorkItemName = estimationWorkItem2.Name;
			if (workItemEditDialog.ShowDialog() == true)
			{
				estimationWorkItem2.Name = workItemEditDialog.WorkItemName;
				EstimationDatabase.ekAsiAdnTFJ(lJfnNeEneCP, estimationWorkItem2);
				NHVnjTqKlqO();
			}
		}
	}

	private void fg6njBUvglu(object sender, RoutedEventArgs e)
	{
		if (!(((TreeView)categoryTreeView).SelectedItem is EstimationCategoryNode estimationCategoryNode))
		{
			return;
		}
		List<EstimationWorkItem> list = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP, estimationCategoryNode.Id);
		if (list.Count > 0)
		{
			if (MessageBox.Show($"Hạng mục '{estimationCategoryNode.Name}' có {list.Count} đầu mục. Xóa hạng mục sẽ xóa tất cả đầu mục và cấu kiện liên quan.\n\nBạn có chắc chắn muốn xóa?", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
		}
		else if (MessageBox.Show("Bạn có chắc chắn muốn xóa hạng mục '" + estimationCategoryNode.Name + "'?", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			EstimationDatabase.gbTsi4L7FdF(lJfnNeEneCP, estimationCategoryNode.Id);
			NHVnjTqKlqO();
			MessageBox.Show(Strings.Common_Msg_DeletedCategory, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void IVPnjG88ErC(object sender, RoutedEventArgs e)
	{
		if (!(((TreeView)categoryTreeView).SelectedItem is EstimationWorkItemNode estimationWorkItemNode2))
		{
			return;
		}
		List<EstimationComponent> list = EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, estimationWorkItemNode2.Id);
		if (list.Count <= 0)
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn xóa đầu mục '" + estimationWorkItemNode2.Name + "'?", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
		}
		else if (MessageBox.Show($"Đầu mục '{estimationWorkItemNode2.Name}' có {list.Count} cấu kiện. Xóa đầu mục sẽ xóa tất cả cấu kiện liên quan.\n\nBạn có chắc chắn muốn xóa?", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			EstimationDatabase.IrksiFtveT6(lJfnNeEneCP, estimationWorkItemNode2.Id);
			NHVnjTqKlqO();
			MessageBox.Show(Strings.Common_Msg_DeletedItem, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void QcWnjhDHWPl(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!Vs6nNlqsbT8.HasValue)
			{
				MessageBox.Show(Strings.Common_Msg_SelectItemBeforeAddElement, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			int? workCodeId = n2YnNMbOQik;
			if (((Selector)componentsDataGrid).SelectedItem is EstimationRow aU5ZnNnmCGd9vqR029K3)
			{
				workCodeId = aU5ZnNnmCGd9vqR029K3.WorkCodeId;
			}
			if (raYnNVMitVt == null)
			{
				MessageBox.Show(Strings.Common_Msg_UIAppNotAvailable, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			ComponentSelectionDialog gl4Bo6nmBeKoqSiZj6k6 = new ComponentSelectionDialog(raYnNVMitVt, Vs6nNlqsbT8.Value);
			WindowOwnerHelper.SetRevitOwner(gl4Bo6nmBeKoqSiZj6k6, raYnNVMitVt);
			if (gl4Bo6nmBeKoqSiZj6k6.ShowDialog() != true)
			{
				return;
			}
			List<ElementId> cioTpHqk47Y = gl4Bo6nmBeKoqSiZj6k6.SelectedElements;
			if (cioTpHqk47Y == null || !cioTpHqk47Y.Any())
			{
				return;
			}
			int Gr4TpL8WxWV;
			int? KxqTpUOErCj;
			int? iObTpijGxms;
			bool mxrTpe2b7U3;
			string vg3TpCTmhye;
			object obj;
			if (lQBnNHfNlQT != null && WolnNUWBNLx != null)
			{
				Gr4TpL8WxWV = Vs6nNlqsbT8.Value;
				KxqTpUOErCj = workCodeId;
				iObTpijGxms = n2YnNMbOQik;
				mxrTpe2b7U3 = ((TreeView)categoryTreeView).SelectedItem is WorkCodeNode;
				vg3TpCTmhye = lJfnNeEneCP;
				if (string.IsNullOrEmpty(vg3TpCTmhye))
				{
					Document document = iuSnNsh35VC;
					if (document == null)
					{
						obj = null;
					}
					else
					{
						obj = document.Title;
						if (obj != null)
						{
							goto IL_0089;
						}
					}
					obj = "DefaultProject";
					goto IL_0089;
				}
				goto IL_008e;
			}
			MessageBox.Show(Strings.Common_Msg_ExternalEventHandlerNotAvailable, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
			IL_0089:
			vg3TpCTmhye = (string)obj;
			goto IL_008e;
			IL_008e:
			lQBnNHfNlQT.rOvcwcfJN5((UIApplication uiApp) =>
			{
				try
				{
					Document document2 = uiApp?.ActiveUIDocument?.Document;
					if (document2 != null)
					{
						Dictionary<string, List<(ElementId, Element)>> dictionary = new Dictionary<string, List<(ElementId, Element)>>();
						foreach (ElementId item2 in cioTpHqk47Y)
						{
							try
							{
								Element element = document2.GetElement(item2);
								if (element != null)
								{
									Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
									string text = ((parameter == null || !parameter.HasValue) ? string.Empty : parameter.AsString());
									string text2 = ElementDimensionHelper.xfqse9vYrgu(element);
									string key = (string.IsNullOrEmpty(text) ? $"ELEMENT_{item2.Value}" : text) + "|" + text2;
									if (!dictionary.ContainsKey(key))
									{
										dictionary[key] = new List<(ElementId, Element)>();
									}
									dictionary[key].Add((item2, element));
								}
							}
							catch (Exception ex2)
							{
								Trace.WriteLine($"[EstimationWindow] Error processing element {item2}: {ex2.Message}");
							}
						}
						Trace.WriteLine($"[EstimationWindow] ExternalEvent: Adding elements to WorkCodeId: {KxqTpUOErCj}");
						foreach (KeyValuePair<string, List<(ElementId, Element)>> item3 in dictionary)
						{
							try
							{
								List<(ElementId, Element)> value = item3.Value;
								Element item = value[0].Item2;
								int count = value.Count;
								string text3 = ElementDimensionHelper.xfqse9vYrgu(item);
								double num = ElementDimensionHelper.w0pseeIBoy9(text3);
								if (num == 0.0)
								{
									num = ElementDimensionHelper.tgcseLGj8pb(item);
								}
								double volume = num * (double)count;
								string key2 = item3.Key;
								int num2 = key2.IndexOf('|');
								string text4 = ((num2 <= 0) ? key2 : key2.Substring(0, num2));
								string text5 = ((!text4.StartsWith("ELEMENT_")) ? text4 : string.Empty);
								EstimationComponent yvym4bnPph1LBtCWNHDy_ = new EstimationComponent
								{
									WorkItemId = Gr4TpL8WxWV,
									WorkCodeId = KxqTpUOErCj,
									ElementId = value[0].Item1,
									Quantity = count,
									Dimensions = text3,
									PerPart = num,
									Volume = volume,
									Mark = text5
								};
								string text6 = vg3TpCTmhye;
								if (string.IsNullOrEmpty(text6))
								{
									text6 = document2.Title ?? "DefaultProject";
									Trace.WriteLine("[EstimationWindow] Using project name from document: " + text6);
								}
								int value2 = EstimationDatabase.TPKsidK2drr(text6, yvym4bnPph1LBtCWNHDy_);
								Trace.WriteLine($"[EstimationWindow] Inserted component with ID: {value2}, Mark: {text5}, Quantity: {count}");
							}
							catch (Exception ex3)
							{
								Trace.WriteLine("[EstimationWindow] Error adding component group " + item3.Key + ": " + ex3.Message);
							}
						}
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
						{
							try
							{
								if (Gr4TpL8WxWV > 0 && !string.IsNullOrEmpty(vg3TpCTmhye))
								{
									vSmnjP7vIQn(Gr4TpL8WxWV, iObTpijGxms, mxrTpe2b7U3);
								}
								else
								{
									Trace.WriteLine($"[EstimationWindow] Cannot refresh UI: capturedWorkItemId={Gr4TpL8WxWV}, capturedProjectName={vg3TpCTmhye}");
								}
							}
							catch (Exception ex7)
							{
								Trace.WriteLine("[EstimationWindow] Error refreshing UI: " + ex7.Message + "\n" + ex7.StackTrace);
								MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex7.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
							}
						}));
					}
					else
					{
						Trace.WriteLine("[EstimationWindow] Document is null in ExternalEvent handler");
					}
				}
				catch (Exception ex4)
				{
					Exception ex5 = ex4;
					Exception ex6 = ex5;
					Trace.WriteLine("[EstimationWindow] Error in ExternalEvent handler: " + ex6.Message + "\n" + ex6.StackTrace);
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex6.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
					}));
				}
			});
			WolnNUWBNLx.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void EGinjwWrRd1(object sender, RoutedEventArgs e)
	{
		NHVnjTqKlqO();
		if (Vs6nNlqsbT8.HasValue)
		{
			vSmnjP7vIQn(Vs6nNlqsbT8.Value);
		}
	}

	private void PdNnjQCX1HI(object object_2)
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Files (*.xlsx)|*.xlsx",
				DefaultExt = ".xlsx",
				FileName = $"{lJfnNeEneCP}_DuToan_{DateTime.Now:yyyyMMdd}.xlsx"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				EstimationExcelExporter.obJslCnmcEL(saveFileDialog.FileName, lJfnNeEneCP);
				MessageBox.Show(Strings.Common_Msg_ExportExcelSuccess, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void g0Enj6Q1bL8(object sender, RoutedEventArgs e)
	{
		MessageBox.Show(Strings.Common_Msg_FeatureComingSoon, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void rd3njrbVclV(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show("Bạn có muốn tạo lại dữ liệu mẫu? Dữ liệu hiện tại sẽ không bị xóa, chỉ thêm các hạng mục và đầu mục mẫu nếu chưa có.", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			M8onjXBf7Wk(bool_2: true);
			NHVnjTqKlqO();
			MessageBox.Show(Strings.Common_Msg_CreatedSampleData, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void M8onjXBf7Wk(bool bool_2 = false)
	{
		try
		{
			List<EstimationCategory> list = EstimationDatabase.mkMsia3UIOe(lJfnNeEneCP);
			Trace.WriteLine($"[EstimationWindow] Found {list.Count} categories in database");
			if ((list.Count == 0) | bool_2)
			{
				Trace.WriteLine("[EstimationWindow] Initializing default data...");
				EstimationCategory estimationCategory = list.FirstOrDefault((EstimationCategory c) => c.Name == "PHẦN THÔ");
				int num;
				if (estimationCategory != null)
				{
					num = estimationCategory.Id;
					Trace.WriteLine($"[EstimationWindow] Category PHẦN THÔ already exists with ID: {num}");
				}
				else
				{
					estimationCategory = new EstimationCategory
					{
						Name = "PHẦN THÔ",
						Order = 0
					};
					num = EstimationDatabase.iBvsiK60n2a(lJfnNeEneCP, estimationCategory);
					Trace.WriteLine($"[EstimationWindow] Created category PHẦN THÔ with ID: {num}");
				}
				List<EstimationWorkItem> source = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP, num);
				var array = new[]
				{
					new
					{
						Name = "Công tác đào đất"
					},
					new
					{
						Name = "Công tác ván khuôn"
					},
					new
					{
						Name = "Công tác cốt thép"
					},
					new
					{
						Name = "Công tác bê tông"
					}
				};
				foreach (var rW6TpxLxk8Y in array)
				{
					if (source.Any((EstimationWorkItem w) => w.Name == rW6TpxLxk8Y.Name))
					{
						Trace.WriteLine("[EstimationWindow] Work item " + rW6TpxLxk8Y.Name + " already exists");
						continue;
					}
					EstimationWorkItem i8vLWDnR3EfWUxx2XklE_ = new EstimationWorkItem
					{
						CategoryId = num,
						WorkCodeId = null,
						Name = rW6TpxLxk8Y.Name,
						Unit = string.Empty
					};
					int value = EstimationDatabase.yf9sikB8WmU(lJfnNeEneCP, i8vLWDnR3EfWUxx2XklE_);
					Trace.WriteLine($"[EstimationWindow] Created work item: {rW6TpxLxk8Y.Name} with ID: {value}");
				}
				EstimationCategory estimationCategory2 = list.FirstOrDefault((EstimationCategory c) => c.Name == "HOÀN THIỆN");
				int num3;
				if (estimationCategory2 != null)
				{
					num3 = estimationCategory2.Id;
					Trace.WriteLine($"[EstimationWindow] Category HOÀN THIỆN already exists with ID: {num3}");
				}
				else
				{
					estimationCategory2 = new EstimationCategory
					{
						Name = "HOÀN THIỆN",
						Order = 1
					};
					num3 = EstimationDatabase.iBvsiK60n2a(lJfnNeEneCP, estimationCategory2);
					Trace.WriteLine($"[EstimationWindow] Created category HOÀN THIỆN with ID: {num3}");
				}
				source = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP, num3);
				array = new[]
				{
					new
					{
						Name = "Công tác chống thấm"
					},
					new
					{
						Name = "Công tác lát nền"
					},
					new
					{
						Name = "Công tác xây tường"
					},
					new
					{
						Name = "Công tác đóng trần"
					},
					new
					{
						Name = "Công tác ốp lát"
					}
				};
				foreach (var tgVTpjslpp2 in array)
				{
					if (source.Any((EstimationWorkItem w) => w.Name == tgVTpjslpp2.Name))
					{
						Trace.WriteLine("[EstimationWindow] Work item " + tgVTpjslpp2.Name + " already exists");
						continue;
					}
					EstimationWorkItem estimationWorkItem_2 = new EstimationWorkItem
					{
						CategoryId = num3,
						WorkCodeId = null,
						Name = tgVTpjslpp2.Name,
						Unit = string.Empty
					};
					int value2 = EstimationDatabase.yf9sikB8WmU(lJfnNeEneCP, estimationWorkItem_2);
					Trace.WriteLine($"[EstimationWindow] Created work item: {tgVTpjslpp2.Name} with ID: {value2}");
				}
				Trace.WriteLine("[EstimationWindow] Default data initialization completed");
			}
			else
			{
				Trace.WriteLine($"[EstimationWindow] Database already has {list.Count} categories, skipping default data initialization");
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[EstimationWindow] Error initializing default data: " + ex.Message + "\n" + ex.StackTrace);
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void VXdnj0JKpFZ(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (!(sender is DataGrid dataGrid))
		{
			return;
		}
		DataGridCell dataGridCell = ocTnj2Jjh81<DataGridCell>(VisualTreeHelper.HitTest((Visual)sender, e.GetPosition((IInputElement)sender)).VisualHit);
		if (!Vs6nNlqsbT8.HasValue)
		{
			return;
		}
		if (dataGridCell != null && dataGridCell.Column != null)
		{
			if (dataGridCell.Column.Header?.ToString() == "Mã công tác")
			{
				e.Handled = true;
				a67njyhcOXi();
			}
			return;
		}
		Point position = e.GetPosition(dataGrid);
		DataGridColumn dataGridColumn = dataGrid.Columns.FirstOrDefault((DataGridColumn c) => c.Header?.ToString() == "Mã công tác");
		if (dataGridColumn == null)
		{
			return;
		}
		double num = 0.0;
		foreach (DataGridColumn column in dataGrid.Columns)
		{
			if (column != dataGridColumn)
			{
				num += column.ActualWidth;
				continue;
			}
			if (position.X >= num && !(position.X > num + dataGridColumn.ActualWidth))
			{
				e.Handled = true;
				a67njyhcOXi();
			}
			break;
		}
	}

	private static T ocTnj2Jjh81<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent != null)
		{
			T val = (T)(object)((parent is T) ? parent : null);
			if (val == null)
			{
				return ocTnj2Jjh81<T>(parent);
			}
			return val;
		}
		return default;
	}

	private void sbMnjIoyT7T()
	{
		if (Vs6nNlqsbT8.HasValue)
		{
			WorkCodeLookupDialog workCodeLookupDialog = new WorkCodeLookupDialog();
			WindowOwnerHelper.SetRevitOwner(workCodeLookupDialog, raYnNVMitVt);
			if (workCodeLookupDialog.ShowDialog() == true && workCodeLookupDialog.SelectedItem != null)
			{
				wLUnjW1iOeZ(Vs6nNlqsbT8.Value, workCodeLookupDialog.SelectedItem);
			}
		}
	}

	private void a67njyhcOXi()
	{
		if (Vs6nNlqsbT8.HasValue)
		{
			WorkCodeLookupDialog workCodeLookupDialog = new WorkCodeLookupDialog();
			WindowOwnerHelper.SetRevitOwner(workCodeLookupDialog, raYnNVMitVt);
			if (workCodeLookupDialog.ShowDialog() == true && workCodeLookupDialog.SelectedItem != null)
			{
				GuhnjSnPg5m(workCodeLookupDialog.SelectedItem);
			}
		}
	}

	private void GuhnjSnPg5m(DinhMucItem dinhMucItem_0)
	{
		try
		{
			if (!Vs6nNlqsbT8.HasValue)
			{
				return;
			}
			int? workCodeId = EstimationDatabase.GKpsenYwlfT(dinhMucItem_0.MaHieu, dinhMucItem_0.TenCongTac, dinhMucItem_0.DonVi);
			EstimationWorkItem estimationWorkItem2 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem estimationWorkItem_0) => estimationWorkItem_0.Id == Vs6nNlqsbT8.Value);
			if (dinhMucItem_0.MaHieu != null)
			{
			}
			if (dinhMucItem_0.TenCongTac != null)
			{
			}
			if (estimationWorkItem2 != null && !estimationWorkItem2.WorkCodeId.HasValue)
			{
				estimationWorkItem2.WorkCodeId = workCodeId;
				estimationWorkItem2.Unit = dinhMucItem_0.DonVi;
				EstimationDatabase.ekAsiAdnTFJ(lJfnNeEneCP, estimationWorkItem2);
			}
			List<EstimationComponent> list = (from c in EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, Vs6nNlqsbT8.Value)
				where !c.WorkCodeId.HasValue || c.WorkCodeId == 0
				select c).ToList();
			if (list.Any())
			{
				foreach (EstimationComponent item in list)
				{
					item.WorkCodeId = workCodeId;
					EstimationDatabase.fLosipxnigM(lJfnNeEneCP, item);
				}
				NHVnjTqKlqO();
			}
			else
			{
				EstimationComponent yvym4bnPph1LBtCWNHDy_ = new EstimationComponent
				{
					WorkItemId = Vs6nNlqsbT8.Value,
					WorkCodeId = workCodeId,
					ElementId = ElementId.InvalidElementId,
					Quantity = 1,
					Dimensions = string.Empty,
					PerPart = 0.0,
					Volume = 0.0,
					Mark = "DUMMY"
				};
				EstimationDatabase.TPKsidK2drr(lJfnNeEneCP, yvym4bnPph1LBtCWNHDy_);
				NHVnjTqKlqO();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void wLUnjW1iOeZ(int int_0, DinhMucItem dinhMucItem_0)
	{
		try
		{
			int? workCodeId = EstimationDatabase.GKpsenYwlfT(dinhMucItem_0.MaHieu, dinhMucItem_0.TenCongTac, dinhMucItem_0.DonVi);
			EstimationWorkItem estimationWorkItem2 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem w) => w.Id == int_0);
			if (estimationWorkItem2 != null)
			{
				string name = estimationWorkItem2.Name;
				estimationWorkItem2.WorkCodeId = workCodeId;
				estimationWorkItem2.Unit = dinhMucItem_0.DonVi;
				estimationWorkItem2.Name = name;
				EstimationDatabase.ekAsiAdnTFJ(lJfnNeEneCP, estimationWorkItem2);
				NHVnjTqKlqO();
				if (Vs6nNlqsbT8.HasValue)
				{
					vSmnjP7vIQn(Vs6nNlqsbT8.Value);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void njunj86vFhI(int int_0, int int_1)
	{
		EstimationCategoryNode estimationCategoryNode = zu5nNLQgMTc.FirstOrDefault((EstimationCategoryNode c) => c.Id == int_1);
		if (estimationCategoryNode == null)
		{
			return;
		}
		EstimationWorkItemNode Y1tTpDD1nN7 = estimationCategoryNode.Children.FirstOrDefault((EstimationWorkItemNode w) => w.Id == int_0);
		if (Y1tTpDD1nN7 != null)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				JZInj53uJTY((ItemsControl)categoryTreeView, Y1tTpDD1nN7);
			}), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private static void JZInj53uJTY(ItemsControl itemsControl_0, object object_2)
	{
		TreeViewItem treeViewItem = THrnjuYsgEU(itemsControl_0, object_2);
		if (treeViewItem != null)
		{
			treeViewItem.IsSelected = true;
			treeViewItem.BringIntoView();
		}
	}

	private static TreeViewItem THrnjuYsgEU(ItemsControl itemsControl_0, object object_2)
	{
		if (itemsControl_0 != null && object_2 != null)
		{
			if (itemsControl_0.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
			{
				foreach (object item in (IEnumerable)itemsControl_0.Items)
				{
					if (itemsControl_0.ItemContainerGenerator.ContainerFromItem(item) is TreeViewItem treeViewItem)
					{
						if (item == object_2)
						{
							return treeViewItem;
						}
						TreeViewItem treeViewItem2 = THrnjuYsgEU(treeViewItem, object_2);
						if (treeViewItem2 != null)
						{
							return treeViewItem2;
						}
					}
				}
				return null;
			}
			itemsControl_0.ItemContainerGenerator.StatusChanged += (object? sender, EventArgs e) =>
			{
				if (itemsControl_0.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
				{
					THrnjuYsgEU(itemsControl_0, object_2);
				}
			};
			return null;
		}
		return null;
	}

	private void uqunj1UfN8V()
	{
		if (RZxnNCDRw56.Count == 0)
		{
			return;
		}
		foreach (IGrouping<int?, EstimationRow> item in (from c in RZxnNCDRw56
			where !string.IsNullOrEmpty(c.WorkCode) && c.WorkCodeId.HasValue
			group c by c.WorkCodeId).ToList())
		{
			EstimationRow aU5ZnNnmCGd9vqR029K3 = item.First();
			int? TmCTpwt2y02 = aU5ZnNnmCGd9vqR029K3.WorkCodeId;
			double volume = RZxnNCDRw56.Where((EstimationRow c) => c.WorkCodeId == TmCTpwt2y02 && !string.IsNullOrEmpty(c.WorkItemName) && !c.IsHeader).ToList().Sum((EstimationRow c) => (double)c.Quantity * c.PerPart);
			aU5ZnNnmCGd9vqR029K3.Volume = volume;
		}
	}

	private void RH2nj7LyKBA(object sender, RoutedEventArgs e)
	{
		if (!Vs6nNlqsbT8.HasValue)
		{
			return;
		}
		try
		{
			EstimationWorkItem estimationWorkItem2 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem estimationWorkItem_0) => estimationWorkItem_0.Id == Vs6nNlqsbT8.Value);
			if (estimationWorkItem2 != null)
			{
				EstimationComponent yvym4bnPph1LBtCWNHDy_ = new EstimationComponent
				{
					WorkItemId = Vs6nNlqsbT8.Value,
					ElementId = ElementId.InvalidElementId,
					Quantity = 1,
					Dimensions = string.Empty,
					PerPart = 0.0,
					Volume = 0.0,
					Mark = string.Empty
				};
				int id = EstimationDatabase.TPKsidK2drr(lJfnNeEneCP, yvym4bnPph1LBtCWNHDy_);
				int index = ((RZxnNCDRw56.Count > 0 && !string.IsNullOrEmpty(RZxnNCDRw56[0].WorkCode)) ? 1 : RZxnNCDRw56.Count);
				EstimationRow aU5ZnNnmCGd9vqR029K3 = new EstimationRow
				{
					Id = id,
					WorkCode = string.Empty,
					WorkItemName = string.Empty,
					Unit = (estimationWorkItem2.Unit ?? string.Empty),
					Quantity = 1,
					Dimensions = string.Empty,
					PerPart = 0.0,
					Volume = 0.0,
					Mark = string.Empty
				};
				RZxnNCDRw56.Insert(index, aU5ZnNnmCGd9vqR029K3);
				uqunj1UfN8V();
				Y9injRpMEIU();
				((Selector)componentsDataGrid).SelectedItem = aU5ZnNnmCGd9vqR029K3;
				((DataGrid)componentsDataGrid).ScrollIntoView((object)aU5ZnNnmCGd9vqR029K3);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void IYjnjOJ7LHn(object sender, RoutedEventArgs e)
	{
		List<EstimationRow> list = ((MultiSelector)componentsDataGrid).SelectedItems.Cast<EstimationRow>().ToList();
		if (list.Count != 0)
		{
			List<EstimationRow> list2 = list.Where((EstimationRow r) => r.IsHeader).ToList();
			List<EstimationRow> list3 = list.Where((EstimationRow r) => !r.IsHeader).ToList();
			bool flag;
			string messageBoxText;
			if (!(flag = list2.Count > 0))
			{
				messageBoxText = ((list3.Count != 1) ? $"Bạn có chắc chắn muốn xóa {list3.Count} dòng cấu kiện được chọn không?" : "Bạn có chắc chắn muốn xóa dòng cấu kiện này không?");
			}
			else
			{
				List<string> values = list2.Select((EstimationRow h) => h.WorkCode).Take(5).ToList();
				string value = string.Join(", ", values) + ((list2.Count <= 5) ? "" : "...");
				messageBoxText = $"Bạn đang chọn xóa {list2.Count} mã công tác ({value}).\nThao tác này sẽ xóa TẤT CẢ cấu kiện thuộc các mã công tác này.\n\nBạn có chắc chắn muốn xóa không?";
			}
			if (MessageBox.Show(messageBoxText, Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				List<EstimationRow> list4 = new List<EstimationRow>();
				if (flag)
				{
					foreach (EstimationRow Ok8Tp6IOxpW in list2)
					{
						if (Ok8Tp6IOxpW.WorkCodeId.HasValue)
						{
							List<EstimationRow> collection = RZxnNCDRw56.Where((EstimationRow c) => c.WorkCodeId == Ok8Tp6IOxpW.WorkCodeId.Value && !c.IsHeader).ToList();
							list4.AddRange(collection);
							list4.Add(Ok8Tp6IOxpW);
						}
					}
				}
				foreach (EstimationRow item in list3)
				{
					if (!list4.Contains(item))
					{
						list4.Add(item);
					}
				}
				int num = 0;
				foreach (EstimationRow row in list4)
				{
					try
					{
						if (row.IsHeader || row.Id <= 0)
						{
							if (!row.IsHeader || !row.WorkCodeId.HasValue || !Vs6nNlqsbT8.HasValue)
							{
								continue;
							}
							foreach (EstimationComponent item2 in (from c in EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, Vs6nNlqsbT8.Value)
								where c.WorkCodeId == row.WorkCodeId.Value && c.Mark == "DUMMY"
								select c).ToList())
							{
								EstimationDatabase.HRKsitd4YQR(lJfnNeEneCP, item2.Id);
							}
							EstimationWorkItem estimationWorkItem2 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem estimationWorkItem_0) => estimationWorkItem_0.Id == Vs6nNlqsbT8.Value);
							if (estimationWorkItem2 != null && estimationWorkItem2.WorkCodeId == row.WorkCodeId.Value)
							{
								estimationWorkItem2.WorkCodeId = null;
								EstimationDatabase.ekAsiAdnTFJ(lJfnNeEneCP, estimationWorkItem2);
							}
							continue;
						}
						EstimationDatabase.HRKsitd4YQR(lJfnNeEneCP, row.Id);
						num++;
					}
					catch (Exception ex)
					{
						Trace.WriteLine($"[EstimationWindow] Error deleting component {row.Id}: {ex.Message}");
					}
				}
				if (flag)
				{
					statusTextBlock.Text = $"Đã xóa {list2.Count} nhóm công tác và {num} cấu kiện.";
					NHVnjTqKlqO();
					return;
				}
				foreach (EstimationRow item3 in list4)
				{
					RZxnNCDRw56.Remove(item3);
				}
				uqunj1UfN8V();
				Y9injRpMEIU();
				statusTextBlock.Text = $"Đã xóa {num} cấu kiện.";
				return;
			}
			catch (Exception ex2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show(Strings.Common_Msg_SelectRowToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void aYYnjqpLTog(object sender, RoutedEventArgs e)
	{
		foreach (EstimationCategoryNode item in zu5nNLQgMTc)
		{
			item.IsExpanded = true;
			foreach (EstimationWorkItemNode child in item.Children)
			{
				child.IsExpanded = true;
			}
		}
	}

	private void x1OnjgKaX4I(object sender, RoutedEventArgs e)
	{
		foreach (EstimationCategoryNode item in zu5nNLQgMTc)
		{
			item.IsExpanded = false;
			foreach (EstimationWorkItemNode child in item.Children)
			{
				child.IsExpanded = false;
			}
		}
	}

	private void dfhnjaH22YV(object object_2)
	{
		if (object_2 is EstimationRow aU5ZnNnmCGd9vqR029K3)
		{
			if (!aU5ZnNnmCGd9vqR029K3.IsHeader)
			{
				((Selector)componentsDataGrid).SelectedItem = aU5ZnNnmCGd9vqR029K3;
				((DataGrid)componentsDataGrid).CurrentCell = new DataGridCellInfo(aU5ZnNnmCGd9vqR029K3, ((DataGrid)componentsDataGrid).Columns[3]);
				((DataGrid)componentsDataGrid).BeginEdit();
			}
			else
			{
				p73njonMh10(aU5ZnNnmCGd9vqR029K3);
			}
		}
	}

	private void LsnnjKVi9pB(object object_2)
	{
		if (object_2 is EstimationRow selectedItem)
		{
			((Selector)componentsDataGrid).SelectedItem = selectedItem;
			IYjnjOJ7LHn(null, null);
		}
	}

	private void TYFnjEpdk4u(object object_2)
	{
		a67njyhcOXi();
	}

	private void twqnj4M1ckU(object object_2)
	{
		EstimationRow row = object_2 as EstimationRow;
		if (row == null || !row.WorkCodeId.HasValue)
		{
			return;
		}
		EstimationRow aU5ZnNnmCGd9vqR029K3 = RZxnNCDRw56.FirstOrDefault((EstimationRow c) => c.IsHeader && c.WorkCodeId == row.WorkCodeId.Value);
		if (aU5ZnNnmCGd9vqR029K3 == null)
		{
			if (row.IsHeader)
			{
				((Selector)componentsDataGrid).SelectedItem = row;
				IYjnjOJ7LHn(null, null);
			}
		}
		else
		{
			((Selector)componentsDataGrid).SelectedItem = aU5ZnNnmCGd9vqR029K3;
			IYjnjOJ7LHn(null, null);
		}
	}

	private void p73njonMh10(EstimationRow estimationRow_0)
	{
		try
		{
			WorkCodeLookupDialog workCodeLookupDialog = new WorkCodeLookupDialog();
			WindowOwnerHelper.SetRevitOwner(workCodeLookupDialog, raYnNVMitVt);
			if (workCodeLookupDialog.ShowDialog() != true)
			{
				return;
			}
			DinhMucItem selectedItem = workCodeLookupDialog.SelectedItem;
			if (selectedItem == null)
			{
				return;
			}
			int? workCodeId = EstimationDatabase.GKpsenYwlfT(selectedItem.MaHieu, selectedItem.TenCongTac, selectedItem.DonVi);
			int mQETpfwavpI = estimationRow_0.WorkCodeId.Value;
			foreach (EstimationComponent item in (from c in EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, Vs6nNlqsbT8.Value)
				where c.WorkCodeId == mQETpfwavpI
				select c).ToList())
			{
				item.WorkCodeId = workCodeId;
				EstimationDatabase.fLosipxnigM(lJfnNeEneCP, item);
			}
			estimationRow_0.WorkCodeId = workCodeId;
			estimationRow_0.WorkCode = selectedItem.MaHieu;
			estimationRow_0.WorkItemName = selectedItem.TenCongTac;
			estimationRow_0.Unit = selectedItem.DonVi ?? string.Empty;
			foreach (EstimationRow item2 in RZxnNCDRw56.Where((EstimationRow c) => c.WorkCodeId == mQETpfwavpI).ToList())
			{
				item2.WorkCodeId = workCodeId;
				item2.WorkCode = selectedItem.MaHieu;
				string.IsNullOrEmpty(item2.WorkItemName);
				item2.Unit = selectedItem.DonVi ?? string.Empty;
			}
			CollectionViewSource collectionViewSource = xjrnNiuhPW7;
			if (collectionViewSource != null)
			{
				collectionViewSource.View.Refresh();
			}
			uqunj1UfN8V();
			Y9injRpMEIU();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ivTnjkJpqnc(object sender, DataGridCellEditEndingEventArgs e)
	{
		object item = e.Row.Item;
		EstimationRow row = item as EstimationRow;
		if (row == null || row.Id <= 0)
		{
			return;
		}
		try
		{
			if (!Vs6nNlqsbT8.HasValue || string.IsNullOrEmpty(lJfnNeEneCP))
			{
				return;
			}
			EstimationComponent estimationComponent = EstimationDatabase.mI0siYuSifw(lJfnNeEneCP, Vs6nNlqsbT8.Value).FirstOrDefault((EstimationComponent c) => c.Id == row.Id);
			if (estimationComponent != null)
			{
				estimationComponent.Quantity = row.Quantity;
				estimationComponent.Dimensions = row.Dimensions ?? string.Empty;
				if (!string.IsNullOrEmpty(estimationComponent.Dimensions))
				{
					estimationComponent.PerPart = ElementDimensionHelper.K9BselFAnuh(estimationComponent.Dimensions, row.Unit);
					double num = uRmnjYW1aqN(row.Unit);
					estimationComponent.Volume = ElementDimensionHelper.tqVseMRIxdG(estimationComponent.PerPart, estimationComponent.Quantity) / num;
					row.PerPart = estimationComponent.PerPart;
				}
				double num2 = uRmnjYW1aqN(row.Unit);
				row.Volume = (double)row.Quantity * row.PerPart / num2;
				estimationComponent.Volume = row.Volume;
				uqunj1UfN8V();
				Y9injRpMEIU();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void rkTnjA7E6Rn(object sender, DataGridRowEditEndingEventArgs e)
	{
	}

	private void cQ7njFvlamR(List<EstimationComponent> list_0)
	{
		if (iuSnNsh35VC == null || list_0 == null || !list_0.Any())
		{
			return;
		}
		foreach (EstimationComponent CmPTpSAFQng in list_0)
		{
			try
			{
				Element element = iuSnNsh35VC.GetElement(CmPTpSAFQng.ElementId);
				if (element == null)
				{
					continue;
				}
				bool flag = false;
				Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				string text = ((parameter != null && parameter.HasValue) ? parameter.AsString() : string.Empty);
				if (text == null)
				{
					text = string.Empty;
				}
				string text2 = ElementDimensionHelper.xfqse9vYrgu(element);
				_ = CmPTpSAFQng.PerPart;
				if (text2 != CmPTpSAFQng.Dimensions && ElementDimensionHelper.w0pseeIBoy9(text2) == 0.0)
				{
					ElementDimensionHelper.tgcseLGj8pb(element);
				}
				if (CmPTpSAFQng.Mark != text)
				{
					CmPTpSAFQng.Mark = text;
					flag = true;
				}
				if (CmPTpSAFQng.Dimensions != text2)
				{
					CmPTpSAFQng.Dimensions = text2;
					string text3 = string.Empty;
					if (CmPTpSAFQng.WorkCodeId.HasValue)
					{
						text3 = EstimationDatabase.lPtseVaEfPW(CmPTpSAFQng.WorkCodeId.Value)?.Unit;
					}
					if (string.IsNullOrEmpty(text3))
					{
						text3 = EstimationDatabase.QvZsiouqGfm(lJfnNeEneCP).FirstOrDefault((EstimationWorkItem w) => w.Id == CmPTpSAFQng.WorkItemId)?.Unit;
					}
					CmPTpSAFQng.PerPart = ElementDimensionHelper.K9BselFAnuh(text2, text3);
					double num = uRmnjYW1aqN(text3);
					CmPTpSAFQng.Volume = CmPTpSAFQng.PerPart * (double)CmPTpSAFQng.Quantity / num;
					flag = true;
				}
				if (flag)
				{
					EstimationDatabase.fLosipxnigM(lJfnNeEneCP, CmPTpSAFQng);
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine($"[Sync] Error syncing component {CmPTpSAFQng.Id}: {ex.Message}");
			}
		}
	}

	private double uRmnjYW1aqN(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return 1.0;
		}
		Match match = Regex.Match(string_1.Trim(), "^(\\d+)(\\D.*)?$");
		if (!match.Success || !double.TryParse(match.Groups[1].Value, out var result))
		{
			return 1.0;
		}
		if (result <= 0.0)
		{
			return 1.0;
		}
		return result;
	}


	[CompilerGenerated]
	private void SUKnjdoIrwr()
	{
		vSmnjP7vIQn(Vs6nNlqsbT8.Value);
	}

	[CompilerGenerated]
	private bool klonjppHD18(EstimationWorkItem estimationWorkItem_0)
	{
		return estimationWorkItem_0.Id == Vs6nNlqsbT8.Value;
	}

	[CompilerGenerated]
	private bool hYUnjthqjdA(EstimationWorkItem estimationWorkItem_0)
	{
		return estimationWorkItem_0.Id == Vs6nNlqsbT8.Value;
	}

	[CompilerGenerated]
	private bool yp9njzR25rP(EstimationWorkItem estimationWorkItem_0)
	{
		return estimationWorkItem_0.Id == Vs6nNlqsbT8.Value;
	}

	internal static bool DjPabvhKcoY8TJ64T9TN()
	{
		return tsVSjqhKNdofe8iKf8TM == null;
	}
}
