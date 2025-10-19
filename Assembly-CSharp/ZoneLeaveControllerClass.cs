using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000581 RID: 1409
public class ZoneLeaveControllerClass
{
	// Token: 0x170007CD RID: 1997
	// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x0019539E File Offset: 0x0019359E
	// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x001953A6 File Offset: 0x001935A6
	public bool NoZoneBlocks { get; set; }

	// Token: 0x06002DB6 RID: 11702 RVA: 0x0032B59C File Offset: 0x0032979C
	public ZoneLeaveControllerClass([CanBeNull] BotsClass botsList, GameDateTime gameTime, BotZone[] allZones, bool haveSectants, int maxBots, [NotNull] IPlayersCollection players)
	{
		this.Int_2 = maxBots;
		this.Bool_2 = haveSectants;
		this.IplayersCollection_0 = players;
		float num = GClass856.Random(this.Float_1, this.Float_2);
		this.Int_0 = (int)num;
		float remain = num - (float)this.Int_0;
		this.Int_1 = this.method_0(remain);
		foreach (BotZone key in allZones)
		{
			this.Dictionary_0.Add(key, new HashSet<WildSpawnType>());
		}
		this.GameDateTime_0 = gameTime;
		DateTime dateTime_ = this.GameDateTime_0.Calculate();
		this.DateTime_0 = dateTime_;
		this.Bool_1 = this.IsDayByHour(this.DateTime_0);
		this.BotsClass = botsList;
		this.BotsClass.OnBotRemove += this.method_8;
		this.BotsClass.OnBotAdd += this.method_1;
	}

