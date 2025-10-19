using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003F0 RID: 1008
public class PathControllerClass : GClass429
{
	// Token: 0x060020D6 RID: 8406 RVA: 0x002F955C File Offset: 0x002F775C
	public static Vector3 smethod_0(BotOwner bot, Vector3 p, Vector3 safePoint)
	{
		for (int i = 0; i < bot.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = bot.BotsGroup.Member(i);
			if (botOwner != bot && (botOwner.PatrollingData.CurTargetPoint - p).sqrMagnitude < 1f)
			{
				return safePoint;
			}
		}
		return p;
	}

	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x060020D7 RID: 8407 RVA: 0x0018CC29 File Offset: 0x0018AE29
	// (set) Token: 0x060020D8 RID: 8408 RVA: 0x0018CC31 File Offset: 0x0018AE31
	public string CallstackPathComeFrom { get; set; }

	// Token: 0x17000577 RID: 1399
	// (get) Token: 0x060020D9 RID: 8409 RVA: 0x0018CC3A File Offset: 0x0018AE3A
	// (set) Token: 0x060020DA RID: 8410 RVA: 0x0018CC42 File Offset: 0x0018AE42
	public float PlayerRemainingDist { get; set; }

	// Token: 0x17000578 RID: 1400
	// (get) Token: 0x060020DB RID: 8411 RVA: 0x0018CC4B File Offset: 0x0018AE4B
	// (set) Token: 0x060020DC RID: 8412 RVA: 0x0018CC53 File Offset: 0x0018AE53
	public float LastPathSetTime { get; set; }

	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x060020DD RID: 8413 RVA: 0x0018CC5C File Offset: 0x0018AE5C
	// (set) Token: 0x060020DE RID: 8414 RVA: 0x0018CC64 File Offset: 0x0018AE64
	public float LastEndPathTime { get; set; }

	// Token: 0x1700057A RID: 1402
	// (get) Token: 0x060020DF RID: 8415 RVA: 0x0018CC6D File Offset: 0x0018AE6D
	public Vector3 PrevCorner
	{
		get
		{
			return this.Vector3_1;
		}
	}

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x060020E0 RID: 8416 RVA: 0x0018CC75 File Offset: 0x0018AE75
	public bool HavePath
	{
		get
		{
			return this.CurPath != null;
		}
	}

