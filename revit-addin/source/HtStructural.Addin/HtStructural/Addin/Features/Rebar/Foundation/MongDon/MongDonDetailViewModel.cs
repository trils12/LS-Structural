using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Services;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

using Parameter = Autodesk.Revit.DB.Parameter;

public class MongDonDetailViewModel : MongDonObservableObject
{
	private ExternalCommandData cQ6CaomUFeE;

	private Document G5kCakx5fEs;

	[CompilerGenerated]
	private MongDonModel OJ1CaAb5CNv;

	[CompilerGenerated]
	private List<string> U0GCaF13RUh = new List<string>
	{
		"D6", "D8", "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25",
		"D28", "D32"
	};

	[CompilerGenerated]
	private ICommand HaMCaYA8X23;

	[CompilerGenerated]
	private ICommand bNBCadcqMys;

	[CompilerGenerated]
	private ICommand qaYCapV28T8;

	[CompilerGenerated]
	private ICommand kjgCatHtwkd;

	[CompilerGenerated]
	private ICommand kJBCazCyZIx;

	[CompilerGenerated]
	private ICommand zTsCKVnx0gV;

	[CompilerGenerated]
	private ICommand s9ZCKn90mtU;

	[CompilerGenerated]
	private Action HWLCKsgaxgS;

	[CompilerGenerated]
	private Action DvWCKH2Nj2L;

	[CompilerGenerated]
	private ObservableCollection<string> nYxCKUJlErI = new ObservableCollection<string>();

	private bool Is1CKLXifQL;

	private string lBgCKCKlHOw;

	private string fYhCKi75Yr0;

	internal static object ohaT8JwdO2xs4jCwSuaE;

	public MongDonModel Model
	{
		[CompilerGenerated]
		get
		{
			return OJ1CaAb5CNv;
		}
		[CompilerGenerated]
		set
		{
			OJ1CaAb5CNv = value;
		}
	}

