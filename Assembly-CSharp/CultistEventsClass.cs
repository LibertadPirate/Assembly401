using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020002B0 RID: 688
public class CultistEventsClass
{
	// Token: 0x0600131B RID: 4891 RVA: 0x001829BE File Offset: 0x00180BBE
	public CultistEventsClass(BotOwner owner)
	{
		this.BotsGroup_0 = owner.BotsGroup;
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x002B5A80 File Offset: 0x002B3C80
	public void method_0()
	{
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (!player.AIData.IsAI)
			{
				if (this.method_1(player))
				{
					this.method_2(player);
				}
				else
				{
					this.method_3(player);
				}
			}
		}
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x001829D2 File Offset: 0x00180BD2
	public bool method_1(IPlayer player)
	{
		return player.FindCultistAmulet() != null;
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x001829DD File Offset: 0x00180BDD
	public void method_2(Player player)
	{
		Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_4;
		this.BotsGroup_0.AddAlly(player);
		this.BotsGroup_0.RemoveEnemy(player, EBotEnemyCause.lighthouseKeeperServices);
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x00182A0F File Offset: 0x00180C0F
	public void method_3(Player player)
	{
		Singleton<BotEventHandler>.Instance.OnBeingHit -= this.method_4;
		this.BotsGroup_0.AddEnemy(player, EBotEnemyCause.lighthouseKeeperServices);
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x00182A36 File Offset: 0x00180C36
	public void ManualUpdate()
	{
		if (Time.time > this.Float_1)
		{
			this.Float_1 = Time.time + 5f;
			this.method_0();
		}
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x002B5AF8 File Offset: 0x002B3CF8
	public void method_4(DamageInfoStruct damageInfo, Player victim)
	{
		if (victim == null)
		{
			return;
		}
		if (victim.AIData == null || !victim.AIData.IsAI)
		{
			return;
		}
		this.Float_1 = Time.time + 5f;
		IPlayer iPlayer = damageInfo.Player.iPlayer;
		if (victim.Profile.Info.Settings.Role.IsSectant())
		{
			this.BotsGroup_0.AddEnemy(iPlayer, EBotEnemyCause.lighthouseKeeperServices);
		}
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x00182A5C File Offset: 0x00180C5C
	public void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnBeingHit -= this.method_4;
	}

	// Token: 0x04000ECA RID: 3786
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x04000ECB RID: 3787
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000ECC RID: 3788
	[NonSerialized]
	public BotsGroup BotsGroup_0;
}
