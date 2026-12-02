using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemSolverModel
{
	public const double Tolerance = 0.002;

	public List<FemNode> Nodes = new List<FemNode>();

	public List<FemMember> Members = new List<FemMember>();

	public List<FemPanel> Panels = new List<FemPanel>();

	public List<FemFrameLoad> Loads = new List<FemFrameLoad>();

	public List<FemPanelLoad> matNWcob2df = new List<FemPanelLoad>();

	public List<FemSupport> Supports = new List<FemSupport>();

	public List<FemSolverDiaphragm> VlXNWTSDJuM = new List<FemSolverDiaphragm>();

	public List<StoryDiaphragmLoad> hUcNW38kPi4 = new List<StoryDiaphragmLoad>();

	public List<FemModelIssue> I16NWZjLyMo = new List<FemModelIssue>();

	public int M8eNWPrEdSO = -1;

	public Dictionary<string, double> QBWNWRMVfiI = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, HtRevitLoadCombination> Combinations = new Dictionary<string, HtRevitLoadCombination>(StringComparer.OrdinalIgnoreCase);

	public List<string> Warnings = new List<string>();

	public double MeshSize = 0.5;

	public string MeshMethod = "Auto";

	public bool xOtNWJtpdEW = true;

	public bool VIDNWDrFbFJ = true;

	public double C6BNWbObYBs = 0.1;

	public double T0rNWvLPVbP = 1.2;

	public bool EbvNWBpT1N8 = true;

	public bool JcoNWGHutyX = true;

	public bool foFNWhv6yxI = true;

	public double y8KNWwmDgQF;

	public HtVec ydvNWQTuM4l;

	public HtVec jOcNW6uEPre;

	public HtVec tKwNWrUhEei;

	public HtVec DlGNWXKOoS4;

	internal static object UqtYi16F5vm6Lm88gwvU;

	public int AddNode(HtVec p, double tolerance = 0.002)
	{
		if (!p.IsFinite)
		{
			throw new InvalidOperationException("Tọa độ nút không hữu hạn.");
		}
		int num = Nodes.FindIndex((FemNode n) => (n.P - p).Length < tolerance);
		if (num < 0)
		{
			Nodes.Add(new FemNode
			{
				P = p
			});
			return Nodes.Count - 1;
		}
		return num;
	}

	public Dictionary<string, double> JbBNWj5qtRG(string string_0)
	{
		Dictionary<string, double> SkOGjzxs1ho = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> UFlGjpCTuFi = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(string_0))
		{
			if (Combinations.Count <= 0)
			{
				if (QBWNWRMVfiI.Count <= 0)
				{
					return SkOGjzxs1ho;
				}
				string_0 = QBWNWRMVfiI.Keys.First();
			}
			else
			{
				string_0 = Combinations.Keys.First();
			}
		}
		gUCNWNkJ6Py(string_0, 1.0);
		return SkOGjzxs1ho;
		void gUCNWNkJ6Py(string text, double double_3)
		{
			if (double.IsNaN(double_3) || double.IsInfinity(double_3))
			{
				throw new InvalidOperationException("Hệ số tổ hợp " + text + " không hữu hạn.");
			}
			if (!UFlGjpCTuFi.Add(text))
			{
				throw new InvalidOperationException("Tổ hợp tham chiếu vòng: " + text + ".");
			}
			if (Combinations.TryGetValue(text, out var value))
			{
				if (!string.Equals(value.Type, "Combination", StringComparison.OrdinalIgnoreCase))
				{
					string.Equals(value.Type, "0", StringComparison.OrdinalIgnoreCase);
				}
				foreach (KeyValuePair<string, double> component in value.Components)
				{
					gUCNWNkJ6Py(component.Key, double_3 * component.Value);
				}
			}
			else
			{
				SkOGjzxs1ho[text] = ((!SkOGjzxs1ho.TryGetValue(text, out var value2)) ? 0.0 : value2) + double_3;
			}
			UFlGjpCTuFi.Remove(text);
		}
	}

	internal static bool rQ4FLn6Fut8CFgS4iEF6()
	{
		return UqtYi16F5vm6Lm88gwvU == null;
	}
}
