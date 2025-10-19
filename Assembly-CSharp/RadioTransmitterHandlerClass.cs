using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001025 RID: 4133
public class RadioTransmitterHandlerClass : GClass1909
{
	// Token: 0x140001B3 RID: 435
	// (add) Token: 0x06007FED RID: 32749 RVA: 0x004766AC File Offset: 0x004748AC
	// (remove) Token: 0x06007FEE RID: 32750 RVA: 0x004766E4 File Offset: 0x004748E4
	public event Action<Player> OnStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Player> action = this.action_0;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Player> action = this.action_0;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001B4 RID: 436
	// (add) Token: 0x06007FEF RID: 32751 RVA: 0x0047671C File Offset: 0x0047491C
	// (remove) Token: 0x06007FF0 RID: 32752 RVA: 0x00476754 File Offset: 0x00474954
	public event Action OnAllTeammatesChangeRadioTransmitterStatus
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001308 RID: 4872
	// (get) Token: 0x06007FF1 RID: 32753 RVA: 0x001CD339 File Offset: 0x001CB539
	public RadioTransmitterStatus Status
	{
		get
		{
			return this.RadioTransmitterRecodableComponent_0.Status;
		}
	}

	// Token: 0x17001309 RID: 4873
	// (get) Token: 0x06007FF2 RID: 32754 RVA: 0x001CD346 File Offset: 0x001CB546
	public RadioTransmitterRecodableComponent RecodableComponent
	{
		get
		{
			return this.RadioTransmitterRecodableComponent_0;
		}
	}

	// Token: 0x06007FF3 RID: 32755 RVA: 0x001CD34E File Offset: 0x001CB54E
	public RadioTransmitterHandlerClass(RadioTransmitterRecodableComponent radioTransmitterRecodableComponent, Player player)
	{
		this.method_0(radioTransmitterRecodableComponent, player);
	}

	// Token: 0x06007FF4 RID: 32756 RVA: 0x001CD38A File Offset: 0x001CB58A
	public void method_0(RadioTransmitterRecodableComponent radioTransmitterRecodableComponent, Player player)
	{
		AbstractGame instance = Singleton<AbstractGame>.Instance;
		this.Bool_1 = (instance != null && instance.GameType == EGameType.Offline);
		this.method_3(player);
		this.method_4(radioTransmitterRecodableComponent);
		this.method_6();
		this.method_5();
		this.method_12();
	}

	// Token: 0x06007FF5 RID: 32757 RVA: 0x001CD3C6 File Offset: 0x001CB5C6
	public void ReInitInOfflineGame(RadioTransmitterRecodableComponent radioTransmitterRecodableComponent, LocalPlayer player)
	{
		this.method_0(radioTransmitterRecodableComponent, player);
	}

	// Token: 0x06007FF6 RID: 32758 RVA: 0x0047678C File Offset: 0x0047498C
	public ~RadioTransmitterHandlerClass()
	{
		this.method_9();
	}

	// Token: 0x06007FF7 RID: 32759 RVA: 0x001CD3D0 File Offset: 0x001CB5D0
	public void OnPlayerAddRecodableHandler(Player player)
	{
		this.method_3(player);
		if (this.Bool_1)
		{
			this.method_10();
			this.method_12();
		}
	}

	// Token: 0x06007FF8 RID: 32760 RVA: 0x001CD3ED File Offset: 0x001CB5ED
	public void OnPlayerRemoveRecodableHandler()
	{
		this.Player_0 = null;
		if (this.Bool_1)
		{
			this.List_1.Clear();
		}
	}

	// Token: 0x06007FF9 RID: 32761 RVA: 0x001CD409 File Offset: 0x001CB609
	public void method_1()
	{
	}

	// Token: 0x06007FFA RID: 32762 RVA: 0x001CD40B File Offset: 0x001CB60B
	public void method_2()
	{
	}

	// Token: 0x06007FFB RID: 32763 RVA: 0x001CD40D File Offset: 0x001CB60D
	public void method_3(Player player)
	{
		this.Player_0 = player;
	}

	// Token: 0x06007FFC RID: 32764 RVA: 0x001CD416 File Offset: 0x001CB616
	public void method_4(RadioTransmitterRecodableComponent recodableComponent)
	{
		this.RadioTransmitterRecodableComponent_0 = recodableComponent;
	}

