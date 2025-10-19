using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000124 RID: 292
public class GClass388
{
	// Token: 0x1700020C RID: 524
	// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0017A6FA File Offset: 0x001788FA
	public Vector3 StartPos { get; }

	// Token: 0x060007B9 RID: 1977 RVA: 0x00285478 File Offset: 0x00283678
	public GClass388(IBot bot, Vector3 startPos)
	{
		if (!this.method_0())
		{
			return;
		}
		this.StartPos = startPos;
		this.String_0 = string.Format("ID:{0} role:{1}  startPos:{2}", bot.Id, bot.Type.ToString(), startPos);
		this.StepRecursiveState();
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x002854E4 File Offset: 0x002836E4
	public void StepRecursiveState()
	{
		if (!this.method_0())
		{
			return;
		}
		GClass387 gclass = new GClass387();
		this.Dictionary_0.Add(this.Int_0, gclass);
		this.Int_0++;
		this.Gclass387_0 = gclass;
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x0017A702 File Offset: 0x00178902
	public void LeaveRecursive(string coverFound)
	{
		if (!this.method_0())
		{
			return;
		}
		this.Gclass387_0.info = this.Gclass387_0.info + " Leave:" + coverFound;
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x00285528 File Offset: 0x00283728
	public void AddKeyInfo(string info, Func<Tuple<float, float>> getRad)
	{
		if (!this.method_0())
		{
			return;
		}
		Tuple<float, float> tuple = getRad();
		float item = tuple.Item1;
		float item2 = tuple.Item2;
		this.Gclass387_0.info = string.Format("{0} dist:{1}-{2}", info, Mathf.Sqrt(item), Mathf.Sqrt(item2));
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00285580 File Offset: 0x00283780
	public void AddGroupsAtStep(HashSet<CustomNavigationPoint> nearGroups, int level)
	{
		if (!this.method_0())
		{
			return;
		}
		foreach (CustomNavigationPoint customNavigationPoint in nearGroups)
		{
			this.Gclass387_0.Set.Add(customNavigationPoint.Id);
		}
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x002855E8 File Offset: 0x002837E8
	public void TryPrint(CustomNavigationPoint point, PointsArrayType arrayType, Vector3? pointToBeClose, CoverSearchData data, bool logAsError)
	{
		if (!this.method_0())
		{
			return;
		}
		if (point != null)
		{
			float num = Mathf.Sqrt(data.Bot.Settings.Cover.MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT);
			StringBuilder stringBuilder = new StringBuilder("\nDistance to care:");
			foreach (Vector3 vector in data.CarePositions)
			{
				float magnitude = (vector - data.CenterPos).magnitude;
				stringBuilder.Append(string.Format(" {0} pos:{1}", magnitude, vector));
			}
			stringBuilder.Append(string.Format(" minDist:{0}", num));
			stringBuilder.Append(string.Format(" UseLineCastToCover:{0}", data.UseLineCastToCover));
			stringBuilder.Append(string.Format(" UseAngCastToCover:{0}", data.UseAngCastToCover));
			string str = (data.EnvironmentId != null) ? data.EnvironmentId.Value.ToString() : "no id";
			stringBuilder.Append(" EnvId:" + str);
			if (data.Shoot2Point != null)
			{
				stringBuilder.Append(" Shoot2Point:" + data.Shoot2Point.Point.ToString() + " ");
			}
			stringBuilder.Append(" shootType:" + data.shootType.ToString() + " ");
			string text = stringBuilder.ToString();
			this.String_0 = string.Format("{0} result:{1}  arrayType:{2}  botpos:{3} pointToBeClose:{4}  {5}", new object[]
			{
				this.String_0,
				point.Id,
				arrayType.ToString(),
				data.Bot.Position,
				(pointToBeClose != null) ? pointToBeClose.Value.ToString() : "null",
				text
			});
		}
		StringBuilder stringBuilder2 = new StringBuilder(this.String_0);
		foreach (KeyValuePair<int, GClass387> keyValuePair in this.Dictionary_0)
		{
			stringBuilder2.Append(string.Format("\nKey: {0}   Reason:{1}[", keyValuePair.Key, keyValuePair.Value.info));
			foreach (int num2 in keyValuePair.Value.Set)
			{
				stringBuilder2.Append(string.Format(",{0}", num2));
			}
			stringBuilder2.Append(",]");
		}
		string str2 = stringBuilder2.ToString();
		string message = "Ids:" + str2;
		if (logAsError)
		{
			Debug.LogError(message);
		}
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x0017A72E File Offset: 0x0017892E
	public bool method_0()
	{
		return GClass398.Instance.IsTraceEnable();
	}

	// Token: 0x040006E6 RID: 1766
	[NonSerialized]
	public Dictionary<int, GClass387> Dictionary_0 = new Dictionary<int, GClass387>();

	// Token: 0x040006E7 RID: 1767
	[NonSerialized]
	public int Int_0;

	// Token: 0x040006E8 RID: 1768
	[NonSerialized]
	public GClass387 Gclass387_0;

	// Token: 0x040006E9 RID: 1769
	[NonSerialized]
	public string String_0;

	// Token: 0x040006EA RID: 1770
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;
}
