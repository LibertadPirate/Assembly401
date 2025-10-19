using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;

// Token: 0x020002AE RID: 686
public class BotBTRService
{
	// Token: 0x060012FC RID: 4860 RVA: 0x00182822 File Offset: 0x00180A22
	public BotBTRService(BotsController botsController)
	{
		this.BotsController = botsController;
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x00182847 File Offset: 0x00180A47
	public void Reset()
	{
		this.FriendlyPlayersByBtrSupport.Clear();
		this.Betrayers.Clear();
		this.OnBTRSupportStop();
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x00182865 File Offset: 0x00180A65
	public void RegisterBotBTR(BotOwner owner)
	{
		this.BtrOwner = owner;
		this.BotsController.BotSpawner.OnBotCreated += this.method_0;
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x002B4E18 File Offset: 0x002B3018
	public void OnBTRSupportPurchased(List<Player> passengers)
	{
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		foreach (Player player in passengers)
		{
			this.method_5(player);
		}
		foreach (Player player2 in allAlivePlayersList)
		{
			foreach (Player player3 in passengers)
			{
				if (!string.IsNullOrEmpty(player2.GroupId) && player2.GroupId == player3.GroupId)
				{
					this.method_5(player2);
				}
			}
		}
		this.method_3();
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x0018288A File Offset: 0x00180A8A
	public void method_0(BotOwner botOwner)
	{
		this.method_1(botOwner.GetPlayer);
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x00182898 File Offset: 0x00180A98
	public void method_1(IPlayer player)
	{
		if (this.FriendlyPlayersByBtrSupport.Count > 0 && player != this.BtrOwner.GetPlayer)
		{
			this.BtrOwner.BotsGroup.AddEnemy(player, EBotEnemyCause.serviceBTR);
		}
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x001828CA File Offset: 0x00180ACA
	public void method_2(IPlayer player)
	{
		this.BtrOwner.BotsGroup.RemoveEnemy(player, EBotEnemyCause.initial);
		this.BtrOwner.BotsGroup.AddNeutral(player);
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x002B4F10 File Offset: 0x002B3110
	public void method_3()
	{
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (!this.FriendlyPlayersByBtrSupport.Contains(player))
			{
				this.method_1(player);
			}
		}
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x002B4F78 File Offset: 0x002B3178
	public void method_4()
	{
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (!this.Betrayers.Contains(player))
			{
				this.method_2(player);
			}
		}
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x001828EF File Offset: 0x00180AEF
	public void method_5(Player player)
	{
		if (this.Betrayers.Contains(player))
		{
			return;
		}
		this.FriendlyPlayersByBtrSupport.Add(player);
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x0018290C File Offset: 0x00180B0C
	public void method_6(Player player)
	{
		this.FriendlyPlayersByBtrSupport.Remove(player);
		this.Betrayers.Add(player);
		this.BtrOwner.BotsGroup.AddEnemy(player, EBotEnemyCause.attackBTR);
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x0018293B File Offset: 0x00180B3B
	public void OnBTRSupportStop()
	{
		this.FriendlyPlayersByBtrSupport.Clear();
		this.method_4();
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x002B4FE0 File Offset: 0x002B31E0
	public void OnBTRSupportInterruptedByBetrayer(IPlayer betrayer)
	{
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if ((!string.IsNullOrEmpty(player.GroupId) && player.GroupId == betrayer.GroupId) || betrayer.Id == player.Id)
			{
				this.method_6(player);
			}
		}
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x0018294E File Offset: 0x00180B4E
	public void Dispose()
	{
		this.FriendlyPlayersByBtrSupport.Clear();
		this.Betrayers.Clear();
		this.BotsController.BotSpawner.OnBotCreated -= this.method_0;
	}

	// Token: 0x04000EC5 RID: 3781
	[NonSerialized]
	public BotsController BotsController;

	// Token: 0x04000EC6 RID: 3782
	[NonSerialized]
	public List<Player> FriendlyPlayersByBtrSupport = new List<Player>();

	// Token: 0x04000EC7 RID: 3783
	[NonSerialized]
	public List<Player> Betrayers = new List<Player>();

	// Token: 0x04000EC8 RID: 3784
	[NonSerialized]
	public BotOwner BtrOwner;
}
