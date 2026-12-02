using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Handlers;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.Truss.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary;

public class SteelProfileLibraryHandler : IExternalEventHandler
{
	private class sBDj9UJPd8EvSQcsryba : ISelectionFilter
	{
		private static object SeAVMA2FL1JpDJs6YD7q;

		public bool AllowElement(Element element_0)
		{
			return element_0 is DetailCurve;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool nVqueh2FCGQ4ZQLiqgAh()
		{
			return SeAVMA2FL1JpDJs6YD7q == null;
		}
	}

	[CompilerGenerated]
	private ProfileLibraryAction PXvez5ISTTL;

	[CompilerGenerated]
	private ProfileDefinition eEMezu1CB4S;

	[CompilerGenerated]
	private IList<Curve> s5Cez1IA4se;

	[CompilerGenerated]
	private Action<ProfileCreationResult, string> ubjez7n9WYl;

	[CompilerGenerated]
	private Action<DetailLineProfileAnalysis> NJmezO7Mmn2;

	[CompilerGenerated]
	private Action oeXezqcodJQ;

	[CompilerGenerated]
	private Action fpdezge3Wq8;

	internal static object rvC3XyQDaOq0SbIFyyUt;

	public ProfileLibraryAction Action
	{
		[CompilerGenerated]
		get
		{
			return PXvez5ISTTL;
		}
		[CompilerGenerated]
		set
		{
			PXvez5ISTTL = value;
		}
	}

	public ProfileDefinition Definition
	{
		[CompilerGenerated]
		get
		{
			return eEMezu1CB4S;
		}
		[CompilerGenerated]
		set
		{
			eEMezu1CB4S = value;
		}
	}

	public IList<Curve> CustomCurves
	{
		[CompilerGenerated]
		get
		{
			return s5Cez1IA4se;
		}
		[CompilerGenerated]
		set
		{
			s5Cez1IA4se = value;
		}
	}

	public Action<ProfileCreationResult, string> OnCreateCompleted
	{
		[CompilerGenerated]
		get
		{
			return ubjez7n9WYl;
		}
		[CompilerGenerated]
		set
		{
			ubjez7n9WYl = value;
		}
	}

	public Action<DetailLineProfileAnalysis> OnDetailLinesAnalyzed
	{
		[CompilerGenerated]
		get
		{
			return NJmezO7Mmn2;
		}
		[CompilerGenerated]
		set
		{
			NJmezO7Mmn2 = value;
		}
	}

	public Action OnPlacementStarted
	{
		[CompilerGenerated]
		get
		{
			return oeXezqcodJQ;
		}
		[CompilerGenerated]
		set
		{
			oeXezqcodJQ = value;
		}
	}

