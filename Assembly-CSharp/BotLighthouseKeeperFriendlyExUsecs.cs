using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002AF RID: 687
public class BotLighthouseKeeperFriendlyExUsecs : GClass533
{
	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x0600130A RID: 4874 RVA: 0x00182982 File Offset: 0x00180B82
	// (set) Token: 0x0600130B RID: 4875 RVA: 0x0018298A File Offset: 0x00180B8A
	public bool Disposed { get; set; }

	// Token: 0x0600130C RID: 4876 RVA: 0x00182993 File Offset: 0x00180B93
	public BotLighthouseKeeperFriendlyExUsecs(BotLighthouseKeeperServices services, IPlayersCollection allBots, Player player) : base(services, allBots, player)
	{
		this.BotLighthouseKeeperServices_0 = services;
		this.IplayersCollection_0 = allBots;
		this.OnFriendlyExUsecActivated(player, false);
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x001829B4 File Offset: 0x00180BB4
	public override void ActivateService(Player playerServiceOwner, bool reactivate)
	{
		this.OnFriendlyExUsecActivated(playerServiceOwner, reactivate);
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x002B5068 File Offset: 0x002B3268
	public void OnFriendlyExUsecActivated(Player playerServiceOwner, bool reactivate)
	{
		foreach (IPlayer player in this.IplayersCollection_0)
		{
			if ((!player.AIData.IsAI || player.AIData.BotOwner.BotState == EBotState.Active) && base.method_1(player))
			{
				player.AIData.BotOwner.BotsGroup.RemoveEnemy(playerServiceOwner, EBotEnemyCause.lighthouseKeeperServices);
				player.AIData.BotOwner.BotsGroup.AddAlly(playerServiceOwner);
				player.AIData.BotOwner.BotsGroup.OnEnemyAdd += base.method_2;
				foreach (Player player2 in Singleton<GameWorld>.Instance.AllAlivePlayersList)
				{
					if (!string.IsNullOrEmpty(player2.GroupId) && player2.GroupId == playerServiceOwner.GroupId && (!reactivate || !this.BotLighthouseKeeperServices_0.MarkedPlayers.Contains(player2.Id)))
					{
						Player player3 = player2;
						player.AIData.BotOwner.BotsGroup.RemoveEnemy(player3, EBotEnemyCause.lighthouseKeeperServices);
						player.AIData.BotOwner.BotsGroup.AddAlly(player3);
						this.List_0.Add(player3);
						if (!reactivate)
						{
							this.BotLighthouseKeeperServices_0.MarkedPlayers.Remove(player2.Id);
						}
					}
				}
				if (player.AIData.BotOwner.BotState == EBotState.Active)
				{
					player.AIData.BotOwner.Brain.BaseBrain.CalcActionNextFrame();
				}
			}
		}
		this.Player_0 = playerServiceOwner;
		Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_7;
		Singleton<BotEventHandler>.Instance.OnKill += this.method_5;
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x002B528C File Offset: 0x002B348C
	public void method_4()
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
					if (base.method_1(player2))
					{
						player2.AIData.BotOwner.BotsGroup.AddEnemy(player, EBotEnemyCause.lighthouseKeeperServices);
						player2.AIData.BotOwner.BotsGroup.OnEnemyAdd -= base.method_2;
					}
				}
			}
		}
		this.IBotTimer = null;
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x002B53B8 File Offset: 0x002B35B8
	public void method_5(IPlayer killer, IPlayer target)
	{
		if (this.Player_0 == null)
		{
			return;
		}
		if (this.BotLighthouseKeeperServices_0.IsPlayerExUsecFriendly(killer) && this.method_6(target))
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
		if (target.AIData != null && target.AIData.IsAI && (base.method_1(target) || base.method_0(target)))
		{
			this.BotLighthouseKeeperServices_0.CancelAllLighthouseKeeperServicesForPlayersTeam(killer);
		}
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x002B5494 File Offset: 0x002B3694
	public bool method_6(IPlayer player)
	{
		if (player.IsAI)
		{
			return false;
		}
		if (player.AIData.PlaceInfo.InfoLogicAllEnemy is AIPlaceInfoLogicZryachiy)
		{
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = player.FindRadioTransmitter();
			if (radioTransmitterRecodableComponent != null && radioTransmitterRecodableComponent.Status == RadioTransmitterStatus.Green)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x002B54D8 File Offset: 0x002B36D8
	public void method_7(DamageInfoStruct damageInfo, Player victim)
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
			this.method_11(damageInfo, victim);
			return;
		}
		if (victim.PlayerId == this.Player_0.Id)
		{
			this.method_10(damageInfo, victim);
			return;
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			Player player2 = this.List_0[i];
			if (victim.PlayerId == player2.Id)
			{
				this.method_8(damageInfo, victim);
				return;
			}
			if (player.iPlayer.Id == player2.Id)
			{
				this.method_9(damageInfo, victim);
				return;
			}
		}
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x002B55B4 File Offset: 0x002B37B4
	public void method_8(DamageInfoStruct damageInfo, Player victim)
	{
		IPlayer iPlayer = damageInfo.Player.iPlayer;
		if (base.method_1(iPlayer))
		{
			return;
		}
		if (this.BotLighthouseKeeperServices_0.IsPlayerExUsecFriendly(iPlayer))
		{
			return;
		}
		this.method_12(iPlayer, false, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x002B55F0 File Offset: 0x002B37F0
	public void method_9(DamageInfoStruct damageInfo, Player victim)
	{
		IPlayer iPlayer = damageInfo.Player.iPlayer;
		if (this.BotLighthouseKeeperServices_0.IsPlayerExUsecFriendly(victim))
		{
			return;
		}
		if (base.method_1(victim))
		{
			this.method_12(iPlayer, false, EBotEnemyCause.lighthouseKeeperServicesTarget);
			base.method_2(iPlayer, EBotEnemyCause.lighthouseKeeperServices);
			return;
		}
		this.method_12(victim, true, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x002B5640 File Offset: 0x002B3840
	public void method_10(DamageInfoStruct damageInfo, Player victim)
	{
		IPlayerOwner player = damageInfo.Player;
		if (player.IsAI)
		{
			if (base.method_1(damageInfo.Player.AIData.BotOwner))
			{
				return;
			}
		}
		else
		{
			int id = damageInfo.Player.iPlayer.Id;
			string groupId = damageInfo.Player.iPlayer.GroupId;
			foreach (BotLighthouseKeeperFriendlyExUsecs botLighthouseKeeperFriendlyExUsecs in this.BotLighthouseKeeperServices_0.FriendlyExUsecs)
			{
				if (!(botLighthouseKeeperFriendlyExUsecs.Player_0 == null) && botLighthouseKeeperFriendlyExUsecs.Player_0.Id != victim.Id)
				{
					if (id == botLighthouseKeeperFriendlyExUsecs.Player_0.Id)
					{
						return;
					}
					if (botLighthouseKeeperFriendlyExUsecs.PlayerGroupId != null && groupId != null && botLighthouseKeeperFriendlyExUsecs.PlayerGroupId == groupId)
					{
						return;
					}
					foreach (Player player2 in botLighthouseKeeperFriendlyExUsecs.List_0)
					{
						if (player2 != null && id == player2.Id)
						{
							return;
						}
					}
				}
			}
		}
		this.method_12(player.iPlayer, false, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x002B57A4 File Offset: 0x002B39A4
	public void method_11(DamageInfoStruct damageInfo, Player victim)
	{
		if (this.IgnoreTargetCauseExUsecFriendly(damageInfo.Player.iPlayer.Id, victim.Id))
		{
			return;
		}
		if (victim.AIData == null || !victim.AIData.IsAI)
		{
			this.method_12(victim, true, EBotEnemyCause.lighthouseKeeperServicesTarget);
			return;
		}
		if (victim.Profile.Info.Settings.Role.IsExUsec())
		{
			this.method_12(damageInfo.Player.iPlayer, false, EBotEnemyCause.lighthouseKeeperServices);
			base.method_2(damageInfo.Player.iPlayer, EBotEnemyCause.lighthouseKeeperServices);
			return;
		}
		this.method_12(victim, true, EBotEnemyCause.lighthouseKeeperServicesTarget);
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x002B5844 File Offset: 0x002B3A44
	public override bool OutOfRange(Vector3 position)
	{
		foreach (IPlayer player in this.IplayersCollection_0)
		{
			if (base.method_1(player))
			{
				float visibleDist = player.AIData.BotOwner.LookSensor.VisibleDist;
				if (player.Position.SqrDistance(position) < visibleDist * visibleDist)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x002B58C4 File Offset: 0x002B3AC4
	public void method_12(IPlayer target, bool marked, EBotEnemyCause cause = EBotEnemyCause.lighthouseKeeperServicesTarget)
	{
		foreach (IPlayer player in this.IplayersCollection_0)
		{
			if (base.method_1(player))
			{
				player.AIData.BotOwner.BotsGroup.AddEnemy(target, cause);
			}
		}
		if (marked)
		{
			this.BotLighthouseKeeperServices_0.MarkedPlayers.Add(target.Id);
		}
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x002B5948 File Offset: 0x002B3B48
	public bool IgnoreTargetCauseExUsecFriendly(int aggressorId, int targetId)
	{
		foreach (BotLighthouseKeeperFriendlyExUsecs botLighthouseKeeperFriendlyExUsecs in this.BotLighthouseKeeperServices_0.FriendlyExUsecs)
		{
			if (targetId == botLighthouseKeeperFriendlyExUsecs.Player_0.Id)
			{
				return true;
			}
			if (botLighthouseKeeperFriendlyExUsecs != this)
			{
				foreach (Player player in botLighthouseKeeperFriendlyExUsecs.List_0)
				{
					if (player != null && targetId == player.Id && aggressorId != botLighthouseKeeperFriendlyExUsecs.PlayerId)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x002B5A18 File Offset: 0x002B3C18
	public void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnBeingHit -= this.method_7;
		Singleton<BotEventHandler>.Instance.OnKill -= this.method_5;
		this.method_4();
		GClass641.IBotTimer ibotTimer = this.IBotTimer;
		if (ibotTimer != null)
		{
			ibotTimer.Stop(false);
		}
		this.IBotTimer = null;
		this.Player_0 = null;
		this.Disposed = true;
	}
}
