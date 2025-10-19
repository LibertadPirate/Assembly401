using System;
using System.Collections;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004FD RID: 1277
[Serializable]
public class PatrolPoint : MonoBehaviour, IPositionPoint, IAICorePointLink
{
	// Token: 0x17000729 RID: 1833
	// (get) Token: 0x06002A2C RID: 10796 RVA: 0x00192AAA File Offset: 0x00190CAA
	public int IdPoint
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x1700072A RID: 1834
	// (get) Token: 0x06002A2D RID: 10797 RVA: 0x00192AB2 File Offset: 0x00190CB2
	// (set) Token: 0x06002A2E RID: 10798 RVA: 0x00192ABA File Offset: 0x00190CBA
	public BotOwner Owner { get; set; }

	// Token: 0x1700072B RID: 1835
	// (get) Token: 0x06002A2F RID: 10799 RVA: 0x00192AC3 File Offset: 0x00190CC3
	public Vector3 position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x1700072C RID: 1836
	// (get) Token: 0x06002A30 RID: 10800 RVA: 0x00192AD0 File Offset: 0x00190CD0
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x1700072D RID: 1837
	// (get) Token: 0x06002A31 RID: 10801 RVA: 0x00192ADD File Offset: 0x00190CDD
	public bool HaveLookSide
	{
		get
		{
			return this.LookIndexes > 0;
		}
	}

	// Token: 0x1700072E RID: 1838
	// (get) Token: 0x06002A32 RID: 10802 RVA: 0x00192AE8 File Offset: 0x00190CE8
	public int LookIndexes
	{
		get
		{
			if (this.PointWithLookSides == null)
			{
				return -1;
			}
			return this.PointWithLookSides.Directions.Count;
		}
	}

	// Token: 0x1700072F RID: 1839
	// (get) Token: 0x06002A33 RID: 10803 RVA: 0x00192B0A File Offset: 0x00190D0A
	// (set) Token: 0x06002A34 RID: 10804 RVA: 0x00192B12 File Offset: 0x00190D12
	public AICorePoint CorePointInGame { get; set; }

