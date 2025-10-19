using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003F2 RID: 1010
public class BotPathFinderClass : GClass429
{
	// Token: 0x06002108 RID: 8456 RVA: 0x002FA1E8 File Offset: 0x002F83E8
	public static EPathCalcResult CalculatePathFull(int connectionGroup, Vector3 from, IAICorePointLink coverTo, AICoversData covers, out Vector3[] path, Action errorCallback = null)
	{
		BotPathFinderClass.Struct16 @struct;
		@struct.errorCallback = errorCallback;
		@struct.from = from;
		@struct.coverTo = coverTo;
		if (BotPathFinderClass.FindPath(@struct.from, @struct.coverTo.Position, out path))
		{
			return EPathCalcResult.PathComplete;
		}
		NavMeshHit navMeshHit;
		if (!GClass855.IsOnNavMesh(@struct.from, 0.1f) && NavMesh.SamplePosition(@struct.from + Vector3.up * 0.1f, out navMeshHit, 0.5f, -1))
		{
			Mathf.Abs(navMeshHit.position.y - @struct.from.y);
			@struct.from = navMeshHit.position;
		}
		Vector3[] array;
		@struct.coverFrom = BotPathFinderClass.GetClosestPointWithWay(covers, @struct.from, connectionGroup, out array);
		if (array == null && !BotPathFinderClass.FindPath(@struct.from, @struct.coverFrom.Position, out array))
		{
			Vector3[] item;
			foreach (AICorePoint aicorePoint in covers.AICorePointsHolder.CorePoints)
			{
				if (aicorePoint.ConnectionGroupId == @struct.coverTo.CorePointInGame.ConnectionGroupId && BotPathFinderClass.FindPath(@struct.from, aicorePoint.Position, out item))
				{
					Vector3[] item2;
					if (aicorePoint == @struct.coverFrom.CorePointInGame && BotPathFinderClass.FindPath(@struct.coverFrom.CorePointInGame.Position, @struct.coverFrom.Position, out item2))
					{
						Vector3[] array2 = BotPathFinderClass.LinkWays(new List<Vector3[]>
						{
							item,
							item2
						});
						path = array2;
						return EPathCalcResult.PathComplete;
					}
					Vector3[] item3;
					Vector3[] item4;
					if (BotPathFinderClass.smethod_1(aicorePoint, @struct.coverTo.CorePointInGame, out item3) && BotPathFinderClass.FindPath(@struct.coverTo.CorePointInGame.Position, @struct.coverTo.Position, out item4))
					{
						Vector3[] array3 = BotPathFinderClass.LinkWays(new List<Vector3[]>
						{
							item,
							item3,
							item4
						});
						path = array3;
						return EPathCalcResult.PathComplete;
					}
				}
			}
			Vector3[] item5;
			if (BotPathFinderClass.FindPath(@struct.from, @struct.coverFrom.CorePointInGame.Position, out item) && BotPathFinderClass.FindPath(@struct.coverFrom.CorePointInGame.Position, @struct.coverTo.Position, out item5))
			{
				Vector3[] array4 = BotPathFinderClass.LinkWays(new List<Vector3[]>
				{
					item,
					item5
				});
				path = array4;
				return EPathCalcResult.PathComplete;
			}
			if (BotPathFinderClass.FindPath(@struct.from, @struct.coverFrom.CorePointInGame.Position, out item))
			{
				Vector3[] item6;
				if (BotPathFinderClass.FindPath(@struct.coverFrom.CorePointInGame.Position, @struct.coverTo.Position, out item6))
				{
					Vector3[] array5 = BotPathFinderClass.LinkWays(new List<Vector3[]>
					{
						item,
						item6
					});
					path = array5;
					return EPathCalcResult.PathComplete;
				}
				Debug.LogError(string.Format("can't find way from cover to core cover. from simple pos:{0} coverFrom.CorePointInGame.Position:{1} ", @struct.from, @struct.coverFrom.CorePointInGame.Position));
			}
			else
			{
				Debug.LogError(string.Format("can't find way from position to core cover. from simple pos:{0} coverFrom.CorePointInGame.Position:{1} ", @struct.from, @struct.coverFrom.CorePointInGame.Position));
			}
			Debug.LogError(string.Format("can't find way from position to closest cover. from:{0} cg:{1}   coverFrom.Position:{2}  coverCG:{3}", new object[]
			{
				@struct.from,
				connectionGroup,
				@struct.coverFrom.Position,
				@struct.coverFrom.ConnectionGroup
			}));
			BotPathFinderClass.smethod_3("0", ref @struct);
			return EPathCalcResult.NeedTeleport;
		}
		Vector3[] item7;
		if (BotPathFinderClass.FindPath(@struct.coverFrom.Position, @struct.coverTo.Position, out item7))
		{
			Vector3[] array6 = BotPathFinderClass.LinkWays(new List<Vector3[]>
			{
				array,
				item7
			});
			path = array6;
			return EPathCalcResult.PathComplete;
		}
		Vector3[] array7;
		if (!BotPathFinderClass.FindPath(@struct.coverFrom.Position, @struct.coverFrom.CorePointInGame.Position, out array7))
		{
			BotPathFinderClass.smethod_3("1", ref @struct);
			path = array7;
			return EPathCalcResult.NeedTeleport;
		}
		Vector3[] array8;
		if (!BotPathFinderClass.smethod_1(@struct.coverFrom.CorePointInGame, @struct.coverTo.CorePointInGame, out array8))
		{
			BotPathFinderClass.smethod_3(string.Format("2 coreError:[{0}({1}) => {2}({3})]   {4}", new object[]
			{
				@struct.coverFrom.CorePointInGame.Id,
				@struct.coverFrom.CorePointInGame.ConnectionGroupId,
				@struct.coverTo.CorePointInGame.Id,
				@struct.coverTo.CorePointInGame.ConnectionGroupId,
				Environment.StackTrace.ToString()
			}), ref @struct);
			path = array8;
			return EPathCalcResult.NeedTeleport;
		}
		Vector3[] array9;
		if (!BotPathFinderClass.FindPath(@struct.coverTo.CorePointInGame.Position, @struct.coverTo.Position, out array9))
		{
			BotPathFinderClass.smethod_3("3", ref @struct);
			path = array9;
			return EPathCalcResult.NeedTeleport;
		}
		Vector3[] array10 = BotPathFinderClass.LinkWays(new List<Vector3[]>
		{
			array,
			array7,
			array8,
			array9
		});
		path = array10;
		return EPathCalcResult.PathComplete;
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x002FA73C File Offset: 0x002F893C
	public static EPathCalcResult CalculatePathFull(int connectionGroup, Vector3 from, Vector3 to, AICoversData covers, out Vector3[] path, bool onlyShortTrie = false, Action errorCallback = null)
	{
		if (BotPathFinderClass.FindPath(from, to, out path))
		{
			return EPathCalcResult.PathComplete;
		}
		if (onlyShortTrie)
		{
			return EPathCalcResult.NeedTeleport;
		}
		Vector3[] array;
		GroupPoint closestPointWithWay = BotPathFinderClass.GetClosestPointWithWay(covers, to, connectionGroup, out array);
		array = ((array != null) ? array.Reverse<Vector3>().ToArray<Vector3>() : null);
		IAICorePointLink iaicorePointLink = closestPointWithWay;
		if (array == null && !BotPathFinderClass.FindPath(closestPointWithWay.Position, to, out array))
		{
			if (!BotPathFinderClass.FindPath(closestPointWithWay.CorePointInGame.Position, to, out array))
			{
				List<AICorePoint> corePoints = covers.AICorePointsHolder.CorePoints;
				bool flag = false;
				foreach (AICorePoint aicorePoint in corePoints)
				{
					if (BotPathFinderClass.FindPath(aicorePoint.Position, to, out array))
					{
						iaicorePointLink = aicorePoint;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return EPathCalcResult.NeedTeleport;
				}
			}
			else
			{
				iaicorePointLink = closestPointWithWay.CorePointInGame;
			}
		}
		Vector3[] item;
		if (BotPathFinderClass.FindPath(from, iaicorePointLink.Position, out item))
		{
			Vector3[] array2 = BotPathFinderClass.LinkWays(new List<Vector3[]>
			{
				item,
				array
			});
			path = array2;
			return EPathCalcResult.PathComplete;
		}
		Vector3[] item2;
		if (BotPathFinderClass.CalculatePathFull(connectionGroup, from, iaicorePointLink, covers, out item2, errorCallback) == EPathCalcResult.PathComplete)
		{
			Vector3[] array3 = BotPathFinderClass.LinkWays(new List<Vector3[]>
			{
				item2,
				array
			});
			path = array3;
			return EPathCalcResult.PathComplete;
		}
		return EPathCalcResult.NeedTeleport;
	}

	// Token: 0x0600210A RID: 8458 RVA: 0x002FA87C File Offset: 0x002F8A7C
	public static void FindPathOfCoresTest(Vector3 f, Vector3 t)
	{
		AICorePoint closest = AICorePointHolder.GetClosest(f);
		AICorePoint closest2 = AICorePointHolder.GetClosest(t);
		BotPathFinderClass.smethod_0(closest, closest2);
		BotPathFinderClass.smethod_0(closest2, closest);
	}

	// Token: 0x0600210B RID: 8459 RVA: 0x002FA8A8 File Offset: 0x002F8AA8
	public static void smethod_0(AICorePoint coreFrom, AICorePoint coreTo)
	{
		float duration = 20f;
		Vector3[] way;
		bool flag;
		Color color;
		if (flag = BotPathFinderClass.smethod_1(coreFrom, coreTo, out way))
		{
			color = Color.cyan;
			GClass369.DebugDrawWay(way, Vector3.up, Color.cyan, duration);
		}
		else
		{
			color = Color.red;
			Debug.LogError(string.Format("Can't draw way between:{0} and {1}", coreFrom.Id, coreTo.Id));
		}
		Debug.DrawRay(coreFrom.Position, Vector3.up * 60f, color, duration);
		Debug.DrawRay(coreTo.Position, Vector3.up * 100f, color, duration);
		Debug.LogError(string.Format("FindPathOfCoresTest  {0}  coreFrom:{1}   coreTo:{2}", flag, coreFrom.Id, coreTo.Id));
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x002FA970 File Offset: 0x002F8B70
	public static GroupPoint GetClosestPoint(AICoversData covers, Vector3 from, int connectionGroup)
	{
		NavGraphVoxelSimple voxelSafe = covers.GetVoxelSafe(from, false);
		if (voxelSafe != null && voxelSafe.HaveStartPointId)
		{
			if (voxelSafe.PointStartSearch.ConnectionGroup == connectionGroup)
			{
				return voxelSafe.PointStartSearch;
			}
			foreach (GroupPoint groupPoint in voxelSafe.Points)
			{
				Vector3[] array;
				if (groupPoint.ConnectionGroup == connectionGroup && BotPathFinderClass.FindPath(from, groupPoint.Position, out array))
				{
					return groupPoint;
				}
			}
		}
		Vector3Int indexes = covers.GetIndexes(from);
		for (int i = 1; i < 10; i++)
		{
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in covers.GetVoxelesExtended(indexes.x, indexes.y, indexes.z, i, false))
			{
				if (navGraphVoxelSimple != null && navGraphVoxelSimple.HaveStartPointId)
				{
					foreach (GroupPoint groupPoint2 in navGraphVoxelSimple.Points)
					{
						Vector3[] array2;
						if (groupPoint2.ConnectionGroup == connectionGroup && BotPathFinderClass.FindPath(from, groupPoint2.Position, out array2))
						{
							return groupPoint2;
						}
					}
				}
			}
		}
		return covers.GetClosest(from, connectionGroup);
	}

	// Token: 0x0600210D RID: 8461 RVA: 0x002FAAF4 File Offset: 0x002F8CF4
	public static GroupPoint GetClosestPointWithWay(AICoversData covers, Vector3 from, int connectionGroup, out Vector3[] corners)
	{
		NavGraphVoxelSimple voxelSafe = covers.GetVoxelSafe(from, false);
		int num = 0;
		GroupPoint groupPoint = null;
		int num2 = 10;
		if (voxelSafe != null && voxelSafe.HaveStartPointId)
		{
			if (voxelSafe.PointStartSearch.ConnectionGroup == connectionGroup)
			{
				bool flag = BotPathFinderClass.FindPath(from, voxelSafe.PointStartSearch.Position, out corners);
				if (groupPoint == null)
				{
					groupPoint = voxelSafe.PointStartSearch;
				}
				num++;
				if (flag)
				{
					return voxelSafe.PointStartSearch;
				}
			}
			foreach (GroupPoint groupPoint2 in voxelSafe.Points)
			{
				if (groupPoint2.ConnectionGroup == connectionGroup)
				{
					bool flag2 = BotPathFinderClass.FindPath(from, groupPoint2.Position, out corners);
					if (groupPoint == null)
					{
						groupPoint = groupPoint2;
					}
					if (num > num2)
					{
						corners = null;
						return groupPoint;
					}
					num++;
					if (flag2)
					{
						return groupPoint2;
					}
				}
			}
		}
		Vector3Int indexes = covers.GetIndexes(from);
		for (int i = 1; i < 5; i++)
		{
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in covers.GetVoxelesExtended(indexes.x, indexes.y, indexes.z, i, false))
			{
				if (navGraphVoxelSimple != null && navGraphVoxelSimple.HaveStartPointId)
				{
					foreach (GroupPoint groupPoint3 in navGraphVoxelSimple.Points)
					{
						if (groupPoint3.ConnectionGroup == connectionGroup)
						{
							bool flag3 = BotPathFinderClass.FindPath(from, groupPoint3.Position, out corners);
							if (groupPoint == null)
							{
								groupPoint = groupPoint3;
							}
							if (num > num2)
							{
								corners = null;
								return groupPoint;
							}
							num++;
							if (flag3)
							{
								return groupPoint3;
							}
						}
					}
				}
			}
		}
		GroupPoint closest = covers.GetClosest(from, connectionGroup);
		corners = null;
		return closest;
	}

	// Token: 0x0600210E RID: 8462 RVA: 0x002FACEC File Offset: 0x002F8EEC
	public static bool smethod_1(AICorePoint from, AICorePoint to, out Vector3[] way)
	{
		List<Vector3[]> list = new List<Vector3[]>();
		if (from.Id == to.Id)
		{
			way = new Vector3[0];
			return true;
		}
		AICorePoint[] array;
		if (BotPathFinderClass.smethod_2(from, to, out array))
		{
			for (int i = 0; i < array.Length - 1; i++)
			{
				AICorePoint aicorePoint = array[i];
				AICorePoint aicorePoint2 = array[i + 1];
				Vector3[] item;
				if (!BotPathFinderClass.FindPath(aicorePoint.Position, aicorePoint2.Position, out item))
				{
					way = null;
					return false;
				}
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			way = BotPathFinderClass.LinkWays(list);
			return true;
		}
		way = null;
		return false;
	}

	// Token: 0x0600210F RID: 8463 RVA: 0x002FAD78 File Offset: 0x002F8F78
	public static bool smethod_2(AICorePoint from, AICorePoint to, out AICorePoint[] way)
	{
		BotPathFinderClass.Struct15 @struct;
		@struct.to = to;
		if (from.ConnectionGroupId != @struct.to.ConnectionGroupId)
		{
			way = null;
			return false;
		}
		if (from.Id == @struct.to.Id)
		{
			way = new AICorePoint[]
			{
				from
			};
			return true;
		}
		@struct.hash = new HashSet<AICorePoint>();
		@struct.hash.Add(from);
		List<AICorePoint> list = new List<AICorePoint>();
		if (BotPathFinderClass.smethod_4(from, list, 0, ref @struct))
		{
			list.Add(from);
			list.Reverse();
			way = list.ToArray();
			return true;
		}
		Debug.LogError(string.Format("Can't draw cause can't find way at graph.  from:{0}  to:{1}", from.Id, @struct.to.Id));
		way = null;
		return false;
	}

	// Token: 0x06002110 RID: 8464 RVA: 0x002FAE38 File Offset: 0x002F9038
	public static Vector3[] LinkWays(List<Vector3[]> ways)
	{
		if (ways.Count == 0)
		{
			return null;
		}
		List<Vector3> list = ways[0].ToList<Vector3>();
		for (int i = 1; i < ways.Count; i++)
		{
			Vector3[] array = ways[i];
			if (array != null && array.Length != 0)
			{
				list.AddRange(array);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06002111 RID: 8465 RVA: 0x002FAE8C File Offset: 0x002F908C
	public static bool FindPath(Vector3 f, Vector3 t, out Vector3[] corners)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(f, t, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			corners = navMeshPath.corners;
			return true;
		}
		corners = null;
		return false;
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x06002112 RID: 8466 RVA: 0x0018CE57 File Offset: 0x0018B057
	// (set) Token: 0x06002113 RID: 8467 RVA: 0x0018CE5F File Offset: 0x0018B05F
	public bool SlowAtTheEnd { get; set; }

	// Token: 0x06002114 RID: 8468 RVA: 0x0018CE68 File Offset: 0x0018B068
	public BotPathFinderClass(BotOwner owner, BotMover botMover, PathControllerClass pathController, AICoversData covers) : base(owner)
	{
		this.BotMover_0 = botMover;
		this.PathControllerClass = pathController;
		this.AicoversData_0 = covers;
	}

	// Token: 0x06002115 RID: 8469 RVA: 0x002FAEC0 File Offset: 0x002F90C0
	public bool method_0(Vector3 pos, bool slowAtTheEnd, bool getUpWithCheck)
	{
		if (this.BotOwner_0.BotLay.IsLay)
		{
			Vector3 vector = pos - this.BotOwner_0.Mover.PositionOnWay;
			if (vector.y < 0.5f)
			{
				vector.y = 0f;
			}
			if (vector.sqrMagnitude > 0.2f)
			{
				this.BotOwner_0.BotLay.GetUp(getUpWithCheck);
			}
			if (this.BotOwner_0.BotLay.IsLay)
			{
				return false;
			}
		}
		this.BotOwner_0.WeaponManager.Stationary.StartMove();
		this.SlowAtTheEnd = slowAtTheEnd;
		return true;
	}

	// Token: 0x06002116 RID: 8470 RVA: 0x002FAF60 File Offset: 0x002F9160
	public NavMeshPathStatus GoToPosition(IAICorePointLink target, bool slowAtTheEnd, float reachDist, bool getUpWithCheck)
	{
		this.SlowAtTheEnd = slowAtTheEnd;
		if (this.PathControllerClass.IsSameWay(target, this.BotOwner_0.Mover.PositionOnWay))
		{
			return NavMeshPathStatus.PathComplete;
		}
		if (!this.method_0(target.Position, slowAtTheEnd, getUpWithCheck))
		{
			return NavMeshPathStatus.PathInvalid;
		}
		Vector3 from;
		if (GClass855.IsOnNavMesh(this.BotOwner_0.Position, 0.3f))
		{
			this.StartsFromDebug = 1;
			from = this.BotOwner_0.Position;
		}
		else if ((this.BotOwner_0.Mover.PositionOnWay - this.BotOwner_0.Position).sqrMagnitude > 1f)
		{
			this.StartsFromDebug = 2;
			from = this.BotOwner_0.Mover.PositionOnWay;
		}
		else
		{
			this.StartsFromDebug = 3;
			from = this.BotOwner_0.Position;
		}
		this.StartsDiffDebug = (this.BotOwner_0.Mover.PositionOnWay - this.BotOwner_0.Position).magnitude;
		Vector3[] way;
		if (BotPathFinderClass.CalculatePathFull(this.BotOwner_0.StartCorePoint.ConnectionGroupId, from, target, this.AicoversData_0, out way, null) == EPathCalcResult.PathComplete)
		{
			this.PathControllerClass.GoToByWay(way, reachDist);
			return NavMeshPathStatus.PathComplete;
		}
		return NavMeshPathStatus.PathInvalid;
	}

	// Token: 0x06002117 RID: 8471 RVA: 0x002FB090 File Offset: 0x002F9290
	public NavMeshPathStatus GoToPosition(Vector3 target, bool slowAtTheEnd, float reachDist, bool getUpWithCheck, bool mustHaveWay, bool onlyShortTrie = false, bool force = false, bool slowCalcUsingNativeNavMesh = false)
	{
		this.SlowAtTheEnd = slowAtTheEnd;
		if (!force && this.PathControllerClass.IsSameWay(target, this.BotOwner_0.Mover.PositionOnWay))
		{
			return NavMeshPathStatus.PathComplete;
		}
		if (slowCalcUsingNativeNavMesh)
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			if (NavMesh.CalculatePath(this.BotOwner_0.Position, target, -1, navMeshPath) && navMeshPath.status != NavMeshPathStatus.PathInvalid)
			{
				this.PathControllerClass.GoToByWay(navMeshPath.corners, reachDist);
				return navMeshPath.status;
			}
		}
		if (!this.method_0(target, slowAtTheEnd, getUpWithCheck))
		{
			return NavMeshPathStatus.PathInvalid;
		}
		Vector3[] way;
		if (BotPathFinderClass.CalculatePathFull(this.BotOwner_0.StartCorePoint.ConnectionGroupId, this.BotOwner_0.Position, target, this.AicoversData_0, out way, onlyShortTrie, new Action(this.method_1)) == EPathCalcResult.PathComplete)
		{
			this.Int_2 = 0;
			this.PathControllerClass.GoToByWay(way, reachDist);
			return NavMeshPathStatus.PathComplete;
		}
		if (mustHaveWay)
		{
			GroupPoint closestPoint = BotPathFinderClass.GetClosestPoint(this.AicoversData_0, this.BotOwner_0.Position, this.BotOwner_0.StartCorePoint.ConnectionGroupId);
			this.BotOwner_0.GetPlayer.Teleport(closestPoint.Position, false);
		}
		return NavMeshPathStatus.PathInvalid;
	}

	// Token: 0x06002118 RID: 8472 RVA: 0x002FB1AC File Offset: 0x002F93AC
	public void method_1()
	{
		string.Format("Bot path find error. {0} PrevSuccessLinkedFrom:{1}  PrevPosLinkedTime:{2} PrevCorner:{3}", new object[]
		{
			this.BotOwner_0.Id,
			this.BotOwner_0.Mover.PrevSuccessLinkedFrom,
			Time.time - this.BotOwner_0.Mover.PrevPosLinkedTime,
			this.BotOwner_0.Mover.PrevCorner()
		});
		this.Int_2++;
		if (this.Int_2 > 5)
		{
			this.Int_2 = 0;
			CoverSearchData data = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 100f, 0f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(0f), PointsArrayType.allWithBush, true, null, null, "Default");
			CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			this.BotOwner_0.Mover.Teleport(coverPointMain.Position);
		}
	}

	// Token: 0x06002119 RID: 8473 RVA: 0x0018CE99 File Offset: 0x0018B099
	public void method_2()
	{
	}

	// Token: 0x0600211A RID: 8474 RVA: 0x002FB2DC File Offset: 0x002F94DC
	public NavMeshPathStatus method_3(Vector3 pos, bool mustHaveWay)
	{
		if (mustHaveWay)
		{
			this.Int_3++;
			if (this.Int_3 <= 10)
			{
				float dist = 0.2f;
				if (!GClass855.IsOnNavMesh(this.BotOwner_0.Position, dist) || GClass855.IsOnNavMesh(pos, dist))
				{
					this.Int_3++;
					if (this.Int_4 > 0)
					{
						this.Int_4--;
						this.Gclass546_0.AddLog(string.Format("Bot NotOnNavMesh id:{0} role:{2}   can't find way from position:{1} to:{3}", new object[]
						{
							this.BotOwner_0.Id,
							this.BotOwner_0.Position,
							this.BotOwner_0.Profile.Info.Settings.Role.ToString(),
							pos
						}));
						if (GClass398.Instance.IsTraceEnable())
						{
							this.method_2();
						}
					}
				}
				this.PathControllerClass.ReturnToNavExtra();
				return NavMeshPathStatus.PathComplete;
			}
			this.Int_3 = 0;
			this.BotMover_1.Stop();
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000);
			if (closestPoint != null)
			{
				this.Gclass546_0.AddLog(string.Format("Bot id:{0} _failNavmeshTimes:{1}   TELEPORTED TO {2}.   ", this.BotOwner_0.Id, this.Int_3, closestPoint.Position));
				this.Gclass546_0.ClearAndPrint();
				this.BotOwner_0.Mover.Teleport(closestPoint.Position);
			}
			else
			{
				this.Gclass546_0.AddLog(string.Format("Bot id:{0} _failNavmeshTimes:{1}   and can't find closest cover. All BAD!! ", this.BotOwner_0.Id, this.Int_3));
			}
		}
		return NavMeshPathStatus.PathInvalid;
	}

	// Token: 0x0600211B RID: 8475 RVA: 0x002FB4BC File Offset: 0x002F96BC
	[CompilerGenerated]
	public static void smethod_3(string sub, ref BotPathFinderClass.Struct16 struct16_0)
	{
		if (Time.time - BotPathFinderClass.Float_0 > 5f)
		{
			BotPathFinderClass.Float_0 = Time.time;
			Action errorCallback = struct16_0.errorCallback;
			if (errorCallback != null)
			{
				errorCallback();
			}
			string.Format("Stage {0} Can't find path from:{1} (id:{2},{3},{4},{5} ) ----> TO:{6}  CorePointInGame:({7},{8} )", new object[]
			{
				sub,
				struct16_0.from,
				struct16_0.coverFrom.Id,
				struct16_0.coverFrom.Position,
				struct16_0.coverFrom.CorePointId,
				struct16_0.coverFrom.CorePointInGame.ConnectionGroupId,
				struct16_0.coverTo.Position,
				struct16_0.coverTo.CorePointInGame.Id,
				struct16_0.coverTo.CorePointInGame.ConnectionGroupId
			});
		}
	}

	// Token: 0x0600211C RID: 8476 RVA: 0x002FB5B4 File Offset: 0x002F97B4
	[CompilerGenerated]
	public static bool smethod_4(AICorePoint p, List<AICorePoint> wayResult, int deep, ref BotPathFinderClass.Struct15 struct15_0)
	{
		if (deep > 20)
		{
			return false;
		}
		foreach (AICorePoint aicorePoint in p.ConnectionsAtNet)
		{
			if (!struct15_0.hash.Contains(aicorePoint))
			{
				struct15_0.hash.Add(aicorePoint);
				if (aicorePoint.Id == struct15_0.to.Id)
				{
					wayResult.Add(aicorePoint);
					return true;
				}
				if (BotPathFinderClass.smethod_4(aicorePoint, wayResult, deep + 1, ref struct15_0))
				{
					wayResult.Add(aicorePoint);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400177B RID: 6011
	[NonSerialized]
	public const int Int_0 = 5;

	// Token: 0x0400177C RID: 6012
	[NonSerialized]
	public const int Int_1 = 10;

	// Token: 0x0400177D RID: 6013
	[NonSerialized]
	public static float Float_0;

	// Token: 0x0400177E RID: 6014
	public int StartsFromDebug;

	// Token: 0x0400177F RID: 6015
	public float StartsDiffDebug;

	// Token: 0x04001780 RID: 6016
	[NonSerialized]
	public int Int_2;

	// Token: 0x04001781 RID: 6017
	[NonSerialized]
	public BotMover BotMover_0;

	// Token: 0x04001782 RID: 6018
	[NonSerialized]
	public PathControllerClass PathControllerClass;

	// Token: 0x04001783 RID: 6019
	[NonSerialized]
	public AICoversData AicoversData_0;

	// Token: 0x04001784 RID: 6020
	[NonSerialized]
	public GClass546 Gclass546_0 = new GClass546();

	// Token: 0x04001785 RID: 6021
	[NonSerialized]
	public int Int_3;

	// Token: 0x04001786 RID: 6022
	[NonSerialized]
	public BotMover BotMover_1;

	// Token: 0x04001787 RID: 6023
	[NonSerialized]
	public int Int_4 = 5;

	// Token: 0x04001788 RID: 6024
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x020022BD RID: 8893
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct15
	{
		// Token: 0x0400D185 RID: 53637
		public HashSet<AICorePoint> hash;

		// Token: 0x0400D186 RID: 53638
		public AICorePoint to;
	}

	// Token: 0x020022BE RID: 8894
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct16
	{
		// Token: 0x0400D187 RID: 53639
		public Action errorCallback;

		// Token: 0x0400D188 RID: 53640
		public Vector3 from;

		// Token: 0x0400D189 RID: 53641
		public GroupPoint coverFrom;

		// Token: 0x0400D18A RID: 53642
		public IAICorePointLink coverTo;
	}
}