	public List<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return U0GCaF13RUh;
		}
		[CompilerGenerated]
		set
		{
			U0GCaF13RUh = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return HaMCaYA8X23;
		}
		[CompilerGenerated]
		set
		{
			HaMCaYA8X23 = value;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return bNBCadcqMys;
		}
		[CompilerGenerated]
		set
		{
			bNBCadcqMys = value;
		}
	}

	public ICommand SwapLayersCommand
	{
		[CompilerGenerated]
		get
		{
			return qaYCapV28T8;
		}
		[CompilerGenerated]
		set
		{
			qaYCapV28T8 = value;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return kjgCatHtwkd;
		}
		[CompilerGenerated]
		set
		{
			kjgCatHtwkd = value;
		}
	}

	public ICommand LoadConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return kJBCazCyZIx;
		}
		[CompilerGenerated]
		set
		{
			kJBCazCyZIx = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return zTsCKVnx0gV;
		}
		[CompilerGenerated]
		set
		{
			zTsCKVnx0gV = value;
		}
	}

	public ICommand OpenQuickLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return s9ZCKn90mtU;
		}
		[CompilerGenerated]
		set
		{
			s9ZCKn90mtU = value;
		}
	}

	public Document Doc => G5kCakx5fEs;

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return nYxCKUJlErI;
		}
		[CompilerGenerated]
		set
		{
			nYxCKUJlErI = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return lBgCKCKlHOw;
		}
		set
		{
			if (!(lBgCKCKlHOw != value))
			{
				return;
			}
			lBgCKCKlHOw = value;
			CPmCanLAX3m("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!Is1CKLXifQL && File.Exists(HRLCaWq0nMj(value)))
				{
					GlcCa7JjDav(null);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return fYhCKi75Yr0;
		}
		set
		{
			bool flag = fYhCKi75Yr0 != value;
			if (flag)
			{
				fYhCKi75Yr0 = value;
				CPmCanLAX3m("SelectedConfigName");
			}
			if (!SavedConfigs.Contains(value))
			{
				if (lBgCKCKlHOw != null)
				{
					SelectedConfigItem = null;
				}
			}
			else if (lBgCKCKlHOw != value)
			{
				SelectedConfigItem = value;
			}
			if (flag && !Is1CKLXifQL && !string.IsNullOrEmpty(value) && File.Exists(HRLCaWq0nMj(value)) && !SavedConfigs.Contains(value))
			{
				GlcCa7JjDav(null);
			}
		}
	}

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			Action action = HWLCKsgaxgS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref HWLCKsgaxgS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = HWLCKsgaxgS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref HWLCKsgaxgS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action RequestRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = DvWCKH2Nj2L;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DvWCKH2Nj2L, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = DvWCKH2Nj2L;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DvWCKH2Nj2L, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public MongDonDetailViewModel(ExternalCommandData externalCommandData_1)
	{
		cQ6CaomUFeE = externalCommandData_1;
		G5kCakx5fEs = externalCommandData_1.Application.ActiveUIDocument.Document;
		Model = new MongDonModel();
		ApplyCommand = new MongDonRelayCommand(kHLCaOkhtAM);
		CancelCommand = new MongDonRelayCommand(LnLCaqwZZMp);
		SwapLayersCommand = new MongDonRelayCommand(DLbCauaSvqo);
		SaveConfigCommand = new MongDonRelayCommand(zwoCa1YMabZ);
		LoadConfigCommand = new MongDonRelayCommand(GlcCa7JjDav);
		DeleteConfigCommand = new MongDonRelayCommand(x0fCa5AWaHL);
		OpenQuickLayoutCommand = new MongDonRelayCommand(zvfCagkGLgf);
		bwvCa8p1iYN();
		if (File.Exists(HRLCaWq0nMj(SelectedConfigName)))
		{
			GlcCa7JjDav(null);
		}
	}

	private string lsTCaSi1Zr9()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "MongDonConfigs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private string HRLCaWq0nMj(string string_2)
	{
		if (string.IsNullOrEmpty(string_2))
		{
			string_2 = "Default";
		}
		return Path.Combine(lsTCaSi1Zr9(), string_2 + ".json");
	}

	private void bwvCa8p1iYN()
	{
		Is1CKLXifQL = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = lsTCaSi1Zr9();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				foreach (string path2 in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path2));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (!string.IsNullOrEmpty(selectedConfigName) && SavedConfigs.Contains(selectedConfigName))
			{
				SelectedConfigName = selectedConfigName;
			}
			else if (string.IsNullOrEmpty(SelectedConfigName))
			{
				SelectedConfigName = "Default";
			}
		}
		finally
		{
			Is1CKLXifQL = false;
		}
	}

	private void x0fCa5AWaHL(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			MessageBox.Show("Không thể xóa cấu hình Default.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		string path = HRLCaWq0nMj(SelectedConfigName);
		if (File.Exists(path) && MessageBox.Show("Bạn có chắc muốn xóa cấu hình '" + SelectedConfigName + "'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			File.Delete(path);
			bwvCa8p1iYN();
			SelectedConfigName = "Default";
		}
	}

	private void DLbCauaSvqo(object object_2)
	{
		if (Model != null && Model.SelectedFoundation != null)
		{
			Model.SelectedFoundation.IsLayerSwapped = !Model.SelectedFoundation.IsLayerSwapped;
			DvWCKH2Nj2L?.Invoke();
		}
	}

	private void zwoCa1YMabZ(object object_2)
	{
		if (Model == null || Model.SelectedFoundation == null)
		{
			return;
		}
		try
		{
			MongDonConfigDto value = new MongDonConfigDto
			{
				BottomX = Model.SelectedFoundation.BottomX,
				BottomY = Model.SelectedFoundation.BottomY,
				Cover = Model.SelectedFoundation.Cover,
				IsLayerSwapped = Model.SelectedFoundation.IsLayerSwapped
			};
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				SelectedConfigName = "Default";
			}
			string path = HRLCaWq0nMj(SelectedConfigName);
			string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				bwvCa8p1iYN();
			}
			if (object_2 != null)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void GlcCa7JjDav(object object_2)
	{
		if (Model == null || Model.SelectedFoundation == null)
		{
			return;
		}
		try
		{
			string path = HRLCaWq0nMj(SelectedConfigName);
			if (!File.Exists(path))
			{
				return;
			}
			MongDonConfigDto mongDonConfigDto = JsonConvert.DeserializeObject<MongDonConfigDto>(File.ReadAllText(path, Encoding.UTF8));
			if (mongDonConfigDto == null)
			{
				return;
			}
			foreach (MongDonFoundationItem foundation in Model.Foundations)
			{
				foundation.BottomX.Diameter = mongDonConfigDto.BottomX.Diameter;
				foundation.BottomX.Spacing = mongDonConfigDto.BottomX.Spacing;
				foundation.BottomX.HasLeftHook = mongDonConfigDto.BottomX.HasLeftHook;
				foundation.BottomX.HasRightHook = mongDonConfigDto.BottomX.HasRightHook;
				foundation.BottomX.LeftHookLength = mongDonConfigDto.BottomX.LeftHookLength;
				foundation.BottomX.RightHookLength = mongDonConfigDto.BottomX.RightHookLength;
				foundation.BottomY.Diameter = mongDonConfigDto.BottomY.Diameter;
				foundation.BottomY.Spacing = mongDonConfigDto.BottomY.Spacing;
				foundation.BottomY.HasLeftHook = mongDonConfigDto.BottomY.HasLeftHook;
				foundation.BottomY.HasRightHook = mongDonConfigDto.BottomY.HasRightHook;
				foundation.BottomY.LeftHookLength = mongDonConfigDto.BottomY.LeftHookLength;
				foundation.BottomY.RightHookLength = mongDonConfigDto.BottomY.RightHookLength;
				foundation.Cover = mongDonConfigDto.Cover;
				foundation.IsLayerSwapped = mongDonConfigDto.IsLayerSwapped;
			}
			DvWCKH2Nj2L?.Invoke();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void kHLCaOkhtAM(object object_2)
	{
		try
		{
			using (TransactionGroup transactionGroup = new TransactionGroup(G5kCakx5fEs, "Batch Create Mong Don Rebar"))
			{
				transactionGroup.Start();
				foreach (MongDonFoundationItem foundation in Model.Foundations)
				{
					ElementId id = new ElementId(foundation.IdValue);
					Element element = G5kCakx5fEs.GetElement(id);
					if (element != null)
					{
						using Transaction transaction = new Transaction(G5kCakx5fEs, "Create Mong Don Rebar - " + foundation.Name);
						transaction.Start();
						new MongDonRebarGenerator(G5kCakx5fEs, element, Model, foundation).MJnCEndrcG5();
						transaction.Commit();
					}
				}
				transactionGroup.Commit();
			}
			MessageBox.Show("Vẽ thép Móng Đơn thành công!", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			HWLCKsgaxgS?.Invoke();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void LnLCaqwZZMp(object object_2)
	{
		HWLCKsgaxgS?.Invoke();
	}

	private void zvfCagkGLgf(object object_2)
	{
		FoundationDetailingSettings foundationDetailingSettings = FoundationDetailingConfigStorage.hXXsLkBcOWP();
		MongDonQuickLayoutViewModel mongDonQuickLayoutViewModel = new MongDonQuickLayoutViewModel(new ObservableCollection<string>(BarDiameters))
		{
			ApplyBottomX = foundationDetailingSettings.MD_ApplyBottomX,
			BottomXDiameter = foundationDetailingSettings.MD_BottomXDiameter,
			BottomXSpacing = foundationDetailingSettings.MD_BottomXSpacing,
			BottomXHasLeftHook = foundationDetailingSettings.MD_BottomXHasLeftHook,
			BottomXLeftHookLength = foundationDetailingSettings.MD_BottomXLeftHookLength,
			BottomXHasRightHook = foundationDetailingSettings.MD_BottomXHasRightHook,
			BottomXRightHookLength = foundationDetailingSettings.MD_BottomXRightHookLength,
			ApplyBottomY = foundationDetailingSettings.MD_ApplyBottomY,
			BottomYDiameter = foundationDetailingSettings.MD_BottomYDiameter,
			BottomYSpacing = foundationDetailingSettings.MD_BottomYSpacing,
			BottomYHasLeftHook = foundationDetailingSettings.MD_BottomYHasLeftHook,
			BottomYLeftHookLength = foundationDetailingSettings.MD_BottomYLeftHookLength,
			BottomYHasRightHook = foundationDetailingSettings.MD_BottomYHasRightHook,
			BottomYRightHookLength = foundationDetailingSettings.MD_BottomYRightHookLength,
			ApplyCover = foundationDetailingSettings.MD_ApplyCover,
			Cover = foundationDetailingSettings.MD_Cover,
			ApplyLayerSwap = foundationDetailingSettings.MD_ApplyLayerSwap,
			IsLayerSwapped = foundationDetailingSettings.MD_IsLayerSwapped
		};
		foreach (MongDonFoundationItem foundation in Model.Foundations)
		{
			mongDonQuickLayoutViewModel.Foundations.Add(new MongDonSelectableFoundation
			{
				Item = foundation,
				IsSelected = true
			});
		}
		MongDonQuickLayoutWindow mongDonQuickLayoutWindow2 = new MongDonQuickLayoutWindow();
		mongDonQuickLayoutWindow2.DataContext = mongDonQuickLayoutViewModel;
		mongDonQuickLayoutWindow2.ShowDialog();
		if (!mongDonQuickLayoutViewModel.IsConfirmed)
		{
			return;
		}
		foundationDetailingSettings.MD_ApplyBottomX = mongDonQuickLayoutViewModel.ApplyBottomX;
		foundationDetailingSettings.MD_BottomXDiameter = mongDonQuickLayoutViewModel.BottomXDiameter;
		foundationDetailingSettings.MD_BottomXSpacing = mongDonQuickLayoutViewModel.BottomXSpacing;
		foundationDetailingSettings.MD_BottomXHasLeftHook = mongDonQuickLayoutViewModel.BottomXHasLeftHook;
		foundationDetailingSettings.MD_BottomXLeftHookLength = mongDonQuickLayoutViewModel.BottomXLeftHookLength;
		foundationDetailingSettings.MD_BottomXHasRightHook = mongDonQuickLayoutViewModel.BottomXHasRightHook;
		foundationDetailingSettings.MD_BottomXRightHookLength = mongDonQuickLayoutViewModel.BottomXRightHookLength;
		foundationDetailingSettings.MD_ApplyBottomY = mongDonQuickLayoutViewModel.ApplyBottomY;
		foundationDetailingSettings.MD_BottomYDiameter = mongDonQuickLayoutViewModel.BottomYDiameter;
		foundationDetailingSettings.MD_BottomYSpacing = mongDonQuickLayoutViewModel.BottomYSpacing;
		foundationDetailingSettings.MD_BottomYHasLeftHook = mongDonQuickLayoutViewModel.BottomYHasLeftHook;
		foundationDetailingSettings.MD_BottomYLeftHookLength = mongDonQuickLayoutViewModel.BottomYLeftHookLength;
		foundationDetailingSettings.MD_BottomYHasRightHook = mongDonQuickLayoutViewModel.BottomYHasRightHook;
		foundationDetailingSettings.MD_BottomYRightHookLength = mongDonQuickLayoutViewModel.BottomYRightHookLength;
		foundationDetailingSettings.MD_ApplyCover = mongDonQuickLayoutViewModel.ApplyCover;
		foundationDetailingSettings.MD_Cover = mongDonQuickLayoutViewModel.Cover;
		foundationDetailingSettings.MD_ApplyLayerSwap = mongDonQuickLayoutViewModel.ApplyLayerSwap;
		foundationDetailingSettings.MD_IsLayerSwapped = mongDonQuickLayoutViewModel.IsLayerSwapped;
		FoundationDetailingConfigStorage.DjBsLoVrcYp(foundationDetailingSettings);
		foreach (MongDonSelectableFoundation foundation2 in mongDonQuickLayoutViewModel.Foundations)
		{
			if (foundation2.IsSelected && foundation2.Item != null)
			{
				MongDonFoundationItem item = foundation2.Item;
				if (mongDonQuickLayoutViewModel.ApplyBottomX)
				{
					item.BottomX.Diameter = mongDonQuickLayoutViewModel.BottomXDiameter;
					item.BottomX.Spacing = mongDonQuickLayoutViewModel.BottomXSpacing;
					item.BottomX.HasLeftHook = mongDonQuickLayoutViewModel.BottomXHasLeftHook;
					item.BottomX.LeftHookLength = mongDonQuickLayoutViewModel.BottomXLeftHookLength;
					item.BottomX.HasRightHook = mongDonQuickLayoutViewModel.BottomXHasRightHook;
					item.BottomX.RightHookLength = mongDonQuickLayoutViewModel.BottomXRightHookLength;
				}
				if (mongDonQuickLayoutViewModel.ApplyBottomY)
				{
					item.BottomY.Diameter = mongDonQuickLayoutViewModel.BottomYDiameter;
					item.BottomY.Spacing = mongDonQuickLayoutViewModel.BottomYSpacing;
					item.BottomY.HasLeftHook = mongDonQuickLayoutViewModel.BottomYHasLeftHook;
					item.BottomY.LeftHookLength = mongDonQuickLayoutViewModel.BottomYLeftHookLength;
					item.BottomY.HasRightHook = mongDonQuickLayoutViewModel.BottomYHasRightHook;
					item.BottomY.RightHookLength = mongDonQuickLayoutViewModel.BottomYRightHookLength;
				}
				if (mongDonQuickLayoutViewModel.ApplyCover)
				{
					item.Cover = mongDonQuickLayoutViewModel.Cover;
				}
				if (mongDonQuickLayoutViewModel.ApplyLayerSwap)
				{
					item.IsLayerSwapped = mongDonQuickLayoutViewModel.IsLayerSwapped;
				}
			}
		}
		DvWCKH2Nj2L?.Invoke();
	}

	public void AMHCaacRw2h(IList<Element> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		Model.SelectedCount = ilist_0.Count;
		Model.ElementName = ((ilist_0.Count <= 1) ? ilist_0[0].Name : $"[Đã chọn {ilist_0.Count} cấu kiện]");
		Model.Foundations.Clear();
		using (IEnumerator<Element> enumerator = ilist_0.GetEnumerator())
		{
			MongDonFoundationItem mongDonFoundationItem2;
			object obj;
			Element current;
			for (; enumerator.MoveNext(); mongDonFoundationItem2.Mark = (string)obj, XiACaKLVrvN(current, mongDonFoundationItem2), Model.Foundations.Add(mongDonFoundationItem2))
			{
				current = enumerator.Current;
				mongDonFoundationItem2 = new MongDonFoundationItem();
				mongDonFoundationItem2.IdValue = current.Id.Value;
				mongDonFoundationItem2.Name = current.Name;
				Parameter parameter = current.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = current.Name;
			}
		}
		if (Model.Foundations.Count > 0)
		{
			MongDonFoundationItem mongDonFoundationItem3 = Model.Foundations[0];
			Model.Width = mongDonFoundationItem3.Width;
			Model.Length = mongDonFoundationItem3.Length;
			Model.Height = mongDonFoundationItem3.Height;
			Model.H1 = mongDonFoundationItem3.H1;
			Model.H2 = mongDonFoundationItem3.H2;
			Model.H3 = mongDonFoundationItem3.H3;
		}
	}

	private void XiACaKLVrvN(Element element_0, MongDonFoundationItem mongDonFoundationItem_0)
	{
		LocationPoint locationPoint = element_0.Location as LocationPoint;
		if (locationPoint != null)
		{
			mongDonFoundationItem_0.Rotation = locationPoint.Rotation;
		}
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement_ = element_0.get_Geometry(options);
		List<Solid> list = oZACa4pZ3Ly(geometryElement_);
		bool flag = false;
		if (list.Count > 0)
		{
			double num = double.MaxValue;
			double num2 = double.MaxValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = double.MinValue;
			foreach (Solid item in list)
			{
				foreach (Face face in item.Faces)
				{
					Mesh mesh = face.Triangulate();
					if (!(mesh != null))
					{
						continue;
					}
					foreach (XYZ vertex in mesh.Vertices)
					{
						if (!(vertex.X >= num))
						{
							num = vertex.X;
						}
						if (!(vertex.X <= num4))
						{
							num4 = vertex.X;
						}
						if (!(vertex.Y >= num2))
						{
							num2 = vertex.Y;
						}
						if (!(vertex.Y <= num5))
						{
							num5 = vertex.Y;
						}
						if (vertex.Z < num3)
						{
							num3 = vertex.Z;
						}
					}
				}
			}
			if (num != double.MaxValue)
			{
				mongDonFoundationItem_0.CenterX = UnitUtils.ConvertFromInternalUnits((num + num4) / 2.0, UnitTypeId.Millimeters);
				mongDonFoundationItem_0.CenterY = UnitUtils.ConvertFromInternalUnits((num2 + num5) / 2.0, UnitTypeId.Millimeters);
				mongDonFoundationItem_0.CenterZ = UnitUtils.ConvertFromInternalUnits(num3, UnitTypeId.Millimeters);
				flag = true;
			}
		}
		if (!flag)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				if (locationPoint != null)
				{
					mongDonFoundationItem_0.CenterX = UnitUtils.ConvertFromInternalUnits(locationPoint.Point.X, UnitTypeId.Millimeters);
					mongDonFoundationItem_0.CenterY = UnitUtils.ConvertFromInternalUnits(locationPoint.Point.Y, UnitTypeId.Millimeters);
					mongDonFoundationItem_0.CenterZ = UnitUtils.ConvertFromInternalUnits(locationPoint.Point.Z, UnitTypeId.Millimeters);
				}
			}
			else
			{
				mongDonFoundationItem_0.CenterX = UnitUtils.ConvertFromInternalUnits((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, UnitTypeId.Millimeters);
				mongDonFoundationItem_0.CenterY = UnitUtils.ConvertFromInternalUnits((boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, UnitTypeId.Millimeters);
				mongDonFoundationItem_0.CenterZ = UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ.Min.Z, UnitTypeId.Millimeters);
			}
		}
		bool flag2 = false;
		bool flag3 = false;
		if (G5kCakx5fEs.GetElement(element_0.GetTypeId()) is ElementType elementType_)
		{
			double num6 = ytdCaEYAuj9(element_0, elementType_, "Width");
			if (num6 == 0.0)
			{
				num6 = ytdCaEYAuj9(element_0, elementType_, "Rộng");
			}
			double num7 = ytdCaEYAuj9(element_0, elementType_, "Length");
			if (num7 == 0.0)
			{
				num7 = ytdCaEYAuj9(element_0, elementType_, "Dài");
			}
			double num8 = ytdCaEYAuj9(element_0, elementType_, "Thickness");
			if (num8 == 0.0)
			{
				num8 = ytdCaEYAuj9(element_0, elementType_, "Foundation Thickness");
			}
			if (num8 == 0.0)
			{
				num8 = ytdCaEYAuj9(element_0, elementType_, "Chiều dày");
			}
			if (num8 == 0.0)
			{
				num8 = ytdCaEYAuj9(element_0, elementType_, "Cao");
			}
			if (num6 > 0.0 && num7 > 0.0 && num8 > 0.0)
			{
				mongDonFoundationItem_0.Width = num6;
				mongDonFoundationItem_0.Length = num7;
				mongDonFoundationItem_0.Height = num8;
				double num9 = ytdCaEYAuj9(element_0, elementType_, "H1");
				double h = ytdCaEYAuj9(element_0, elementType_, "H2");
				double h2 = ytdCaEYAuj9(element_0, elementType_, "H3");
				if (num9 <= 0.0)
				{
					mongDonFoundationItem_0.H1 = num8;
					mongDonFoundationItem_0.H2 = 0.0;
					mongDonFoundationItem_0.H3 = 0.0;
				}
				else
				{
					mongDonFoundationItem_0.H1 = num9;
					mongDonFoundationItem_0.H2 = h;
					mongDonFoundationItem_0.H3 = h2;
					flag3 = true;
				}
				flag2 = true;
			}
		}
		if (!flag2)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 != null)
			{
				double val = Math.Abs(boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X);
				double val2 = Math.Abs(boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y);
				mongDonFoundationItem_0.Width = UnitUtils.ConvertFromInternalUnits(Math.Min(val, val2), UnitTypeId.Millimeters);
				mongDonFoundationItem_0.Length = UnitUtils.ConvertFromInternalUnits(Math.Max(val, val2), UnitTypeId.Millimeters);
				mongDonFoundationItem_0.Height = UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z, UnitTypeId.Millimeters);
			}
		}
		if (flag3 || list.Count <= 0)
		{
			return;
		}
		List<XYZ> list2 = new List<XYZ>();
		foreach (Solid item2 in list)
		{
			foreach (Edge edge in item2.Edges)
			{
				foreach (XYZ item3 in edge.Tessellate())
				{
					list2.Add(item3);
				}
			}
		}
		List<double> list3 = (from z in list2.Select((XYZ v) => Math.Round(v.Z, 4)).Distinct()
			orderby z
			select z).ToList();
		if (list3.Count >= 3)
		{
			double num10 = UnitUtils.ConvertFromInternalUnits(list3[1] - list3[0], UnitTypeId.Millimeters);
			if (Math.Abs(num10 - 50.0) < 5.0 || Math.Abs(num10 - 100.0) < 5.0 || Math.Abs(num10 - 150.0) < 5.0)
			{
				list3.RemoveAt(0);
				if (!flag2 && !(mongDonFoundationItem_0.Height <= 0.0))
				{
					mongDonFoundationItem_0.Height -= num10;
				}
			}
		}
		if (list3.Count <= 1 || list3.Last() - list3.First() > UnitUtils.ConvertToInternalUnits(10000.0, UnitTypeId.Millimeters) || list3.Count < 2)
		{
			return;
		}
		if (list3.Count < 4)
		{
			if (list3.Count != 3)
			{
				mongDonFoundationItem_0.H1 = UnitUtils.ConvertFromInternalUnits(list3.Last() - list3.First(), UnitTypeId.Millimeters);
				mongDonFoundationItem_0.H2 = 0.0;
				mongDonFoundationItem_0.H3 = 0.0;
			}
			else
			{
				mongDonFoundationItem_0.H1 = UnitUtils.ConvertFromInternalUnits(list3[1] - list3[0], UnitTypeId.Millimeters);
				mongDonFoundationItem_0.H2 = UnitUtils.ConvertFromInternalUnits(list3[2] - list3[1], UnitTypeId.Millimeters);
				mongDonFoundationItem_0.H3 = 0.0;
			}
		}
		else
		{
			mongDonFoundationItem_0.H1 = UnitUtils.ConvertFromInternalUnits(list3[1] - list3[0], UnitTypeId.Millimeters);
			mongDonFoundationItem_0.H2 = UnitUtils.ConvertFromInternalUnits(list3[2] - list3[1], UnitTypeId.Millimeters);
			mongDonFoundationItem_0.H3 = UnitUtils.ConvertFromInternalUnits(list3[3] - list3[2], UnitTypeId.Millimeters);
		}
		mongDonFoundationItem_0.Height = mongDonFoundationItem_0.H1 + mongDonFoundationItem_0.H2 + mongDonFoundationItem_0.H3;
	}

	private double ytdCaEYAuj9(Element element_0, ElementType elementType_0, string string_2)
	{
		Parameter parameter = element_0.LookupParameter(string_2);
		if (parameter == null || !parameter.HasValue)
		{
			parameter = elementType_0.LookupParameter(string_2);
			if (parameter == null || !parameter.HasValue)
			{
				return 0.0;
			}
			return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
	}

	private List<Solid> oZACa4pZ3Ly(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid { Volume: >0.0 } solid)
			{
				list.Add(solid);
			}
			if (!(item is GeometryInstance geometryInstance))
			{
				continue;
			}
			foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
			{
				if (item2 is Solid { Volume: >0.0 } solid2)
				{
					list.Add(solid2);
				}
			}
		}
		return list;
	}

	internal static bool kYtAlXwdqgLMMknetPND()
	{
		return ohaT8JwdO2xs4jCwSuaE == null;
	}
}
