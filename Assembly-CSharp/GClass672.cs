using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.GlobalEvents;
using UnityEngine;

// Token: 0x02000570 RID: 1392
public class GClass672
{
	// Token: 0x06002CE6 RID: 11494 RVA: 0x00328A90 File Offset: 0x00326C90
	public GClass672(List<GClass674> activePursuits, BotSpawner spawner, LocationSettingsClass.Location.GClass1425 halloweenConfig)
	{
		this.Gclass25_0 = new GClass25(4f, new Action(this.method_1), false);
		this.BotSpawner_0 = spawner;
		this.List_0 = activePursuits;
		this.Gclass1425_0 = halloweenConfig;
	}

	// Token: 0x06002CE7 RID: 11495 RVA: 0x00194919 File Offset: 0x00192B19
	public void ManualUpdate()
	{
		this.Gclass25_0.Update();
	}

	// Token: 0x06002CE8 RID: 11496 RVA: 0x00328AEC File Offset: 0x00326CEC
	public void method_0(GClass672.Class337 pcsInfo)
	{
		int num = 0;
		while (pcsInfo.spawnsRemains > 0)
		{
			GClass672.Class339 @class = new GClass672.Class339();
			@class.gclass672_0 = this;
			@class.spawnParams = this.method_5();
			Action task = new Action(@class.method_0);
			int num2 = num;
			this.BotSpawner_0.BotGame.BotsController.AiTaskManager.RegisterDelayedTask((float)num2, task);
			pcsInfo.spawnsRemains--;
			num++;
		}
	}

