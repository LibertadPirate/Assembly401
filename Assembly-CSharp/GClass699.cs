using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x020005A0 RID: 1440
public class GClass699
{
	// Token: 0x06002F39 RID: 12089 RVA: 0x0032F814 File Offset: 0x0032DA14
	public GClass699(string title)
	{
		this.String_0 = title;
		this.List_0 = this.List_1;
	}

	// Token: 0x06002F3A RID: 12090 RVA: 0x0032F874 File Offset: 0x0032DA74
	public void StartCheckCarePlayers(string spawnPointId)
	{
		this.Gclass693_0 = new GClass693(spawnPointId);
		if (!this.Dictionary_0.ContainsKey(spawnPointId))
		{
			this.Dictionary_0.Add(spawnPointId, this.Gclass693_0);
			return;
		}
		this.Dictionary_0[spawnPointId] = this.Gclass693_0;
	}

	// Token: 0x06002F3B RID: 12091 RVA: 0x00195EF9 File Offset: 0x001940F9
	public void StartScavTogerther()
	{
		this.Gclass696_0.Inited = true;
	}

	// Token: 0x06002F3C RID: 12092 RVA: 0x00195F07 File Offset: 0x00194107
	public void StartCalcFarthestFromPlayers()
	{
		this.Gclass701_0.StartCalcFarthestFromPlayers();
	}

	// Token: 0x06002F3D RID: 12093 RVA: 0x00195F14 File Offset: 0x00194114
	public void Finish(string finishTitle)
	{
		this.String_1 = finishTitle;
		Task.Run(new Action(this.method_0));
	}

	// Token: 0x06002F3E RID: 12094 RVA: 0x00195F2F File Offset: 0x0019412F
	public void Finish(IEnumerable<ISpawnPoint> result, string finishTitle)
	{
		this.Ienumerable_0 = result;
		this.String_1 = finishTitle;
		Task.Run(new Action(this.method_0));
	}

	// Token: 0x06002F3F RID: 12095 RVA: 0x00195F51 File Offset: 0x00194151
	public void Finish(ISpawnPoint result, string finishTitle)
	{
		this.IspawnPoint_0 = result;
		this.String_1 = finishTitle;
		Task.Run(new Action(this.method_0));
	}

	// Token: 0x06002F40 RID: 12096 RVA: 0x00195F73 File Offset: 0x00194173
	public void NoValidPointsFirstIteration()
	{
		this.List_0 = this.List_2;
	}

	// Token: 0x06002F41 RID: 12097 RVA: 0x0032F8C0 File Offset: 0x0032DAC0
	public void AddValidSpawnPoint(ISpawnPoint sp)
	{
		GClass698 gclass698_ = new GClass698(sp);
		this.Gclass698_0 = gclass698_;
		this.List_0.Add(this.Gclass698_0);
	}

	// Token: 0x06002F42 RID: 12098 RVA: 0x00195F81 File Offset: 0x00194181
	public void AddValidSpawnPointTime(ISpawnPoint sp, bool isValid, float time)
	{
		this.Gclass698_0.Time = time;
	}

	// Token: 0x06002F43 RID: 12099 RVA: 0x00195F8F File Offset: 0x0019418F
	public void AddValidSpawnPointSide(ISpawnPoint sp, bool isValid, EPlayerSide? profileDataSide)
	{
		this.Gclass698_0.ProfileDataSide = profileDataSide;
	}

