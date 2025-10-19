using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x02000B97 RID: 2967
public class GClass1201 : GInterface4
{
	// Token: 0x14000121 RID: 289
	// (add) Token: 0x06005CE6 RID: 23782 RVA: 0x003F4F54 File Offset: 0x003F3154
	// (remove) Token: 0x06005CE7 RID: 23783 RVA: 0x003F4F8C File Offset: 0x003F318C
	public event Action<string, GClass408> OnPlayerDataAdded
	{
		[CompilerGenerated]
		add
		{
			Action<string, GClass408> action = this.action_0;
			Action<string, GClass408> action2;
			do
			{
				action2 = action;
				Action<string, GClass408> value2 = (Action<string, GClass408>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string, GClass408>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, GClass408> action = this.action_0;
			Action<string, GClass408> action2;
			do
			{
				action2 = action;
				Action<string, GClass408> value2 = (Action<string, GClass408>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string, GClass408>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000122 RID: 290
	// (add) Token: 0x06005CE8 RID: 23784 RVA: 0x003F4FC4 File Offset: 0x003F31C4
	// (remove) Token: 0x06005CE9 RID: 23785 RVA: 0x003F4FFC File Offset: 0x003F31FC
	public event Action<string, GClass408> OnPlayerDataRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<string, GClass408> action = this.action_1;
			Action<string, GClass408> action2;
			do
			{
				action2 = action;
				Action<string, GClass408> value2 = (Action<string, GClass408>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string, GClass408>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, GClass408> action = this.action_1;
			Action<string, GClass408> action2;
			do
			{
				action2 = action;
				Action<string, GClass408> value2 = (Action<string, GClass408>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string, GClass408>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000D52 RID: 3410
	// (get) Token: 0x06005CEA RID: 23786 RVA: 0x001B63D5 File Offset: 0x001B45D5
	public Player MyPlayer { get; }

	// Token: 0x17000D53 RID: 3411
	// (get) Token: 0x06005CEB RID: 23787 RVA: 0x001B63DD File Offset: 0x001B45DD
	public bool IsDeveloperMode { get; }

	// Token: 0x17000D54 RID: 3412
	// (get) Token: 0x06005CEC RID: 23788 RVA: 0x001B63E5 File Offset: 0x001B45E5
	public GameWorld GameWorld { get; }

	// Token: 0x06005CED RID: 23789 RVA: 0x001B63ED File Offset: 0x001B45ED
	public void Initialize(int playerId = 0)
	{
	}

	// Token: 0x06005CEE RID: 23790 RVA: 0x003F5034 File Offset: 0x003F3234
	public ActorDataStruct GetBotDebugData(IPlayer person, string profileId)
	{
		return default(ActorDataStruct);
	}

	// Token: 0x06005CEF RID: 23791 RVA: 0x001B63EF File Offset: 0x001B45EF
	public void FillGroupData(List<GStruct21> resultCache)
	{
	}

	// Token: 0x06005CF0 RID: 23792 RVA: 0x001B63F1 File Offset: 0x001B45F1
	public void FillProfilesData(GClass406 resultCache)
	{
	}

	// Token: 0x06005CF1 RID: 23793 RVA: 0x003F504C File Offset: 0x003F324C
	public GStruct11 GetSpawnsData()
	{
		return default(GStruct11);
	}

	// Token: 0x06005CF2 RID: 23794 RVA: 0x003F5064 File Offset: 0x003F3264
	public GStruct22 GetZoneData()
	{
		return default(GStruct22);
	}

	// Token: 0x06005CF3 RID: 23795 RVA: 0x001B63F3 File Offset: 0x001B45F3
	public List<GStruct21> GetGroupData()
	{
		return null;
	}

	// Token: 0x06005CF4 RID: 23796 RVA: 0x001B63F6 File Offset: 0x001B45F6
	public GClass406 GetProfilesData()
	{
		return null;
	}

	// Token: 0x06005CF5 RID: 23797 RVA: 0x001B63F9 File Offset: 0x001B45F9
	public void SpawnBotDebugServer(EPlayerSide side, bool canBeSnipe, WildSpawnType profile = WildSpawnType.assault, BotDifficulty botDifficulty = BotDifficulty.normal, bool forcedSpawn = false)
	{
	}

	// Token: 0x06005CF6 RID: 23798 RVA: 0x001B63FB File Offset: 0x001B45FB
	public void SpawnBotDebugClient(EPlayerSide side, bool canBeSnipe, DebugBotProfileChooser profile = DebugBotProfileChooser.Random, bool forcedSpawn = false)
	{
	}

	// Token: 0x06005CF7 RID: 23799 RVA: 0x001B63FD File Offset: 0x001B45FD
	public void SpawnBotDebugServerLocalFiles(EPlayerSide side, bool canBeSnipe, int count, DebugBotProfileChooser profile = DebugBotProfileChooser.Random, bool forcedSpawn = false)
	{
	}

	// Token: 0x06005CF8 RID: 23800 RVA: 0x001B63FF File Offset: 0x001B45FF
	public void DebugSpawnBot(WildSpawnType profile, BotDifficulty difficulty)
	{
	}

	// Token: 0x06005CF9 RID: 23801 RVA: 0x001B6401 File Offset: 0x001B4601
	public void TeleportClosestBot(Vector3 pos)
	{
	}

	// Token: 0x06005CFA RID: 23802 RVA: 0x001B6403 File Offset: 0x001B4603
	public void TeleportSelectedBot(int botId, Vector3 pos)
	{
	}

	// Token: 0x06005CFB RID: 23803 RVA: 0x001B6405 File Offset: 0x001B4605
	public void DeserializeDebugBotStruct(byte[] data)
	{
	}

	// Token: 0x06005CFC RID: 23804 RVA: 0x001B6407 File Offset: 0x001B4607
	public void DeserializeDataZones(byte[] spawns)
	{
	}

	// Token: 0x06005CFD RID: 23805 RVA: 0x001B6409 File Offset: 0x001B4609
	public void DeserializeDataGroups(byte[] data)
	{
	}

	// Token: 0x06005CFE RID: 23806 RVA: 0x001B640B File Offset: 0x001B460B
	public void StartGettingInfo()
	{
	}

	// Token: 0x06005CFF RID: 23807 RVA: 0x001B640D File Offset: 0x001B460D
	public void StopGettingInfo()
	{
	}

	// Token: 0x06005D00 RID: 23808 RVA: 0x001B640F File Offset: 0x001B460F
	public void KillBot(int botId)
	{
	}

	// Token: 0x06005D01 RID: 23809 RVA: 0x001B6411 File Offset: 0x001B4611
	public void KillAllBots()
	{
	}

	// Token: 0x06005D02 RID: 23810 RVA: 0x001B6413 File Offset: 0x001B4613
	public void SetDebugBrain(int botId, DebugBotDesition selectedDebugBrain)
	{
	}

	// Token: 0x06005D03 RID: 23811 RVA: 0x001B6415 File Offset: 0x001B4615
	public void SetDebugBrainAllBots(DebugBotDesition selectedDebugBrain)
	{
	}

	// Token: 0x06005D04 RID: 23812 RVA: 0x001B6417 File Offset: 0x001B4617
	public void DeserializeCanFireAllBots(byte[] data)
	{
	}

	// Token: 0x06005D05 RID: 23813 RVA: 0x001B6419 File Offset: 0x001B4619
	public void SetDataProfiles(byte[] data)
	{
	}

	// Token: 0x06005D06 RID: 23814 RVA: 0x001B641B File Offset: 0x001B461B
	public void SetCanFireAllBots(bool canFire)
	{
	}

	// Token: 0x06005D07 RID: 23815 RVA: 0x001B641D File Offset: 0x001B461D
	public bool GetCanFireAllBots()
	{
		return false;
	}

	// Token: 0x06005D08 RID: 23816 RVA: 0x001B6420 File Offset: 0x001B4620
	public void SetIgnoreKarmaAllBots(bool needIgnore)
	{
	}

	// Token: 0x06005D09 RID: 23817 RVA: 0x001B6422 File Offset: 0x001B4622
	public void SetFreeForAll(bool isFree)
	{
	}

	// Token: 0x06005D0A RID: 23818 RVA: 0x001B6424 File Offset: 0x001B4624
	public void AddEffectToBot(int botId, EDebugBotEffect selectedEffect)
	{
	}

	// Token: 0x06005D0B RID: 23819 RVA: 0x001B6426 File Offset: 0x001B4626
	public void AddEffectToAllBots(EDebugBotEffect selectedEffect)
	{
	}

	// Token: 0x06005D0C RID: 23820 RVA: 0x001B6428 File Offset: 0x001B4628
	public void SetDisableGrenadesForAll(bool needDisable)
	{
	}

	// Token: 0x06005D0D RID: 23821 RVA: 0x001B642A File Offset: 0x001B462A
	public void AddDebugLogMarker(int playerId)
	{
	}

	// Token: 0x06005D0E RID: 23822 RVA: 0x001B642C File Offset: 0x001B462C
	public void SetNetworkDataUpdateKd(float networkDataUpdateKd)
	{
	}

	// Token: 0x04005233 RID: 21043
	[CompilerGenerated]
	private Action<string, GClass408> action_0;

	// Token: 0x04005234 RID: 21044
	[CompilerGenerated]
	private Action<string, GClass408> action_1;

	// Token: 0x04005235 RID: 21045
	[CompilerGenerated]
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04005236 RID: 21046
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005237 RID: 21047
	[CompilerGenerated]
	[NonSerialized]
	public GameWorld GameWorld_0;
}
