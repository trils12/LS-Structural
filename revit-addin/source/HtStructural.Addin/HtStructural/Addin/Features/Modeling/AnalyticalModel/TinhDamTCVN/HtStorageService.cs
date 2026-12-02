using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class HtStorageService
{
	public static class bcEttR3hcG1Bkpwng620
	{
		private static object FWGCFirKFrMnfxMHx5yU;

		public static bool Y7T3hT1g6mw(Element element_0, out ElementIdentity elementIdentity_0)
		{
			return ElementIdentityHelper.AprsP2PKcP6(element_0, out elementIdentity_0);
		}

		public static ElementIdentity hAr3h3tofWE(Element element_0, string string_0 = "Core")
		{
			return ElementIdentityHelper.nncsPf1pdYF(element_0, string_0);
		}

		public static void Set(Element element, ElementIdentity identity)
		{
			ElementIdentityHelper.tOxsPI37Brl(element, identity);
		}

		public static void Hyg3hZAKNuD(Element element_0, string string_0 = "Core", Guid? nullable_0 = null)
		{
			ElementIdentityHelper.HADsPyraZpy(element_0, string_0, nullable_0);
		}

		internal static bool yknfwYrKYu3f6c8aWJBj()
		{
			return FWGCFirKFrMnfxMHx5yU == null;
		}
	}

	public static class Project
	{
		private static object k142XxrKpnVaxJUw97i9;

		public static bool rrc3hP3j6Sf(Document document_0, out Guid guid_0, out string string_0)
		{
			guid_0 = Guid.Empty;
			string_0 = string.Empty;
			if (document_0 != null)
			{
				try
				{
					ProjectDataSchemaFields projectDataSchemaFields = HtSchemaRegistry.UVbsRStM5DX();
					DataStorage dataStorage = YsK3hDElF3S(document_0);
					if (dataStorage == null)
					{
						return false;
					}
					Entity entity = dataStorage.GetEntity(projectDataSchemaFields.Schema);
					if (entity.IsValid())
					{
						guid_0 = entity.Get<Guid>(projectDataSchemaFields.ProjectGuidField);
						string_0 = entity.Get<string>(projectDataSchemaFields.ProjectSettingsJsonField) ?? string.Empty;
						return guid_0 != Guid.Empty;
					}
					return false;
				}
				catch
				{
					return false;
				}
			}
			return false;
		}

		public static Guid XbY3hRkDqTa(Document document_0, string string_0 = "{}")
		{
			if (document_0 == null)
			{
				throw new ArgumentNullException("doc");
			}
			if (rrc3hP3j6Sf(document_0, out var guid_, out var _))
			{
				return guid_;
			}
			Guid guid = Guid.NewGuid();
			RLD3hJL169S(document_0, guid, string_0);
			return guid;
		}

		public static void RLD3hJL169S(Document document_0, Guid guid_0, object object_1)
		{
			if (document_0 == null)
			{
				throw new ArgumentNullException("doc");
			}
			ProjectDataSchemaFields projectDataSchemaFields = HtSchemaRegistry.UVbsRStM5DX();
			DataStorage dataStorage = YsK3hDElF3S(document_0);
			if (dataStorage == null)
			{
				dataStorage = DataStorage.Create(document_0);
				dataStorage.Name = "HT_Core_ProjectData";
			}
			Entity entity = new Entity(projectDataSchemaFields.Schema);
			entity.Set(projectDataSchemaFields.ProjectGuidField, guid_0);
			entity.Set(projectDataSchemaFields.ArchitectureVersionField, 1);
			entity.Set(projectDataSchemaFields.ProjectSettingsJsonField, (string)(object_1 ?? "{}"));
			entity.Set(projectDataSchemaFields.LastUpdatedEpochField, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
			dataStorage.SetEntity(entity);
		}

		private static DataStorage YsK3hDElF3S(Document document_0)
		{
			ExtensibleStorageFilter filter = new ExtensibleStorageFilter(HtSchemaGuids.dOlsRtRDIom);
			return new FilteredElementCollector(document_0).OfClass(typeof(DataStorage)).WherePasses(filter).Cast<DataStorage>()
				.FirstOrDefault();
		}

		internal static bool BfNojcrKt2ZvqQauY1Pm()
		{
			return k142XxrKpnVaxJUw97i9 == null;
		}
	}

	public static class xmDJ2i3hbwJlocd1S6DC
	{
		private static object bM3y34rEVxLuIKDSwsGt;

		public static bool CanEdit(Document doc, ElementId elementId)
		{
			return WorksharingCheckoutHelper.N4psRo9oure(doc, elementId);
		}

		public static ISet<ElementId> tKF3hv3pfLS(Document document_0, IEnumerable<ElementId> ienumerable_0, out List<ElementId> list_0)
		{
			return WorksharingCheckoutHelper.wTwsRkNDNE8(document_0, ienumerable_0, out list_0);
		}

		internal static bool W3xLdDrEnT00nLjFl53E()
		{
			return bM3y34rEVxLuIKDSwsGt == null;
		}
	}

	public static class Filter
	{
		internal static object aRQHZOrEHaDIPAEC74Uk;

		public static FilteredElementCollector Bbr3hBqHyKI(Document document_0, Guid guid_0)
		{
			return SchemaElementCollector.VMAsPJPAQ7C(document_0, guid_0);
		}

		public static ICollection<ElementId> UXR3hGQivMw(Document document_0, Guid guid_0)
		{
			return SchemaElementCollector.J4LsPDxHspZ(document_0, guid_0);
		}

		internal static bool rVx4mMrEUwPN5RNJg5wG()
		{
			return aRQHZOrEHaDIPAEC74Uk == null;
		}
	}

	public sealed class SKWoba3hhk9OdlQQaYOD
	{
		[CompilerGenerated]
		private string A4r3hw4gAtK = string.Empty;

		[CompilerGenerated]
		private string wNn3hQODRmr = string.Empty;

		[CompilerGenerated]
		private int LCO3h6cML2o = 2;

		[CompilerGenerated]
		private int Tej3hrTR8ht = 2;

		[CompilerGenerated]
		private string pqi3hXKcPhm = "D20";

		[CompilerGenerated]
		private string vDZ3h0mMAto = "d8";

		[CompilerGenerated]
		private double DKd3h2NQmLd = 200.0;

		[CompilerGenerated]
		private double d813hfVUNAV = 100.0;

		[CompilerGenerated]
		private double qCm3hIMEoeg;

		[CompilerGenerated]
		private double PL13hyPqxRk;

		[CompilerGenerated]
		private double CGg3hSaWkSd;

		[CompilerGenerated]
		private double zak3hWurM9j = 1.0;

		[CompilerGenerated]
		private string ir43h8aVHJr = "Designed";

		[CompilerGenerated]
		private long Psj3h5a8axy = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

		internal static object UMUv3urECCXH5rlHfSO2;

		public string EtabsStory
		{
			[CompilerGenerated]
			get
			{
				return A4r3hw4gAtK;
			}
			[CompilerGenerated]
			set
			{
				A4r3hw4gAtK = value;
			}
		}

		public string EtabsLabel
		{
			[CompilerGenerated]
			get
			{
				return wNn3hQODRmr;
			}
			[CompilerGenerated]
			set
			{
				wNn3hQODRmr = value;
			}
		}

		public int QuantityB
		{
			[CompilerGenerated]
			get
			{
				return LCO3h6cML2o;
			}
			[CompilerGenerated]
			set
			{
				LCO3h6cML2o = value;
			}
		}

		public int QuantityH
		{
			[CompilerGenerated]
			get
			{
				return Tej3hrTR8ht;
			}
			[CompilerGenerated]
			set
			{
				Tej3hrTR8ht = value;
			}
		}

		public string RebarDiameter
		{
			[CompilerGenerated]
			get
			{
				return pqi3hXKcPhm;
			}
			[CompilerGenerated]
			set
			{
				pqi3hXKcPhm = value;
			}
		}

		public string StirrupDiameter
		{
			[CompilerGenerated]
			get
			{
				return vDZ3h0mMAto;
			}
			[CompilerGenerated]
			set
			{
				vDZ3h0mMAto = value;
			}
		}

		public double StirrupSpacing
		{
			[CompilerGenerated]
			get
			{
				return DKd3h2NQmLd;
			}
			[CompilerGenerated]
			set
			{
				DKd3h2NQmLd = value;
			}
		}

		public double StirrupSupportA
		{
			[CompilerGenerated]
			get
			{
				return d813hfVUNAV;
			}
			[CompilerGenerated]
			set
			{
				d813hfVUNAV = value;
			}
		}

		public double ForceN
		{
			[CompilerGenerated]
			get
			{
				return qCm3hIMEoeg;
			}
			[CompilerGenerated]
			set
			{
				qCm3hIMEoeg = value;
			}
		}

		public double ForceMx
		{
			[CompilerGenerated]
			get
			{
				return PL13hyPqxRk;
			}
			[CompilerGenerated]
			set
			{
				PL13hyPqxRk = value;
			}
		}

		public double ForceMy
		{
			[CompilerGenerated]
			get
			{
				return CGg3hSaWkSd;
			}
			[CompilerGenerated]
			set
			{
				CGg3hSaWkSd = value;
			}
		}

		public double SafetyFactor
		{
			[CompilerGenerated]
			get
			{
				return zak3hWurM9j;
			}
			[CompilerGenerated]
			set
			{
				zak3hWurM9j = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return ir43h8aVHJr;
			}
			[CompilerGenerated]
			set
			{
				ir43h8aVHJr = value;
			}
		}

		public long CalculatedEpoch
		{
			[CompilerGenerated]
			get
			{
				return Psj3h5a8axy;
			}
			[CompilerGenerated]
			set
			{
				Psj3h5a8axy = value;
			}
		}

		internal static bool BPhHfYrEiOStTyu1Tiu1()
		{
			return UMUv3urECCXH5rlHfSO2 == null;
		}
	}

	public sealed class QMUkL13hucklR7GsiPpS
	{
		[CompilerGenerated]
		private string e543h170fwp = "Modeled";

		[CompilerGenerated]
		private string uFk3h7pINoY = string.Empty;

		[CompilerGenerated]
		private List<long> hqD3hOEGmOE = new List<long>();

		[CompilerGenerated]
		private long o7N3hqYAdNp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

		private static object sXPQ6wrElPTEDFBSFpd2;

		public string DetailingStatus
		{
			[CompilerGenerated]
			get
			{
				return e543h170fwp;
			}
			[CompilerGenerated]
			set
			{
				e543h170fwp = value;
			}
		}

		public string ConfigPayloadJson
		{
			[CompilerGenerated]
			get
			{
				return uFk3h7pINoY;
			}
			[CompilerGenerated]
			set
			{
				uFk3h7pINoY = value;
			}
		}

		public List<long> RebarElementIds
		{
			[CompilerGenerated]
			get
			{
				return hqD3hOEGmOE;
			}
			[CompilerGenerated]
			set
			{
				hqD3hOEGmOE = value;
			}
		}

		public long LastUpdatedEpoch
		{
			[CompilerGenerated]
			get
			{
				return o7N3hqYAdNp;
			}
			[CompilerGenerated]
			set
			{
				o7N3hqYAdNp = value;
			}
		}

		internal static bool UFiJe5rEMd0m0WaULpJW()
		{
			return sXPQ6wrElPTEDFBSFpd2 == null;
		}
	}

	public static class Column
	{
		internal static object YGOiOjrExwDJPXqPBLQ0;

		public static void b1c3hgb5CE6(Element element_0, object object_1)
		{
			if (element_0 == null || !element_0.IsValidObject || object_1 == null)
			{
				return;
			}
			try
			{
				string text = ColumnDetailingDatabase.iaBsV3BuCcQ();
				if (!string.IsNullOrEmpty(text))
				{
					ColumnDetailingDatabase.LLmsV8Z2NmA(text, element_0.UniqueId, object_1);
				}
			}
			catch (Exception)
			{
			}
		}

		public static bool FUt3haBFfdS(Element element_0, out SKWoba3hhk9OdlQQaYOD skwoba3hhk9OdlQQaYOD_0)
		{
			skwoba3hhk9OdlQQaYOD_0 = null;
			if (element_0 != null && element_0.IsValidObject)
			{
				try
				{
					string text = ColumnDetailingDatabase.iaBsV3BuCcQ();
					if (!string.IsNullOrEmpty(text))
					{
						skwoba3hhk9OdlQQaYOD_0 = ColumnDetailingDatabase.inTsV556ZsU(text, element_0.UniqueId);
						return skwoba3hhk9OdlQQaYOD_0 != null;
					}
					return false;
				}
				catch
				{
					return false;
				}
			}
			return false;
		}

		public static void EaG3hKbDdOg(object object_1, object object_2, IEnumerable<ElementId> ienumerable_0 = null, string string_0 = "Modeled")
		{
		}

		public static bool fcO3hEe3Whm(object object_1, out QMUkL13hucklR7GsiPpS qmukL13hucklR7GsiPpS_0)
		{
			qmukL13hucklR7GsiPpS_0 = null;
			return false;
		}

		internal static bool Yx0V7orEmZZx4sPiTHD3()
		{
			return YGOiOjrExwDJPXqPBLQ0 == null;
		}
	}

	public static class VQOvob3h43M3bPjUrqNN
	{
		internal static object LO0NkurENkex3a2EtARQ;

		public static bool Mjb3hoKvogi(Document document_0)
		{
			if (document_0 != null)
			{
				try
				{
					ExtensibleStorageFilter filter = new ExtensibleStorageFilter(HtSchemaGuids.lbusJHkrbH9);
					return new FilteredElementCollector(document_0).OfClass(typeof(DataStorage)).WherePasses(filter).Any();
				}
				catch
				{
					return false;
				}
			}
			return false;
		}

		public static bool bcw3hklBXIF(Document document_0, out string string_0, out string string_1)
		{
			string_0 = string.Empty;
			string_1 = string.Empty;
			if (document_0 != null)
			{
				try
				{
					FemSessionSchemaFields femSessionSchemaFields = HtSchemaRegistry.a7ssRuLja8A();
					DataStorage dataStorage = LUJ3hFtMVja(document_0);
					if (dataStorage == null)
					{
						return false;
					}
					Entity entity = dataStorage.GetEntity(femSessionSchemaFields.Schema);
					if (!entity.IsValid())
					{
						return false;
					}
					string_1 = entity.Get<string>(femSessionSchemaFields.SessionTitleField) ?? string.Empty;
					string_0 = entity.Get<string>(femSessionSchemaFields.SessionPayloadJsonField) ?? string.Empty;
					return !string.IsNullOrWhiteSpace(string_0);
				}
				catch
				{
					return false;
				}
			}
			return false;
		}

		public static void FgC3hAUoeTc(Document document_0, object object_1, object object_2)
		{
			if (document_0 == null)
			{
				throw new ArgumentNullException("doc");
			}
			FemSessionSchemaFields femSessionSchemaFields = HtSchemaRegistry.a7ssRuLja8A();
			DataStorage dataStorage = LUJ3hFtMVja(document_0);
			if (dataStorage == null)
			{
				dataStorage = DataStorage.Create(document_0);
				dataStorage.Name = "HT_Fem_SessionData";
			}
			Entity entity = new Entity(femSessionSchemaFields.Schema);
			entity.Set(femSessionSchemaFields.SessionTitleField, (string)(object_1 ?? string.Empty));
			entity.Set(femSessionSchemaFields.ArchitectureVersionField, 1);
			entity.Set(femSessionSchemaFields.SessionPayloadJsonField, (string)(object_2 ?? "{}"));
			entity.Set(femSessionSchemaFields.LastUpdatedEpochField, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
			dataStorage.SetEntity(entity);
		}

		private static DataStorage LUJ3hFtMVja(Document document_0)
		{
			ExtensibleStorageFilter filter = new ExtensibleStorageFilter(HtSchemaGuids.lbusJHkrbH9);
			return new FilteredElementCollector(document_0).OfClass(typeof(DataStorage)).WherePasses(filter).Cast<DataStorage>()
				.FirstOrDefault();
		}

		internal static bool FHJbPNrEcjynhBtIyYVi()
		{
			return LO0NkurENkex3a2EtARQ == null;
		}
	}
}
