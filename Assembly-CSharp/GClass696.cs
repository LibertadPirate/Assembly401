using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x0200059E RID: 1438
public class GClass696
{
	// Token: 0x06002F2F RID: 12079 RVA: 0x0032F65C File Offset: 0x0032D85C
	public StringBuilder DebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.IspawnPoint_0 == null)
		{
			stringBuilder.Append("_groupPlayerIsNullISpawnPoint == null");
			if (this.Nullable_0 != null)
			{
				stringBuilder.AppendLine(string.Format("_groupCenter:{0}", this.Nullable_0.Value));
			}
			stringBuilder.AppendLine("start checking...");
			foreach (GClass696.GClass697 gclass in this.List_0)
			{
				stringBuilder.AppendLine(gclass.DebugInfo().ToString());
			}
			stringBuilder.AppendLine("end checking...");
			if (this.IspawnPoint_1 != null)
			{
				stringBuilder.AppendLine(string.Format("_closest:{0} ClosestЕmpDist:{1}", this.IspawnPoint_1.Id, this.Float_0));
			}
			return stringBuilder;
		}
		stringBuilder.Append("_groupPlayerIsNullISpawnPoint:" + this.IspawnPoint_0.Id);
		return stringBuilder;
	}

	// Token: 0x06002F30 RID: 12080 RVA: 0x00195E94 File Offset: 0x00194094
	public void GroupPlayerIsNull(ISpawnPoint spawnPoint)
	{
		this.IspawnPoint_0 = spawnPoint;
	}

	// Token: 0x06002F31 RID: 12081 RVA: 0x00195E9D File Offset: 0x0019409D
	public void SetGroupCenter(Vector3 groupCenter)
	{
		this.Nullable_0 = new Vector3?(groupCenter);
	}

	// Token: 0x06002F32 RID: 12082 RVA: 0x0032F76C File Offset: 0x0032D96C
	public void CheckValidPoints(ISpawnPoint validPoint)
	{
		GClass696.GClass697 gclass = new GClass696.GClass697(validPoint);
		this.Gclass697_0 = gclass;
		this.List_0.Add(gclass);
	}

	// Token: 0x06002F33 RID: 12083 RVA: 0x00195EAB File Offset: 0x001940AB
	public void CheckValidPointsIsOccupied(bool notOccupied)
	{
		this.Gclass697_0.NotOccupied = notOccupied;
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x00195EB9 File Offset: 0x001940B9
	public void CheckValidPointsSDist(float sDist)
	{
		this.Gclass697_0.SDist = sDist;
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x00195EC7 File Offset: 0x001940C7
	public void SetClosest(ISpawnPoint closest, float tmpDist)
	{
		this.IspawnPoint_1 = closest;
		this.Float_0 = tmpDist;
	}

	// Token: 0x0400251A RID: 9498
	public bool Inited;

	// Token: 0x0400251B RID: 9499
	[NonSerialized]
	public ISpawnPoint IspawnPoint_0;

	// Token: 0x0400251C RID: 9500
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x0400251D RID: 9501
	[NonSerialized]
	public List<GClass696.GClass697> List_0 = new List<GClass696.GClass697>();

	// Token: 0x0400251E RID: 9502
	[NonSerialized]
	public GClass696.GClass697 Gclass697_0;

	// Token: 0x0400251F RID: 9503
	[NonSerialized]
	public ISpawnPoint IspawnPoint_1;

	// Token: 0x04002520 RID: 9504
	[NonSerialized]
	public float Float_0;

	// Token: 0x0200238E RID: 9102
	public class GClass697
	{
		// Token: 0x17002CD3 RID: 11475
		// (get) Token: 0x0601112B RID: 69931 RVA: 0x002317C8 File Offset: 0x0022F9C8
		// (set) Token: 0x0601112C RID: 69932 RVA: 0x002317D0 File Offset: 0x0022F9D0
		public bool NotOccupied { get; set; }

		// Token: 0x17002CD4 RID: 11476
		// (get) Token: 0x0601112D RID: 69933 RVA: 0x002317D9 File Offset: 0x0022F9D9
		// (set) Token: 0x0601112E RID: 69934 RVA: 0x002317E1 File Offset: 0x0022F9E1
		public float SDist { get; set; }

		// Token: 0x0601112F RID: 69935 RVA: 0x002317EA File Offset: 0x0022F9EA
		public GClass697(ISpawnPoint spawnPoint)
		{
			this.IspawnPoint_0 = spawnPoint;
		}

		// Token: 0x06011130 RID: 69936 RVA: 0x0064F8E0 File Offset: 0x0064DAE0
		public StringBuilder DebugInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("_spawnPoint:" + this.IspawnPoint_0.Id);
			stringBuilder.Append(string.Format("NotOccupied:{0}", this.NotOccupied));
			stringBuilder.Append(string.Format("SDist:{0}", this.SDist));
			return stringBuilder;
		}

		// Token: 0x0400D480 RID: 54400
		[NonSerialized]
		public ISpawnPoint IspawnPoint_0;

		// Token: 0x0400D481 RID: 54401
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400D482 RID: 54402
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;
	}
}
