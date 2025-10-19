using System;
using System.Diagnostics;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020015A0 RID: 5536
public class MetricsEventsClass
{
	// Token: 0x0600AEF7 RID: 44791 RVA: 0x0050DDEC File Offset: 0x0050BFEC
	public MetricsEventsClass(LoggerClass logger)
	{
		this.LoggerClass = logger;
		this.Float_0 = Time.fixedTime;
		this.Stopwatch_0 = new Stopwatch();
		this.Stopwatch_0.Start();
		this.LoggerClass.LogInfo(string.Format("ClientMetricsEvents():{0}", this.Float_0), Array.Empty<object>());
	}

	// Token: 0x0600AEF8 RID: 44792 RVA: 0x0050DE4C File Offset: 0x0050C04C
	public void SetMatchingCompleted()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.MatchingCompleted = valueTuple.Item1;
		this.MatchingCompletedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("MatchingCompleted:{0} real:{1} diff:{2}", this.MatchingCompleted, this.MatchingCompletedReal, MetricsEventsClass.smethod_0(this.MatchingCompletedReal, this.MatchingCompleted)), Array.Empty<object>());
	}

	// Token: 0x0600AEF9 RID: 44793 RVA: 0x0050DEC0 File Offset: 0x0050C0C0
	public void SetLocationLoaded()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.LocationLoaded = valueTuple.Item1;
		this.LocationLoadedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("LocationLoaded:{0} real:{1} diff:{2}", this.LocationLoaded, this.LocationLoadedReal, MetricsEventsClass.smethod_0(this.LocationLoadedReal, this.LocationLoaded)), Array.Empty<object>());
	}

	// Token: 0x0600AEFA RID: 44794 RVA: 0x0050DF34 File Offset: 0x0050C134
	public void SetGamePrepared()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GamePrepared = valueTuple.Item1;
		this.GamePreparedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GamePrepared:{0} real:{1} diff:{2}", this.GamePrepared, this.GamePreparedReal, MetricsEventsClass.smethod_0(this.GamePreparedReal, this.GamePrepared)), Array.Empty<object>());
	}

	// Token: 0x0600AEFB RID: 44795 RVA: 0x0050DFA8 File Offset: 0x0050C1A8
	public void SetGameCreated()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GameCreated = valueTuple.Item1;
		this.GameCreatedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GameCreated:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GameCreated,
			MetricsEventsClass.smethod_0(this.GameCreated, this.GamePrepared),
			this.GameCreatedReal,
			MetricsEventsClass.smethod_0(this.GameCreatedReal, this.GamePreparedReal),
			MetricsEventsClass.smethod_0(this.GameCreatedReal, this.GameCreated)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AEFC RID: 44796 RVA: 0x0050E05C File Offset: 0x0050C25C
	public void SetGamePooled()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GamePooled = valueTuple.Item1;
		this.GamePooledReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GamePooled:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GamePooled,
			MetricsEventsClass.smethod_0(this.GamePooled, this.GameCreated),
			this.GamePooledReal,
			MetricsEventsClass.smethod_0(this.GamePooledReal, this.GameCreatedReal),
			MetricsEventsClass.smethod_0(this.GamePooledReal, this.GamePooled)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AEFD RID: 44797 RVA: 0x0050E110 File Offset: 0x0050C310
	public void SetGameRunned()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GameRunned = valueTuple.Item1;
		this.GameRunnedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GameRunned:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GameRunned,
			MetricsEventsClass.smethod_0(this.GameRunned, this.GamePooled),
			this.GameRunnedReal,
			MetricsEventsClass.smethod_0(this.GameRunnedReal, this.GamePooledReal),
			MetricsEventsClass.smethod_0(this.GameRunnedReal, this.GameRunned)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AEFE RID: 44798 RVA: 0x0050E1C4 File Offset: 0x0050C3C4
	public void SetGameSpawn()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GameSpawn = valueTuple.Item1;
		this.GameSpawnReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GameSpawn:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GameSpawn,
			MetricsEventsClass.smethod_0(this.GameSpawn, this.GameRunned),
			this.GameSpawnReal,
			MetricsEventsClass.smethod_0(this.GameSpawnReal, this.GameRunnedReal),
			MetricsEventsClass.smethod_0(this.GameSpawnReal, this.GameSpawn)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AEFF RID: 44799 RVA: 0x0050E278 File Offset: 0x0050C478
	public void SetPlayerSpawnEvent()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.PlayerSpawnEvent = valueTuple.Item1;
		this.PlayerSpawnEventReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("PlayerSpawnEvent:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.PlayerSpawnEvent,
			MetricsEventsClass.smethod_0(this.PlayerSpawnEvent, this.GameSpawn),
			this.PlayerSpawnEventReal,
			MetricsEventsClass.smethod_0(this.PlayerSpawnEventReal, this.GameSpawnReal),
			MetricsEventsClass.smethod_0(this.PlayerSpawnEventReal, this.PlayerSpawnEvent)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AF00 RID: 44800 RVA: 0x0050E32C File Offset: 0x0050C52C
	public void SetGameSpawned()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GameSpawned = valueTuple.Item1;
		this.GameSpawnedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GameSpawned:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GameSpawned,
			MetricsEventsClass.smethod_0(this.GameSpawned, this.PlayerSpawnEvent),
			this.GameSpawnedReal,
			MetricsEventsClass.smethod_0(this.GameSpawnedReal, this.PlayerSpawnEventReal),
			MetricsEventsClass.smethod_0(this.GameSpawnedReal, this.GameSpawned)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AF01 RID: 44801 RVA: 0x0050E3E0 File Offset: 0x0050C5E0
	public void SetGameStarting()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GameStarting = valueTuple.Item1;
		this.GameStartingReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GameStarting:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GameStarting,
			MetricsEventsClass.smethod_0(this.GameStarting, this.GameSpawned),
			this.GameStartingReal,
			MetricsEventsClass.smethod_0(this.GameStartingReal, this.GameSpawnedReal),
			MetricsEventsClass.smethod_0(this.GameStartingReal, this.GameStarting)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AF02 RID: 44802 RVA: 0x0050E494 File Offset: 0x0050C694
	public void SetGameStarted()
	{
		ValueTuple<float, float> valueTuple = this.method_0();
		this.GameStarted = valueTuple.Item1;
		this.GameStartedReal = valueTuple.Item2;
		this.LoggerClass.LogInfo(string.Format("GameStarted:{0}({1}) real:{2}({3}) diff:{4}", new object[]
		{
			this.GameStarted,
			MetricsEventsClass.smethod_0(this.GameStarted, this.GameStarting),
			this.GameStartedReal,
			MetricsEventsClass.smethod_0(this.GameStartedReal, this.GameStartingReal),
			MetricsEventsClass.smethod_0(this.GameStartedReal, this.GameStarted)
		}), Array.Empty<object>());
	}

	// Token: 0x0600AF03 RID: 44803 RVA: 0x0050E548 File Offset: 0x0050C748
	public ValueTuple<float, float> method_0()
	{
		float item = MetricsEventsClass.smethod_0(Time.fixedTime, this.Float_0);
		float item2 = MetricsEventsClass.smethod_0((float)this.Stopwatch_0.Elapsed.TotalSeconds, 0f);
		return new ValueTuple<float, float>(item, item2);
	}

	// Token: 0x0600AF04 RID: 44804 RVA: 0x001EC6E1 File Offset: 0x001EA8E1
	public static float smethod_0(float from, float value)
	{
		return (float)((int)((from - value) * 100f)) / 100f;
	}

	// Token: 0x04008DB1 RID: 36273
	[JsonIgnore]
	[NonSerialized]
	public LoggerClass LoggerClass;

	// Token: 0x04008DB2 RID: 36274
	[JsonIgnore]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008DB3 RID: 36275
	[JsonIgnore]
	[NonSerialized]
	public Stopwatch Stopwatch_0;

	// Token: 0x04008DB4 RID: 36276
	public float MatchingCompleted;

	// Token: 0x04008DB5 RID: 36277
	public float MatchingCompletedReal;

	// Token: 0x04008DB6 RID: 36278
	public float LocationLoaded;

	// Token: 0x04008DB7 RID: 36279
	public float LocationLoadedReal;

	// Token: 0x04008DB8 RID: 36280
	public float GamePrepared;

	// Token: 0x04008DB9 RID: 36281
	public float GamePreparedReal;

	// Token: 0x04008DBA RID: 36282
	public float GameCreated;

	// Token: 0x04008DBB RID: 36283
	public float GameCreatedReal;

	// Token: 0x04008DBC RID: 36284
	public float GamePooled;

	// Token: 0x04008DBD RID: 36285
	public float GamePooledReal;

	// Token: 0x04008DBE RID: 36286
	public float GameRunned;

	// Token: 0x04008DBF RID: 36287
	public float GameRunnedReal;

	// Token: 0x04008DC0 RID: 36288
	public float GameSpawn;

	// Token: 0x04008DC1 RID: 36289
	public float GameSpawnReal;

	// Token: 0x04008DC2 RID: 36290
	public float PlayerSpawnEvent;

	// Token: 0x04008DC3 RID: 36291
	public float PlayerSpawnEventReal;

	// Token: 0x04008DC4 RID: 36292
	public float GameSpawned;

	// Token: 0x04008DC5 RID: 36293
	public float GameSpawnedReal;

	// Token: 0x04008DC6 RID: 36294
	public float GameStarting;

	// Token: 0x04008DC7 RID: 36295
	public float GameStartingReal;

	// Token: 0x04008DC8 RID: 36296
	public float GameStarted;

	// Token: 0x04008DC9 RID: 36297
	public float GameStartedReal;
}