	// Token: 0x06007FFD RID: 32765 RVA: 0x004767B8 File Offset: 0x004749B8
	public void method_5()
	{
		bool isEncoded = this.RadioTransmitterRecodableComponent_0.IsEncoded;
		if (this.Bool_1)
		{
			if (isEncoded)
			{
				this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Green);
				return;
			}
			this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Red);
			return;
		}
		else
		{
			if (isEncoded)
			{
				this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Yellow);
				return;
			}
			this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Red);
			return;
		}
	}

	// Token: 0x06007FFE RID: 32766 RVA: 0x001CD41F File Offset: 0x001CB61F
	public void SetEncoded(bool isEncoded)
	{
		if (this.Bool_1)
		{
			this.RadioTransmitterRecodableComponent_0.SetEncoded(isEncoded);
			this.method_13();
		}
	}

	// Token: 0x06007FFF RID: 32767 RVA: 0x001CD43B File Offset: 0x001CB63B
	public void method_6()
	{
		if (Singleton<GameWorld>.Instance.LocationId == "Lighthouse")
		{
			this.Bool_2 = true;
			return;
		}
		this.Bool_2 = false;
	}

	// Token: 0x06008000 RID: 32768 RVA: 0x001CD462 File Offset: 0x001CB662
	public void method_7()
	{
	}

	// Token: 0x06008001 RID: 32769 RVA: 0x001CD464 File Offset: 0x001CB664
	public void method_8()
	{
	}

	// Token: 0x06008002 RID: 32770 RVA: 0x001CD466 File Offset: 0x001CB666
	public void method_9()
	{
	}

	// Token: 0x06008003 RID: 32771 RVA: 0x00476814 File Offset: 0x00474A14
	public void method_10()
	{
		if (!this.Bool_1)
		{
			return;
		}
		foreach (Player player in Singleton<GameWorld>.Instance.allAlivePlayersByID.Values)
		{
			if (player.IsAI)
			{
				WildSpawnType role = player.AIData.BotOwner.Profile.Info.Settings.Role;
				foreach (WildSpawnType wildSpawnType in this.WildSpawnType_0)
				{
					if (role == wildSpawnType)
					{
						this.List_1.Add(player.AIData.BotOwner);
						break;
					}
				}
			}
		}
	}

	// Token: 0x06008004 RID: 32772 RVA: 0x004768DC File Offset: 0x00474ADC
	public void method_11()
	{
		string groupId = this.Player_0.Profile.Info.GroupId;
		this.List_0.Clear();
		if (string.IsNullOrEmpty(groupId))
		{
			return;
		}
		foreach (Player player in Singleton<GameWorld>.Instance.AllPlayersEverExisted)
		{
			if (!player.IsAI && !(this.Player_0 == player) && player != null)
			{
				Player item = player;
				if (player.GroupId == groupId)
				{
					this.List_0.Add(item);
				}
			}
		}
	}

	// Token: 0x06008005 RID: 32773 RVA: 0x001CD468 File Offset: 0x001CB668
	public void method_12()
	{
		this.method_13();
		this.method_17();
	}

	// Token: 0x06008006 RID: 32774 RVA: 0x001CD476 File Offset: 0x001CB676
	public void method_13()
	{
		if (this.Bool_1)
		{
			this.method_15();
		}
	}

	// Token: 0x06008007 RID: 32775 RVA: 0x00476988 File Offset: 0x00474B88
	public bool method_14()
	{
		foreach (IPlayer player in this.List_0)
		{
			if (player.HealthController.IsAlive)
			{
				RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = player.FindRadioTransmitter();
				if (radioTransmitterRecodableComponent == null)
				{
					return false;
				}
				if (!radioTransmitterRecodableComponent.IsEncoded)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06008008 RID: 32776 RVA: 0x00476A00 File Offset: 0x00474C00
	public void method_15()
	{
		if (this.Bool_1)
		{
			if (this.Player_0 == null)
			{
				this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.NotInitialized);
				return;
			}
			bool isEncoded = this.RadioTransmitterRecodableComponent_0.IsEncoded;
			bool flag = this.method_14();
			RadioTransmitterStatus status = this.RadioTransmitterRecodableComponent_0.Status;
			if (isEncoded)
			{
				if (this.Bool_2 && flag && status == RadioTransmitterStatus.Green)
				{
					this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Green);
				}
				else
				{
					this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Yellow);
				}
			}
			else
			{
				this.RadioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Red);
			}
			if (status != this.RadioTransmitterRecodableComponent_0.Status)
			{
				Action<Player> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.Player_0);
			}
		}
	}

	// Token: 0x06008009 RID: 32777 RVA: 0x001CD486 File Offset: 0x001CB686
	public void method_16()
	{
	}

	// Token: 0x0600800A RID: 32778 RVA: 0x001CD488 File Offset: 0x001CB688
	public void OnGetRadioTransmitterStatusFromClient()
	{
		this.method_17();
	}

	// Token: 0x0600800B RID: 32779 RVA: 0x001CD490 File Offset: 0x001CB690
	public void method_17()
	{
	}

	// Token: 0x0600800C RID: 32780 RVA: 0x001CD492 File Offset: 0x001CB692
	public void method_18()
	{
	}

	// Token: 0x0600800D RID: 32781 RVA: 0x001CD494 File Offset: 0x001CB694
	public void method_19()
	{
	}

	// Token: 0x04006C31 RID: 27697
	[NonSerialized]
	public const string String_0 = "Lighthouse";

	// Token: 0x04006C32 RID: 27698
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04006C33 RID: 27699
	[NonSerialized]
	public RadioTransmitterRecodableComponent RadioTransmitterRecodableComponent_0;

	// Token: 0x04006C34 RID: 27700
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04006C35 RID: 27701
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04006C36 RID: 27702
	[NonSerialized]
	public List<IPlayer> List_0 = new List<IPlayer>();

	// Token: 0x04006C37 RID: 27703
	[NonSerialized]
	public List<BotOwner> List_1 = new List<BotOwner>();

	// Token: 0x04006C38 RID: 27704
	[NonSerialized]
	public WildSpawnType[] WildSpawnType_0 = new WildSpawnType[]
	{
		WildSpawnType.bossZryachiy,
		WildSpawnType.followerZryachiy
	};

	// Token: 0x04006C39 RID: 27705
	[CompilerGenerated]
	private Action<Player> action_0;

	// Token: 0x04006C3A RID: 27706
	[CompilerGenerated]
	private Action action_1;
}