	// Token: 0x06002CE9 RID: 11497 RVA: 0x00328B5C File Offset: 0x00326D5C
	public void method_1()
	{
		int num = 0;
		float num2 = this.Gclass1425_0.CrowdAttackBlockRadius * this.Gclass1425_0.CrowdAttackBlockRadius;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GClass674 gclass = this.List_0[i];
			if (gclass.TargetAllowToSpawnCrowd)
			{
				if (gclass.Disposed)
				{
					this.List_0.RemoveAt(i);
					i--;
				}
				if (gclass.ReadyToSpawn() && gclass.TargetAllowToSpawnCrowd)
				{
					bool flag = false;
					int j = 0;
					while (j < i)
					{
						GClass674 gclass2 = this.List_0[j];
						if (!gclass2.TargetAllowToSpawnCrowd || gclass.CurPosition.SqrDistance(gclass2.CurPosition) >= num2)
						{
							j++;
						}
						else
						{
							flag = true;
							IL_A6:
							if (flag)
							{
								goto IL_D2;
							}
							num++;
							GClass672.Class337 pcsInfo = this.method_2(gclass.Target);
							this.method_0(pcsInfo);
							if (num < this.Gclass1425_0.CrowdsLimit)
							{
								goto IL_D2;
							}
							return;
						}
					}
					goto IL_A6;
				}
			}
			IL_D2:;
		}
	}

	// Token: 0x06002CEA RID: 11498 RVA: 0x00328C54 File Offset: 0x00326E54
	public GClass672.Class337 method_2(IPlayer player)
	{
		GClass672.Class337 @class;
		if (!this.Dictionary_0.ContainsKey(player.ProfileId))
		{
			@class = new GClass672.Class337();
			@class.spawnsRemains = this.method_4();
			@class.nextSpawnsTime = 0f;
			this.Dictionary_0.Add(player.ProfileId, @class);
		}
		else
		{
			@class = this.Dictionary_0[player.ProfileId];
		}
		if (Time.time > @class.nextSpawnsTime)
		{
			this.method_3(@class);
			this.method_7(player);
		}
		return @class;
	}

	// Token: 0x06002CEB RID: 11499 RVA: 0x00194926 File Offset: 0x00192B26
	public void method_3(GClass672.Class337 pcsInfo)
	{
		pcsInfo.spawnsRemains = this.method_4();
		pcsInfo.nextSpawnsTime = Time.time + this.Gclass1425_0.CrowdCooldownPerPlayerSec;
	}

	// Token: 0x06002CEC RID: 11500 RVA: 0x00328CD4 File Offset: 0x00326ED4
	public int method_4()
	{
		if (this.Gclass1425_0.InfectionPercentage <= 0)
		{
			return 0;
		}
		if (this.Gclass1425_0.InfectionPercentage >= 100)
		{
			return this.Gclass1425_0.MaxCrowdAttackSpawnLimit;
		}
		return (int)(this.Gclass1425_0.CalcRealInfectionLevel() * (float)this.Gclass1425_0.MaxCrowdAttackSpawnLimit);
	}

	// Token: 0x06002CED RID: 11501 RVA: 0x00328D28 File Offset: 0x00326F28
	public LocationSettingsClass.Location.GClass1427 method_5()
	{
		int b = this.Gclass1425_0.CrowdAttackSpawnParams.Sum(new Func<LocationSettingsClass.Location.GClass1427, int>(GClass672.Class338.class338_0.method_0));
		int num = GClass856.RandomInclude(0, b);
		for (int i = 0; i < this.Gclass1425_0.CrowdAttackSpawnParams.Count; i++)
		{
			int weight = this.Gclass1425_0.CrowdAttackSpawnParams[i].Weight;
			if (num < weight)
			{
				return this.Gclass1425_0.CrowdAttackSpawnParams[i];
			}
			num -= weight;
		}
		return this.Gclass1425_0.CrowdAttackSpawnParams[this.Gclass1425_0.CrowdAttackSpawnParams.Count - 1];
	}

	// Token: 0x06002CEE RID: 11502 RVA: 0x0019494B File Offset: 0x00192B4B
	public void method_6()
	{
	}

	// Token: 0x06002CEF RID: 11503 RVA: 0x0019494D File Offset: 0x00192B4D
	public void method_7(IPlayer player)
	{
		GlobalEventHandlerClass.CreateEvent<BotsCrowdSpawnEvent>().Invoke(player.ProfileId);
	}

	// Token: 0x0400240A RID: 9226
	[NonSerialized]
	public Dictionary<string, GClass672.Class337> Dictionary_0 = new Dictionary<string, GClass672.Class337>();

	// Token: 0x0400240B RID: 9227
	[NonSerialized]
	public List<GClass674> List_0 = new List<GClass674>();

	// Token: 0x0400240C RID: 9228
	[NonSerialized]
	public BotSpawner BotSpawner_0;

	// Token: 0x0400240D RID: 9229
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x0400240E RID: 9230
	[NonSerialized]
	public LocationSettingsClass.Location.GClass1425 Gclass1425_0;

	// Token: 0x02002355 RID: 9045
	public class Class337
	{
		// Token: 0x0400D3F7 RID: 54263
		public int spawnsRemains;

		// Token: 0x0400D3F8 RID: 54264
		public float nextSpawnsTime;
	}

	// Token: 0x02002356 RID: 9046
	[CompilerGenerated]
	[Serializable]
	public class Class338
	{
		// Token: 0x0601107E RID: 69758 RVA: 0x002313D9 File Offset: 0x0022F5D9
		public int method_0(LocationSettingsClass.Location.GClass1427 x)
		{
			return x.Weight;
		}

		// Token: 0x0400D3F9 RID: 54265
		public static readonly GClass672.Class338 class338_0 = new GClass672.Class338();

		// Token: 0x0400D3FA RID: 54266
		public static Func<LocationSettingsClass.Location.GClass1427, int> func_0;
	}

	// Token: 0x02002357 RID: 9047
	[CompilerGenerated]
	public class Class339
	{
		// Token: 0x06011080 RID: 69760 RVA: 0x0064DDD4 File Offset: 0x0064BFD4
		public void method_0()
		{
			BossLocationSpawn bossLocationSpawn = new BossLocationSpawn();
			bossLocationSpawn.BossChance = 100f;
			bossLocationSpawn.BossDifficult = this.spawnParams.Difficulty.ToString();
			bossLocationSpawn.BossName = this.spawnParams.Role.ToString();
			bossLocationSpawn.ForceSpawn = true;
			bossLocationSpawn.BossEscortAmount = "0";
			bossLocationSpawn.BossEscortDifficult = this.spawnParams.Difficulty.ToString();
			bossLocationSpawn.BossEscortType = this.spawnParams.Role.ToString();
			bossLocationSpawn.ParseMainTypesTypes();
			BotSpawnParams botSpawnParams = new BotSpawnParams();
			this.gclass672_0.BotSpawner_0.BossSpawner.Spawn(bossLocationSpawn, botSpawnParams, null).HandleExceptions();
		}

		// Token: 0x0400D3FB RID: 54267
		public LocationSettingsClass.Location.GClass1427 spawnParams;

		// Token: 0x0400D3FC RID: 54268
		public GClass672 gclass672_0;
	}
}