	// Token: 0x06002F44 RID: 12100 RVA: 0x00195F9D File Offset: 0x0019419D
	public void CarePlayersIsNull(string spawnPointId)
	{
		this.Gclass693_0.CarePlayersIsNull();
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x00195FAA File Offset: 0x001941AA
	public void CheckPlayer(string spawnPointId, int playerId, Vector3 playerPosition, ISpawnPointCollider spawnPointCollider, bool contain)
	{
		this.Gclass693_0.CheckPlayer(playerId, playerPosition, spawnPointCollider, contain);
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x00195FBD File Offset: 0x001941BD
	public void CheckDist(string spawnPointId, int playerId, Vector3 playerPosition, Vector3 spawnPointPosition, float sDist, float distanceSqr)
	{
		this.Gclass693_0.CheckDist(playerId, playerPosition, spawnPointPosition, sDist, distanceSqr);
	}

	// Token: 0x06002F47 RID: 12103 RVA: 0x00195FD2 File Offset: 0x001941D2
	public void CarePlayersIsGood(string spawnPointId)
	{
		this.Gclass693_0.CarePlayersIsGood();
	}

	// Token: 0x06002F48 RID: 12104 RVA: 0x00195FDF File Offset: 0x001941DF
	public void AddFarthestFromPlayersResult(ISpawnPoint rnd, float dist)
	{
		this.Gclass701_0.AddFarthestFromPlayersResult(rnd, dist);
	}

	// Token: 0x06002F49 RID: 12105 RVA: 0x00195FEE File Offset: 0x001941EE
	public void AddFarthestFromPlayers(ISpawnPoint spawnPoint, float sqrDistance)
	{
		this.Gclass701_0.AddFarthestFromPlayers(spawnPoint, sqrDistance);
	}

	// Token: 0x06002F4A RID: 12106 RVA: 0x00195FFD File Offset: 0x001941FD
	public void AddNotOccupied(ISpawnPoint point, bool isNotOccupied)
	{
		this.Gclass701_0.AddNotOccupied(point, isNotOccupied);
	}

	// Token: 0x06002F4B RID: 12107 RVA: 0x0019600C File Offset: 0x0019420C
	public void AddFinalNoValiedRandom(ISpawnPoint spawnPoint)
	{
		this.Gclass701_0.AddFinalNoValiedRandom(spawnPoint);
	}

	// Token: 0x06002F4C RID: 12108 RVA: 0x0019601A File Offset: 0x0019421A
	public void HaveValidPoints()
	{
		this.Bool_0 = true;
	}

	// Token: 0x06002F4D RID: 12109 RVA: 0x00196023 File Offset: 0x00194223
	public void GroupPlayerIsNull(ISpawnPoint spawnPoint)
	{
		this.Gclass696_0.GroupPlayerIsNull(spawnPoint);
	}

	// Token: 0x06002F4E RID: 12110 RVA: 0x00196031 File Offset: 0x00194231
	public void SetGroupCenter(Vector3 groupCenterPoint)
	{
		this.Gclass696_0.SetGroupCenter(groupCenterPoint);
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x0019603F File Offset: 0x0019423F
	public void CheckValidPoints(ISpawnPoint validPoint)
	{
		this.Gclass696_0.CheckValidPoints(validPoint);
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x0019604D File Offset: 0x0019424D
	public void CheckValidPointsIsOccupied(bool notOccupied)
	{
		this.Gclass696_0.CheckValidPointsIsOccupied(notOccupied);
	}

	// Token: 0x06002F51 RID: 12113 RVA: 0x0019605B File Offset: 0x0019425B
	public void CheckValidPointsSDist(float sDist)
	{
		this.Gclass696_0.CheckValidPointsSDist(sDist);
	}

	// Token: 0x06002F52 RID: 12114 RVA: 0x00196069 File Offset: 0x00194269
	public void SetClosest(ISpawnPoint closest, float tmpDist)
	{
		this.Gclass696_0.SetClosest(closest, tmpDist);
	}

	// Token: 0x06002F53 RID: 12115 RVA: 0x00196078 File Offset: 0x00194278
	public void SetValid(bool isValid)
	{
		this.Gclass698_0.IsValid = isValid;
	}

	// Token: 0x06002F54 RID: 12116 RVA: 0x00196086 File Offset: 0x00194286
	public void LastRandom(ISpawnPoint lastRnd)
	{
		this.IspawnPoint_1 = lastRnd;
	}

	// Token: 0x06002F55 RID: 12117 RVA: 0x0019608F File Offset: 0x0019428F
	public void method_0()
	{
		if (!GClass399.Instance.IsDebugEnable())
		{
			return;
		}
		this.method_1();
	}

	// Token: 0x06002F56 RID: 12118 RVA: 0x0032F8EC File Offset: 0x0032DAEC
	public void method_1()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=======SpawnSystemDebugCollector " + this.String_0);
		stringBuilder.AppendLine(string.Format("----listFirst----:{0}", this.List_1.Count));
		foreach (GClass698 gclass in this.List_1)
		{
			stringBuilder.AppendLine(gclass.DebugInfo());
		}
		stringBuilder.AppendLine(string.Format("----listSecond----:{0}", this.List_2.Count));
		foreach (GClass698 gclass2 in this.List_2)
		{
			stringBuilder.AppendLine(gclass2.DebugInfo());
		}
		stringBuilder.AppendLine("-----dcCheckCarePlayers----");
		foreach (KeyValuePair<string, GClass693> keyValuePair in this.Dictionary_0)
		{
			stringBuilder.AppendLine(keyValuePair.Value.DebugInfo().ToString());
		}
		stringBuilder.AppendLine(string.Format("_haveNotValidePoints:{0}", this.Bool_0));
		if (this.Gclass701_0.Inited)
		{
			stringBuilder.AppendLine(this.Gclass701_0.DebugInfo().ToString());
		}
		if (this.Gclass696_0.Inited)
		{
			stringBuilder.AppendLine(this.Gclass696_0.DebugInfo().ToString());
		}
		if (this.IspawnPoint_1 != null)
		{
			stringBuilder.AppendLine("Last random:" + this.IspawnPoint_1.Id);
		}
		if (this.IspawnPoint_0 != null)
		{
			stringBuilder.AppendLine(string.Format("_resultPoint:{0}  Position:{1}", this.IspawnPoint_0.Id, this.IspawnPoint_0.Position));
		}
		if (this.Ienumerable_0 != null)
		{
			stringBuilder.AppendLine(string.Format("_resultPoints:{0} ", this.Ienumerable_0.Count<ISpawnPoint>()));
			foreach (ISpawnPoint spawnPoint in this.Ienumerable_0)
			{
				stringBuilder.AppendLine(string.Format("_resultPoint:{0}  Position:{1}", spawnPoint.Id, spawnPoint.Position));
			}
		}
		stringBuilder.AppendLine("===END===" + this.String_1 + "===END===");
		stopwatch.Stop();
	}

	// Token: 0x04002525 RID: 9509
	[NonSerialized]
	public List<GClass698> List_0;

	// Token: 0x04002526 RID: 9510
	[NonSerialized]
	public List<GClass698> List_1 = new List<GClass698>();

	// Token: 0x04002527 RID: 9511
	[NonSerialized]
	public List<GClass698> List_2 = new List<GClass698>();

	// Token: 0x04002528 RID: 9512
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002529 RID: 9513
	[NonSerialized]
	public Dictionary<string, GClass693> Dictionary_0 = new Dictionary<string, GClass693>();

	// Token: 0x0400252A RID: 9514
	[NonSerialized]
	public GClass693 Gclass693_0;

	// Token: 0x0400252B RID: 9515
	[NonSerialized]
	public GClass696 Gclass696_0 = new GClass696();

	// Token: 0x0400252C RID: 9516
	[NonSerialized]
	public GClass701 Gclass701_0 = new GClass701();

	// Token: 0x0400252D RID: 9517
	[NonSerialized]
	public GClass698 Gclass698_0;

	// Token: 0x0400252E RID: 9518
	[NonSerialized]
	public ISpawnPoint IspawnPoint_0;

	// Token: 0x0400252F RID: 9519
	[NonSerialized]
	public IEnumerable<ISpawnPoint> Ienumerable_0;

	// Token: 0x04002530 RID: 9520
	[NonSerialized]
	public string String_0;

	// Token: 0x04002531 RID: 9521
	[NonSerialized]
	public string String_1;

	// Token: 0x04002532 RID: 9522
	[NonSerialized]
	public ISpawnPoint IspawnPoint_1;
}
