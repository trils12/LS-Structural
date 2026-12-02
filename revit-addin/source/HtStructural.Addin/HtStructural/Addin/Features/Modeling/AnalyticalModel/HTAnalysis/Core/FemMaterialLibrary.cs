using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemMaterialLibrary
{
	private static readonly Regex dYhNyVP0VWe;

	private static readonly Regex LCFNynr48WB;

	internal static object U0Kq6y6AFXsU0vvPTxhi;

	public static List<HtMaterialDefinition> FAkNIZrpQAO()
	{
		return new List<HtMaterialDefinition>
		{
			new HtMaterialDefinition
			{
				Name = "B15",
				Type = "Concrete",
				E = 24000000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 8.5,
				Rbt = 0.75
			},
			new HtMaterialDefinition
			{
				Name = "B20",
				Type = "Concrete",
				E = 27500000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 11.5,
				Rbt = 0.9
			},
			new HtMaterialDefinition
			{
				Name = "B22.5 (M300)",
				Type = "Concrete",
				E = 29000000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 13.0,
				Rbt = 0.98
			},
			new HtMaterialDefinition
			{
				Name = "B25",
				Type = "Concrete",
				E = 30000000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 14.5,
				Rbt = 1.05
			},
			new HtMaterialDefinition
			{
				Name = "B30",
				Type = "Concrete",
				E = 32500000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 17.0,
				Rbt = 1.15
			},
			new HtMaterialDefinition
			{
				Name = "B35",
				Type = "Concrete",
				E = 34500000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 19.5,
				Rbt = 1.3
			},
			new HtMaterialDefinition
			{
				Name = "B40",
				Type = "Concrete",
				E = 36000000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 22.0,
				Rbt = 1.4
			},
			new HtMaterialDefinition
			{
				Name = "SS400",
				Type = "Steel",
				E = 206000000.0,
				Nu = 0.3,
				Density = 78.5,
				Fy = 235.0,
				Fu = 400.0
			},
			new HtMaterialDefinition
			{
				Name = "Q235",
				Type = "Steel",
				E = 206000000.0,
				Nu = 0.3,
				Density = 78.5,
				Fy = 235.0,
				Fu = 370.0
			},
			new HtMaterialDefinition
			{
				Name = "Q345",
				Type = "Steel",
				E = 206000000.0,
				Nu = 0.3,
				Density = 78.5,
				Fy = 345.0,
				Fu = 490.0
			},
			new HtMaterialDefinition
			{
				Name = "A36",
				Type = "Steel",
				E = 200000000.0,
				Nu = 0.3,
				Density = 78.5,
				Fy = 250.0,
				Fu = 400.0
			},
			new HtMaterialDefinition
			{
				Name = "A572 Gr50",
				Type = "Steel",
				E = 200000000.0,
				Nu = 0.3,
				Density = 78.5,
				Fy = 345.0,
				Fu = 450.0
			}
		};
	}

	public static void DTRNIPNUej2(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		if (!yju4XAN5B8vaWQyoLta7_0.Materials.Any((HtMaterialDefinition m) => MhANIRJgZkS(m)))
		{
			yju4XAN5B8vaWQyoLta7_0.Materials.AddRange(FAkNIZrpQAO());
		}
	}

	private static bool MhANIRJgZkS(HtMaterialDefinition htMaterialDefinition_0)
	{
		if (htMaterialDefinition_0.Type == "Concrete")
		{
			return true;
		}
		return htMaterialDefinition_0.Type == "Steel";
	}

	private static bool IsSteel(HtMaterialDefinition m)
	{
		return m.Type == "Steel";
	}

	private static HtMaterialKind Bc4NIJGnYCY(HtMaterialDefinition htMaterialDefinition_0)
	{
		if (!IsSteel(htMaterialDefinition_0))
		{
			return HtMaterialKind.Concrete;
		}
		return HtMaterialKind.Steel;
	}

	private static bool Qa7NIDF5XZp(string? string_0, string? string_1)
	{
		return string.Equals((string_0 ?? string.Empty).Trim(), (string_1 ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);
	}

	public static HtMaterialDefinition? qFMNIb6bvUq(HtFemEngine e, string? string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			DTRNIPNUej2(e);
			HtMaterialDefinition htMaterialDefinition2 = e.Materials.FirstOrDefault((HtMaterialDefinition m) => MhANIRJgZkS(m) && Qa7NIDF5XZp(m.Name, string_0));
			if (htMaterialDefinition2 == null)
			{
				string adeGm9iGI1A = string_0.Trim();
				return e.Materials.FirstOrDefault((HtMaterialDefinition m) => MhANIRJgZkS(m) && m.Name.StartsWith(adeGm9iGI1A + " ", StringComparison.OrdinalIgnoreCase));
			}
			return htMaterialDefinition2;
		}
		return null;
	}

	public static HtMaterialDefinition DMNNIvv6F6B(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0)
	{
		DTRNIPNUej2(yju4XAN5B8vaWQyoLta7_0);
		HtMaterialDefinition htMaterialDefinition2 = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0.MaterialName);
		if (htMaterialDefinition2 == null)
		{
			bool YB2Gmm0Zsh4 = htSectionCatalogItem_0.MaterialKind == HtMaterialKind.Steel;
			return qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, (!YB2Gmm0Zsh4) ? "B25" : "SS400") ?? yju4XAN5B8vaWQyoLta7_0.Materials.FirstOrDefault((HtMaterialDefinition x) => MhANIRJgZkS(x) && IsSteel(x) == YB2Gmm0Zsh4) ?? yju4XAN5B8vaWQyoLta7_0.Materials.First((HtMaterialDefinition x) => MhANIRJgZkS(x));
		}
		return htMaterialDefinition2;
	}

	public static HtMaterialDefinition X7yNIBsA20Z(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, string? preferName)
	{
		DTRNIPNUej2(yju4XAN5B8vaWQyoLta7_0);
		HtMaterialDefinition htMaterialDefinition2 = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, preferName);
		if (double_0 > 0.0)
		{
			if (htMaterialDefinition2 == null || Math.Abs(htMaterialDefinition2.E - double_0) >= 100000.0)
			{
				bool gEIGmNBW4Bx = double_0 > 100000000.0;
				HtMaterialDefinition htMaterialDefinition3 = yju4XAN5B8vaWQyoLta7_0.Materials.FirstOrDefault((HtMaterialDefinition m) => MhANIRJgZkS(m) && IsSteel(m) == gEIGmNBW4Bx && Math.Abs(m.E - double_0) < 100000.0);
				if (htMaterialDefinition3 != null)
				{
					return htMaterialDefinition3;
				}
				string text = (gEIGmNBW4Bx ? "Thep-E" : "BT-E") + (double_0 / 1000000.0).ToString("0.#", CultureInfo.InvariantCulture);
				HtMaterialDefinition htMaterialDefinition4 = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, text);
				if (htMaterialDefinition4 != null)
				{
					return htMaterialDefinition4;
				}
				HtMaterialDefinition htMaterialDefinition5 = new HtMaterialDefinition
				{
					Name = text,
					Type = ((!gEIGmNBW4Bx) ? "Concrete" : "Steel"),
					E = double_0,
					Nu = (gEIGmNBW4Bx ? 0.3 : 0.2),
					Density = ((!gEIGmNBW4Bx) ? 25.0 : 78.5)
				};
				yju4XAN5B8vaWQyoLta7_0.Materials.Add(htMaterialDefinition5);
				return htMaterialDefinition5;
			}
			return htMaterialDefinition2;
		}
		return htMaterialDefinition2 ?? DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, new HtSectionCatalogItem
		{
			MaterialName = "B25"
		});
	}

	public static HtSectionCatalogItem? Find(HtFemEngine e, string? name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return null;
		}
		return e.Sections.FirstOrDefault((HtSectionCatalogItem s) => Qa7NIDF5XZp(s.SectionName, name));
	}

	public static bool swfNIGnE6uW(HtSectionCatalogItem htSectionCatalogItem_0)
	{
		return htSectionCatalogItem_0.ShapeType == HtSectionShapeType.ConcreteRect;
	}

	public static bool IsSlab(HtSectionCatalogItem s)
	{
		if (s.ShapeType == HtSectionShapeType.Slab)
		{
			return true;
		}
		return Qa7NIDF5XZp(s.Type, "Slab");
	}

	public static bool tDTNIhvDKXO(HtSectionCatalogItem htSectionCatalogItem_0)
	{
		if (htSectionCatalogItem_0.ShapeType == HtSectionShapeType.Wall)
		{
			return true;
		}
		return Qa7NIDF5XZp(htSectionCatalogItem_0.Type, "Wall");
	}

	private static bool UjkNIwI4qup(HtSectionCatalogItem htSectionCatalogItem_0)
	{
		if (htSectionCatalogItem_0.ShapeType == HtSectionShapeType.ConcreteCircle)
		{
			return true;
		}
		return htSectionCatalogItem_0.ShapeType == HtSectionShapeType.SteelPipe;
	}

	private static bool Near(double a, double b)
	{
		return Math.Abs(a - b) < 0.5;
	}

	private static bool TNUNIQ8dT88(HtSectionCatalogItem htSectionCatalogItem_0, string string_0)
	{
		return Qa7NIDF5XZp(string.IsNullOrWhiteSpace(htSectionCatalogItem_0.Type) ? "Beam" : htSectionCatalogItem_0.Type, string_0);
	}

	private static bool x52NI6jAxms(HtSectionCatalogItem htSectionCatalogItem_0, HtSectionCatalogItem htSectionCatalogItem_1)
	{
		if (htSectionCatalogItem_0.ShapeType != htSectionCatalogItem_1.ShapeType || !Qa7NIDF5XZp(htSectionCatalogItem_0.MaterialName, htSectionCatalogItem_1.MaterialName))
		{
			return false;
		}
		if (!IsSlab(htSectionCatalogItem_0) && !IsSlab(htSectionCatalogItem_1))
		{
			if (tDTNIhvDKXO(htSectionCatalogItem_0) || tDTNIhvDKXO(htSectionCatalogItem_1))
			{
				if (tDTNIhvDKXO(htSectionCatalogItem_0) && tDTNIhvDKXO(htSectionCatalogItem_1))
				{
					return Near(htSectionCatalogItem_0.DepthH, htSectionCatalogItem_1.DepthH);
				}
				return false;
			}
			if (swfNIGnE6uW(htSectionCatalogItem_0))
			{
				if (Near(htSectionCatalogItem_0.WidthB, htSectionCatalogItem_1.WidthB))
				{
					return Near(htSectionCatalogItem_0.DepthH, htSectionCatalogItem_1.DepthH);
				}
				return false;
			}
			if (Near(htSectionCatalogItem_0.WidthB, htSectionCatalogItem_1.WidthB) && Near(htSectionCatalogItem_0.DepthH, htSectionCatalogItem_1.DepthH) && Near(htSectionCatalogItem_0.FlangeTf, htSectionCatalogItem_1.FlangeTf) && Near(htSectionCatalogItem_0.WebTw, htSectionCatalogItem_1.WebTw) && Near(htSectionCatalogItem_0.DiameterD, htSectionCatalogItem_1.DiameterD) && Near(htSectionCatalogItem_0.WallThicknessT, htSectionCatalogItem_1.WallThicknessT))
			{
				return Near(htSectionCatalogItem_0.SeparationS, htSectionCatalogItem_1.SeparationS);
			}
			return false;
		}
		if (IsSlab(htSectionCatalogItem_0) && IsSlab(htSectionCatalogItem_1))
		{
			return Near(htSectionCatalogItem_0.DepthH, htSectionCatalogItem_1.DepthH);
		}
		return false;
	}

	private static string RDUNIrcVDmC(double double_0)
	{
		return Math.Round(double_0, 1).ToString("0.#", CultureInfo.InvariantCulture);
	}

	private static string j8mNIX9qgUK(string? materialName)
	{
		string text = (materialName ?? string.Empty).Trim();
		int num = text.IndexOf(' ');
		if (num <= 0)
		{
			return text;
		}
		return text.Substring(0, num);
	}

	private static string UniqueName(HtFemEngine e, string baseName, string? materialName)
	{
		if (Find(e, baseName) != null)
		{
			string text = baseName + "-" + j8mNIX9qgUK(materialName);
			if (string.IsNullOrEmpty(j8mNIX9qgUK(materialName)) || Find(e, text) != null)
			{
				for (int i = 2; i < 1000; i++)
				{
					string text2 = baseName + "_" + i.ToString(CultureInfo.InvariantCulture);
					if (Find(e, text2) == null)
					{
						return text2;
					}
				}
				return baseName + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
			}
			return text;
		}
		return baseName;
	}

	private static string lKcNI0FK8aQ(string string_0, double double_0, double double_1)
	{
		return (Qa7NIDF5XZp(string_0, "Column") ? "C" : "D") + RDUNIrcVDmC(double_0) + "x" + RDUNIrcVDmC(double_1);
	}

	private static void FoZNI2ohy7j(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0)
	{
		HtMaterialDefinition htMaterialDefinition2 = DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0);
		htSectionCatalogItem_0.MaterialName = htMaterialDefinition2.Name;
		htSectionCatalogItem_0.MaterialKind = Bc4NIJGnYCY(htMaterialDefinition2);
		htSectionCatalogItem_0.ConcreteMaterial = htMaterialDefinition2.DisplayName;
	}

	public static HtSectionCatalogItem rmiNIfyS0m7(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0)
	{
		if (yju4XAN5B8vaWQyoLta7_0.Sections.Contains(htSectionCatalogItem_0))
		{
			return htSectionCatalogItem_0;
		}
		if (string.IsNullOrWhiteSpace(htSectionCatalogItem_0.Type))
		{
			HtSectionCatalogItem htSectionCatalogItem = htSectionCatalogItem_0;
			string type;
			if (tDTNIhvDKXO(htSectionCatalogItem_0))
			{
				type = "Wall";
			}
			else
			{
				type = ((!IsSlab(htSectionCatalogItem_0)) ? "Beam" : "Slab");
			}
			htSectionCatalogItem.Type = type;
		}
		FoZNI2ohy7j(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0);
		if (string.IsNullOrWhiteSpace(htSectionCatalogItem_0.SectionName))
		{
			HtSectionCatalogItem htSectionCatalogItem2 = htSectionCatalogItem_0;
			string sectionName;
			if (tDTNIhvDKXO(htSectionCatalogItem_0))
			{
				sectionName = "W" + RDUNIrcVDmC(htSectionCatalogItem_0.DepthH);
			}
			else if (IsSlab(htSectionCatalogItem_0))
			{
				sectionName = "S" + RDUNIrcVDmC(htSectionCatalogItem_0.DepthH);
			}
			else
			{
				sectionName = (swfNIGnE6uW(htSectionCatalogItem_0) ? lKcNI0FK8aQ(htSectionCatalogItem_0.Type, htSectionCatalogItem_0.WidthB, htSectionCatalogItem_0.DepthH) : htSectionCatalogItem_0.DimensionsDisplay.Replace(" ", string.Empty));
			}
			htSectionCatalogItem2.SectionName = sectionName;
		}
		htSectionCatalogItem_0.SectionName = htSectionCatalogItem_0.SectionName.Trim();
		HtSectionCatalogItem htSectionCatalogItem3 = Find(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0.SectionName);
		if (htSectionCatalogItem3 != null)
		{
			if (x52NI6jAxms(htSectionCatalogItem3, htSectionCatalogItem_0))
			{
				return htSectionCatalogItem3;
			}
			HtSectionCatalogItem htSectionCatalogItem4 = yju4XAN5B8vaWQyoLta7_0.Sections.FirstOrDefault((HtSectionCatalogItem s) => x52NI6jAxms(s, htSectionCatalogItem_0) && TNUNIQ8dT88(s, htSectionCatalogItem_0.Type));
			if (htSectionCatalogItem4 != null)
			{
				return htSectionCatalogItem4;
			}
			htSectionCatalogItem_0.SectionName = UniqueName(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0.SectionName, htSectionCatalogItem_0.MaterialName);
		}
		yju4XAN5B8vaWQyoLta7_0.Sections.Add(htSectionCatalogItem_0);
		return htSectionCatalogItem_0;
	}

	public static void fhENIIO52Fk(HtFemEngine yju4XAN5B8vaWQyoLta7_0, IEnumerable<HtSectionCatalogItem> ienumerable_0)
	{
		List<HtSectionCatalogItem> list = ienumerable_0.ToList();
		yju4XAN5B8vaWQyoLta7_0.Sections.Clear();
		foreach (HtSectionCatalogItem item in list)
		{
			if (item != null && !string.IsNullOrWhiteSpace(item.SectionName))
			{
				rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, item);
			}
		}
	}

	public static HtSectionCatalogItem JvJNIyWRyrT(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, double double_0, double double_1, string? materialName, string? preferredName = null)
	{
		HtMaterialDefinition tupGmvmPKPe = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, materialName) ?? DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, new HtSectionCatalogItem
		{
			MaterialName = "B25"
		});
		if (!string.IsNullOrWhiteSpace(preferredName))
		{
			HtSectionCatalogItem htSectionCatalogItem = Find(yju4XAN5B8vaWQyoLta7_0, preferredName);
			double double_2;
			double double_3;
			if (htSectionCatalogItem != null)
			{
				if (swfNIGnE6uW(htSectionCatalogItem) && Near(htSectionCatalogItem.WidthB, double_0) && Near(htSectionCatalogItem.DepthH, double_1) && Qa7NIDF5XZp(htSectionCatalogItem.MaterialName, tupGmvmPKPe.Name))
				{
					return htSectionCatalogItem;
				}
				preferredName = null;
			}
			else if (AniNIuOVB1x(preferredName, out double_2, out double_3))
			{
				preferredName = null;
			}
		}
		string sectionName;
		if (!string.IsNullOrWhiteSpace(preferredName))
		{
			sectionName = preferredName.Trim();
		}
		else
		{
			HtSectionCatalogItem htSectionCatalogItem2 = yju4XAN5B8vaWQyoLta7_0.Sections.FirstOrDefault((HtSectionCatalogItem s) => swfNIGnE6uW(s) && !IsSlab(s) && TNUNIQ8dT88(s, string_0) && Near(s.WidthB, double_0) && Near(s.DepthH, double_1) && Qa7NIDF5XZp(s.MaterialName, tupGmvmPKPe.Name));
			if (htSectionCatalogItem2 != null)
			{
				return htSectionCatalogItem2;
			}
			sectionName = UniqueName(yju4XAN5B8vaWQyoLta7_0, lKcNI0FK8aQ(string_0, double_0, double_1), tupGmvmPKPe.Name);
		}
		HtSectionCatalogItem htSectionCatalogItem3 = new HtSectionCatalogItem
		{
			SectionName = sectionName,
			Type = (Qa7NIDF5XZp(string_0, "Column") ? "Column" : (string.IsNullOrWhiteSpace(string_0) ? "Beam" : string_0)),
			ShapeType = HtSectionShapeType.ConcreteRect,
			MaterialKind = Bc4NIJGnYCY(tupGmvmPKPe),
			MaterialName = tupGmvmPKPe.Name,
			ConcreteMaterial = tupGmvmPKPe.DisplayName,
			WidthB = Math.Round(double_0, 1),
			DepthH = Math.Round(double_1, 1)
		};
		yju4XAN5B8vaWQyoLta7_0.Sections.Add(htSectionCatalogItem3);
		return htSectionCatalogItem3;
	}

	public static HtSectionCatalogItem aLmNISU3BSZ(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, string? materialName)
	{
		HtMaterialDefinition YWaGmhqnaPf = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, materialName) ?? DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, new HtSectionCatalogItem
		{
			MaterialName = "B25"
		});
		HtSectionCatalogItem htSectionCatalogItem = yju4XAN5B8vaWQyoLta7_0.Sections.FirstOrDefault((HtSectionCatalogItem s) => IsSlab(s) && Near(s.DepthH, double_0) && Qa7NIDF5XZp(s.MaterialName, YWaGmhqnaPf.Name));
		if (htSectionCatalogItem != null)
		{
			return htSectionCatalogItem;
		}
		HtSectionCatalogItem htSectionCatalogItem2 = new HtSectionCatalogItem
		{
			SectionName = UniqueName(yju4XAN5B8vaWQyoLta7_0, "S" + RDUNIrcVDmC(double_0), YWaGmhqnaPf.Name),
			Type = "Slab",
			ShapeType = HtSectionShapeType.Slab,
			MaterialKind = Bc4NIJGnYCY(YWaGmhqnaPf),
			MaterialName = YWaGmhqnaPf.Name,
			ConcreteMaterial = YWaGmhqnaPf.DisplayName,
			WidthB = 1000.0,
			DepthH = Math.Round(double_0, 1)
		};
		yju4XAN5B8vaWQyoLta7_0.Sections.Add(htSectionCatalogItem2);
		return htSectionCatalogItem2;
	}

	public static HtSectionCatalogItem T4GNIWU48K8(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, string? materialName, string? preferredName = null)
	{
		HtMaterialDefinition HpnGm65f8vm = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, materialName) ?? DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, new HtSectionCatalogItem
		{
			MaterialName = "B25"
		});
		if (!string.IsNullOrWhiteSpace(preferredName))
		{
			HtSectionCatalogItem htSectionCatalogItem = Find(yju4XAN5B8vaWQyoLta7_0, preferredName);
			if (htSectionCatalogItem != null && tDTNIhvDKXO(htSectionCatalogItem) && Near(htSectionCatalogItem.DepthH, double_0) && Qa7NIDF5XZp(htSectionCatalogItem.MaterialName, HpnGm65f8vm.Name))
			{
				return htSectionCatalogItem;
			}
		}
		HtSectionCatalogItem htSectionCatalogItem2 = yju4XAN5B8vaWQyoLta7_0.Sections.FirstOrDefault((HtSectionCatalogItem s) => tDTNIhvDKXO(s) && Near(s.DepthH, double_0) && Qa7NIDF5XZp(s.MaterialName, HpnGm65f8vm.Name));
		if (htSectionCatalogItem2 == null)
		{
			string baseName = ((!string.IsNullOrWhiteSpace(preferredName)) ? preferredName.Trim() : ("W" + RDUNIrcVDmC(double_0)));
			HtSectionCatalogItem htSectionCatalogItem3 = new HtSectionCatalogItem
			{
				SectionName = UniqueName(yju4XAN5B8vaWQyoLta7_0, baseName, HpnGm65f8vm.Name),
				Type = "Wall",
				ShapeType = HtSectionShapeType.Wall,
				MaterialKind = Bc4NIJGnYCY(HpnGm65f8vm),
				MaterialName = HpnGm65f8vm.Name,
				ConcreteMaterial = HpnGm65f8vm.DisplayName,
				WidthB = 1000.0,
				DepthH = Math.Round(double_0, 1)
			};
			yju4XAN5B8vaWQyoLta7_0.Sections.Add(htSectionCatalogItem3);
			return htSectionCatalogItem3;
		}
		return htSectionCatalogItem2;
	}

	public static HtSectionCatalogItem QugNI8x2rLb(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0, string? materialName)
	{
		HtMaterialDefinition htMaterialDefinition2 = qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, materialName);
		if (htMaterialDefinition2 != null && !Qa7NIDF5XZp(htSectionCatalogItem_0.MaterialName, htMaterialDefinition2.Name))
		{
			if (!IsSlab(htSectionCatalogItem_0))
			{
				if (tDTNIhvDKXO(htSectionCatalogItem_0))
				{
					return T4GNIWU48K8(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0.DepthH, htMaterialDefinition2.Name);
				}
				HtSectionCatalogItem NkXGmXJQKf5 = e4dNI5pi5FA(htSectionCatalogItem_0);
				NkXGmXJQKf5.MaterialName = htMaterialDefinition2.Name;
				HtSectionCatalogItem htSectionCatalogItem = yju4XAN5B8vaWQyoLta7_0.Sections.FirstOrDefault((HtSectionCatalogItem s) => x52NI6jAxms(s, NkXGmXJQKf5) && TNUNIQ8dT88(s, htSectionCatalogItem_0.Type));
				if (htSectionCatalogItem == null)
				{
					string text = htSectionCatalogItem_0.SectionName;
					string text2 = "-" + j8mNIX9qgUK(htSectionCatalogItem_0.MaterialName);
					if (text.EndsWith(text2, StringComparison.OrdinalIgnoreCase) && text.Length > text2.Length)
					{
						text = text.Substring(0, text.Length - text2.Length);
					}
					NkXGmXJQKf5.SectionName = ((Find(yju4XAN5B8vaWQyoLta7_0, text) != null) ? UniqueName(yju4XAN5B8vaWQyoLta7_0, text + "-" + j8mNIX9qgUK(htMaterialDefinition2.Name), null) : text);
					NkXGmXJQKf5.MaterialKind = Bc4NIJGnYCY(htMaterialDefinition2);
					NkXGmXJQKf5.ConcreteMaterial = htMaterialDefinition2.DisplayName;
					NkXGmXJQKf5.Count = 0;
					yju4XAN5B8vaWQyoLta7_0.Sections.Add(NkXGmXJQKf5);
					return NkXGmXJQKf5;
				}
				return htSectionCatalogItem;
			}
			return aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0.DepthH, htMaterialDefinition2.Name);
		}
		return htSectionCatalogItem_0;
	}

	private static HtSectionCatalogItem e4dNI5pi5FA(HtSectionCatalogItem htSectionCatalogItem_0)
	{
		return new HtSectionCatalogItem
		{
			SectionName = htSectionCatalogItem_0.SectionName,
			Type = htSectionCatalogItem_0.Type,
			ShapeType = htSectionCatalogItem_0.ShapeType,
			MaterialKind = htSectionCatalogItem_0.MaterialKind,
			MaterialName = htSectionCatalogItem_0.MaterialName,
			ConcreteMaterial = htSectionCatalogItem_0.ConcreteMaterial,
			WidthB = htSectionCatalogItem_0.WidthB,
			DepthH = htSectionCatalogItem_0.DepthH,
			FlangeTf = htSectionCatalogItem_0.FlangeTf,
			WebTw = htSectionCatalogItem_0.WebTw,
			DiameterD = htSectionCatalogItem_0.DiameterD,
			WallThicknessT = htSectionCatalogItem_0.WallThicknessT,
			SeparationS = htSectionCatalogItem_0.SeparationS
		};
	}

	public static bool AniNIuOVB1x(string? string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		Match match = dYhNyVP0VWe.Match(string_0);
		if (match.Success)
		{
			if (!double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double_0) || !double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double_1) || !(double_0 > 0.0))
			{
				return false;
			}
			return double_1 > 0.0;
		}
		return false;
	}

	public static string[] UmJNI1r88vu(string? text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			Match match = LCFNynr48WB.Match(text);
			if (!match.Success)
			{
				return new string[0];
			}
			return new string[2]
			{
				match.Groups[1].Value,
				match.Groups[2].Value
			};
		}
		return new string[0];
	}

	public static bool Ov2NI70eE4Q(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string? input, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		HtSectionCatalogItem htSectionCatalogItem = Find(yju4XAN5B8vaWQyoLta7_0, input);
		if (htSectionCatalogItem == null)
		{
			if (!AniNIuOVB1x(input, out var double_2, out var double_3))
			{
				return false;
			}
			double_0 = double_2 / 1000.0;
			double_1 = double_3 / 1000.0;
			return true;
		}
		UgINIqJjU2g(htSectionCatalogItem, out double_0, out double_1);
		if (!(double_0 > 0.0))
		{
			return false;
		}
		return double_1 > 0.0;
	}

	public static HtSectionCatalogItem? Ed0NIOtk6c0(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string? input, string? currentMaterialName, out string string_1)
	{
		string_1 = string.Empty;
		string text = (input ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			string_1 = "Chưa chọn tiết diện.";
			return null;
		}
		HtSectionCatalogItem htSectionCatalogItem = Find(yju4XAN5B8vaWQyoLta7_0, text);
		if (htSectionCatalogItem == null)
		{
			int num = text.IndexOf('·');
			if (num > 0)
			{
				htSectionCatalogItem = Find(yju4XAN5B8vaWQyoLta7_0, text.Substring(0, num));
			}
		}
		if (Qa7NIDF5XZp(string_0, "Wall"))
		{
			if (htSectionCatalogItem != null)
			{
				if (!tDTNIhvDKXO(htSectionCatalogItem))
				{
					string_1 = "'" + htSectionCatalogItem.SectionName + "' khong phai tiet dien vach.";
					return null;
				}
				return htSectionCatalogItem;
			}
			string text2 = text;
			if (text2.StartsWith("W", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(1).Trim();
			}
			if (text2.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(0, text2.Length - 2).Trim();
			}
			if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				string_1 = "Khong co tiet dien vach '" + text + "' trong danh muc. Nhap chieu day mm, vi du 200 hoac W200.";
				return null;
			}
			if (result < 50.0 || result > 3000.0)
			{
				string_1 = "Chieu day vach " + text + " khong hop le - nhap theo mm (50..3000), vi du 200 hoac W200.";
				return null;
			}
			return T4GNIWU48K8(yju4XAN5B8vaWQyoLta7_0, result, currentMaterialName);
		}
		if (htSectionCatalogItem == null)
		{
			if (!AniNIuOVB1x(text, out var double_, out var double_2))
			{
				string_1 = "Không có tiết diện '" + text + "' trong danh mục. Chọn tiết diện có sẵn hoặc nhập bxh (mm), ví dụ 300x600.";
				return null;
			}
			if (!(double_ < 50.0) && !(double_2 < 50.0) && double_ <= 5000.0 && !(double_2 > 5000.0))
			{
				return JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, string_0, double_, double_2, currentMaterialName);
			}
			string_1 = "Kích thước " + text + " không hợp lệ — nhập theo mm, ví dụ 300x600.";
			return null;
		}
		if (IsSlab(htSectionCatalogItem) || tDTNIhvDKXO(htSectionCatalogItem))
		{
			string_1 = $"'{htSectionCatalogItem.SectionName}' la tiet dien {((!IsSlab(htSectionCatalogItem)) ? "vach" : "san")}, khong dung duoc cho dam / cot.";
			return null;
		}
		return htSectionCatalogItem;
	}

	private static void UgINIqJjU2g(HtSectionCatalogItem htSectionCatalogItem_0, out double double_0, out double double_1)
	{
		if (UjkNIwI4qup(htSectionCatalogItem_0))
		{
			double num = ((htSectionCatalogItem_0.DiameterD <= 0.0) ? htSectionCatalogItem_0.WidthB : htSectionCatalogItem_0.DiameterD);
			double_0 = num / 1000.0;
			double_1 = num / 1000.0;
		}
		else
		{
			double_0 = htSectionCatalogItem_0.WidthB / 1000.0;
			double_1 = htSectionCatalogItem_0.DepthH / 1000.0;
		}
	}

	private static void Apply(HtFemEngine e, HtBeam b, HtSectionCatalogItem s)
	{
		UgINIqJjU2g(s, out var double_, out var double_2);
		b.SectionItem = s;
		b.SectionName = s.SectionName;
		b.Width = double_;
		b.Height = double_2;
		b.E = DMNNIvv6F6B(e, s).E;
	}

	private static void Apply(HtFemEngine e, HtColumn c, HtSectionCatalogItem s)
	{
		UgINIqJjU2g(s, out var double_, out var double_2);
		c.SectionItem = s;
		c.SectionName = s.SectionName;
		c.Width = double_;
		c.Height = double_2;
		c.E = DMNNIvv6F6B(e, s).E;
	}

	private static void Apply(HtFemEngine e, HtSlab sl, HtSectionCatalogItem s)
	{
		sl.SectionItem = s;
		sl.SectionName = s.SectionName;
		sl.Thickness = s.DepthH / 1000.0;
		sl.E = DMNNIvv6F6B(e, s).E;
	}

	private static void Apply(HtFemEngine e, HtWall w, HtSectionCatalogItem s)
	{
		HtMaterialDefinition htMaterialDefinition2 = DMNNIvv6F6B(e, s);
		w.SectionItem = s;
		w.SectionName = s.SectionName;
		w.Thickness = s.DepthH / 1000.0;
		w.E = htMaterialDefinition2.E;
		w.Nu = htMaterialDefinition2.Nu;
		w.WeightDensity = htMaterialDefinition2.Density;
	}

	public static void Assign(HtFemEngine e, HtBeam b, HtSectionCatalogItem s)
	{
		Apply(e, b, rmiNIfyS0m7(e, s));
	}

	public static void Assign(HtFemEngine e, HtColumn c, HtSectionCatalogItem s)
	{
		Apply(e, c, rmiNIfyS0m7(e, s));
	}

	public static void Assign(HtFemEngine e, HtSlab sl, HtSectionCatalogItem s)
	{
		Apply(e, sl, rmiNIfyS0m7(e, s));
	}

	public static void Assign(HtFemEngine e, HtWall w, HtSectionCatalogItem s)
	{
		Apply(e, w, rmiNIfyS0m7(e, s));
	}

	public static void D6mNIgOuPbF(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtBeam htBeam_0, HtMaterialDefinition htMaterialDefinition_0)
	{
		if (htBeam_0.IsNullSection)
		{
			htBeam_0.E = htMaterialDefinition_0.E;
			return;
		}
		HtSectionCatalogItem htSectionCatalogItem_ = ((htBeam_0.SectionItem == null) ? F7tNIdv9XFp(yju4XAN5B8vaWQyoLta7_0, "Beam", htBeam_0.SectionName, htBeam_0.Width, htBeam_0.Height, htBeam_0.E, 0.22, 0.4, null, htBeam_0.Name) : rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, htBeam_0.SectionItem));
		Apply(yju4XAN5B8vaWQyoLta7_0, htBeam_0, QugNI8x2rLb(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_, htMaterialDefinition_0.Name));
	}

	public static void hNHNIaUTHOP(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtColumn htColumn_0, HtMaterialDefinition htMaterialDefinition_0)
	{
		HtSectionCatalogItem htSectionCatalogItem_ = ((htColumn_0.SectionItem != null) ? rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, htColumn_0.SectionItem) : F7tNIdv9XFp(yju4XAN5B8vaWQyoLta7_0, "Column", htColumn_0.SectionName, htColumn_0.Width, htColumn_0.Height, htColumn_0.E, 0.22, 0.35, null, htColumn_0.Name));
		Apply(yju4XAN5B8vaWQyoLta7_0, htColumn_0, QugNI8x2rLb(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_, htMaterialDefinition_0.Name));
	}

	public static void hKjNIK8iULA(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSlab htSlab_0, HtMaterialDefinition htMaterialDefinition_0)
	{
		if (htSlab_0.Thickness > 0.01)
		{
			double double_ = ((htSlab_0.Thickness <= 0.0) ? 0.12 : htSlab_0.Thickness) * 1000.0;
			Apply(yju4XAN5B8vaWQyoLta7_0, htSlab_0, aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, double_, htMaterialDefinition_0.Name));
		}
	}

	public static void uWXNIE3o7ny(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtWall htWall_0, HtMaterialDefinition htMaterialDefinition_0)
	{
		double double_ = ((htWall_0.Thickness <= 0.0) ? 0.2 : htWall_0.Thickness) * 1000.0;
		Apply(yju4XAN5B8vaWQyoLta7_0, htWall_0, T4GNIWU48K8(yju4XAN5B8vaWQyoLta7_0, double_, htMaterialDefinition_0.Name));
	}

	public static bool eZ4NI4fVOeB(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem? s, HtMaterialDefinition htMaterialDefinition_0)
	{
		if (s == null)
		{
			return true;
		}
		return IsSteel(DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, s)) == IsSteel(htMaterialDefinition_0);
	}

	public static int hUBNIofbGs0(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0)
	{
		int num = 0;
		foreach (HtBeam item in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam x) => x.SectionItem == htSectionCatalogItem_0))
		{
			Apply(yju4XAN5B8vaWQyoLta7_0, item, htSectionCatalogItem_0);
			num++;
		}
		foreach (HtColumn item2 in yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn x) => x.SectionItem == htSectionCatalogItem_0))
		{
			Apply(yju4XAN5B8vaWQyoLta7_0, item2, htSectionCatalogItem_0);
			num++;
		}
		foreach (HtSlab item3 in yju4XAN5B8vaWQyoLta7_0.Slabs.Where((HtSlab x) => x.SectionItem == htSectionCatalogItem_0))
		{
			Apply(yju4XAN5B8vaWQyoLta7_0, item3, htSectionCatalogItem_0);
			num++;
		}
		foreach (HtWall item4 in yju4XAN5B8vaWQyoLta7_0.Walls.Where((HtWall x) => x.SectionItem == htSectionCatalogItem_0))
		{
			Apply(yju4XAN5B8vaWQyoLta7_0, item4, htSectionCatalogItem_0);
			num++;
		}
		return num;
	}

	public static int GqpNIk74wRF(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0)
	{
		return Enumerable.Count(yju4XAN5B8vaWQyoLta7_0.Beams, (HtBeam x) => x.SectionItem == htSectionCatalogItem_0) + Enumerable.Count(yju4XAN5B8vaWQyoLta7_0.Columns, (HtColumn x) => x.SectionItem == htSectionCatalogItem_0) + Enumerable.Count(yju4XAN5B8vaWQyoLta7_0.Slabs, (HtSlab x) => x.SectionItem == htSectionCatalogItem_0) + Enumerable.Count(yju4XAN5B8vaWQyoLta7_0.Walls, (HtWall x) => x.SectionItem == htSectionCatalogItem_0);
	}

	public static bool TsxNIAtNquo(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0, out string string_0)
	{
		string_0 = string.Empty;
		int num = GqpNIk74wRF(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0);
		if (num <= 0)
		{
			yju4XAN5B8vaWQyoLta7_0.Sections.Remove(htSectionCatalogItem_0);
			return true;
		}
		string_0 = $"Tiết diện {htSectionCatalogItem_0.SectionName} đang được {num} cấu kiện sử dụng — gán tiết diện khác cho chúng trước khi xóa.";
		return false;
	}

	public static void HZHNIFNvIjl(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string? concreteName)
	{
		string name = (qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, concreteName) ?? DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, new HtSectionCatalogItem
		{
			MaterialName = "B25"
		})).Name;
		if (!yju4XAN5B8vaWQyoLta7_0.Sections.Any((HtSectionCatalogItem s) => !IsSlab(s) && TNUNIQ8dT88(s, "Beam")))
		{
			double[][] array = new double[4][]
			{
				new double[2] { 200.0, 300.0 },
				new double[2] { 220.0, 400.0 },
				new double[2] { 220.0, 500.0 },
				new double[2] { 300.0, 600.0 }
			};
			foreach (double[] array2 in array)
			{
				JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, "Beam", array2[0], array2[1], name);
			}
		}
		if (!yju4XAN5B8vaWQyoLta7_0.Sections.Any((HtSectionCatalogItem s) => !IsSlab(s) && TNUNIQ8dT88(s, "Column")))
		{
			double[][] array = new double[4][]
			{
				new double[2] { 220.0, 220.0 },
				new double[2] { 220.0, 300.0 },
				new double[2] { 300.0, 300.0 },
				new double[2] { 400.0, 400.0 }
			};
			foreach (double[] array3 in array)
			{
				JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, "Column", array3[0], array3[1], name);
			}
		}
	}

	private static bool YuLNIY5W4LR(HtSectionCatalogItem htSectionCatalogItem_0, double double_0, double double_1)
	{
		if (!UjkNIwI4qup(htSectionCatalogItem_0))
		{
			if (!Near(htSectionCatalogItem_0.WidthB, double_0 * 1000.0))
			{
				return false;
			}
			return Near(htSectionCatalogItem_0.DepthH, double_1 * 1000.0);
		}
		return true;
	}

	private static HtSectionCatalogItem F7tNIdv9XFp(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string? name, double double_0, double double_1, double double_2, double double_3, double double_4, LoadAssignmentResult? rep, string string_1)
	{
		HtSectionCatalogItem htSectionCatalogItem = Find(yju4XAN5B8vaWQyoLta7_0, name);
		if (htSectionCatalogItem != null && IsSlab(htSectionCatalogItem))
		{
			htSectionCatalogItem = null;
		}
		bool flag = false;
		if (htSectionCatalogItem != null)
		{
			if (YuLNIY5W4LR(htSectionCatalogItem, double_0, double_1) || !(double_0 > 0.0) || double_1 <= 0.0)
			{
				HtMaterialDefinition htMaterialDefinition2 = DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem);
				if (!(double_2 > 0.0) || !(Math.Abs(double_2 - htMaterialDefinition2.E) >= 100000.0))
				{
					return htSectionCatalogItem;
				}
				return QugNI8x2rLb(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem, X7yNIBsA20Z(yju4XAN5B8vaWQyoLta7_0, double_2, null).Name);
			}
			flag = true;
			rep?.Warnings.Add($"{string_1}: tên tiết diện '{name}' không khớp kích thước đã lưu {RDUNIrcVDmC(double_0 * 1000.0)}x{RDUNIrcVDmC(double_1 * 1000.0)} mm — giữ kích thước đã lưu, cần kiểm tra lại.");
		}
		double num = ((double_0 <= 0.0) ? double_3 : double_0);
		double num2 = ((!(double_1 <= 0.0)) ? double_1 : double_4);
		if (!(double_0 > 0.0) || double_1 <= 0.0)
		{
			rep?.Warnings.Add($"{string_1}: thiếu kích thước tiết diện — tạm dùng {RDUNIrcVDmC(num * 1000.0)}x{RDUNIrcVDmC(num2 * 1000.0)} mm.");
		}
		HtMaterialDefinition htMaterialDefinition3 = X7yNIBsA20Z(yju4XAN5B8vaWQyoLta7_0, double_2, null);
		string preferredName = ((!flag && !string.IsNullOrWhiteSpace(name)) ? name : null);
		return JvJNIyWRyrT(yju4XAN5B8vaWQyoLta7_0, string_0, num * 1000.0, num2 * 1000.0, htMaterialDefinition3.Name, preferredName);
	}

	private static void gqZNIpRXmwO(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		List<HtBeam> list = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => b.SectionItem == null && !b.IsNullSection && !string.IsNullOrWhiteSpace(b.SectionName)).ToList();
		List<HtColumn> list2 = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.SectionItem == null && !string.IsNullOrWhiteSpace(c.SectionName)).ToList();
		if (list.Count == 0 && list2.Count == 0)
		{
			return;
		}
		foreach (HtSectionCatalogItem s in yju4XAN5B8vaWQyoLta7_0.Sections.Where((HtSectionCatalogItem x) => !IsSlab(x) && !tDTNIhvDKXO(x)).ToList())
		{
			if (GqpNIk74wRF(yju4XAN5B8vaWQyoLta7_0, s) > 0)
			{
				continue;
			}
			List<double> list3 = (from v in (from b in list
					where Qa7NIDF5XZp(b.SectionName, s.SectionName) && YuLNIY5W4LR(s, b.Width, b.Height)
					select b.E).Concat(from c in list2
					where Qa7NIDF5XZp(c.SectionName, s.SectionName) && YuLNIY5W4LR(s, c.Width, c.Height)
					select c.E)
				where v > 0.0
				select Math.Round(v / 100000.0)).Distinct().ToList();
			if (list3.Count == 1)
			{
				double num = list3[0] * 100000.0;
				if (!(Math.Abs(DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, s).E - num) < 100000.0))
				{
					HtMaterialDefinition htMaterialDefinition2 = X7yNIBsA20Z(yju4XAN5B8vaWQyoLta7_0, num, null);
					s.MaterialName = htMaterialDefinition2.Name;
					s.MaterialKind = Bc4NIJGnYCY(htMaterialDefinition2);
					s.ConcreteMaterial = htMaterialDefinition2.DisplayName;
				}
			}
		}
	}

	public static LoadAssignmentResult SSBNItimGwo(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		LoadAssignmentResult loadAssignmentResult = new LoadAssignmentResult();
		DTRNIPNUej2(yju4XAN5B8vaWQyoLta7_0);
		gqZNIpRXmwO(yju4XAN5B8vaWQyoLta7_0);
		int count = yju4XAN5B8vaWQyoLta7_0.Sections.Count;
		foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			if (!beam.IsNullSection)
			{
				if (beam.SectionItem != null)
				{
					Apply(yju4XAN5B8vaWQyoLta7_0, beam, rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, beam.SectionItem));
					continue;
				}
				Apply(yju4XAN5B8vaWQyoLta7_0, beam, F7tNIdv9XFp(yju4XAN5B8vaWQyoLta7_0, "Beam", beam.SectionName, beam.Width, beam.Height, beam.E, 0.22, 0.4, loadAssignmentResult, "Dầm " + beam.Name));
				loadAssignmentResult.Assigned++;
			}
		}
		foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			if (column.SectionItem == null)
			{
				Apply(yju4XAN5B8vaWQyoLta7_0, column, F7tNIdv9XFp(yju4XAN5B8vaWQyoLta7_0, "Column", column.SectionName, column.Width, column.Height, column.E, 0.22, 0.35, loadAssignmentResult, "Cột " + column.Name));
				loadAssignmentResult.Assigned++;
			}
			else
			{
				Apply(yju4XAN5B8vaWQyoLta7_0, column, rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, column.SectionItem));
			}
		}
		foreach (HtSlab slab in yju4XAN5B8vaWQyoLta7_0.Slabs)
		{
			if (slab.Thickness > 0.01)
			{
				if (slab.SectionItem != null && IsSlab(slab.SectionItem))
				{
					Apply(yju4XAN5B8vaWQyoLta7_0, slab, rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, slab.SectionItem));
					continue;
				}
				double double_ = ((slab.Thickness <= 0.0) ? 0.12 : slab.Thickness) * 1000.0;
				Apply(yju4XAN5B8vaWQyoLta7_0, slab, aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, double_, X7yNIBsA20Z(yju4XAN5B8vaWQyoLta7_0, slab.E, null).Name));
				loadAssignmentResult.Assigned++;
			}
			else
			{
				slab.SectionItem = null;
				slab.SectionName = string.Empty;
			}
		}
		foreach (HtWall wall in yju4XAN5B8vaWQyoLta7_0.Walls)
		{
			if (wall.SectionItem == null || !tDTNIhvDKXO(wall.SectionItem))
			{
				double double_2 = ((wall.Thickness <= 0.0) ? 0.2 : wall.Thickness) * 1000.0;
				Apply(yju4XAN5B8vaWQyoLta7_0, wall, T4GNIWU48K8(yju4XAN5B8vaWQyoLta7_0, double_2, X7yNIBsA20Z(yju4XAN5B8vaWQyoLta7_0, wall.E, null).Name, (!string.IsNullOrWhiteSpace(wall.SectionName)) ? wall.SectionName : null));
				loadAssignmentResult.Assigned++;
			}
			else
			{
				Apply(yju4XAN5B8vaWQyoLta7_0, wall, rmiNIfyS0m7(yju4XAN5B8vaWQyoLta7_0, wall.SectionItem));
			}
		}
		foreach (HtSectionCatalogItem item in yju4XAN5B8vaWQyoLta7_0.Sections.Where((HtSectionCatalogItem x) => swfNIGnE6uW(x) && !IsSlab(x) && !tDTNIhvDKXO(x)))
		{
			string[] array = UmJNI1r88vu(item.SectionName);
			if (array.Length == 2 && double.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && (!Near(result, item.WidthB) || !Near(result2, item.DepthH)))
			{
				loadAssignmentResult.Warnings.Add($"Tiết diện '{item.SectionName}' có kích thước thực {RDUNIrcVDmC(item.WidthB)}x{RDUNIrcVDmC(item.DepthH)} mm, khác với tên.");
			}
		}
		loadAssignmentResult.Created = yju4XAN5B8vaWQyoLta7_0.Sections.Count - count;
		return loadAssignmentResult;
	}

	public static FemSectionProperties s5aNIzVDgmJ(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0, bool bool_0)
	{
		HtMaterialDefinition htMaterialDefinition2 = DMNNIvv6F6B(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0);
		bool flag = IsSteel(htMaterialDefinition2);
		double num;
		if (htMaterialDefinition2.E <= 0.0)
		{
			num = ((!flag) ? 30000000.0 : 206000000.0);
		}
		else
		{
			num = htMaterialDefinition2.E;
		}
		double num2;
		if (!(htMaterialDefinition2.Nu <= 0.0) && !(htMaterialDefinition2.Nu >= 0.5))
		{
			num2 = htMaterialDefinition2.Nu;
		}
		else
		{
			num2 = ((!flag) ? 0.2 : 0.3);
		}
		double num3;
		if (htMaterialDefinition2.Density <= 0.0)
		{
			num3 = (flag ? 78.5 : 25.0);
		}
		else
		{
			num3 = htMaterialDefinition2.Density;
		}
		if (!swfNIGnE6uW(htSectionCatalogItem_0))
		{
			FemSectionProperties femSectionProperties = FemSectionProperties.AsUNSPNAsY6(htSectionCatalogItem_0, num, num2, num3);
			if (bool_0)
			{
				double wMcNSRbV6Mc = femSectionProperties.wMcNSRbV6Mc;
				femSectionProperties.wMcNSRbV6Mc = femSectionProperties.VAmNSJx4uZF;
				femSectionProperties.VAmNSJx4uZF = wMcNSRbV6Mc;
				double g3vNSvF7f4u = femSectionProperties.g3vNSvF7f4u;
				femSectionProperties.g3vNSvF7f4u = femSectionProperties.nlHNSBTvD6L;
				femSectionProperties.nlHNSBTvD6L = g3vNSvF7f4u;
			}
			return femSectionProperties;
		}
		double num4 = htSectionCatalogItem_0.WidthB / 1000.0;
		double num5 = htSectionCatalogItem_0.DepthH / 1000.0;
		if (!bool_0)
		{
			return FemSectionProperties.Rectangle(num4, num5, num, num2, num3);
		}
		return FemSectionProperties.nAxNSZMl7dp(num4, num5, num, num2, num3);
	}

	static FemMaterialLibrary()
	{
		dYhNyVP0VWe = new Regex("^\\s*(\\d+(?:\\.\\d+)?)\\s*[xX\\*]\\s*(\\d+(?:\\.\\d+)?)\\s*$", RegexOptions.Compiled);
		LCFNynr48WB = new Regex("(\\d+(?:\\.\\d+)?)\\s*[xX\\*]\\s*(\\d+(?:\\.\\d+)?)", RegexOptions.Compiled);
	}

	internal static bool HpTxF86AYZfFfaapiYbm()
	{
		return U0Kq6y6AFXsU0vvPTxhi == null;
	}
}
