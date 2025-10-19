using System;
using System.Text;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x0200059D RID: 1437
public class GClass693
{
	// Token: 0x06002F29 RID: 12073 RVA: 0x00195E4D File Offset: 0x0019404D
	public GClass693(string id)
	{
		this.String_0 = id;
	}

	// Token: 0x06002F2A RID: 12074 RVA: 0x0032F5A8 File Offset: 0x0032D7A8
	public StringBuilder DebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("_id:" + this.String_0 + " ");
		stringBuilder.Append(string.Format("_carePlayersIsNull:{0} ", this.Bool_0));
		stringBuilder.Append(string.Format("_carePlayersIsGood:{0} ", this.Bool_1));
		if (this.Gclass695_0 != null)
		{
			stringBuilder.AppendLine(this.Gclass695_0.Debug().ToString());
		}
		if (this.Gclass694_0 != null)
		{
			stringBuilder.AppendLine(this.Gclass694_0.Debug().ToString());
		}
		stringBuilder.Append("--------");
		return stringBuilder;
	}

	// Token: 0x06002F2B RID: 12075 RVA: 0x00195E5C File Offset: 0x0019405C
	public void CarePlayersIsNull()
	{
		this.Bool_0 = true;
	}

	// Token: 0x06002F2C RID: 12076 RVA: 0x00195E65 File Offset: 0x00194065
	public void CheckPlayer(int playerId, Vector3 playerPosition, ISpawnPointCollider spawnPointCollider, bool contain)
	{
		this.Gclass694_0 = new GClass693.GClass694(playerId, playerPosition, spawnPointCollider, contain);
	}

	// Token: 0x06002F2D RID: 12077 RVA: 0x00195E77 File Offset: 0x00194077
	public void CheckDist(int playerId, Vector3 playerPosition, Vector3 spawnPointPosition, float sDist, float distanceSqr)
	{
		this.Gclass695_0 = new GClass693.GClass695(playerId, playerPosition, spawnPointPosition, sDist, distanceSqr);
	}

	// Token: 0x06002F2E RID: 12078 RVA: 0x00195E8B File Offset: 0x0019408B
	public void CarePlayersIsGood()
	{
		this.Bool_1 = true;
	}

	// Token: 0x04002515 RID: 9493
	[NonSerialized]
	public string String_0;

	// Token: 0x04002516 RID: 9494
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002517 RID: 9495
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002518 RID: 9496
	[NonSerialized]
	public GClass693.GClass695 Gclass695_0;

	// Token: 0x04002519 RID: 9497
	[NonSerialized]
	public GClass693.GClass694 Gclass694_0;

	// Token: 0x0200238C RID: 9100
	public class GClass694
	{
		// Token: 0x06011127 RID: 69927 RVA: 0x00231776 File Offset: 0x0022F976
		public GClass694(int playerId, Vector3 playerPosition, ISpawnPointCollider spawnPointCollider, bool contain)
		{
			this.Int_0 = playerId;
			this.Vector3_0 = playerPosition;
			this.IspawnPointCollider_0 = spawnPointCollider;
			this.Bool_0 = contain;
		}

		// Token: 0x06011128 RID: 69928 RVA: 0x0064F7A4 File Offset: 0x0064D9A4
		public StringBuilder Debug()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("playerId:{0} ", this.Int_0));
			stringBuilder.Append(string.Format("playerPosition:{0} ", this.Vector3_0));
			stringBuilder.Append("collider:" + this.IspawnPointCollider_0.DebugInfo() + " ");
			stringBuilder.Append(string.Format("contain:{0} ", this.Bool_0));
			return stringBuilder;
		}

		// Token: 0x0400D477 RID: 54391
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400D478 RID: 54392
		[NonSerialized]
		public Vector3 Vector3_0;

		// Token: 0x0400D479 RID: 54393
		[NonSerialized]
		public ISpawnPointCollider IspawnPointCollider_0;

		// Token: 0x0400D47A RID: 54394
		[NonSerialized]
		public bool Bool_0;
	}

	// Token: 0x0200238D RID: 9101
	public class GClass695
	{
		// Token: 0x06011129 RID: 69929 RVA: 0x0023179B File Offset: 0x0022F99B
		public GClass695(int playerId, Vector3 playerPosition, Vector3 spawnPointPosition, float sDist, float distanceSqr)
		{
			this.Int_0 = playerId;
			this.Vector3_0 = playerPosition;
			this.Vector3_1 = spawnPointPosition;
			this.Float_0 = sDist;
			this.Float_1 = distanceSqr;
		}

		// Token: 0x0601112A RID: 69930 RVA: 0x0064F82C File Offset: 0x0064DA2C
		public StringBuilder Debug()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("playerId:{0} ", this.Int_0));
			stringBuilder.Append(string.Format("playerPosition:{0} ", this.Vector3_0));
			stringBuilder.Append(string.Format("spawnPointPosition:{0} ", this.Vector3_1));
			stringBuilder.Append(string.Format("sDist:{0} < distanceSqr:{1} ", this.Float_0, this.Float_1));
			stringBuilder.Append(string.Format("isDistOk:{0} ", this.Float_0 < this.Float_1));
			return stringBuilder;
		}

		// Token: 0x0400D47B RID: 54395
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400D47C RID: 54396
		[NonSerialized]
		public Vector3 Vector3_0;

		// Token: 0x0400D47D RID: 54397
		[NonSerialized]
		public Vector3 Vector3_1;

		// Token: 0x0400D47E RID: 54398
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400D47F RID: 54399
		[NonSerialized]
		public float Float_1;
	}
}