	// Token: 0x1400003F RID: 63
	// (add) Token: 0x060020E1 RID: 8417 RVA: 0x002F95B8 File Offset: 0x002F77B8
	// (remove) Token: 0x060020E2 RID: 8418 RVA: 0x002F95F0 File Offset: 0x002F77F0
	public event Action<bool> OnWayChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x060020E3 RID: 8419 RVA: 0x002F9628 File Offset: 0x002F7828
	public Vector3? TargetPoint
	{
		get
		{
			if (this.CurPath == null)
			{
				return null;
			}
			return new Vector3?(this.CurPath.TargetPoint.Position);
		}
	}

	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x060020E4 RID: 8420 RVA: 0x0018CC80 File Offset: 0x0018AE80
	// (set) Token: 0x060020E5 RID: 8421 RVA: 0x002F965C File Offset: 0x002F785C
	public BotCurrentPathAbstractClass CurPath
	{
		get
		{
			return this.BotCurrentPathAbstractClass_1;
		}
		set
		{
			if (this.BotCurrentPathAbstractClass_1 != null)
			{
				this.BotCurrentPathAbstractClass = this.BotCurrentPathAbstractClass_1;
			}
			this.BotCurrentPathAbstractClass_1 = value;
			if (this.BotCurrentPathAbstractClass_1 != null)
			{
				this.BotCurrentPathAbstractClass_1.onPathCornerChanged = this.onPathCornerChanged;
				this.BotCurrentPathAbstractClass_1.CurPathChanged();
			}
			if (value != null)
			{
				value.onPathCornerChanged = null;
			}
			if (this.BotCurrentPathAbstractClass_1 != null)
			{
				this.PlayerRemainingDist = 5f;
				this.Vector3_0 = this.BotCurrentPathAbstractClass_1.TargetPoint.Position;
				return;
			}
			this.StopPos = this.BotOwner_0.Position;
		}
	}

	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x060020E6 RID: 8422 RVA: 0x0018CC88 File Offset: 0x0018AE88
	public Vector3 CurrentCornerPoint
	{
		get
		{
			return this.Vector3_2;
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x060020E7 RID: 8423 RVA: 0x0018CC90 File Offset: 0x0018AE90
	public string PathStack
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x0018CC98 File Offset: 0x0018AE98
	public PathControllerClass(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060020E9 RID: 8425 RVA: 0x002F96F0 File Offset: 0x002F78F0
	public void SetPath(Vector3[] pathCorners)
	{
		GClass550 combineBotPath = new GClass550(pathCorners, new Action<GInterface9>(this.method_1));
		this.method_0(combineBotPath);
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x0018CCC2 File Offset: 0x0018AEC2
	public void IncCornerIndex()
	{
		this.Vector3_1 = this.Vector3_2;
		this.Vector3_2 = this.CurPath.CurrentCorner();
		this.CurPath.IncCornerIndex();
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x002F9718 File Offset: 0x002F7918
	public void OnEndInteract()
	{
		if (this.HavePath)
		{
			this.BotOwner_0.GoToPoint(this.BotOwner_0.Mover.LastDestination(), true, -1f, false, true, true, false, true);
		}
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x002F9754 File Offset: 0x002F7954
	public void GoToPointNoWay(Vector3? trg)
	{
		if (trg != null)
		{
			Vector3[] path = new Vector3[]
			{
				trg.Value
			};
			this.SetPath(path);
		}
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x002F9788 File Offset: 0x002F7988
	public void GoToByWay(Vector3[] way, float reachDist)
	{
		GClass550 gclass = new GClass550(way, new Action<GInterface9>(this.method_1));
		gclass.SetReachDist(reachDist);
		this.method_0(gclass);
	}

	// Token: 0x060020EE RID: 8430 RVA: 0x0018CCEC File Offset: 0x0018AEEC
	public void Stop()
	{
		if (this.CurPath == null)
		{
			return;
		}
		this.BotCurrentPathAbstractClass_1.CheckIsFinished(this.BotOwner_0);
		if (this.BotCurrentPathAbstractClass_1 != null)
		{
			this.BotCurrentPathAbstractClass = this.BotCurrentPathAbstractClass_1;
		}
		this.method_0(null);
	}

	// Token: 0x060020EF RID: 8431 RVA: 0x002F97B8 File Offset: 0x002F79B8
	public void DrawSelectedGizmosWay()
	{
		BotCurrentPathAbstractClass curPath = this.CurPath;
		if (curPath != null)
		{
			curPath.DrawSelectedGizmosWay(0.5f, Color.blue);
		}
		Gizmos.color = Color.green;
		Gizmos.DrawLine(this.BotOwner_0.Position + Vector3.up, this.Vector3_2);
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x0018CD23 File Offset: 0x0018AF23
	public void DrawSelectedGizmosLastWay()
	{
		BotCurrentPathAbstractClass botCurrentPathAbstractClass = this.BotCurrentPathAbstractClass;
		if (botCurrentPathAbstractClass == null)
		{
			return;
		}
		botCurrentPathAbstractClass.DrawSelectedGizmosWay(0.5f, Color.cyan);
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x0018CD3F File Offset: 0x0018AF3F
	public Vector3 CurrentCorner()
	{
		return this.CurPath.CurrentCorner();
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x0018CD4C File Offset: 0x0018AF4C
	public bool IsLast()
	{
		return this.BotCurrentPathAbstractClass_1 != null && this.BotCurrentPathAbstractClass_1.IsLast();
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x002F980C File Offset: 0x002F7A0C
	public Vector3 LastTargetPoint(float distCoef)
	{
		BotCurrentPathAbstractClass curPath = this.CurPath;
		int num = curPath.Length - 1;
		float num2 = 0f;
		float[] array = new float[curPath.Length];
		for (int i = 0; i < curPath.Length - 1; i++)
		{
			float sqrMagnitude = (curPath.GetPoint(i) - curPath.GetPoint(i + 1)).sqrMagnitude;
			num2 += sqrMagnitude;
			array[i] = num2;
		}
		float num3 = num2 * distCoef;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] > num3)
			{
				num = j;
				IL_89:
				num = Mathf.Clamp(num, 1, curPath.Length + 1);
				Vector3 point = curPath.GetPoint(num);
				return PathControllerClass.smethod_0(this.BotOwner_0, point, curPath.GetPoint(curPath.Length - 1));
			}
		}
		goto IL_89;
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x002F98D8 File Offset: 0x002F7AD8
	public bool CheckShouldMove()
	{
		Vector3 position = this.BotOwner_0.Position;
		Vector3 vector = this.CurPath.TargetPoint.Position - position;
		this.PlayerRemainingDist = vector.magnitude;
		vector.y = ((Mathf.Abs(vector.y) > this.BotOwner_0.Settings.FileSettings.Move.Y_APPROXIMATION) ? vector.y : 0f);
		bool flag = this.PlayerRemainingDist > this.CurPath.ReachDist;
		if (!flag)
		{
			this.Stop();
		}
		return flag;
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x002F996C File Offset: 0x002F7B6C
	public bool GoToSamePoint(Vector3 trg)
	{
		return this.CurPath != null && (this.CurPath.TargetPoint.Position - trg).sqrMagnitude < 0.1f;
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x0018CD63 File Offset: 0x0018AF63
	public Vector3 LastDestination()
	{
		return this.Vector3_0;
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x0018CD6B File Offset: 0x0018AF6B
	public void DebugDrawLastWay()
	{
		this.Gclass551_0.DrawLastWay();
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x0018CD78 File Offset: 0x0018AF78
	public void ReturnToNavExtra()
	{
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x0018CD7A File Offset: 0x0018AF7A
	public bool IsSameWay(Vector3 target, Vector3 ownerPosition)
	{
		return this.BotCurrentPathAbstractClass_1 != null && this.BotCurrentPathAbstractClass_1.Length > 0 && this.BotCurrentPathAbstractClass_1.IsSame(target, ownerPosition);
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x0018CDA1 File Offset: 0x0018AFA1
	public bool IsSameWay(IAICorePointLink target, Vector3 ownerPosition)
	{
		return this.BotCurrentPathAbstractClass_1 != null && this.BotCurrentPathAbstractClass_1.Length > 0 && this.BotCurrentPathAbstractClass_1.IsSame(target, ownerPosition);
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x002F99A8 File Offset: 0x002F7BA8
	public void method_0(GClass550 combineBotPath)
	{
		bool obj = this.CurPath != null;
		if (this.CurPath != null && combineBotPath == null)
		{
			this.LastEndPathTime = Time.time;
		}
		this.CurPath = combineBotPath;
		if (this.CurPath != null)
		{
			this.PlayerRemainingDist = (this.CurPath.TargetPoint.Position - this.BotOwner_0.Position).magnitude;
			this.LastPathSetTime = Time.time;
		}
		else
		{
			this.PlayerRemainingDist = 0f;
		}
		this.Gclass551_0.AddWay(combineBotPath, this.BotOwner_0.Position);
		Action<bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(obj);
	}

	// Token: 0x060020FC RID: 8444 RVA: 0x0018CDC8 File Offset: 0x0018AFC8
	public void method_1(GInterface9 obj)
	{
		this.Stop();
		obj.BotCome(this.BotOwner_0);
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x002F9A54 File Offset: 0x002F7C54
	public bool method_2(Vector3[] pathToCheck)
	{
		for (int i = 0; i < pathToCheck.Length - 1; i++)
		{
			Vector3 b = pathToCheck[i];
			Vector3 vector = pathToCheck[i + 1] - b;
			if (vector.x == 0f && vector.z == 0f && Mathf.Abs(vector.y) > 0f)
			{
				string text = "";
				foreach (Vector3 vector2 in pathToCheck)
				{
					text = text + vector2.ToString() + "  ";
				}
				Debug.LogError(string.Format("new way fail !!! {0}   path:{1}    curPos:{2}", this.BotOwner_0.Id, text, this.BotOwner_0.Position));
				return true;
			}
		}
		return false;
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x002F9B28 File Offset: 0x002F7D28
	public Vector3[] GetWayPoints(int maxWayPoints)
	{
		if (this.CurPath == null)
		{
			return new Vector3[0];
		}
		int curIndex = this.CurPath.CurIndex;
		int num = Mathf.Min(this.CurPath.Length - curIndex, maxWayPoints);
		Vector3[] array = new Vector3[num];
		int num2 = 0;
		for (int i = curIndex; i < num + curIndex; i++)
		{
			Vector3 point = this.CurPath.GetPoint(i);
			array[num2] = point;
			num2++;
		}
		return array;
	}

	// Token: 0x060020FF RID: 8447 RVA: 0x002F9B9C File Offset: 0x002F7D9C
	public bool TryReplacePathAround(Vector3 centerAvoid, [CanBeNull] List<Vector3> subAvoids, out BotCurrentPathAbstractClass curPath)
	{
		PathControllerClass.Class249 @class = new PathControllerClass.Class249();
		@class.centerAvoid = centerAvoid;
		@class.subAvoids = subAvoids;
		Vector3 vector = this.BotOwner_0.Position - @class.centerAvoid;
		if (this.BotCurrentPathAbstractClass_1 == null)
		{
			curPath = this.BotCurrentPathAbstractClass_1;
			return false;
		}
		float duration = 5f;
		int curIndex = this.BotCurrentPathAbstractClass_1.CurIndex;
		int num = 0;
		Func<List<Vector3>, float> avoidFund;
		if (@class.subAvoids != null && @class.subAvoids.Count > 1)
		{
			avoidFund = new Func<List<Vector3>, float>(@class.method_1);
		}
		else
		{
			avoidFund = new Func<List<Vector3>, float>(@class.method_0);
		}
		int i = curIndex;
		while (i < this.BotCurrentPathAbstractClass_1.Length)
		{
			Vector3 point = this.BotCurrentPathAbstractClass_1.GetPoint(i);
			Vector3 rhs = point - @class.centerAvoid;
			num++;
			float sqrMagnitude = rhs.sqrMagnitude;
			GClass810.DebugPoint(point + Vector3.up * 0.5f, 0.3f, duration, true, Color.white);
			if (sqrMagnitude <= 25f || Vector3.Dot(vector, rhs) >= 0f)
			{
				i++;
			}
			else
			{
				Vector3 n = GClass855.NormalizeFastSelf(vector) * this.Float_4;
				Vector3 vector2 = point;
				Vector3 vector3 = GClass855.Rotate90(n, GClass855.SideTurn.left) + @class.centerAvoid;
				Vector3 vector4 = GClass855.Rotate90(n, GClass855.SideTurn.right) + @class.centerAvoid;
				NavMesh.CalculatePath(this.BotOwner_0.Position, vector3, -1, PathControllerClass.NavMeshPath_0);
				NavMesh.CalculatePath(this.BotOwner_0.Position, vector4, -1, PathControllerClass.NavMeshPath_1);
				GClass369.DebugDrawArc(this.BotOwner_0.Position, vector3, 2f, duration, Color.green);
				GClass369.DebugDrawArc(vector2, vector3, 2f, duration, Color.green);
				GClass369.DebugDrawArc(this.BotOwner_0.Position, vector4, 2f, duration, Color.cyan);
				GClass369.DebugDrawArc(vector2, vector4, 2f, duration, Color.cyan);
				List<Vector3> list = this.method_3(PathControllerClass.NavMeshPath_0, PathControllerClass.NavMeshPath_1, vector2, avoidFund);
				if (list == null)
				{
					curPath = this.BotCurrentPathAbstractClass_1;
					return false;
				}
				List<Vector3> list2 = PathControllerClass.TryRuildbuildWay(this.BotCurrentPathAbstractClass_1, i, list);
				if (list2 != null)
				{
					this.BotOwner_0.Mover.GoToByWay(list2.ToArray(), 0.4f);
					curPath = this.BotCurrentPathAbstractClass_1;
					return true;
				}
				curPath = this.BotCurrentPathAbstractClass_1;
				return false;
			}
		}
		curPath = this.BotCurrentPathAbstractClass_1;
		return false;
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x002F9DF0 File Offset: 0x002F7FF0
	public List<Vector3> method_3(NavMeshPath p1, NavMeshPath p2, Vector3 fin, Func<List<Vector3>, float> avoidFund)
	{
		if (p1.status == NavMeshPathStatus.PathComplete && p1.status != NavMeshPathStatus.PathComplete)
		{
			NavMesh.CalculatePath(p1.corners[p1.corners.Length - 1], fin, -1, PathControllerClass.NavMeshPath_3);
			if (PathControllerClass.NavMeshPath_3.status == NavMeshPathStatus.PathComplete)
			{
				return this.method_4(p1.corners, PathControllerClass.NavMeshPath_3.corners);
			}
			return null;
		}
		else if (p2.status == NavMeshPathStatus.PathComplete && p2.status != NavMeshPathStatus.PathComplete)
		{
			NavMesh.CalculatePath(p2.corners[p2.corners.Length - 1], fin, -1, PathControllerClass.NavMeshPath_4);
			if (PathControllerClass.NavMeshPath_4.status == NavMeshPathStatus.PathComplete)
			{
				return this.method_4(p2.corners, PathControllerClass.NavMeshPath_4.corners);
			}
			return null;
		}
		else
		{
			if (p1.status != NavMeshPathStatus.PathComplete || p2.status != NavMeshPathStatus.PathComplete)
			{
				return null;
			}
			NavMesh.CalculatePath(p1.corners[p1.corners.Length - 1], fin, -1, PathControllerClass.NavMeshPath_3);
			NavMesh.CalculatePath(p2.corners[p2.corners.Length - 1], fin, -1, PathControllerClass.NavMeshPath_4);
			if (PathControllerClass.NavMeshPath_3.status == NavMeshPathStatus.PathComplete && PathControllerClass.NavMeshPath_4.status != NavMeshPathStatus.PathComplete)
			{
				return this.method_4(p1.corners, PathControllerClass.NavMeshPath_3.corners);
			}
			if (PathControllerClass.NavMeshPath_4.status == NavMeshPathStatus.PathComplete && PathControllerClass.NavMeshPath_3.status != NavMeshPathStatus.PathComplete)
			{
				return this.method_4(p2.corners, PathControllerClass.NavMeshPath_4.corners);
			}
			float num = p1.CalculatePathLength();
			float num2 = p2.CalculatePathLength();
			float num3 = PathControllerClass.NavMeshPath_3.CalculatePathLength();
			float num4 = PathControllerClass.NavMeshPath_4.CalculatePathLength();
			GClass369.DebugDrawWay(p1.corners, Vector3.up, Color.green, 10f);
			GClass369.DebugDrawWay(PathControllerClass.NavMeshPath_3.corners, Vector3.up, Color.green, 10f);
			GClass369.DebugDrawWay(p2.corners, Vector3.up, Color.cyan, 10f);
			GClass369.DebugDrawWay(PathControllerClass.NavMeshPath_4.corners, Vector3.up, Color.cyan, 10f);
			float num5 = num + num3;
			float num6 = num2 + num4;
			if (num5 < num6)
			{
				List<Vector3> list = this.method_4(p1.corners, PathControllerClass.NavMeshPath_3.corners);
				float num7 = avoidFund(list);
				if (num7 < this.Float_5)
				{
					List<Vector3> list2 = this.method_4(p2.corners, PathControllerClass.NavMeshPath_4.corners);
					float num8 = avoidFund(list2);
					if (num8 > num7)
					{
						if (num8 > this.Float_5)
						{
							return null;
						}
						return list2;
					}
				}
				return list;
			}
			List<Vector3> list3 = this.method_4(p2.corners, PathControllerClass.NavMeshPath_4.corners);
			float num9 = avoidFund(list3);
			if (num9 < this.Float_5)
			{
				List<Vector3> list4 = this.method_4(p1.corners, PathControllerClass.NavMeshPath_3.corners);
				float num10 = avoidFund(list4);
				if (num9 < num10)
				{
					if (num10 > this.Float_5)
					{
						return null;
					}
					return list4;
				}
			}
			return list3;
		}
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x002FA0D0 File Offset: 0x002F82D0
	public List<Vector3> method_4(Vector3[] p1, Vector3[] p2)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 item in p1)
		{
			list.Add(item);
		}
		foreach (Vector3 item2 in p2)
		{
			list.Add(item2);
		}
		return list;
	}

	// Token: 0x06002102 RID: 8450 RVA: 0x002FA124 File Offset: 0x002F8324
	public static List<Vector3> TryRuildbuildWay(BotCurrentPathAbstractClass curPath, int curPathCurIndex, List<Vector3> firstPath)
	{
		for (int i = curPathCurIndex; i < curPath.Length; i++)
		{
			Vector3 point = curPath.GetPoint(i);
			firstPath.Add(point);
		}
		return firstPath;
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x0018CDDC File Offset: 0x0018AFDC
	public void SetReachDist(float reachDist)
	{
		if (this.BotCurrentPathAbstractClass_1 != null)
		{
			this.BotCurrentPathAbstractClass_1.SetReachDist(reachDist);
		}
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x0018CDF2 File Offset: 0x0018AFF2
	public bool IsPointOnCurrentWay(Vector3 point, float maxDist)
	{
		return this.BotCurrentPathAbstractClass_1 != null && this.BotCurrentPathAbstractClass_1.IsPointOnWay(point, maxDist);
	}

	// Token: 0x06002105 RID: 8453 RVA: 0x002FA154 File Offset: 0x002F8354
	public Vector3? FindPointFarThan(float dist, out int index)
	{
		index = 0;
		if (this.BotCurrentPathAbstractClass_1 == null)
		{
			return null;
		}
		Vector3 position = this.BotOwner_0.Position;
		float num = 0f;
		for (int i = this.BotCurrentPathAbstractClass_1.CurIndex; i < this.BotCurrentPathAbstractClass_1.Length; i++)
		{
			Vector3 point = this.BotCurrentPathAbstractClass_1.GetPoint(i);
			float magnitude = (position - point).magnitude;
			num += magnitude;
			if (num > dist)
			{
				index = i;
				return new Vector3?(point);
			}
		}
		return null;
	}

	// Token: 0x06002106 RID: 8454 RVA: 0x0018CE0B File Offset: 0x0018B00B
	public List<Vector3> GetCornersFromIndex(int index)
	{
		if (this.BotCurrentPathAbstractClass_1 == null)
		{
			return null;
		}
		return this.BotCurrentPathAbstractClass_1.GetCornersFromIndex(index);
	}

	// Token: 0x04001762 RID: 5986
	public Action<int, Vector3[]> onPathCornerChanged;

	// Token: 0x04001763 RID: 5987
	[NonSerialized]
	public string String_0;

	// Token: 0x04001764 RID: 5988
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x04001765 RID: 5989
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001766 RID: 5990
	[NonSerialized]
	public GClass551 Gclass551_0 = new GClass551();

	// Token: 0x04001767 RID: 5991
	[NonSerialized]
	public BotCurrentPathAbstractClass BotCurrentPathAbstractClass;

	// Token: 0x04001768 RID: 5992
	[NonSerialized]
	public BotCurrentPathAbstractClass BotCurrentPathAbstractClass_1;

	// Token: 0x04001769 RID: 5993
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400176A RID: 5994
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400176B RID: 5995
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x0400176C RID: 5996
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400176D RID: 5997
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400176E RID: 5998
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x0400176F RID: 5999
	public Vector3 StopPos;

	// Token: 0x04001770 RID: 6000
	[NonSerialized]
	public const float Float_3 = 25f;

	// Token: 0x04001771 RID: 6001
	[NonSerialized]
	public float Float_4 = 5f;

	// Token: 0x04001772 RID: 6002
	[NonSerialized]
	public static NavMeshPath NavMeshPath_0 = new NavMeshPath();

	// Token: 0x04001773 RID: 6003
	[NonSerialized]
	public static NavMeshPath NavMeshPath_1 = new NavMeshPath();

	// Token: 0x04001774 RID: 6004
	[NonSerialized]
	public static NavMeshPath NavMeshPath_2 = new NavMeshPath();

	// Token: 0x04001775 RID: 6005
	[NonSerialized]
	public static NavMeshPath NavMeshPath_3 = new NavMeshPath();

	// Token: 0x04001776 RID: 6006
	[NonSerialized]
	public static NavMeshPath NavMeshPath_4 = new NavMeshPath();

	// Token: 0x04001777 RID: 6007
	[NonSerialized]
	public float Float_5 = 1.44f;

	// Token: 0x020022BC RID: 8892
	[CompilerGenerated]
	public class Class249
	{
		// Token: 0x06010EF6 RID: 69366 RVA: 0x00646510 File Offset: 0x00644710
		public float method_0(List<Vector3> path)
		{
			float num = float.MaxValue;
			foreach (Vector3 b in path)
			{
				float sqrMagnitude = (this.centerAvoid - b).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
				}
			}
			return num;
		}

		// Token: 0x06010EF7 RID: 69367 RVA: 0x0064657C File Offset: 0x0064477C
		public float method_1(List<Vector3> path)
		{
			float num = float.MaxValue;
			foreach (Vector3 a in this.subAvoids)
			{
				foreach (Vector3 b in path)
				{
					float sqrMagnitude = (a - b).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
					}
				}
			}
			return num;
		}

		// Token: 0x0400D183 RID: 53635
		public Vector3 centerAvoid;

		// Token: 0x0400D184 RID: 53636
		public List<Vector3> subAvoids;
	}
}
