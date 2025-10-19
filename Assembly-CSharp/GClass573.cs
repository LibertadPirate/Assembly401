using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000456 RID: 1110
public class GClass573
{
	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x06002407 RID: 9223 RVA: 0x0018EF6B File Offset: 0x0018D16B
	public int DangerZonesCount
	{
		get
		{
			return this.BotZoneDangerAreas_0.ActiveAreas.Count;
		}
	}

	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x06002408 RID: 9224 RVA: 0x0018EF7D File Offset: 0x0018D17D
	public int AssaultGroupsCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x06002409 RID: 9225 RVA: 0x0018EF8A File Offset: 0x0018D18A
	public GClass573(BotZoneDangerAreas botZoneDangerAreas, BotsGroup group)
	{
		this.BotsGroup_0 = group;
		this.BotZoneDangerAreas_0 = botZoneDangerAreas;
		this.Bool_0 = LocalBotSettingsProviderClass.Core.CAN_ASSAULT_DANGER_ZONES;
	}

	// Token: 0x0600240A RID: 9226 RVA: 0x003075B4 File Offset: 0x003057B4
	public void ManualUpdate()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (Time.time > this.Float_1)
		{
			this.Float_1 = Time.time + 2f;
			if (this.BotZoneDangerAreas_0.ActiveAreas.Count > 0)
			{
				foreach (AIDangerArea botZoneDangerArea in this.BotZoneDangerAreas_0.ActiveAreas)
				{
					this.method_0(botZoneDangerArea);
				}
			}
		}
	}

	// Token: 0x0600240B RID: 9227 RVA: 0x00307648 File Offset: 0x00305848
	public void method_0(AIDangerArea botZoneDangerArea)
	{
		if (botZoneDangerArea.IsAssaultIsReady)
		{
			return;
		}
		List<BotOwner> list = new List<BotOwner>();
		for (int i = 0; i < this.BotsGroup_0.MembersCount; i++)
		{
			BotOwner botOwner = this.BotsGroup_0.Member(i);
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.assault || botOwner.Profile.Info.Settings.Role == WildSpawnType.cursedAssault)
			{
				Vector3 vector = botOwner.Position - botZoneDangerArea.Point;
				vector.y = 0f;
				if (vector.sqrMagnitude < 3600f)
				{
					list.Add(botOwner);
				}
			}
		}
		if (list.Count >= 3)
		{
			botZoneDangerArea.IsAssaultIsReady = true;
			List<BotOwner> list2 = new List<BotOwner>();
			for (int j = 0; j < list.Count; j++)
			{
				BotOwner item = list[j];
				list2.Add(item);
			}
			MiniAssaultBotsGroup item2 = new MiniAssaultBotsGroup(botZoneDangerArea, list2);
			this.List_0.Add(item2);
		}
	}

	// Token: 0x0600240C RID: 9228 RVA: 0x00307744 File Offset: 0x00305944
	public void Dispose()
	{
		foreach (MiniAssaultBotsGroup miniAssaultBotsGroup in this.List_0)
		{
			miniAssaultBotsGroup.Dispose();
		}
		this.List_0.Clear();
	}

	// Token: 0x0400197F RID: 6527
	[NonSerialized]
	public const float Float_0 = 3600f;

	// Token: 0x04001980 RID: 6528
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001981 RID: 6529
	[NonSerialized]
	public BotZoneDangerAreas BotZoneDangerAreas_0;

	// Token: 0x04001982 RID: 6530
	[NonSerialized]
	public BotsGroup BotsGroup_0;

	// Token: 0x04001983 RID: 6531
	[NonSerialized]
	public List<MiniAssaultBotsGroup> List_0 = new List<MiniAssaultBotsGroup>();

	// Token: 0x04001984 RID: 6532
	[NonSerialized]
	public bool Bool_0;
}
