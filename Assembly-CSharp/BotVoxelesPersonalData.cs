using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using UnityEngine;

// Token: 0x02000220 RID: 544
public class BotVoxelesPersonalData : GClass429
{
	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0017E4B7 File Offset: 0x0017C6B7
	public int MaxX
	{
		get
		{
			return this.Data.MaxX;
		}
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0017E4C4 File Offset: 0x0017C6C4
	public int MaxY
	{
		get
		{
			return this.Data.MaxY;
		}
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06000D1B RID: 3355 RVA: 0x0017E4D1 File Offset: 0x0017C6D1
	public int MaxZ
	{
		get
		{
			return this.Data.MaxZ;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0017E4DE File Offset: 0x0017C6DE
	public Vector3 _min
	{
		get
		{
			return this.Data.MinVoxelesValues;
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0017E4EB File Offset: 0x0017C6EB
	// (set) Token: 0x06000D1E RID: 3358 RVA: 0x0017E4F3 File Offset: 0x0017C6F3
	public NavGraphVoxelSimple CurVoxel { get; set; }

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x06000D1F RID: 3359 RVA: 0x0029C270 File Offset: 0x0029A470
	// (remove) Token: 0x06000D20 RID: 3360 RVA: 0x0029C2A8 File Offset: 0x0029A4A8
	public event Action<NavGraphVoxelSimple> OnVoxelChange;

	// Token: 0x06000D21 RID: 3361 RVA: 0x0017E4FC File Offset: 0x0017C6FC
	public BotVoxelesPersonalData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0017E510 File Offset: 0x0017C710
	public List<CustomNavigationPoint> Points(Func<CustomNavigationPoint, bool> func)
	{
		return this.AllPoints.Where(func).ToList<CustomNavigationPoint>();
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x0029C2E0 File Offset: 0x0029A4E0
	public void Activate(AICoversData data)
	{
		this.Data = data;
		int id = this.BotOwner_0.Id;
		this.AllPoints = data.GetCovers(id);
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x0029C310 File Offset: 0x0029A510
	public int GetLastConnectionId()
	{
		int connectionGroupId;
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.LastCover != null)
		{
			connectionGroupId = this.BotOwner_0.Memory.BotCurrentCoverInfo.LastCover.CorePointInGame.ConnectionGroupId;
		}
		else
		{
			connectionGroupId = this.BotOwner_0.VoxelesPersonalData.CurVoxel.PointStartSearch.CorePointInGame.ConnectionGroupId;
		}
		return connectionGroupId;
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x0029C378 File Offset: 0x0029A578
	public NavGraphVoxelSimple GetVoxelSafe(Vector3 pos, bool withLogs = false)
	{
		int num = (int)((float)((int)(pos.x - this._min.x)) / 10f);
		int num2 = (int)((float)((int)(pos.y - this._min.y)) / 5f);
		int num3 = (int)((float)((int)(pos.z - this._min.z)) / 10f);
		num = Mathf.Clamp(num, 0, this.MaxX - 1);
		num2 = Mathf.Clamp(num2, 0, this.MaxY - 1);
		num3 = Mathf.Clamp(num3, 0, this.MaxZ - 1);
		if (withLogs)
		{
			Debug.LogError(string.Format("GetVoxelSafe graph voxel:  x:{0}  y:{1} z:{2}  MaxX:{3}  MaxZ:{4}  min:{5}   pos:{6}", new object[]
			{
				num,
				num2,
				num3,
				this.MaxX,
				this.MaxZ,
				this._min,
				pos
			}));
		}
		NavGraphVoxelSimple result;
		try
		{
			NavGraphVoxelSimple navGraphVoxelSimple = this.Data.VoxelesArray[num, num2, num3];
			if (navGraphVoxelSimple != null)
			{
				result = navGraphVoxelSimple;
			}
			else
			{
				string.Format("bot id:{0}  at pos:{1}  can't find SIMPLE voxel at :{2}  _min:{3}   MaxX:{4}  MaxY:{5} MaxZ:{6}  ", new object[]
				{
					this.BotOwner_0.Id,
					this.BotOwner_0.Position,
					pos,
					this._min,
					this.MaxX,
					this.MaxY,
					this.MaxZ
				});
				for (int i = 1; i < 10; i++)
				{
					foreach (NavGraphVoxelSimple navGraphVoxelSimple2 in this.Data.GetVoxelesExtended(num, num2, num3, i, false))
					{
						if (navGraphVoxelSimple2 != null && navGraphVoxelSimple2.HaveStartPointId)
						{
							return navGraphVoxelSimple2;
						}
					}
				}
				result = null;
			}
		}
		catch (Exception ex)
		{
			Debug.DrawRay(pos, Vector3.up * 50f, Color.yellow, 10f);
			Debug.LogError(string.Format("nav graph voxel error:  x:{0}  y:{1} z:{2}  MaxX:{3}  MaxZ:{4}", new object[]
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

	// Token: 0x06000D26 RID: 3366 RVA: 0x0029C618 File Offset: 0x0029A818
	public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int rad, bool onlyWithPoints)
	{
		int num = (int)((float)((int)(pos.x - this._min.x)) / 10f);
		int num2 = (int)((float)((int)(pos.y - this._min.y)) / 5f);
		int num3 = (int)((float)((int)(pos.z - this._min.z)) / 10f);
		num = Mathf.Clamp(num, 0, this.MaxX - 1);
		num2 = Mathf.Clamp(num2, 0, this.MaxY - 1);
		num3 = Mathf.Clamp(num3, 0, this.MaxZ - 1);
		return this.Data.GetVoxelesExtended(num, num2, num3, rad, onlyWithPoints);
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x0029C6BC File Offset: 0x0029A8BC
	public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage)
	{
		int num = (int)((float)((int)(pos.x - this._min.x)) / 10f);
		int num2 = (int)((float)((int)(pos.y - this._min.y)) / 5f);
		int num3 = (int)((float)((int)(pos.z - this._min.z)) / 10f);
		num = Mathf.Clamp(num, 0, this.MaxX - 1);
		num2 = Mathf.Clamp(num2, 0, this.MaxY - 1);
		num3 = Mathf.Clamp(num3, 0, this.MaxZ - 1);
		return this.Data.GetClosestsPointInVoxelesExtended(num, num2, num3, rad, pos, new int?(connectionGroup), withFoliage);
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x0017E523 File Offset: 0x0017C723
	public void SetCurrectVoxel(NavGraphVoxelSimple prevVoxel)
	{
		if (prevVoxel != this.CurVoxel)
		{
			this.CurVoxel = prevVoxel;
			Action<NavGraphVoxelSimple> onVoxelChange = this.OnVoxelChange;
			if (onVoxelChange == null)
			{
				return;
			}
			onVoxelChange(this.CurVoxel);
		}
	}

	// Token: 0x06000D29 RID: 3369 RVA: 0x0029C768 File Offset: 0x0029A968
	public NavGraphVoxelSimple GetVoxelSafeByIndex(int x, int y, int z)
	{
		x = Mathf.Clamp(x, 0, this.MaxX - 1);
		z = Mathf.Clamp(z, 0, this.MaxY - 1);
		y = Mathf.Clamp(y, 0, this.MaxZ - 1);
		return this.Data.VoxelesArray[x, y, z];
	}

	// Token: 0x04000B61 RID: 2913
	[NonSerialized]
	public List<CustomNavigationPoint> AllPoints = new List<CustomNavigationPoint>();

	// Token: 0x04000B62 RID: 2914
	[NonSerialized]
	public AICoversData Data;
}
