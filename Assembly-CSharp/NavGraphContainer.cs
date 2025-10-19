using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200022F RID: 559
public class NavGraphContainer : MonoBehaviour
{
	// Token: 0x06000D6B RID: 3435 RVA: 0x0029D678 File Offset: 0x0029B878
	public static List<GroupPoint> CollectCovers()
	{
		AICoversData aicoversData = AICoversData.CreateOrFind(false);
		return aicoversData.Points.ToList<GroupPoint>().Concat(aicoversData.AIManualPointsHolder.ManualPoints).ToList<GroupPoint>();
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x0029D6AC File Offset: 0x0029B8AC
	public static NavGraphEditorPoint smethod_0(Vector3 pos, NavGraphVoxel voxel, HashSet<NavGraphVoxel> used)
	{
		int i = 0;
		while (i < voxel.Neightbourhoods.Count)
		{
			NavGraphVoxel navGraphVoxel = voxel.Neightbourhoods[i];
			if (used.Contains(navGraphVoxel))
			{
				i++;
			}
			else
			{
				used.Add(navGraphVoxel);
				float num;
				NavGraphEditorPoint closestPoint = navGraphVoxel.GetClosestPoint(pos, out num, -1);
				if (closestPoint != null)
				{
					return closestPoint;
				}
				return NavGraphContainer.smethod_0(pos, navGraphVoxel, used);
			}
		}
		return null;
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x0029D708 File Offset: 0x0029B908
	public static List<IPositionPoint> smethod_1()
	{
		List<GroupPoint> list = NavGraphContainer.CollectCovers();
		List<IPositionPoint> list2 = new List<IPositionPoint>();
		foreach (GroupPoint item in list)
		{
			list2.Add(item);
		}
		return list2;
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0017E7F4 File Offset: 0x0017C9F4
	public Vector3 Min
	{
		get
		{
			return this.vector3_0;
		}
	}

	// Token: 0x17000364 RID: 868
	// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0017E7FC File Offset: 0x0017C9FC
	public Vector3 Max
	{
		get
		{
			return this.vector3_1;
		}
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x0029D764 File Offset: 0x0029B964
	public void InitEditor()
	{
		this.Path.Clear();
		this.Points.Clear();
		this.PointWays.Clear();
		this.DcPoints.Clear();
		this.DcPoints.Clear();
		this.DcPointWays.Clear();
		List<IPositionPoint> points = NavGraphContainer.smethod_1();
		this.method_0<IPositionPoint>(points);
		this.method_3();
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x0029D7C8 File Offset: 0x0029B9C8
	public NavGraphVoxel GetVoxelEditor(Vector3 pos)
	{
		int num = (int)((float)((int)(pos.x - this.vector3_0.x)) / 10f);
		int num2 = (int)((float)((int)(pos.y - this.vector3_0.y)) / 5f);
		int num3 = (int)((float)((int)(pos.z - this.vector3_0.z)) / 10f);
		NavGraphVoxel result;
		try
		{
			result = this.VoxelesArray[num, num2, num3];
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.DrawRay(pos, Vector3.up * 50f, Color.yellow, 10f);
			UnityEngine.Debug.LogError(string.Format("nav graph voxel error: x:{0}  y:{1}  z:{2}  MaxX:{3}  MaxY:{4}  MaxZ:{5}  min:{6} max:{7}  pos:{8}", new object[]
			{
				num,
				num2,
				num3,
				this.MaxX,
				this.MaxY,
				this.MaxZ,
				this.vector3_0,
				this.vector3_1,
				pos
			}));
			if (this.VoxelesArray != null)
			{
				UnityEngine.Debug.LogError(string.Format("VoxelesArray:{0}", this.VoxelesArray.Length));
			}
			throw ex;
		}
		return result;
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0029D91C File Offset: 0x0029BB1C
	public NavGraphVoxel GetVoxelSafe(Vector3 pos, bool withLogs = false)
	{
		int num = (int)((float)((int)(pos.x - this.vector3_0.x)) / 10f);
		int num2 = (int)((float)((int)(pos.y - this.vector3_0.y)) / 5f);
		int num3 = (int)((float)((int)(pos.z - this.vector3_0.z)) / 10f);
		num = Mathf.Clamp(num, 0, this.MaxX - 1);
		num3 = Mathf.Clamp(num3, 0, this.MaxZ - 1);
		num2 = Mathf.Clamp(num2, 0, this.MaxY - 1);
		if (withLogs)
		{
			UnityEngine.Debug.LogError(string.Format("GetVoxelSafe graph voxel:  x:{0}  y:{1} z:{2}  MaxX:{3}  MaxZ:{4}  min:{5}   pos:{6}", new object[]
			{
				num,
				num2,
				num3,
				this.MaxX,
				this.MaxZ,
				this.vector3_0,
				pos
			}));
		}
		NavGraphVoxel result;
		try
		{
			result = this.VoxelesArray[num, num2, num3];
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.DrawRay(pos, Vector3.up * 50f, Color.yellow, 10f);
			UnityEngine.Debug.LogError(string.Format("nav graph voxel error:  x:{0}  y:{1} z:{2}  MaxX:{3}  MaxZ:{4}", new object[]
			{
				num,
				num2,
				num3,
				this.MaxX,
				this.MaxZ
			}));
			throw ex;
		}
		return result;
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x0017E804 File Offset: 0x0017CA04
	public void ConvertDicToList()
	{
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x0029DAA8 File Offset: 0x0029BCA8
	public void ConvertListToDic()
	{
		this.DcPointWays.Clear();
		foreach (NavGraphEditorPointWay navGraphEditorPointWay in this.PointWays)
		{
			this.DcPointWays.Add(navGraphEditorPointWay.Id, navGraphEditorPointWay);
		}
		this.DcPath.Clear();
		foreach (NavGraphEditorPath navGraphEditorPath in this.Path)
		{
			this.DcPath.Add(navGraphEditorPath.Id, navGraphEditorPath);
		}
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x0017E806 File Offset: 0x0017CA06
	public NavGraphEditorPointWay GetWay(int navGraphEditorPointWay)
	{
		return this.DcPointWays[navGraphEditorPointWay];
	}

	// Token: 0x06000D76 RID: 3446 RVA: 0x0029DB6C File Offset: 0x0029BD6C
	public int GetNewId()
	{
		int num = this.int_1;
		this.int_1 = num + 1;
		return num;
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x0017E814 File Offset: 0x0017CA14
	public void ResetId()
	{
		this.int_1 = 10;
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x0017E81E File Offset: 0x0017CA1E
	public void AddPath(NavGraphEditorPath navGraphEditorPath)
	{
		this.Path.Add(navGraphEditorPath);
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x0017E82C File Offset: 0x0017CA2C
	public void AddWay(NavGraphEditorPointWay p1)
	{
		this.PointWays.Add(p1);
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0029DB8C File Offset: 0x0029BD8C
	public void CheckData()
	{
		if (!this.IsInited)
		{
			UnityEngine.Debug.LogError("do init");
			return;
		}
		int num = 0;
		foreach (NavGraphEditorPoint navGraphEditorPoint in this.Points)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			foreach (NavGraphEditorPointWay navGraphEditorPointWay in navGraphEditorPoint.ClosestPointsWaysArray)
			{
				num++;
				if (list.Contains(navGraphEditorPointWay.Id))
				{
					UnityEngine.Debug.LogError(string.Format("point have wrong:{0} have bad closetsWays:{1}", navGraphEditorPoint.Id, navGraphEditorPointWay.Id));
				}
				else
				{
					list.Add(navGraphEditorPointWay.Id);
				}
				if (list2.Contains(navGraphEditorPointWay.TargetPointId))
				{
					UnityEngine.Debug.LogError(string.Format("point have wrong:{0} have bad listIdsTrgs:{1}", navGraphEditorPoint.Id, navGraphEditorPointWay.TargetPointId));
				}
				else
				{
					list2.Add(navGraphEditorPointWay.TargetPointId);
				}
			}
		}
		UnityEngine.Debug.Log(string.Format("Check complete:{0}", num));
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0029DCE8 File Offset: 0x0029BEE8
	public void RefreshData()
	{
		this.ConvertListToDic();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		this.RefreshPointsData();
		foreach (KeyValuePair<int, NavGraphEditorPointWay> keyValuePair in this.DcPointWays)
		{
			NavGraphEditorPointWay value = keyValuePair.Value;
			NavGraphEditorPoint targetPoint;
			if (this.DcPoints.TryGetValue(value.TargetPointId, out targetPoint))
			{
				value.TargetPoint = targetPoint;
			}
			else
			{
				UnityEngine.Debug.LogError(string.Format(" RefreshData:  DcPoints:{0}  can't find trg TargetPointId:{1}  way:{2} StartPointId:{3}", new object[]
				{
					value.Id,
					value.TargetPointId,
					value.Id,
					value.StartPointId
				}));
			}
			NavGraphEditorPoint startPoint;
			if (this.DcPoints.TryGetValue(value.StartPointId, out startPoint))
			{
				value.StartPoint = startPoint;
			}
			else
			{
				UnityEngine.Debug.LogError(string.Format("RefreshData:  DcPoints:{0}  can't find startPoint :{1}  ", value.Id, value.StartPointId));
			}
			NavGraphEditorPath path;
			if (this.DcPath.TryGetValue(value.PathId, out path))
			{
				value.Path = path;
			}
			else
			{
				UnityEngine.Debug.LogError(string.Format(" RefreshData:  DcPoints:{0}  can't find path:{1}", value.Id, value.PathId));
			}
			NavGraphEditorPointWay reverse;
			if (this.DcPointWays.TryGetValue(value.ReverseId, out reverse))
			{
				value.Reverse = reverse;
			}
			else
			{
				UnityEngine.Debug.LogError(string.Format("RefreshData:  DcPoints:{0}  can't double path:{1}", value.Id, value.ReverseId));
			}
		}
		foreach (KeyValuePair<int, NavGraphEditorPath> keyValuePair2 in this.DcPath)
		{
			NavGraphEditorPath value2 = keyValuePair2.Value;
			value2.SetBaseCoef();
			NavGraphEditorPoint from;
			if (this.DcPoints.TryGetValue(value2.FromId, out from))
			{
				value2.From = from;
			}
			else
			{
				UnityEngine.Debug.LogError(string.Format(" RefreshData:  DcPath:{0}  can't from path:{1}", value2.Id, value2.FromId));
			}
			NavGraphEditorPoint to;
			if (this.DcPoints.TryGetValue(value2.ToId, out to))
			{
				value2.To = to;
			}
			else
			{
				UnityEngine.Debug.LogError(string.Format(" RefreshData:  DcPath:{0}  can't to path:{1}", value2.Id, value2.ToId));
			}
		}
		this.VoxelesArray = new NavGraphVoxel[this.MaxX, this.MaxY, this.MaxZ];
		try
		{
			int num = this.MaxX * this.MaxZ * this.MaxY;
			UnityEngine.Debug.Log(string.Format("Compare voxeles count:{0}  and  {1}", num, this.VoxelsList.Count));
			this.DcVoxeles.Clear();
			foreach (NavGraphVoxel navGraphVoxel in this.VoxelsList)
			{
				navGraphVoxel.Points = new List<NavGraphEditorPoint>();
				this.VoxelesArray[(int)navGraphVoxel.IndexX, (int)navGraphVoxel.IndexY, (int)navGraphVoxel.IndexZ] = navGraphVoxel;
				if (navGraphVoxel.PointsIds == null)
				{
					UnityEngine.Debug.LogError("voxel have no points is null");
				}
				else
				{
					foreach (int num2 in navGraphVoxel.PointsIds)
					{
						try
						{
							NavGraphEditorPoint item = this.DcPoints[num2];
							navGraphVoxel.Points.Add(item);
						}
						catch (Exception)
						{
							UnityEngine.Debug.LogError(string.Format("ERROR! try get point from voxel by id:{0}   ", num2));
						}
					}
					if (!this.DcVoxeles.ContainsKey((int)navGraphVoxel.Id))
					{
						this.DcVoxeles.Add((int)navGraphVoxel.Id, navGraphVoxel);
					}
				}
			}
			this.method_1(this.DcVoxeles);
			foreach (NavGraphVoxel navGraphVoxel2 in this.VoxelsList)
			{
				GClass417.CachePathesToVoxel(navGraphVoxel2, false);
			}
			if (this.DoorLinks != null)
			{
				foreach (NavMeshDoorLink navMeshDoorLink in this.DoorLinks)
				{
					NavGraphEditorPath connectedNavGraphOpenStatePath;
					if (navMeshDoorLink.ConnectedNavGraphPathOpenStateId > 0 && this.DcPath.TryGetValue(navMeshDoorLink.ConnectedNavGraphPathOpenStateId, out connectedNavGraphOpenStatePath))
					{
						navMeshDoorLink.ConnectedNavGraphOpenStatePath = connectedNavGraphOpenStatePath;
					}
					NavGraphEditorPath connectedNavGraphCloseStatePath;
					if (navMeshDoorLink.ConnectedNavGraphPathCloseStateId > 0 && this.DcPath.TryGetValue(navMeshDoorLink.ConnectedNavGraphPathCloseStateId, out connectedNavGraphCloseStatePath))
					{
						navMeshDoorLink.ConnectedNavGraphCloseStatePath = connectedNavGraphCloseStatePath;
					}
				}
			}
			this.method_2(this.MaxX, this.MaxY, this.MaxZ);
		}
		catch (Exception arg)
		{
			UnityEngine.Debug.LogError(string.Format("Refresh error   \n:{0}  ", arg));
		}
		List<IPositionPoint> points = NavGraphContainer.smethod_1();
		this.method_0<IPositionPoint>(points);
		stopwatch.Stop();
		UnityEngine.Debug.Log(string.Format("Refresh nav graph ends ElapsedMilliseconds:{0}", stopwatch.ElapsedMilliseconds));
		this.IsInited = true;
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x0029E2DC File Offset: 0x0029C4DC
	public void RemovePoint(NavGraphEditorPoint point)
	{
		if (point == null)
		{
			UnityEngine.Debug.LogError("Try remove null point");
			return;
		}
		this.Points.Remove(point);
		this.DcPoints.Remove(point.Id);
		foreach (NavGraphEditorPoint navGraphEditorPoint in point.ClosestPointsAsPoints)
		{
			navGraphEditorPoint.ClosestPointsAsPoints.Remove(point);
		}
		foreach (NavGraphEditorPointWay navGraphEditorPointWay in point.ClosestPointsWaysArray.ToList<NavGraphEditorPointWay>())
		{
			navGraphEditorPointWay.TargetPoint.ClosestPointsWaysIds.Remove(navGraphEditorPointWay.ReverseId);
			navGraphEditorPointWay.TargetPoint.ClosestPointsWaysArray.Remove(navGraphEditorPointWay.Reverse);
			this.PointWays.Remove(navGraphEditorPointWay);
			this.PointWays.Remove(navGraphEditorPointWay.Reverse);
			this.Path.Remove(navGraphEditorPointWay.Path);
			this.DcPath.Remove(navGraphEditorPointWay.PathId);
			this.DcPointWays.Remove(navGraphEditorPointWay.Id);
			this.DcPointWays.Remove(navGraphEditorPointWay.Reverse.Id);
			this.DcPath.Remove(navGraphEditorPointWay.PathId);
		}
		this.GetVoxelSafe(point.Position, false).RemovePoint(point);
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x0029E468 File Offset: 0x0029C668
	public void RefreshPointsData()
	{
		this.DcPoints.Clear();
		this.DcPointWays.Clear();
		foreach (NavGraphEditorPoint navGraphEditorPoint in this.Points)
		{
			this.DcPoints.Add(navGraphEditorPoint.Id, navGraphEditorPoint);
		}
		foreach (NavGraphEditorPointWay navGraphEditorPointWay in this.PointWays)
		{
			this.DcPointWays.Add(navGraphEditorPointWay.Id, navGraphEditorPointWay);
		}
		foreach (KeyValuePair<int, NavGraphEditorPoint> keyValuePair in this.DcPoints)
		{
			NavGraphEditorPoint value = keyValuePair.Value;
			List<NavGraphEditorPointWay> list = new List<NavGraphEditorPointWay>();
			value.ClosestPointsAsPoints = new HashSet<NavGraphEditorPoint>();
			foreach (int num in value.ClosestPointsWaysIds)
			{
				NavGraphEditorPointWay navGraphEditorPointWay2;
				if (this.DcPointWays.TryGetValue(num, out navGraphEditorPointWay2))
				{
					list.Add(navGraphEditorPointWay2);
					value.ClosestPointsAsPoints.Add(navGraphEditorPointWay2.TargetPoint);
				}
				else
				{
					UnityEngine.Debug.LogError(string.Format("RefreshData:  point:{0}  can't find way:{1} DcPointWays:{2}", value.Id, num, this.DcPointWays.Count));
				}
			}
			value.ClosestPointsWaysArray = list.ToList<NavGraphEditorPointWay>();
			value.IsInited = true;
		}
	}

	// Token: 0x06000D7E RID: 3454 RVA: 0x0017E83A File Offset: 0x0017CA3A
	public void SetLastWayAstar(GClass420 wayStarCalc)
	{
		this.gclass420_0 = wayStarCalc;
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x0029E644 File Offset: 0x0029C844
	public bool HaveSamePath(NavGraphEditorPoint from, NavGraphEditorPoint to)
	{
		NavGraphContainer.Class158 @class = new NavGraphContainer.Class158();
		@class.from = from;
		@class.to = to;
		return this.Path.FirstOrDefault(new Func<NavGraphEditorPath, bool>(@class.method_0)) != null;
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0029E680 File Offset: 0x0029C880
	public NavGraphEditorPoint GetClosets(Vector3 pos)
	{
		NavGraphVoxel voxelSafe = this.GetVoxelSafe(pos, false);
		float num;
		NavGraphEditorPoint closestPoint = voxelSafe.GetClosestPoint(pos, out num, -1);
		if (closestPoint != null)
		{
			return closestPoint;
		}
		NavGraphEditorPoint navGraphEditorPoint = NavGraphContainer.smethod_0(pos, voxelSafe, new HashSet<NavGraphVoxel>
		{
			voxelSafe
		});
		if (navGraphEditorPoint != null)
		{
			return navGraphEditorPoint;
		}
		return this.Points.FirstOrDefault<NavGraphEditorPoint>();
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x0017E843 File Offset: 0x0017CA43
	public int GetSearchIdInGame()
	{
		this.int_0++;
		return this.int_0;
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0029E6D0 File Offset: 0x0029C8D0
	public NavGraphVoxel GetVoxelByIndex(int i, int j, int k)
	{
		i = Mathf.Clamp(i, 0, this.MaxX - 1);
		j = Mathf.Clamp(j, 0, this.MaxY - 1);
		k = Mathf.Clamp(k, 0, this.MaxZ - 1);
		return this.VoxelesArray[i, j, k];
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0029E724 File Offset: 0x0029C924
	public void method_0<T>(List<T> points) where T : IPositionPoint
	{
		this.vector3_1 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		this.vector3_0 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		foreach (T t in points)
		{
			float x = t.Position.x;
			float y = t.Position.y;
			float z = t.Position.z;
			if (x > this.vector3_1.x)
			{
				this.vector3_1.x = x;
			}
			if (z > this.vector3_1.z)
			{
				this.vector3_1.z = z;
			}
			if (y > this.vector3_1.y)
			{
				this.vector3_1.y = y;
			}
			if (x < this.vector3_0.x)
			{
				this.vector3_0.x = x;
			}
			if (z < this.vector3_0.z)
			{
				this.vector3_0.z = z;
			}
			if (y < this.vector3_0.y)
			{
				this.vector3_0.y = y;
			}
		}
		this.vector3_0.x = (float)((int)(this.vector3_0.x - 1f));
		this.vector3_0.y = (float)((int)(this.vector3_0.y - 1f));
		this.vector3_0.z = (float)((int)(this.vector3_0.z - 1f));
		this.vector3_1.x = (float)((int)(this.vector3_1.x + 1f));
		this.vector3_1.y = (float)((int)(this.vector3_1.y + 1f));
		this.vector3_1.z = (float)((int)(this.vector3_1.z + 1f));
		UnityEngine.Debug.Log(string.Format("InitMinMax: min:{0} max:{1}   points:{2}", this.vector3_0, this.vector3_1, points.Count));
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0029E96C File Offset: 0x0029CB6C
	public void method_1(Dictionary<int, NavGraphVoxel> dcVoxeles)
	{
		foreach (KeyValuePair<int, NavGraphVoxel> keyValuePair in dcVoxeles)
		{
			NavGraphVoxel value = keyValuePair.Value;
			value.Neightbourhoods = new List<NavGraphVoxel>();
			foreach (int key in value.NeightbourhoodsIds)
			{
				value.Neightbourhoods.Add(dcVoxeles[key]);
			}
		}
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0029EA18 File Offset: 0x0029CC18
	public void method_2(int deltaX, int deltaY, int deltaZ)
	{
		for (int i = 0; i < deltaX; i++)
		{
			for (int j = 0; j < deltaZ; j++)
			{
				for (int k = 0; k < deltaY; k++)
				{
					NavGraphVoxel navGraphVoxel = this.VoxelesArray[i, k, j];
					navGraphVoxel.Neightbourhoods = new List<NavGraphVoxel>();
					if (i > 0)
					{
						navGraphVoxel.AddNeightbourhood(this.VoxelesArray[i - 1, k, j]);
					}
					if (i < deltaX - 1)
					{
						navGraphVoxel.AddNeightbourhood(this.VoxelesArray[i + 1, k, j]);
					}
					if (j > 0)
					{
						navGraphVoxel.AddNeightbourhood(this.VoxelesArray[i, k, j - 1]);
					}
					if (j < deltaZ - 1)
					{
						navGraphVoxel.AddNeightbourhood(this.VoxelesArray[i, k, j + 1]);
					}
				}
			}
		}
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0029EAE4 File Offset: 0x0029CCE4
	public void method_3()
	{
		int num = 1 + (int)((this.vector3_1.x - this.vector3_0.x) / 10f);
		int num2 = 2 + (int)((this.vector3_1.y - this.vector3_0.y) / 5f);
		int num3 = 1 + (int)((this.vector3_1.z - this.vector3_0.z) / 10f);
		UnityEngine.Debug.DrawLine(this.vector3_0, this.vector3_1, Color.red, 10f);
		this.VoxelesArray = new NavGraphVoxel[num, num2, num3];
		this.VoxelsList = new List<NavGraphVoxel>(num * num3);
		int num4 = 0;
		for (int i = 0; i < num; i++)
		{
			float x = this.vector3_0.x + (float)i * 10f;
			for (int j = 0; j < num3; j++)
			{
				float z = this.vector3_0.z + (float)j * 10f;
				for (int k = 0; k < num2; k++)
				{
					float y = this.vector3_0.y + (float)k * 5f;
					NavGraphVoxel navGraphVoxel = new NavGraphVoxel(new Vector3(x, y, z), i, k, j, num4++);
					this.VoxelsList.Add(navGraphVoxel);
					this.VoxelesArray[i, k, j] = navGraphVoxel;
				}
			}
		}
		this.method_2(num, num2, num3);
		this.MaxX = num;
		this.MaxY = num2;
		this.MaxZ = num3;
		UnityEngine.Debug.Log(string.Format("Voxeles created  min:{0}   max:{1}   deltaX:{2}   deltaY:{3} deltaZ:{4}", new object[]
		{
			this.vector3_0,
			this.vector3_1,
			num,
			num2,
			num3
		}));
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0017E859 File Offset: 0x0017CA59
	public void OnDrawGizmos()
	{
		if (!this.IsInited)
		{
			return;
		}
		GClass420 gclass = this.gclass420_0;
		if (gclass != null)
		{
			gclass.OnDrawGizmosSelected();
		}
		if (this._drawSelected)
		{
			this.method_4();
		}
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0029ECB8 File Offset: 0x0029CEB8
	public void method_4()
	{
		Vector3 position = Camera.current.transform.position;
		float num = this.DistDrawCover * this.DistDrawCover;
		Vector3 vector = Vector3.up * 0.1f;
		foreach (NavGraphEditorPoint navGraphEditorPoint in this.Points)
		{
			if ((navGraphEditorPoint.Position - position).sqrMagnitude < num)
			{
				Color color = navGraphEditorPoint.HaveLinkedCover ? Color.yellow : (navGraphEditorPoint.HavePatrol ? Color.blue : Color.green);
				Gizmos.color = color;
				Gizmos.DrawRay(navGraphEditorPoint.Position, vector);
				GClass810.DrawCircle(navGraphEditorPoint.Position, color, 0.05f);
				GClass810.DrawCircle(navGraphEditorPoint.Position + vector, color, 0.1f);
			}
		}
		Gizmos.color = Color.magenta;
		foreach (NavGraphEditorPath navGraphEditorPath in this.Path)
		{
			if ((navGraphEditorPath.MidPos() - position).sqrMagnitude < num)
			{
				navGraphEditorPath.DrawGizmosSelected(vector);
			}
		}
		this.method_5();
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0017E883 File Offset: 0x0017CA83
	public void OnDrawGizmosSelected()
	{
		if (!this.IsInited)
		{
			return;
		}
		if (!this._drawSelected)
		{
			this.method_4();
		}
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x0029EE2C File Offset: 0x0029D02C
	public void method_5()
	{
		if (!this.DrawVoxeles)
		{
			return;
		}
		Gizmos.DrawRay(this.vector3_0, Vector3.up * 100f);
		Vector3 position = Camera.current.transform.position;
		float num = this.DistDrawVoxeles * this.DistDrawVoxeles;
		for (int i = 0; i < this.MaxX; i++)
		{
			for (int j = 0; j < this.MaxZ; j++)
			{
				for (int k = 0; k < this.MaxY; k++)
				{
					NavGraphVoxel navGraphVoxel = this.VoxelesArray[i, k, j];
					if ((navGraphVoxel.Position - position).sqrMagnitude <= num)
					{
						navGraphVoxel.OnDrawGizmos(Color.cyan, 1f);
					}
				}
			}
		}
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0029EEEC File Offset: 0x0029D0EC
	public static NavGraphContainer CreateOfFind()
	{
		NavGraphContainer navGraphContainer = UnityEngine.Object.FindObjectOfType<NavGraphContainer>();
		if (navGraphContainer != null)
		{
			return navGraphContainer;
		}
		navGraphContainer = new GameObject("NavGraphContainer").AddComponent<NavGraphContainer>();
		BotZone botZone = UnityEngine.Object.FindObjectOfType<BotZone>();
		if (botZone != null)
		{
			navGraphContainer.transform.SetParent(botZone.transform.parent);
		}
		return navGraphContainer;
	}

	// Token: 0x04000B96 RID: 2966
	public List<NavMeshDoorLink> DoorLinks;

	// Token: 0x04000B97 RID: 2967
	public List<NavGraphEditorPoint> Points = new List<NavGraphEditorPoint>();

	// Token: 0x04000B98 RID: 2968
	public List<NavGraphEditorPath> Path = new List<NavGraphEditorPath>();

	// Token: 0x04000B99 RID: 2969
	public List<NavGraphEditorPointWay> PointWays = new List<NavGraphEditorPointWay>();

	// Token: 0x04000B9A RID: 2970
	public List<NavGraphVoxel> VoxelsList = new List<NavGraphVoxel>();

	// Token: 0x04000B9B RID: 2971
	[NonSerialized]
	public Dictionary<int, NavGraphEditorPoint> DcPoints = new Dictionary<int, NavGraphEditorPoint>();

	// Token: 0x04000B9C RID: 2972
	[NonSerialized]
	public Dictionary<int, NavGraphEditorPath> DcPath = new Dictionary<int, NavGraphEditorPath>();

	// Token: 0x04000B9D RID: 2973
	[NonSerialized]
	public Dictionary<int, NavGraphEditorPointWay> DcPointWays = new Dictionary<int, NavGraphEditorPointWay>();

	// Token: 0x04000B9E RID: 2974
	[NonSerialized]
	public Dictionary<int, NavGraphVoxel> DcVoxeles = new Dictionary<int, NavGraphVoxel>();

	// Token: 0x04000B9F RID: 2975
	[NonSerialized]
	public NavGraphVoxel[,,] VoxelesArray;

	// Token: 0x04000BA0 RID: 2976
	public int MaxX;

	// Token: 0x04000BA1 RID: 2977
	public int MaxY;

	// Token: 0x04000BA2 RID: 2978
	public int MaxZ;

	// Token: 0x04000BA3 RID: 2979
	public bool _drawSelected;

	// Token: 0x04000BA4 RID: 2980
	public float DistDrawCover = 10f;

	// Token: 0x04000BA5 RID: 2981
	public float DistDrawVoxeles = 10f;

	// Token: 0x04000BA6 RID: 2982
	public bool DrawVoxeles;

	// Token: 0x04000BA7 RID: 2983
	[NonSerialized]
	public bool IsInited;

	// Token: 0x04000BA8 RID: 2984
	[NonSerialized]
	private int int_0;

	// Token: 0x04000BA9 RID: 2985
	private Vector3 vector3_0;

	// Token: 0x04000BAA RID: 2986
	private Vector3 vector3_1;

	// Token: 0x04000BAB RID: 2987
	private int int_1 = 10;

	// Token: 0x04000BAC RID: 2988
	private GClass420 gclass420_0;

	// Token: 0x02002250 RID: 8784
	[CompilerGenerated]
	public class Class158
	{
		// Token: 0x06010E00 RID: 69120 RVA: 0x00644C28 File Offset: 0x00642E28
		public bool method_0(NavGraphEditorPath x)
		{
			if (x.FromId == this.from.Id)
			{
				if (x.ToId == this.to.Id)
				{
					return true;
				}
			}
			return x.FromId == this.to.Id && x.ToId == this.from.Id;
		}

		// Token: 0x0400D063 RID: 53347
		public NavGraphEditorPoint from;

		// Token: 0x0400D064 RID: 53348
		public NavGraphEditorPoint to;
	}
}