	// Token: 0x06002DB7 RID: 11703 RVA: 0x001953AF File Offset: 0x001935AF
	public void SetMaxBots(int maxBots)
	{
		this.Int_2 = maxBots;
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x0032B6C4 File Offset: 0x003298C4
	public void Activate()
	{
		StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)this.Float_3), true).OnTimer += this.method_4;
		if (this.Bool_2)
		{
			if (this.IsDayByHour(this.DateTime_0))
			{
				this.method_2();
				return;
			}
			this.method_3();
		}
	}

	// Token: 0x06002DB9 RID: 11705 RVA: 0x001953B8 File Offset: 0x001935B8
	public bool IsDay()
	{
		return this.IsDayByHour(this.DateTime_0);
	}

	// Token: 0x06002DBA RID: 11706 RVA: 0x0032B724 File Offset: 0x00329924
	public bool IsDayByHour(DateTime dateTime)
	{
		return (dateTime.Hour >= this.Int_0 + 1 || (dateTime.Minute >= this.Int_1 && dateTime.Hour >= this.Int_0)) && (float)dateTime.Hour < 23f;
	}

	// Token: 0x06002DBB RID: 11707 RVA: 0x001953C6 File Offset: 0x001935C6
	public Dictionary<BotZone, HashSet<WildSpawnType>> GetForDebug()
	{
		return this.Dictionary_0;
	}

	// Token: 0x06002DBC RID: 11708 RVA: 0x001953CE File Offset: 0x001935CE
	public void RunScenarionTimeChecks()
	{
		this.method_4();
	}

	// Token: 0x06002DBD RID: 11709 RVA: 0x0032B784 File Offset: 0x00329984
	public bool IsZoneBlockFor(BotZone zone, WildSpawnType type)
	{
		HashSet<WildSpawnType> hashSet;
		return !this.NoZoneBlocks && !(zone == null) && this.Dictionary_0.TryGetValue(zone, out hashSet) && hashSet.Contains(type);
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x0032B7C0 File Offset: 0x003299C0
	public void BotSpawned(BotOwner bot)
	{
		BotZone botZone = bot.BotsGroup.BotZone;
		bool flag = this.Dictionary_0[botZone].Contains(bot.Profile.Info.Settings.Role);
		if (DebugBotData.UseDebugData && DebugBotData.Instance.NoZoneBlocks)
		{
			return;
		}
		if (flag)
		{
			bot.LeaveData.DoLeaveExternal();
		}
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x0032B824 File Offset: 0x00329A24
	public void ClearByTypeAll(WildSpawnType wildSpawnType)
	{
		if (this.NoZoneBlocks)
		{
			return;
		}
		foreach (BotOwner botOwner in this.BotsClass.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role == wildSpawnType)
			{
				botOwner.LeaveData.DoLeaveExternal();
			}
		}
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x0032B89C File Offset: 0x00329A9C
	public void ClearZone(BotZone zone, WildSpawnType wildSpawnType)
	{
		foreach (BotOwner botOwner in this.BotsClass.GetListByZone(zone))
		{
			if (botOwner.Profile.Info.Settings.Role == wildSpawnType)
			{
				botOwner.LeaveData.DoLeaveExternal();
			}
		}
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x0032B914 File Offset: 0x00329B14
	public void UnBlockZoneFor(BotZone botZone, WildSpawnType spawnType)
	{
		HashSet<WildSpawnType> hashSet;
		if (this.Dictionary_0.TryGetValue(botZone, out hashSet))
		{
			hashSet.Remove(spawnType);
		}
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x0032B93C File Offset: 0x00329B3C
	public void BlockZoneFor(BotZone botZone, WildSpawnType spawnType)
	{
		if (this.NoZoneBlocks)
		{
			return;
		}
		HashSet<WildSpawnType> hashSet;
		if (this.Dictionary_0.TryGetValue(botZone, out hashSet))
		{
			hashSet.Add(spawnType);
			return;
		}
		HashSet<WildSpawnType> hashSet2 = new HashSet<WildSpawnType>();
		hashSet2.Add(spawnType);
		this.Dictionary_0.Add(botZone, hashSet2);
	}

	// Token: 0x06002DC3 RID: 11715 RVA: 0x001953D6 File Offset: 0x001935D6
	public GStruct22 GetDebugData()
	{
		return new GStruct22(this.Dictionary_0);
	}

	// Token: 0x06002DC4 RID: 11716 RVA: 0x001953E3 File Offset: 0x001935E3
	public int GetHour()
	{
		return this.DateTime_0.Hour;
	}

	// Token: 0x06002DC5 RID: 11717 RVA: 0x0032B988 File Offset: 0x00329B88
	public void LeaveAll()
	{
		foreach (BotOwner botOwner in this.BotsClass.BotOwners)
		{
			botOwner.LeaveData.DoLeaveExternal();
		}
	}

	// Token: 0x06002DC6 RID: 11718 RVA: 0x0032B9E0 File Offset: 0x00329BE0
	public void ClearForPlaces(int waveEscortCount)
	{
		int count = this.BotsClass.Count;
		int num = this.Int_2 - count;
		int num2 = waveEscortCount - num;
		int num3 = this.BotsClass.BotOwners.Count(new Func<BotOwner, bool>(ZoneLeaveControllerClass.Class350.class350_0.method_0));
		num2 -= num3;
		if (num2 <= 0)
		{
			return;
		}
		HashSet<BotOwner> hashSet = new HashSet<BotOwner>();
		IEnumerable<IPlayer> enumerable = this.IplayersCollection_0.ExceptAI();
		for (int i = 0; i < num2; i++)
		{
			BotOwner botOwner = null;
			float minValue = float.MinValue;
			foreach (BotOwner botOwner2 in this.BotsClass.BotOwners)
			{
				WildSpawnType role = botOwner2.Profile.Info.Settings.Role;
				if (!hashSet.Contains(botOwner2) && !role.IsBossOrFollower())
				{
					float num4 = float.MinValue;
					foreach (IPlayer player in enumerable)
					{
						float sqrMagnitude = (player.Position - botOwner2.Position).sqrMagnitude;
						if (sqrMagnitude > num4)
						{
							num4 = sqrMagnitude;
						}
					}
					if (minValue < num4)
					{
						botOwner = botOwner2;
					}
				}
			}
			if (botOwner != null)
			{
				hashSet.Add(botOwner);
				botOwner.LeaveData.DoLeaveExternal();
			}
		}
	}

	// Token: 0x06002DC7 RID: 11719 RVA: 0x001953F0 File Offset: 0x001935F0
	public void BlockAllZonesSimpleTypes()
	{
		this.method_6(WildSpawnType.assault);
		this.method_6(WildSpawnType.assaultGroup);
		this.method_6(WildSpawnType.marksman);
		this.method_6(WildSpawnType.cursedAssault);
	}

	// Token: 0x06002DC8 RID: 11720 RVA: 0x00195410 File Offset: 0x00193610
	public void UnBlockAllZonesAsDay()
	{
		this.method_7(WildSpawnType.assault);
		this.method_7(WildSpawnType.assaultGroup);
		this.method_7(WildSpawnType.marksman);
		this.method_7(WildSpawnType.cursedAssault);
	}

	// Token: 0x06002DC9 RID: 11721 RVA: 0x0032BB78 File Offset: 0x00329D78
	public void ClearZoneAndBlockForSimlpe(BotZone botZone)
	{
		this.ClearZone(botZone, WildSpawnType.assault);
		this.ClearZone(botZone, WildSpawnType.assaultGroup);
		this.ClearZone(botZone, WildSpawnType.marksman);
		this.ClearZone(botZone, WildSpawnType.cursedAssault);
		this.BlockZoneFor(botZone, WildSpawnType.assault);
		this.BlockZoneFor(botZone, WildSpawnType.assaultGroup);
		this.BlockZoneFor(botZone, WildSpawnType.marksman);
		this.BlockZoneFor(botZone, WildSpawnType.cursedAssault);
	}

	// Token: 0x06002DCA RID: 11722 RVA: 0x00195430 File Offset: 0x00193630
	public int method_0(float remain)
	{
		return (int)(60f * Mathf.Clamp01(remain));
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x0019543F File Offset: 0x0019363F
	public void method_1(BotOwner obj)
	{
		this.BotSpawned(obj);
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x0032BBCC File Offset: 0x00329DCC
	public void method_2()
	{
		this.method_5(WildSpawnType.sectantPriest, -1f);
		this.method_5(WildSpawnType.sectantWarrior, -1f);
		this.method_5(WildSpawnType.sectantOni, -1f);
		this.method_5(WildSpawnType.sectantPrizrak, -1f);
		this.method_5(WildSpawnType.sectantPredvestnik, -1f);
		this.method_7(WildSpawnType.assault);
		this.method_7(WildSpawnType.assaultGroup);
		this.method_7(WildSpawnType.marksman);
		this.method_7(WildSpawnType.cursedAssault);
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x00195448 File Offset: 0x00193648
	public void method_3()
	{
		this.method_7(WildSpawnType.sectantPriest);
		this.method_7(WildSpawnType.sectantWarrior);
		this.method_7(WildSpawnType.sectantOni);
		this.method_7(WildSpawnType.sectantPrizrak);
		this.method_7(WildSpawnType.sectantPredvestnik);
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x0032BC38 File Offset: 0x00329E38
	public void method_4()
	{
		DateTime dateTime = this.GameDateTime_0.Calculate();
		bool flag = this.IsDayByHour(dateTime);
		if (this.Bool_2)
		{
			if (!flag && this.Bool_1)
			{
				this.method_3();
			}
			if (flag && !this.Bool_1)
			{
				this.method_2();
			}
		}
		this.Bool_1 = flag;
		this.DateTime_0 = dateTime;
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x0032BC94 File Offset: 0x00329E94
	public void method_5(WildSpawnType type, float blockPeriodSec = -1f)
	{
		ZoneLeaveControllerClass.Class351 @class = new ZoneLeaveControllerClass.Class351();
		@class.ZoneLeaveControllerClass = this;
		@class.type = type;
		if (this.NoZoneBlocks)
		{
			return;
		}
		this.method_6(@class.type);
		if (blockPeriodSec > 0f)
		{
			StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)blockPeriodSec), false).OnTimer += @class.method_0;
		}
		this.ClearByTypeAll(@class.type);
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x0032BD08 File Offset: 0x00329F08
	public void method_6(WildSpawnType typeToBlock)
	{
		foreach (KeyValuePair<BotZone, HashSet<WildSpawnType>> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Add(typeToBlock);
		}
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x0032BD64 File Offset: 0x00329F64
	public void method_7(WildSpawnType typeToBlock)
	{
		foreach (KeyValuePair<BotZone, HashSet<WildSpawnType>> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Remove(typeToBlock);
		}
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x00195472 File Offset: 0x00193672
	public void method_8(BotOwner bot)
	{
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00195474 File Offset: 0x00193674
	public void Dispose()
	{
	}

	// Token: 0x04002478 RID: 9336
	[NonSerialized]
	public const float Float_0 = 23f;

	// Token: 0x04002479 RID: 9337
	[NonSerialized]
	public float Float_1 = 5.5f;

	// Token: 0x0400247A RID: 9338
	[NonSerialized]
	public float Float_2 = 6.5f;

	// Token: 0x0400247B RID: 9339
	[NonSerialized]
	public BotsClass BotsClass;

	// Token: 0x0400247C RID: 9340
	[NonSerialized]
	public float Float_3 = 2f;

	// Token: 0x0400247D RID: 9341
	[NonSerialized]
	public float Float_4 = 90f;

	// Token: 0x0400247E RID: 9342
	[NonSerialized]
	public int Int_0 = 6;

	// Token: 0x0400247F RID: 9343
	[NonSerialized]
	public int Int_1;

	// Token: 0x04002480 RID: 9344
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002481 RID: 9345
	[NonSerialized]
	public Dictionary<BotZone, HashSet<WildSpawnType>> Dictionary_0 = new Dictionary<BotZone, HashSet<WildSpawnType>>();

	// Token: 0x04002482 RID: 9346
	[NonSerialized]
	public GameDateTime GameDateTime_0;

	// Token: 0x04002483 RID: 9347
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x04002484 RID: 9348
	[NonSerialized]
	public IPlayersCollection IplayersCollection_0;

	// Token: 0x04002485 RID: 9349
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002486 RID: 9350
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04002487 RID: 9351
	[NonSerialized]
	public int Int_2;

	// Token: 0x02002362 RID: 9058
	[CompilerGenerated]
	[Serializable]
	public class Class350
	{
		// Token: 0x0601109E RID: 69790 RVA: 0x00231619 File Offset: 0x0022F819
		public bool method_0(BotOwner x)
		{
			return x.LeaveData.WannaLeave;
		}

		// Token: 0x0400D415 RID: 54293
		public static readonly ZoneLeaveControllerClass.Class350 class350_0 = new ZoneLeaveControllerClass.Class350();

		// Token: 0x0400D416 RID: 54294
		public static Func<BotOwner, bool> func_0;
	}

	// Token: 0x02002363 RID: 9059
	[CompilerGenerated]
	public class Class351
	{
		// Token: 0x060110A0 RID: 69792 RVA: 0x0023162E File Offset: 0x0022F82E
		public void method_0()
		{
			this.ZoneLeaveControllerClass.method_7(this.type);
		}

		// Token: 0x0400D417 RID: 54295
		public ZoneLeaveControllerClass ZoneLeaveControllerClass;

		// Token: 0x0400D418 RID: 54296
		public WildSpawnType type;
	}
}
