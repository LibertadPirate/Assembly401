using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000100 RID: 256
public class GClass380 : GClass379
{
	// Token: 0x060006E9 RID: 1769 RVA: 0x0028228C File Offset: 0x0028048C
	public static GroupPoint GetStartPoint(IBot bot, Vector3 pos, out string replaceInfo)
	{
		CustomNavigationPoint lastCover = bot.LastCover;
		replaceInfo = "";
		if (lastCover != null)
		{
			Vector3 vector = lastCover.Position - pos;
			if (Mathf.Abs(vector.y) < 1f && vector.sqrMagnitude < 16f)
			{
				return lastCover.GroupPoint;
			}
		}
		NavGraphVoxelSimple voxelSafe = bot.GetVoxelSafe(pos);
		int connectionGroupId = bot.ConnectionGroupId;
		bool withFoliage = bot.Type != WildSpawnType.assault && bot.Type != WildSpawnType.assaultGroup;
		GroupPoint closestsPointVoxelesExtended = bot.GetClosestsPointVoxelesExtended(pos, 1, connectionGroupId, withFoliage);
		if (closestsPointVoxelesExtended != null)
		{
			return closestsPointVoxelesExtended;
		}
		GroupPoint groupPoint = voxelSafe.PointStartSearch;
		if (groupPoint == null || groupPoint.ConnectionGroup != connectionGroupId)
		{
			if (lastCover != null && lastCover.GroupPoint.ConnectionGroup == connectionGroupId)
			{
				groupPoint = lastCover.GroupPoint;
			}
			if (groupPoint == null || groupPoint.ConnectionGroup != connectionGroupId)
			{
				using (List<GroupPoint>.Enumerator enumerator = voxelSafe.Points.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.ConnectionGroup == connectionGroupId)
						{
							break;
						}
					}
				}
			}
			if (groupPoint == null || groupPoint.ConnectionGroup != connectionGroupId)
			{
				groupPoint = GClass380.FoundStartPointExtended(bot, pos);
			}
			if (groupPoint == null || groupPoint.ConnectionGroup != connectionGroupId)
			{
				groupPoint = bot.GetClosest(pos, connectionGroupId);
			}
			if (groupPoint == null)
			{
			}
		}
		return groupPoint;
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x002823E0 File Offset: 0x002805E0
	public CustomNavigationPoint GetClosestPoint(BotOwner bot, Vector3 pos, bool noRestrictions, [CanBeNull] Func<GroupPoint, bool> goodFunc, bool printErrorLogsIfFail, int maxIterations = 1000)
	{
		int connectionGroupId = bot.StartCorePoint.ConnectionGroupId;
		string text;
		GroupPoint startPoint = GClass380.GetStartPoint(bot.CoverSearchInfo, pos, out text);
		bool flag = GClass398.Instance.IsTraceEnable();
		this.Gclass368_0.Clear();
		this.HashSet_0.Clear();
		this.GroupPoint_0 = null;
		this.Float_0 = float.MaxValue;
		this.Int_0 = 0;
		int num = 0;
		this.Bool_0 = (GClass398.Instance.IsTraceEnable() && DebugBotData.UseDebugData && DebugBotData.Instance.DebugCoverLogs);
		this.StringBuilder_0 = new StringBuilder();
		if (this.Bool_0)
		{
			this.method_7(string.Format("botid:{0}  {1}  at start pos:{2}  botPos:{3} ", new object[]
			{
				bot.Id,
				bot.Profile.Info.Settings.Role.ToString(),
				pos,
				bot.Position
			}), false);
		}
		if (goodFunc == null)
		{
			noRestrictions = true;
		}
		if (startPoint != null)
		{
			if (printErrorLogsIfFail || flag)
			{
				string.Format("Start point id:{0}  pos:{1}", startPoint.Id, startPoint.Position);
			}
			if (startPoint.IsFreeById(bot.Id) && !startPoint.IsSpotted && (noRestrictions || goodFunc(startPoint)))
			{
				CustomNavigationPoint byId = startPoint.GetById(bot.Id);
				if (flag)
				{
					this.method_5(pos, bot, byId);
				}
				return byId;
			}
			CustomNavigationPoint closestPoint;
			if (this.method_8(bot, pos, false, goodFunc, startPoint, maxIterations, out closestPoint, ref num))
			{
				if (flag)
				{
					this.method_5(pos, bot, closestPoint);
				}
				return closestPoint;
			}
		}
		if (this.GroupPoint_0 != null)
		{
			return this.GroupPoint_0.GetById(bot.Id);
		}
		if (!noRestrictions)
		{
			CustomNavigationPoint closestPoint = this.GetClosestPoint(bot, pos, true, null, false, 1000);
			if (closestPoint != null)
			{
				if (flag)
				{
					this.method_5(pos, bot, closestPoint);
				}
				return closestPoint;
			}
		}
		return null;
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x002825BC File Offset: 0x002807BC
	public static GroupPoint FoundStartPointExtended(IBot bot, Vector3 pos)
	{
		for (int i = 2; i < 10; i++)
		{
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in bot.GetVoxelesExtended(pos, i, false))
			{
				using (List<GroupPoint>.Enumerator enumerator2 = navGraphVoxelSimple.Points.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.ConnectionGroup == bot.ConnectionGroupId)
						{
							return navGraphVoxelSimple.PointStartSearch;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0017A0A0 File Offset: 0x001782A0
	public void method_5(Vector3 startPos, BotOwner bot, CustomNavigationPoint taken)
	{
		if (bot != null)
		{
			bot.CoverSearchInfo.SetLastSearchClosestsDebug(this.Gclass368_0, startPos, taken);
		}
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x00282674 File Offset: 0x00280874
	public GroupPointSearchData method_6(GroupPoint groupP, Vector3 targetPos)
	{
		if (this.HashSet_0.Contains(groupP.Id))
		{
			return null;
		}
		float power = 1f / (groupP.Position - targetPos).sqrMagnitude;
		GroupPointSearchData groupPointSearchData = new GroupPointSearchData(groupP, power);
		this.Gclass368_0.Add(groupPointSearchData);
		if (this.Bool_0)
		{
			this.method_7(string.Format(" add:{0} ", groupP.Id), false);
		}
		return groupPointSearchData;
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x002826EC File Offset: 0x002808EC
	public void method_7(string info, bool withLine = false)
	{
		try
		{
			if (withLine)
			{
				this.StringBuilder_0.AppendLine(info);
			}
			else
			{
				this.StringBuilder_0.Append(info);
			}
		}
		catch (Exception)
		{
			this.Bool_0 = false;
		}
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x00282734 File Offset: 0x00280934
	public bool method_8(BotOwner bot, Vector3 pos, bool noRestrictions, Func<GroupPoint, bool> goodFunc, GroupPoint curUsingPoint, int maxIterations, out CustomNavigationPoint customNavigationPoint, ref int deepCheck)
	{
		if (this.Bool_0)
		{
			this.method_7("", true);
		}
		this.Int_0++;
		if (this.Int_0 > maxIterations || this.Int_0 > 1000)
		{
			if (this.Bool_0)
			{
				this.method_7(" tooMuch iterations", false);
			}
			customNavigationPoint = null;
			return false;
		}
		deepCheck++;
		if (this.method_6(curUsingPoint, pos) == null)
		{
			if (this.Gclass368_0.Count > 0)
			{
				GroupPointSearchData groupPointSearchData = this.Gclass368_0.TakeFirstAndRemove();
				return this.method_8(bot, pos, noRestrictions, goodFunc, groupPointSearchData.Point, maxIterations, out customNavigationPoint, ref deepCheck);
			}
			if (this.Bool_0)
			{
				this.method_7(string.Format(" dataToCheck == null. _list:{0}", this.Gclass368_0.Count), false);
			}
			customNavigationPoint = null;
			return false;
		}
		else
		{
			if (curUsingPoint == null)
			{
				customNavigationPoint = null;
				return false;
			}
			if (noRestrictions || goodFunc == null || goodFunc(curUsingPoint))
			{
				if (noRestrictions)
				{
					customNavigationPoint = curUsingPoint.GetById(bot.Id);
					return true;
				}
				if (curUsingPoint.IsFreeById(bot.Id))
				{
					customNavigationPoint = curUsingPoint.GetById(bot.Id);
					return true;
				}
			}
			if (!curUsingPoint.IsSpotted && curUsingPoint.IsFreeById(bot.Id))
			{
				float num = Mathf.Abs(49f - (curUsingPoint.Position - pos).sqrMagnitude);
				if (num < this.Float_0)
				{
					this.Float_0 = num;
					this.GroupPoint_0 = curUsingPoint;
				}
			}
			this.HashSet_0.Add(curUsingPoint.Id);
			if (this.Bool_0)
			{
				this.method_7(string.Format(" add from Neigh:{0}(", curUsingPoint.NeighbourhoodsWays.Count), false);
			}
			foreach (GroupPointWay groupPointWay in curUsingPoint.NeighbourhoodsWays)
			{
				GroupPoint target = groupPointWay.Target;
				this.method_6(target, pos);
			}
			if (this.Bool_0)
			{
				this.method_7(string.Format(" ) _list:{0}", this.Gclass368_0.Count), false);
			}
			if (this.Gclass368_0.Count == 0)
			{
				customNavigationPoint = null;
				return false;
			}
			GroupPointSearchData groupPointSearchData2 = this.Gclass368_0.TakeFirstAndRemove();
			if (this.Bool_0)
			{
				this.method_7(string.Format(" take from:{0} ", groupPointSearchData2.Point.Id), false);
			}
			return this.method_8(bot, pos, noRestrictions, goodFunc, groupPointSearchData2.Point, maxIterations, out customNavigationPoint, ref deepCheck);
		}
	}

	// Token: 0x04000626 RID: 1574
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04000627 RID: 1575
	[NonSerialized]
	public GClass368<GroupPointSearchData> Gclass368_0 = new GClass368<GroupPointSearchData>();

	// Token: 0x04000628 RID: 1576
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000629 RID: 1577
	[NonSerialized]
	public GroupPoint GroupPoint_0;

	// Token: 0x0400062A RID: 1578
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400062B RID: 1579
	[NonSerialized]
	public const float Float_1 = 49f;

	// Token: 0x0400062C RID: 1580
	[NonSerialized]
	public StringBuilder StringBuilder_0;

	// Token: 0x0400062D RID: 1581
	[NonSerialized]
	public int Int_0;
}