	public Action OnPlacementCompleted
	{
		[CompilerGenerated]
		get
		{
			return fpdezge3Wq8;
		}
		[CompilerGenerated]
		set
		{
			fpdezge3Wq8 = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (Action != ProfileLibraryAction.CreateTemplate)
		{
			List<Curve> list = new List<Curve>();
			try
			{
				SelectionPromptBanner.Show("NHAN PROFILE", "Quet chon cac Detail Line tao thanh bien dang kin", "Nhan ESC de huy");
				foreach (Reference item in uiapplication_0.ActiveUIDocument.Selection.PickObjects(ObjectType.Element, new sBDj9UJPd8EvSQcsryba(), "Chon Detail Line tao profile"))
				{
					if (uiapplication_0.ActiveUIDocument.Document.GetElement(item) is DetailCurve detailCurve && detailCurve.GeometryCurve != null)
					{
						list.Add(detailCurve.GeometryCurve.Clone());
					}
				}
				IList<Curve> ilist_ = DetailLineProfileAnalyzer.QW6lVgh7GGh(list, uiapplication_0.ActiveUIDocument.ActiveView);
				DetailLineProfileAnalysis obj = new DetailLineProfileAnalyzer().n02lVa4Zayw(ilist_);
				OnDetailLinesAnalyzed?.Invoke(obj);
				return;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				OnDetailLinesAnalyzed?.Invoke(new DetailLineProfileAnalysis
				{
					IsValid = false,
					ErrorMessage = "Da huy chon Detail Line."
				});
				return;
			}
			catch (Exception ex2)
			{
				OnDetailLinesAnalyzed?.Invoke(new DetailLineProfileAnalysis
				{
					IsValid = false,
					ErrorMessage = ex2.Message
				});
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		try
		{
			if (Definition != null)
			{
				ProfileCreationResult profileCreationResult = new ProfileCreationResult
				{
					Definition = Definition,
					LogPath = ProfileFamilyTypeService.LogFilePath
				};
				if (Definition.CreateProfileRfa)
				{
					try
					{
						profileCreationResult.Definition = new ProfileFamilyCreator().Create(uiapplication_0.Application, Definition, CustomCurves);
					}
					catch (Exception ex3)
					{
						profileCreationResult.Warnings.Add("Profile RFA: " + ex3.Message);
					}
				}
				ProfileFamilyTypeService profileFamilyTypeService = new ProfileFamilyTypeService(uiapplication_0.ActiveUIDocument.Document, uiapplication_0.Application);
				if (Definition.CreateBeamType)
				{
					try
					{
						profileCreationResult.Beam = profileFamilyTypeService.CMOlVxJDHjG(Definition);
					}
					catch (Exception ex4)
					{
						profileCreationResult.Warnings.Add("Dầm: " + ex4.Message);
					}
				}
				if (Definition.CreateColumnType)
				{
					try
					{
						profileCreationResult.Column = profileFamilyTypeService.uwKlVmFyVnp(Definition);
					}
					catch (Exception ex5)
					{
						profileCreationResult.Warnings.Add("Cột: " + ex5.Message);
					}
				}
				upjezSWw1Wk(profileCreationResult);
				if (!Definition.CreateProfileRfa && (profileCreationResult.Beam != null || profileCreationResult.Column != null))
				{
					SteelProfileDatabase.Instance.hm4lMEJJqLg(Definition.ToSteelProfile(), out var _);
				}
				if (profileCreationResult.HasAnyOutput)
				{
					new CustomProfileRepository().RihezFMhsuE(Definition);
				}
				string arg = (profileCreationResult.HasAnyOutput ? string.Empty : string.Join(" | ", profileCreationResult.Warnings));
				ProfileFamilyTypeResult profileFamilyTypeResult = (Definition.PlaceAfterCreate ? VlQezWVkuam(profileCreationResult, Definition.PlacementTarget) : null);
				if (profileFamilyTypeResult == null)
				{
					if (Definition.PlaceAfterCreate && (profileCreationResult.Beam != null || profileCreationResult.Column != null))
					{
						profileCreationResult.Warnings.Add("Không xác định được Type cần dựng ngay.");
					}
				}
				else
				{
					profileCreationResult.PlacementRequested = true;
					profileCreationResult.PlacementTarget = profileFamilyTypeResult.Target;
					OnCreateCompleted?.Invoke(profileCreationResult, arg);
					try
					{
						OnPlacementStarted?.Invoke();
						profileCreationResult.PlacedInstanceCount = YnSez89d5Jd(uiapplication_0, profileFamilyTypeResult);
					}
					catch (Exception ex6)
					{
						profileCreationResult.Warnings.Add("Dựng " + profileFamilyTypeResult.Target + ": " + ex6.Message);
					}
					finally
					{
						OnPlacementCompleted?.Invoke();
					}
				}
				OnCreateCompleted?.Invoke(profileCreationResult, arg);
				return;
			}
			throw new System.InvalidOperationException("Chưa có dữ liệu tiết diện.");
		}
		catch (Exception ex7)
		{
			OnCreateCompleted?.Invoke(null, ex7.Message);
		}
	}

	public string GetName()
	{
		return "HT Steel Profile Detail Line Handler";
	}

	private static void upjezSWw1Wk(ProfileCreationResult profileCreationResult_0)
	{
		if (profileCreationResult_0?.Definition != null)
		{
			if (profileCreationResult_0.Beam != null)
			{
				profileCreationResult_0.Definition.BeamFamilyName = profileCreationResult_0.Beam.FamilyName;
				profileCreationResult_0.Definition.BeamTypeName = profileCreationResult_0.Beam.TypeName;
				profileCreationResult_0.Definition.BeamSymbolUniqueId = profileCreationResult_0.Beam.SymbolUniqueId;
			}
			if (profileCreationResult_0.Column != null)
			{
				profileCreationResult_0.Definition.ColumnFamilyName = profileCreationResult_0.Column.FamilyName;
				profileCreationResult_0.Definition.ColumnTypeName = profileCreationResult_0.Column.TypeName;
				profileCreationResult_0.Definition.ColumnSymbolUniqueId = profileCreationResult_0.Column.SymbolUniqueId;
			}
		}
	}

	private static ProfileFamilyTypeResult VlQezWVkuam(ProfileCreationResult profileCreationResult_0, string string_0)
	{
		if (profileCreationResult_0 != null)
		{
			if (profileCreationResult_0.Beam == null || profileCreationResult_0.Column != null)
			{
				if (profileCreationResult_0.Column == null || profileCreationResult_0.Beam != null)
				{
					if (!string.Equals(string_0, "Column", StringComparison.OrdinalIgnoreCase))
					{
						return profileCreationResult_0.Beam;
					}
					return profileCreationResult_0.Column;
				}
				return profileCreationResult_0.Column;
			}
			return profileCreationResult_0.Beam;
		}
		return null;
	}

	private static int YnSez89d5Jd(UIApplication uiapplication_0, ProfileFamilyTypeResult profileFamilyTypeResult_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument == null)
		{
			throw new System.InvalidOperationException("Không có Project Revit đang hoạt động.");
		}
		FamilySymbol pGrJPzXR2JX = uIDocument.Document.GetElement(profileFamilyTypeResult_0.SymbolUniqueId) as FamilySymbol;
		if (pGrJPzXR2JX == null)
		{
			throw new System.InvalidOperationException("Không tìm lại được FamilySymbol vừa tạo: " + profileFamilyTypeResult_0.DisplayText);
		}
		HashSet<int> Rj7JRV440LV = (from FamilyInstance instance in new FilteredElementCollector(uIDocument.Document).OfClass(typeof(FamilyInstance))
			where instance.Symbol != null && instance.Symbol.Id.bqynAg4Pog4() == pGrJPzXR2JX.Id.bqynAg4Pog4()
			select instance.Id.bqynAg4Pog4()).ToHashSet();
		SelectionPromptBanner.Show("DUNG " + profileFamilyTypeResult_0.Target.ToUpperInvariant(), "Click tren View Revit de dung " + profileFamilyTypeResult_0.FamilyName + " : " + profileFamilyTypeResult_0.TypeName, "Nhan ESC de ket thuc");
		try
		{
			uIDocument.PromptForFamilyInstancePlacement(pGrJPzXR2JX);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		return new FilteredElementCollector(uIDocument.Document).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>().Count((FamilyInstance instance) => instance.Symbol != null && instance.Symbol.Id.bqynAg4Pog4() == pGrJPzXR2JX.Id.bqynAg4Pog4() && !Rj7JRV440LV.Contains(instance.Id.bqynAg4Pog4()));
	}

	internal static bool f2KyBCQDKmjXPc5tlugF()
	{
		return rvC3XyQDaOq0SbIFyyUt == null;
	}
}
