using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x020002AC RID: 684
public abstract class GClass533
{
	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x060012ED RID: 4845 RVA: 0x001826F6 File Offset: 0x001808F6
	public string PlayerProfileId
	{
		get
		{
			if (!(this.Player_0 == null))
			{
				return this.Player_0.Profile.Id;
			}
			return null;
		}
	}

	// Token: 0x1700044A RID: 1098
	// (get) Token: 0x060012EE RID: 4846 RVA: 0x00182718 File Offset: 0x00180918
	public int PlayerId
	{
		get
		{
			return this.Player_0.Id;
		}
	}

	// Token: 0x1700044B RID: 1099
	// (get) Token: 0x060012EF RID: 4847 RVA: 0x00182725 File Offset: 0x00180925
	public string PlayerGroupId
	{
		get
		{
			if (!(this.Player_0 == null))
			{
				return this.Player_0.GroupId;
			}
			return null;
		}
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00182742 File Offset: 0x00180942
	public GClass533(BotLighthouseKeeperServices services, IPlayersCollection allBots, Player player)
	{
		this.BotLighthouseKeeperServices_0 = services;
		this.IplayersCollection_0 = allBots;
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x002B4D60 File Offset: 0x002B2F60
	public bool method_0(IPlayer player)
	{
		return player.IsAI && (player.AIData.Player.Profile.Info.Settings.Role == WildSpawnType.bossZryachiy || player.AIData.Player.Profile.Info.Settings.Role == WildSpawnType.followerZryachiy);
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x00182763 File Offset: 0x00180963
	public bool method_1(IPlayer player)
	{
		return player.IsAI && player.AIData.Player.Profile.Info.Settings.Role.IsExUsec();
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x002B4DC0 File Offset: 0x002B2FC0
	public void method_2(IPlayer player, EBotEnemyCause cause)
	{
		if (this.IBotTimer == null && cause != EBotEnemyCause.lighthouseKeeperServicesTarget)
		{
			this.IBotTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(5.0), false);
			this.IBotTimer.OnTimer += this.method_3;
		}
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x00182793 File Offset: 0x00180993
	public void Reactivate()
	{
		if (this.Player_0 == null)
		{
			return;
		}
		this.IBotTimer.Stop(false);
		this.IBotTimer = null;
		this.ActivateService(this.Player_0, true);
	}

	// Token: 0x060012F5 RID: 4853
	public abstract bool OutOfRange(Vector3 position);

	// Token: 0x060012F6 RID: 4854
	public abstract void ActivateService(Player playerServiceOwner, bool reactivate);

	// Token: 0x060012F7 RID: 4855 RVA: 0x001827C4 File Offset: 0x001809C4
	[CompilerGenerated]
	public void method_3()
	{
		this.Reactivate();
	}

	// Token: 0x04000EBE RID: 3774
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04000EBF RID: 3775
	[NonSerialized]
	public List<Player> List_0 = new List<Player>();

	// Token: 0x04000EC0 RID: 3776
	[NonSerialized]
	public BotLighthouseKeeperServices BotLighthouseKeeperServices_0;

	// Token: 0x04000EC1 RID: 3777
	[NonSerialized]
	public IPlayersCollection IplayersCollection_0;

	// Token: 0x04000EC2 RID: 3778
	[NonSerialized]
	public GClass641.IBotTimer IBotTimer;
}
