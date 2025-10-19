using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020002B2 RID: 690
public class BotLighthouseKeeperServices
{
	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x06001334 RID: 4916 RVA: 0x00182A8F File Offset: 0x00180C8F
	public List<BotLighthouseKeeperFriendlyExUsecs> FriendlyExUsecs
	{
		get
		{
			return this.FriendlyExUsecs_1;
		}
	}

	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x06001335 RID: 4917 RVA: 0x00182A97 File Offset: 0x00180C97
	public List<BotLighthouseKeeperFriendlyZryachiy> FriendlyZryachiy
	{
		get
		{
			return this.FriendlyZryachiy_1;
		}
	}

	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x06001336 RID: 4918 RVA: 0x00182A9F File Offset: 0x00180C9F
	public List<int> MarkedPlayers
	{
		get
		{
			return this.MarkedPlayers_1;
		}
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x00182AA7 File Offset: 0x00180CA7
	public BotLighthouseKeeperServices(BotsController botsController)
	{
		this.BotsController = botsController;
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x002B65DC File Offset: 0x002B47DC
	public bool IsPlayerExUsecFriendly(IPlayer player)
	{
		foreach (BotLighthouseKeeperFriendlyExUsecs botLighthouseKeeperFriendlyExUsecs in this.FriendlyExUsecs_1)
		{
			if (!string.IsNullOrEmpty(botLighthouseKeeperFriendlyExUsecs.PlayerGroupId) && botLighthouseKeeperFriendlyExUsecs.PlayerGroupId == player.GroupId)
			{
				return true;
			}
			if (botLighthouseKeeperFriendlyExUsecs.PlayerId == player.Id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x002B6664 File Offset: 0x002B4864
	public bool IsPlayerZryachiyFriendly(IPlayer player)
	{
		foreach (BotLighthouseKeeperFriendlyZryachiy botLighthouseKeeperFriendlyZryachiy in this.FriendlyZryachiy_1)
		{
			if (!string.IsNullOrEmpty(botLighthouseKeeperFriendlyZryachiy.PlayerGroupId) && botLighthouseKeeperFriendlyZryachiy.PlayerGroupId == player.GroupId)
			{
				return true;
			}
			if (botLighthouseKeeperFriendlyZryachiy.PlayerId == player.Id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x002B66EC File Offset: 0x002B48EC
	public bool ShallWarn(BotOwner owner, Player playerToWarn)
	{
		return (this.IsExUsecsServiceActive(playerToWarn) && owner.Profile.Info.Settings.Role.IsExUsec()) || (this.IsPlayerZryachiyFriendly(playerToWarn) && (owner.Profile.Info.Settings.Role == WildSpawnType.bossZryachiy || owner.AIData.Player.Profile.Info.Settings.Role == WildSpawnType.followerZryachiy));
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x002B6768 File Offset: 0x002B4968
	public void OnFriendlyExUsecPurchased(Player player)
	{
		BotLighthouseKeeperFriendlyExUsecs item = new BotLighthouseKeeperFriendlyExUsecs(this, this.BotsController.Players, player);
		this.FriendlyExUsecs_1.Add(item);
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x002B6794 File Offset: 0x002B4994
	public void OnFriendlyZryachiyPurchased(Player player)
	{
		BotLighthouseKeeperFriendlyZryachiy item = new BotLighthouseKeeperFriendlyZryachiy(this, this.BotsController.Players, player);
		this.FriendlyZryachiy_1.Add(item);
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x002B67C0 File Offset: 0x002B49C0
	public void CancelAllLighthouseKeeperServicesForPlayersTeam(IPlayer player)
	{
		foreach (Player player2 in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (player2 != null && !string.IsNullOrEmpty(player2.GroupId) && player2.GroupId == player.GroupId)
			{
				this.method_1(player2);
			}
		}
		if (player.GroupId == null)
		{
			this.method_1(player);
		}
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x002B6850 File Offset: 0x002B4A50
	public void method_0(string playerProfileId)
	{
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		for (int i = 0; i < allAlivePlayersList.Count; i++)
		{
			Player player = allAlivePlayersList[i];
			if (player != null && player.Profile.Id == playerProfileId)
			{
				this.CancelAllLighthouseKeeperServicesForPlayersTeam(player);
				return;
			}
		}
	}

	// Token: 0x0600133F RID: 4927 RVA: 0x002B68A8 File Offset: 0x002B4AA8
	public bool IsExUsecsServiceActive(IPlayer player)
	{
		using (List<BotLighthouseKeeperFriendlyExUsecs>.Enumerator enumerator = this.FriendlyExUsecs_1.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.PlayerProfileId == player.Profile.Id)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x002B6914 File Offset: 0x002B4B14
	public void method_1(IPlayer player)
	{
		for (int i = 0; i < this.FriendlyExUsecs_1.Count; i++)
		{
			BotLighthouseKeeperFriendlyExUsecs botLighthouseKeeperFriendlyExUsecs = this.FriendlyExUsecs_1[i];
			if (botLighthouseKeeperFriendlyExUsecs != null && (botLighthouseKeeperFriendlyExUsecs.Disposed || (!string.IsNullOrEmpty(player.GroupId) && botLighthouseKeeperFriendlyExUsecs.PlayerGroupId == player.GroupId) || botLighthouseKeeperFriendlyExUsecs.PlayerProfileId == player.Profile.Id))
			{
				botLighthouseKeeperFriendlyExUsecs.Dispose();
				this.FriendlyExUsecs_1.RemoveAt(i);
				i--;
			}
		}
		for (int j = 0; j < this.FriendlyZryachiy_1.Count; j++)
		{
			BotLighthouseKeeperFriendlyZryachiy botLighthouseKeeperFriendlyZryachiy = this.FriendlyZryachiy_1[j];
			if (botLighthouseKeeperFriendlyZryachiy != null && (botLighthouseKeeperFriendlyZryachiy.Disposed || (!string.IsNullOrEmpty(player.GroupId) && botLighthouseKeeperFriendlyZryachiy.PlayerGroupId == player.GroupId) || botLighthouseKeeperFriendlyZryachiy.PlayerProfileId == player.Profile.Id))
			{
				botLighthouseKeeperFriendlyZryachiy.Dispose();
				this.FriendlyZryachiy_1.RemoveAt(j);
				j--;
			}
		}
		Profile.TraderInfo traderInfo;
		if (player.Profile.TradersInfo.TryGetValue("638f541a29ffd1183d187f57", out traderInfo))
		{
			RadioTransmitterRecodableComponent recodableComponent = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId).RecodableItemsHandler.GetRecodableComponent<RadioTransmitterRecodableComponent>();
			bool flag = ((recodableComponent != null) ? recodableComponent.Handler : null) != null;
			if (traderInfo.Standing > 0.009999999776482582)
			{
				traderInfo.SetStanding(0.009999999776482582);
				if (flag && recodableComponent.Status == RadioTransmitterStatus.Green)
				{
					recodableComponent.SetStatus(RadioTransmitterStatus.Yellow);
				}
			}
			else
			{
				traderInfo.SetStanding(0.0);
				if (flag)
				{
					recodableComponent.SetEncoded(false);
					recodableComponent.SetStatus(RadioTransmitterStatus.Red);
				}
			}
			if (flag)
			{
				recodableComponent.Handler.OnGetRadioTransmitterStatusFromClient();
			}
		}
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x002B6ADC File Offset: 0x002B4CDC
	public void Dispose()
	{
		foreach (BotLighthouseKeeperFriendlyZryachiy botLighthouseKeeperFriendlyZryachiy in this.FriendlyZryachiy_1)
		{
			if (botLighthouseKeeperFriendlyZryachiy != null)
			{
				botLighthouseKeeperFriendlyZryachiy.Dispose();
			}
		}
		foreach (BotLighthouseKeeperFriendlyExUsecs botLighthouseKeeperFriendlyExUsecs in this.FriendlyExUsecs_1)
		{
			if (botLighthouseKeeperFriendlyExUsecs != null)
			{
				botLighthouseKeeperFriendlyExUsecs.Dispose();
			}
		}
		List<BotLighthouseKeeperFriendlyZryachiy> friendlyZryachiy_ = this.FriendlyZryachiy_1;
		if (friendlyZryachiy_ != null)
		{
			friendlyZryachiy_.Clear();
		}
		List<BotLighthouseKeeperFriendlyExUsecs> friendlyExUsecs_ = this.FriendlyExUsecs_1;
		if (friendlyExUsecs_ == null)
		{
			return;
		}
		friendlyExUsecs_.Clear();
	}

	// Token: 0x04000ECF RID: 3791
	[NonSerialized]
	public const float CHECK_FRIENDLY_PERIOD = 5f;

	// Token: 0x04000ED0 RID: 3792
	[NonSerialized]
	public float NextCheckTime;

	// Token: 0x04000ED1 RID: 3793
	[NonSerialized]
	public BotsController BotsController;

	// Token: 0x04000ED2 RID: 3794
	[NonSerialized]
	public List<BotLighthouseKeeperFriendlyExUsecs> FriendlyExUsecs_1 = new List<BotLighthouseKeeperFriendlyExUsecs>();

	// Token: 0x04000ED3 RID: 3795
	[NonSerialized]
	public List<BotLighthouseKeeperFriendlyZryachiy> FriendlyZryachiy_1 = new List<BotLighthouseKeeperFriendlyZryachiy>();

	// Token: 0x04000ED4 RID: 3796
	[NonSerialized]
	public List<int> MarkedPlayers_1 = new List<int>();
}