	// Token: 0x17000730 RID: 1840
	// (get) Token: 0x06002A35 RID: 10805 RVA: 0x00192B1B File Offset: 0x00190D1B
	public int SubPointsCount
	{
		get
		{
			return this.subPoints.Count;
		}
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x00192B28 File Offset: 0x00190D28
	public void Awake()
	{
		this.subPoints = this.method_0();
	}

	// Token: 0x06002A37 RID: 10807 RVA: 0x00192B36 File Offset: 0x00190D36
	public Vector3 PositionForTest()
	{
		if (this.ActionData != null)
		{
			return this.ActionData.GoTo;
		}
		return this.Position;
	}

	// Token: 0x06002A38 RID: 10808 RVA: 0x00192B58 File Offset: 0x00190D58
	public Vector3 LookDir(int index)
	{
		return this.PointWithLookSides.Directions[index];
	}

	// Token: 0x06002A39 RID: 10809 RVA: 0x0031F3BC File Offset: 0x0031D5BC
	public void SetOwner(BotOwner owner)
	{
		if (owner != null)
		{
			if (this.subPoints.Count > 0 && owner.BotFollower.HaveBoss)
			{
				return;
			}
			foreach (PatrolPoint patrolPoint in owner.PatrollingData.Way.Points)
			{
				if (patrolPoint.Owner == this.Owner)
				{
					patrolPoint.SetOwner(null);
				}
			}
		}
		if (this.ActionData != null && this.Owner != null && owner == null)
		{
			this.ActionData.SetLeaveUser(this.Owner);
		}
		this.Owner = owner;
		if (this.ActionData != null)
		{
			this.ActionData.SetCurrentUser(this.Owner);
		}
	}

	// Token: 0x06002A3A RID: 10810 RVA: 0x00192B6B File Offset: 0x00190D6B
	public int GetOwnerId()
	{
		if (this.Owner == null)
		{
			return -1;
		}
		return this.Owner.Id;
	}

	// Token: 0x06002A3B RID: 10811 RVA: 0x0031F4B0 File Offset: 0x0031D6B0
	public void CreateSubPoints(PatrolWay way)
	{
		int num = 6;
		this.method_1();
		List<PatrolPoint> list = this.method_0();
		if (this.SubManual)
		{
			PointWithLookSides component = base.GetComponent<PointWithLookSides>();
			if (component != null)
			{
				this.PointWithLookSides = component;
				component.Refresh();
			}
			this.subPoints = new List<PatrolPoint>();
			using (IEnumerator enumerator = base.transform.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					NavMeshHit navMeshHit;
					if (NavMesh.SamplePosition(transform.position + Vector3.up, out navMeshHit, 1.5f, -1))
					{
						transform.position = navMeshHit.position;
					}
					else
					{
						string str = (transform.parent != null) ? transform.parent.name : "No parent";
						Debug.LogError("Can't sample to to navmesh " + transform.name + "  with SubManual == true  parent:" + str);
					}
					PatrolPoint component2 = transform.GetComponent<PatrolPoint>();
					NavMeshPath navMeshPath = new NavMeshPath();
					if (NavMesh.CalculatePath(this.Position, transform.position, -1, navMeshPath))
					{
						if (navMeshPath.status != NavMeshPathStatus.PathComplete)
						{
							Debug.LogError(string.Concat(new string[]
							{
								"Can't cal path:",
								transform.gameObject.name,
								" with some of sub points ",
								base.gameObject.name,
								". This points setted manually. SO FIX IT!!!!222"
							}));
						}
						else
						{
							float magnitude = (navMeshPath.corners[0] - this.Position).magnitude;
							float magnitude2 = (navMeshPath.corners[navMeshPath.corners.Length - 1] - transform.position).magnitude;
							if (magnitude > 0.7f)
							{
								Debug.LogError(string.Format("distToStart ERROR  {0}  {1}   {2}", magnitude, transform.gameObject.name, base.gameObject.name));
							}
							if (magnitude2 > 0.7f)
							{
								Debug.LogError(string.Format("distToEnd ERROR  {0} {1}   {2}", magnitude2, transform.gameObject.name, base.gameObject.name));
							}
						}
					}
					else
					{
						Debug.LogError("Can't cal path with some of sub points " + base.gameObject.name + ". This points setted manually. SO FIX IT!!!!111");
					}
					if (component2 != null)
					{
						this.subPoints.Add(component2);
						PointWithLookSides componentInChildren = component2.GetComponentInChildren<PointWithLookSides>();
						bool flag = false;
						bool flag2 = false;
						if (componentInChildren != null)
						{
							flag = true;
							component2.PointWithLookSides = componentInChildren;
						}
						PointWithLookSides component3 = component2.GetComponent<PointWithLookSides>();
						if (component3 != null)
						{
							flag2 = true;
							component2.PointWithLookSides = component3;
						}
						if (flag && flag2)
						{
							Debug.LogError("Patrol point " + base.gameObject.name + "  have 2 PointWithLookSides");
						}
						if (component2.PointWithLookSides != null)
						{
							component2.PointWithLookSides.Refresh();
						}
					}
				}
				goto IL_3B9;
			}
		}
		foreach (PatrolPoint patrolPoint in list)
		{
			UnityEngine.Object.DestroyImmediate(patrolPoint.gameObject);
		}
		this.subPoints = new List<PatrolPoint>();
		this.method_2(1.7f * way.CoefSubPoints, 0f);
		this.method_2(2.5f * way.CoefSubPoints, 0f);
		this.method_2(3.4f * way.CoefSubPoints, 0f);
		if (this.subPoints.Count <= num)
		{
			this.method_2(1.7f * way.CoefSubPoints, 1f);
			this.method_2(2.5f * way.CoefSubPoints, 1f);
		}
		IL_3B9:
		int num2 = num + 1;
		if (this.subPoints.Count <= num2)
		{
			int i = num2 - this.subPoints.Count;
			while (i > 0)
			{
				i--;
				PatrolPoint patrolPoint2;
				if (this.subPoints.Count > 0)
				{
					patrolPoint2 = this.subPoints.RandomElement<PatrolPoint>();
				}
				else
				{
					patrolPoint2 = this;
				}
				Vector3 position = patrolPoint2.transform.position;
				float num3 = 1f;
				float x = GClass856.Random(-1f, num3);
				float z = GClass856.Random(-1f, num3);
				Vector3 b = new Vector3(x, 0f, z);
				if (!this.method_3(position + b, num3, 2f, num3, false))
				{
					num3 = 0.1f;
					x = GClass856.Random(-0.1f, num3);
					z = GClass856.Random(-0.1f, num3);
					b = new Vector3(x, 0f, z);
					this.method_3(position + b, num3, 2f, num3, false);
				}
			}
			i = num - this.subPoints.Count;
			if (i > 0)
			{
				Debug.LogWarning("Auto fixed subpoints of:" + base.gameObject.name);
			}
		}
		if (this.subPoints.Count <= num)
		{
			int num4 = 4;
			if (this.subPoints.Count <= 4)
			{
				Debug.LogError(string.Format("Под точек слишком мало Меньше:{0}. !!!!BLOCKER!!!!! Правь сейчас! name:{1}. ", num4, base.gameObject.name));
			}
			else
			{
				Debug.LogWarning(string.Format("Под точек слишком мало Меньше:{0}. name:{1}. This is not BLOCKER.Под точек нехватает. Это не полный пиздец, но ты лучше присмотрись!", num, base.gameObject.name));
			}
		}
		int num5 = 25;
		if (base.transform.childCount > 25)
		{
			Debug.LogError(string.Format("1Под точек as Transform Больше {0} < {1} name:{2}. This is not BLOCKER. Но лучше посмотреть, явно их многовато!", num5, base.transform.childCount, base.gameObject.name));
		}
		if (this.subPoints.Count > num5)
		{
			Debug.LogError(string.Format("1Под точек as subPoints Больше {0} < {1} name:{2}. This is not BLOCKER. Но лучше посмотреть, явно их многовато!", num5, this.subPoints.Count, base.gameObject.name));
		}
	}

