using System;
using System.Collections.Generic;
using System.Text;
using EFT.Game.Spawning;

// Token: 0x020005A2 RID: 1442
public class GClass701
{
	// Token: 0x06002F59 RID: 12121 RVA: 0x0032FC40 File Offset: 0x0032DE40
	public StringBuilder DebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("_collectionsOccupiedPoints");
		foreach (KeyValuePair<ISpawnPoint, bool> keyValuePair in this.Dictionary_0)
		{
			stringBuilder.AppendLine(string.Format("point:{0} ({1}) val:{2}", keyValuePair.Key.Id, keyValuePair.Key.Position, keyValuePair.Value));
		}
		stringBuilder.AppendLine(string.Format("_calcFarestFromPlayer:{0}", this.Bool_0));
		foreach (GClass700 gclass in this.List_0)
		{
			stringBuilder.AppendLine(gclass.DebugInfo().ToString());
		}
		if (this.Gclass700_0 != null)
		{
			stringBuilder.AppendLine("_resultFarset:" + this.Gclass700_0.DebugInfo().ToString());
		}
		if (this.IspawnPoint_0 != null)
		{
			stringBuilder.AppendLine(string.Format("_finalNoValidRandom:{0}", this.IspawnPoint_0));
		}
		return stringBuilder;
	}

	// Token: 0x06002F5A RID: 12122 RVA: 0x001960D7 File Offset: 0x001942D7
	public void StartCalcFarthestFromPlayers()
	{
		this.Inited = true;
		this.Bool_0 = true;
	}

	// Token: 0x06002F5B RID: 12123 RVA: 0x001960E7 File Offset: 0x001942E7
	public void AddFarthestFromPlayersResult(ISpawnPoint rnd, float dist)
	{
		this.Gclass700_0 = new GClass700(rnd, dist);
	}

	// Token: 0x06002F5C RID: 12124 RVA: 0x001960F6 File Offset: 0x001942F6
	public void AddFarthestFromPlayers(ISpawnPoint spawnPoint, float sqrDistance)
	{
		this.List_0.Add(new GClass700(spawnPoint, sqrDistance));
	}

	// Token: 0x06002F5D RID: 12125 RVA: 0x0019610A File Offset: 0x0019430A
	public void AddNotOccupied(ISpawnPoint point, bool isNotOccupied)
	{
		this.Dictionary_0.ForceAddValue(point, isNotOccupied);
	}

	// Token: 0x06002F5E RID: 12126 RVA: 0x00196119 File Offset: 0x00194319
	public void AddFinalNoValiedRandom(ISpawnPoint spawnPoint)
	{
		this.IspawnPoint_0 = spawnPoint;
	}

	// Token: 0x04002537 RID: 9527
	public bool Inited;

	// Token: 0x04002538 RID: 9528
	[NonSerialized]
	public List<GClass700> List_0 = new List<GClass700>();

	// Token: 0x04002539 RID: 9529
	[NonSerialized]
	public GClass700 Gclass700_0;

	// Token: 0x0400253A RID: 9530
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400253B RID: 9531
	[NonSerialized]
	public Dictionary<ISpawnPoint, bool> Dictionary_0 = new Dictionary<ISpawnPoint, bool>();

	// Token: 0x0400253C RID: 9532
	[NonSerialized]
	public ISpawnPoint IspawnPoint_0;
}
