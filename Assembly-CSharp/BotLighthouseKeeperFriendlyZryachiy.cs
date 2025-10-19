using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002B1 RID: 689
public class BotLighthouseKeeperFriendlyZryachiy : GClass533
{
	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x06001323 RID: 4899 RVA: 0x00182A74 File Offset: 0x00180C74
	// (set) Token: 0x06001324 RID: 4900 RVA: 0x00182A7C File Offset: 0x00180C7C
	public bool Disposed { get; set; }

	// Token: 0x06001325 RID: 4901 RVA: 0x002B5B70 File Offset: 0x002B3D70
	public BotLighthouseKeeperFriendlyZryachiy(BotLighthouseKeeperServices services, IPlayersCollection allBots, Player player) : base(services, allBots, player)
	{
		this.BotLighthouseKeeperServices_0 = services;
		this.IplayersCollection_0 = allBots;
		foreach (IPlayer player2 in this.IplayersCollection_0)
		{
			if (player2.Profile.Info.Settings.Role == WildSpawnType.bossZryachiy)
			{
				this.Zryachiy = player2.AIData.BotOwner;
				break;
			}
		}
		this.OnFriendlyZryachiyActivated(player, false);
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x00182A85 File Offset: 0x00180C85
	public override void ActivateService(Player playerServiceOwner, bool reactivate)
	{
		this.OnFriendlyZryachiyActivated(playerServiceOwner, reactivate);
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x002B5C04 File Offset: 0x002B3E04
	public void OnFriendlyZryachiyActivated(Player playerServiceOwner, bool reactivate)
	{
		foreach (IPlayer player in this.IplayersCollection_0)
		{
			if (base.method_0(player))
			{
				player.AIData.BotOwner.BotsGroup.RemoveEnemy(playerServiceOwner, EBotEnemyCause.lighthouseKeeperServices);
				player.AIData.BotOwner.BotsGroup.AddAlly(playerServiceOwner);
				player.AIData.BotOwner.BotsGroup.OnEnemyAdd += base.method_2;
				foreach (Player player2 in Singleton<GameWorld>.Instance.AllAlivePlayersList)
				{
					if (!string.IsNullOrEmpty(player2.GroupId) && player2.GroupId == playerServiceOwner.GroupId && (!reactivate || !this.BotLighthouseKeeperServices_0.MarkedPlayers.Contains(player2.Id)))
					{
						Player player3 = player2;
						this.List_0.Add(player3);
						player.AIData.BotOwner.BotsGroup.RemoveEnemy(player3, EBotEnemyCause.lighthouseKeeperServices);
						player.AIData.BotOwner.BotsGroup.AddAlly(player3);
						if (!reactivate)
						{
							this.BotLighthouseKeeperServices_0.MarkedPlayers.Remove(player2.Id);
						}
					}
				}
				player.AIData.BotOwner.Brain.BaseBrain.CalcActionNextFrame();
			}
		}
		this.Player_0 = playerServiceOwner;
		Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_6;
		Singleton<BotEventHandler>.Instance.OnKill += this.method_4;
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x002B5DF0 File Offset: 0x002B3FF0
	public void method_4(IPlayer killer, IPlayer target)
	{
		if (this.Player_0 == null)
		{
			return;
		}
		if (this.BotLighthouseKeeperServices_0.IsPlayerZryachiyFriendly(killer) && this.method_5(target))
		{
			this.BotLighthouseKeeperServices_0.CancelAllLighthouseKeeperServicesForPlayersTeam(killer);
			return;
		}
		bool flag = killer.Id == this.Player_0.Id;
		foreach (Player player in this.List_0)
		{
			flag |= (player.Id == killer.Id);
		}
		if (!flag)
		{
			return;
		}
		if (target.AIData != null && target.AIData.IsAI && base.method_0(target))
		{
			this.BotLighthouseKeeperServices_0.CancelAllLighthouseKeeperServicesForPlayersTeam(killer);
		}
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x002B5EC4 File Offset: 0x002B40C4
	public bool method_5(IPlayer player)
	{
		if (player.IsAI)
		{
			return false;
		}
		AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = player.AIData.PlaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
		if (aiplaceInfoLogicZryachiy != null)
		{
			if (!aiplaceInfoLogicZryachiy.AttackPossible)
			{
				return false;
			}
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = player.FindRadioTransmitter();
			if (radioTransmitterRecodableComponent != null && radioTransmitterRecodableComponent.Status == RadioTransmitterStatus.Green)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x002B5F14 File Offset: 0x002B4114
	public void method_6(DamageInfoStruct damageInfo, Player victim)
	{
		if (this.Player_0 == null)
		{
			return;
		}
		IPlayerOwner player = damageInfo.Player;
		if (player == null || player.iPlayer == null)
		{
			return;
		}
		if (this.OutOfRange(victim.Position))
		{
			return;
		}
		if (player.iPlayer.Id == this.Player_0.Id)
		{
			this.method_10(damageInfo, victim);
			return;
		}
		if (victim.PlayerId == this.Player_0.Id)
		{
			this.method_9(damageInfo, victim);
			return;
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			Player player2 = this.List_0[i];
			if (victim.PlayerId == player2.Id)
			{
				this.method_7(damageInfo, victim);
				return;
			}
			if (player.iPlayer.Id == player2.Id)
			{
				this.method_8(damageInfo, victim);
				return;
			}
		}
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x002B5FF0 File Offset: 0x002B41F0
	public void method_7(DamageInfoStruct damageInfo, Player victim)
	{
		IPlayer iPlayer = damageInfo.Player.iPlayer;
		if (base.method_0(iPlayer))
		{
			return;
		}
		if (this.BotLighthouseKeeperServices_0.IsPlayerZryachiyFriendly(iPlayer))
		{
			return;
		}
		this.method_11(iPlayer, false, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x002B602C File Offset: 0x002B422C
	public void method_8(DamageInfoStruct damageInfo, Player victim)
	{
		IPlayer iPlayer = damageInfo.Player.iPlayer;
		if (this.BotLighthouseKeeperServices_0.IsPlayerZryachiyFriendly(victim))
		{
			return;
		}
		if (base.method_0(victim))
		{
			this.method_11(iPlayer, false, EBotEnemyCause.lighthouseKeeperServicesTarget);
			base.method_2(iPlayer, EBotEnemyCause.lighthouseKeeperServices);
			return;
		}
		this.method_11(victim, true, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x002B607C File Offset: 0x002B427C
	public void method_9(DamageInfoStruct damageInfo, Player victim)
	{
		if (damageInfo.Player.IsAI)
		{
			if (base.method_0(damageInfo.Player.AIData.BotOwner))
			{
				return;
			}
		}
		else
		{
			int id = damageInfo.Player.iPlayer.Id;
			string groupId = damageInfo.Player.iPlayer.GroupId;
			foreach (BotLighthouseKeeperFriendlyZryachiy botLighthouseKeeperFriendlyZryachiy in this.BotLighthouseKeeperServices_0.FriendlyZryachiy)
			{
				if (!(botLighthouseKeeperFriendlyZryachiy.Player_0 == null) && botLighthouseKeeperFriendlyZryachiy.Player_0.Id != victim.Id)
				{
					if (id == botLighthouseKeeperFriendlyZryachiy.Player_0.Id)
					{
						return;
					}
					if (botLighthouseKeeperFriendlyZryachiy.PlayerGroupId != null && groupId != null && botLighthouseKeeperFriendlyZryachiy.PlayerGroupId == groupId)
					{
						return;
					}
					foreach (Player player in botLighthouseKeeperFriendlyZryachiy.List_0)
					{
						if (player != null && id == player.Id)
						{
							return;
						}
					}
				}
			}
		}
		this.method_11(damageInfo.Player.iPlayer, false, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x002B61DC File Offset: 0x002B43DC
	public void method_10(DamageInfoStruct damageInfo, Player victim)
	{
		if (this.method_13(damageInfo.Player.iPlayer.Id, victim.Id))
		{
			return;
		}
		if (victim.AIData == null || !victim.AIData.IsAI)
		{
			this.method_11(victim, true, EBotEnemyCause.lighthouseKeeperServicesTarget);
			return;
		}
		if (base.method_0(victim))
		{
			this.method_11(damageInfo.Player.iPlayer, false, EBotEnemyCause.lighthouseKeeperServices);
			base.method_2(damageInfo.Player.iPlayer, EBotEnemyCause.lighthouseKeeperServices);
			return;
		}
		this.method_11(victim, true, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x002B6268 File Offset: 0x002B4468
	public override bool OutOfRange(Vector3 position)
	{
		float currentVisibleDistance = this.Zryachiy.Settings.Current.CurrentVisibleDistance;
		return this.Zryachiy.Position.SqrDistance(position) > currentVisibleDistance * currentVisibleDistance;
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x002B62A4 File Offset: 0x002B44A4
	public void method_11(IPlayer target, bool marked, EBotEnemyCause cause = EBotEnemyCause.lighthouseKeeperServicesTarget)
	{
		foreach (IPlayer player in this.IplayersCollection_0)
		{
			if (base.method_0(player))
			{
				player.AIData.BotOwner.BotsGroup.AddEnemy(target, cause);
				ZyriachyBossLogicClass zyriachyBossLogicClass = player.AIData.BotOwner.Boss.BossLogic as ZyriachyBossLogicClass;
				if (zyriachyBossLogicClass != null)
				{
					zyriachyBossLogicClass.AddEnemy(target, cause);
				}
			}
		}
		if (marked)
		{
			this.BotLighthouseKeeperServices_0.MarkedPlayers.Add(target.Id);
		}
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x002B634C File Offset: 0x002B454C
	public void method_12()
	{
		if (this.Player_0 == null)
		{
			return;
		}
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		GClass641.IBotTimer ibotTimer = this.IBotTimer;
		if (ibotTimer != null)
		{
			ibotTimer.Stop(false);
		}
		foreach (Player player in allAlivePlayersList)
		{
			if ((!string.IsNullOrEmpty(player.GroupId) && player.GroupId == this.Player_0.GroupId) || player == this.Player_0)
			{
				foreach (IPlayer player2 in this.IplayersCollection_0)
				{
					if (base.method_0(player2))
					{
						player2.AIData.BotOwner.BotsGroup.OnEnemyAdd -= base.method_2;
						ZyriachyBossLogicClass zyriachyBossLogicClass = player2.AIData.BotOwner.Boss.BossLogic as ZyriachyBossLogicClass;
						if (zyriachyBossLogicClass != null)
						{
							zyriachyBossLogicClass.AddEnemy(player, EBotEnemyCause.zryachiyLogic);
						}
						player2.AIData.BotOwner.BotsGroup.AddEnemy(player, EBotEnemyCause.lighthouseKeeperServices);
					}
				}
			}
		}
		this.IBotTimer = null;
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x002B64A4 File Offset: 0x002B46A4
	public bool method_13(int aggressorId, int targetId)
	{
		foreach (BotLighthouseKeeperFriendlyZryachiy botLighthouseKeeperFriendlyZryachiy in this.BotLighthouseKeeperServices_0.FriendlyZryachiy)
		{
			if (targetId == botLighthouseKeeperFriendlyZryachiy.Player_0.Id)
			{
				return true;
			}
			if (botLighthouseKeeperFriendlyZryachiy != this)
			{
				foreach (Player player in botLighthouseKeeperFriendlyZryachiy.List_0)
				{
					if (player != null && targetId == player.Id && aggressorId != botLighthouseKeeperFriendlyZryachiy.PlayerId)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x002B6574 File Offset: 0x002B4774
	public void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnBeingHit -= this.method_6;
		Singleton<BotEventHandler>.Instance.OnKill -= this.method_4;
		this.method_12();
		GClass641.IBotTimer ibotTimer = this.IBotTimer;
		if (ibotTimer != null)
		{
			ibotTimer.Stop(false);
		}
		this.IBotTimer = null;
		this.Player_0 = null;
		this.Disposed = true;
	}

	// Token: 0x04000ECD RID: 3789
	[NonSerialized]
	public BotOwner Zryachiy;
}