	// Token: 0x06002A3C RID: 10812 RVA: 0x0031FABC File Offset: 0x0031DCBC
	public Vector3? GetLookDirection(int index, bool wasCutted)
	{
		if (index < 0 || this.LookIndexes < 0)
		{
			return null;
		}
		if (this.LookIndexes <= index)
		{
			return null;
		}
		return new Vector3?(this.PointWithLookSides.Directions[index]);
	}

	// Token: 0x06002A3D RID: 10813 RVA: 0x00192B88 File Offset: 0x00190D88
	public void SetWay(PatrolWay patrolWay)
	{
		this.PatrolWay = patrolWay;
	}

	// Token: 0x06002A3E RID: 10814 RVA: 0x0031FB0C File Offset: 0x0031DD0C
	public void CheckData(PatrolWay way)
	{
		if (way.PatrolType == PatrolType.reserved)
		{
			AReserveWayAction componentInChildren = base.GetComponentInChildren<AReserveWayAction>();
			if (componentInChildren == null)
			{
				Debug.LogError("Patrol point at reserv way have no data to use:" + base.gameObject.name);
				return;
			}
			this.ActionData = componentInChildren;
			this.ActionData.RefreshData();
		}
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x00192B91 File Offset: 0x00190D91
	public bool IsFreeFor(BotOwner botOwner = null)
	{
		return this.Owner == null || (!(botOwner == null) && botOwner == this.Owner);
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x00192BBA File Offset: 0x00190DBA
	public void TryAutoFixActionData()
	{
		if (this.ActionData != null)
		{
			this.ActionData.AutoFix();
		}
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x00192BD5 File Offset: 0x00190DD5
	public PatrolPoint GetSubPoint(int index)
	{
		return this.subPoints[Mathf.Clamp(index, 0, this.subPoints.Count - 1)];
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x00192BF6 File Offset: 0x00190DF6
	public void SetCorePoint(AICorePoint point)
	{
		this._corePointId = point.Id;
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x00192C04 File Offset: 0x00190E04
	public void Restore(AICorePointHolder holder)
	{
		this.CorePointInGame = holder.GetCorePoint(this._corePointId);
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x0031FB60 File Offset: 0x0031DD60
	public List<PatrolPoint> method_0()
	{
		this.PointWithLookSides = null;
		this.ActionData = null;
		List<PatrolPoint> list = new List<PatrolPoint>();
		List<GameObject> list2 = new List<GameObject>();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			PatrolPoint component = transform.GetComponent<PatrolPoint>();
			if (component != null)
			{
				list.Add(component);
			}
			else
			{
				PointWithLookSides component2 = transform.GetComponent<PointWithLookSides>();
				if (component2 != null)
				{
					this.PointWithLookSides = component2;
					this.PointWithLookSides.Refresh();
				}
				else
				{
					AReserveWayAction component3 = transform.GetComponent<AReserveWayAction>();
					if (component3 != null)
					{
						this.ActionData = component3;
					}
					else
					{
						list2.Add(transform.gameObject);
					}
				}
			}
		}
		if (list2.Count > 0)
		{
			Debug.LogError("Patrol point have child without any good data:" + base.gameObject.name + "    FIXED " + list2.Count.ToString());
			GameObject gameObject;
			PointWithLookSides pointWithLookSides;
			if (this.PointWithLookSides == null)
			{
				gameObject = new GameObject("Looks");
				pointWithLookSides = gameObject.AddComponent<PointWithLookSides>();
				gameObject.transform.SetParent(base.transform, false);
				gameObject.transform.localPosition = Vector3.zero;
			}
			else
			{
				pointWithLookSides = this.PointWithLookSides;
				gameObject = this.PointWithLookSides.gameObject;
			}
			foreach (GameObject gameObject2 in list2)
			{
				gameObject2.transform.SetParent(gameObject.transform, true);
				Vector3 vector = gameObject2.transform.position - base.transform.position;
				if (vector.sqrMagnitude <= 1E-06f)
				{
					Debug.LogError("WRONG DIST " + gameObject2.gameObject.name);
				}
				vector.y = 0f;
				vector = GClass855.NormalizeFastSelf(vector);
				pointWithLookSides.Directions.Add(vector);
			}
			this.PointWithLookSides = pointWithLookSides;
		}
		return list;
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x0031FD9C File Offset: 0x0031DF9C
	public void method_1()
	{
		foreach (LookDirections lookDirections in base.GetComponentsInChildren<LookDirections>())
		{
			float magnitude = (lookDirections.Position - base.transform.position).magnitude;
			if (magnitude > 12f)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"SubManual: distToCore > 12:",
					magnitude.ToString(),
					"    atpoint: ",
					base.gameObject.name,
					"   fix it MANUALLY"
				}));
			}
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(lookDirections.Position, out navMeshHit, 5f, -1))
			{
				if (navMeshHit.distance > 0.5f)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"SubManual: hit.distance too long:",
						navMeshHit.distance.ToString(),
						"    atpoint: ",
						base.gameObject.name,
						"    autofix"
					}));
				}
				NavMeshPath path = new NavMeshPath();
				if (NavMesh.CalculatePath(lookDirections.Position, navMeshHit.position, -1, path))
				{
					lookDirections.transform.position = navMeshHit.position;
					lookDirections.NormalizeLookSide();
					if (lookDirections.GetComponent<PatrolPoint>() == null)
					{
						lookDirections.gameObject.AddComponent<PatrolPoint>();
						GameObject gameObject = new GameObject("Look sides");
						PointWithLookSides pointWithLookSides = gameObject.AddComponent<PointWithLookSides>();
						gameObject.transform.SetParent(lookDirections.gameObject.transform, false);
						pointWithLookSides.Directions = new List<Vector3>();
						pointWithLookSides.Directions.Add(lookDirections.dir);
					}
				}
				else
				{
					Debug.LogError("SubManual: NO PATH AT SUB POINT:    at point: " + base.gameObject.name + "   fix it MANUALLY");
				}
			}
			else
			{
				Debug.LogError("SubManual: Can't find navmesh near:" + base.gameObject.name + "   fix it MANUALLY");
			}
		}
		LookDirections[] componentsInChildren = base.GetComponentsInChildren<LookDirections>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
		}
	}

	// Token: 0x06002A46 RID: 10822 RVA: 0x0031FF9C File Offset: 0x0031E19C
	public void method_2(float offset, float yOffset = 0f)
	{
		Vector3 vector = new Vector3(GClass856.Random(-1f, 1f), 0f, GClass856.Random(-1f, 1f));
		vector = GClass855.NormalizeFastSelf(vector) * offset;
		for (int i = 0; i < 4; i++)
		{
			vector = GClass855.RotateOnAngUp(vector, GClass856.Random(70f, 110f));
			Vector3 pos = this.position + vector;
			this.method_3(pos, offset, yOffset, 0.3f, true);
		}
	}

	// Token: 0x06002A47 RID: 10823 RVA: 0x00320020 File Offset: 0x0031E220
	public bool method_3(Vector3 pos, float offset, float yOffset, float sampleOffset, bool checkDdist)
	{
		NavMeshHit navMeshHit = default(NavMeshHit);
		if (NavMesh.SamplePosition(pos, out navMeshHit, sampleOffset + yOffset, -1))
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			if (NavMesh.CalculatePath(this.position, pos, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
			{
				float num = navMeshPath.CalculatePathLength();
				if (!checkDdist || num < offset * 4f)
				{
					Debug.DrawRay(navMeshHit.position, Vector3.up * 2f, Color.green, 5f);
					GameObject gameObject = new GameObject("SubPoint_" + (base.transform.childCount + 1).ToString());
					PatrolPoint item = gameObject.AddComponent<PatrolPoint>();
					gameObject.transform.SetParent(base.transform);
					gameObject.transform.position = navMeshHit.position;
					this.subPoints.Add(item);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002A48 RID: 10824 RVA: 0x0032010C File Offset: 0x0031E30C
	public void method_4()
	{
		Gizmos.color = new Color(0f, 1f, 1f, 0.9f);
		GClass850.DrawCube(base.transform.position, base.transform.rotation, new Vector3(1f, 4f, 1f) * 0.2f);
	}

	// Token: 0x06002A49 RID: 10825 RVA: 0x00320170 File Offset: 0x0031E370
	public void method_5()
	{
		if (GClass806.NoDrawSatelites)
		{
			return;
		}
		Gizmos.color = new Color(1f, 0.9215686f, 0.01568628f, 0.9f);
		if (this.subPoints != null)
		{
			foreach (PatrolPoint patrolPoint in this.subPoints)
			{
				if (patrolPoint != null)
				{
					GClass850.DrawCube(patrolPoint.transform.position, base.transform.rotation, new Vector3(1f, 4f, 1f) * 0.14f);
				}
			}
		}
	}

	// Token: 0x06002A4A RID: 10826 RVA: 0x00192C18 File Offset: 0x00190E18
	public void OnDrawGizmos()
	{
		if (GClass806.AlwaysDrawPatrolPoints)
		{
			this.method_7();
		}
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x00192C27 File Offset: 0x00190E27
	public void OnDrawGizmosSelected()
	{
		if (!GClass806.AlwaysDrawPatrolPoints)
		{
			this.method_7();
		}
		this.method_6();
	}

	// Token: 0x06002A4C RID: 10828 RVA: 0x00320230 File Offset: 0x0031E430
	public void method_6()
	{
		if (this.Owner != null)
		{
			Gizmos.color = new Color(0.8f, 0.2f, 0.4f, 0.7f);
			for (int i = 0; i < this.Owner.Id; i++)
			{
				Gizmos.DrawSphere(base.transform.position + Vector3.up * (1f + 0.2f * (float)i), 0.1f);
			}
		}
	}

	// Token: 0x06002A4D RID: 10829 RVA: 0x003202B4 File Offset: 0x0031E4B4
	public void method_7()
	{
		if (this.ActionData != null)
		{
			this.ActionData.DrawGizmos();
		}
		this.method_4();
		this.method_5();
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 50f))
		{
			Gizmos.DrawLine(base.transform.position, raycastHit.point);
		}
	}

	// Token: 0x040021B5 RID: 8629
	[SerializeField]
	private int _corePointId;

	// Token: 0x040021B6 RID: 8630
	public int Id;

	// Token: 0x040021B7 RID: 8631
	public bool CanUseByBoss = true;

	// Token: 0x040021B8 RID: 8632
	public PatrolWay PatrolWay;

	// Token: 0x040021B9 RID: 8633
	public bool ShallSit;

	// Token: 0x040021BA RID: 8634
	public PatrolPointType PatrolPointType;

	// Token: 0x040021BB RID: 8635
	public AReserveWayAction ActionData;

	// Token: 0x040021BC RID: 8636
	public PointWithLookSides PointWithLookSides;

	// Token: 0x040021BD RID: 8637
	public bool SubManual;

	// Token: 0x040021BE RID: 8638
	[SerializeField]
	private List<PatrolPoint> subPoints;

	// Token: 0x040021BF RID: 8639
	private bool _errorPrinted;
}
