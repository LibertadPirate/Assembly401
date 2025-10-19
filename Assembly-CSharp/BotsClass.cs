using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;

// Token: 0x0200057D RID: 1405
public class BotsClass
{
	// Token: 0x170007C7 RID: 1991
	// (get) Token: 0x06002D90 RID: 11664 RVA: 0x00195253 File Offset: 0x00193453
	public int Count
	{
		get
		{
			return this.HashSet_0.Count;
		}
	}

	// Token: 0x14000070 RID: 112
	// (add) Token: 0x06002D91 RID: 11665 RVA: 0x0032B0C8 File Offset: 0x003292C8
	// (remove) Token: 0x06002D92 RID: 11666 RVA: 0x0032B100 File Offset: 0x00329300
	public event Action<BotOwner> OnBotAdd
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner> action = this.action_0;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner> action = this.action_0;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000071 RID: 113
	// (add) Token: 0x06002D93 RID: 11667 RVA: 0x0032B138 File Offset: 0x00329338
	// (remove) Token: 0x06002D94 RID: 11668 RVA: 0x0032B170 File Offset: 0x00329370
	public event Action<BotOwner> OnBotRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner> action = this.action_1;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner> action = this.action_1;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000072 RID: 114
	// (add) Token: 0x06002D95 RID: 11669 RVA: 0x0032B1A8 File Offset: 0x003293A8
	// (remove) Token: 0x06002D96 RID: 11670 RVA: 0x0032B1E0 File Offset: 0x003293E0
	public event Action<Player> OnPlayerRemove
	{
		[CompilerGenerated]
		add
		{
			Action<Player> action = this.action_2;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Player> action = this.action_2;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170007C8 RID: 1992
	// (get) Token: 0x06002D97 RID: 11671 RVA: 0x00195260 File Offset: 0x00193460
	public IEnumerable<BotOwner> BotOwners
	{
		get
		{
			return this.HashSet_0;
		}
	}

	// Token: 0x06002D98 RID: 11672 RVA: 0x00195268 File Offset: 0x00193468
	public BotsClass(GClass412 connections)
	{
		this.Gclass412_0 = connections;
	}

	// Token: 0x06002D99 RID: 11673 RVA: 0x0032B218 File Offset: 0x00329418
	public List<BotOwner> GetListByZone(BotZone zone)
	{
		List<BotOwner> list = new List<BotOwner>();
		foreach (BotOwner botOwner in this.HashSet_0)
		{
			if (botOwner.BotsGroup.BotZone == zone)
			{
				list.Add(botOwner);
			}
		}
		return list;
	}

	// Token: 0x06002D9A RID: 11674 RVA: 0x0032B288 File Offset: 0x00329488
	public IEnumerable<BotOwner> GetOtherSideRule(EPlayerSide side)
	{
		BotsClass.Class348 @class = new BotsClass.Class348();
		@class.side = side;
		return this.HashSet_0.Where(new Func<BotOwner, bool>(@class.method_0));
	}

	// Token: 0x06002D9B RID: 11675 RVA: 0x0032B2BC File Offset: 0x003294BC
	public IEnumerable<BotOwner> GetEnemies(BotOwner owner)
	{
		BotsClass.Class349 @class = new BotsClass.Class349();
		@class.BotsClass = this;
		@class.owner = owner;
		return this.HashSet_0.Where(new Func<BotOwner, bool>(@class.method_0));
	}

	// Token: 0x06002D9C RID: 11676 RVA: 0x0032B2F4 File Offset: 0x003294F4
	public bool method_0(BotOwner botToCheck, BotOwner owner, BotSettingsComponents fileSettings)
	{
		bool result = false;
		WildSpawnType role = botToCheck.Profile.Info.Settings.Role;
		if (owner.Settings.IsEnemyByChance(botToCheck))
		{
			result = true;
		}
		else if (owner.Settings.GetFriendlyBotTypes().Contains(role) || owner.Settings.GetWarnBotTypes().Contains(role))
		{
			return false;
		}
		if (owner.Settings.GetEnemyBotTypes().Contains(role))
		{
			result = true;
		}
		return result;
	}

	// Token: 0x06002D9D RID: 11677 RVA: 0x0032B36C File Offset: 0x0032956C
	public void AddFromList()
	{
		if (this.List_0.Count > 0)
		{
			foreach (BotOwner botOwner in this.List_0)
			{
				this.HashSet_0.Add(botOwner);
				this.Gclass412_0.AddPerson(botOwner);
				Action<BotOwner> action = this.action_0;
				if (action != null)
				{
					action(botOwner);
				}
			}
			this.List_0.Clear();
		}
	}

	// Token: 0x06002D9E RID: 11678 RVA: 0x00195298 File Offset: 0x00193498
	public void Add(BotOwner bot)
	{
		this.List_0.Add(bot);
	}

	// Token: 0x06002D9F RID: 11679 RVA: 0x001952A6 File Offset: 0x001934A6
	public bool Remove(BotOwner bot)
	{
		this.Gclass412_0.Remove(bot);
		bot.BotsGroup.RemoveAlly(bot);
		bool flag = this.HashSet_0.Remove(bot);
		if (flag)
		{
			Action<BotOwner> action = this.action_1;
			if (action == null)
			{
				return flag;
			}
			action(bot);
		}
		return flag;
	}

	// Token: 0x06002DA0 RID: 11680 RVA: 0x001952E0 File Offset: 0x001934E0
	public void RemovePlayer(Player player)
	{
		this.Gclass412_0.Remove(player);
		Action<Player> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(player);
	}

	// Token: 0x06002DA1 RID: 11681 RVA: 0x001952FF File Offset: 0x001934FF
	public void Clear()
	{
		this.HashSet_0.Clear();
	}

	// Token: 0x06002DA2 RID: 11682 RVA: 0x0032B400 File Offset: 0x00329600
	public void CheckActivation()
	{
		foreach (BotOwner botOwner in this.HashSet_0)
		{
			botOwner.PostActivate();
		}
	}

	// Token: 0x06002DA3 RID: 11683 RVA: 0x0019530C File Offset: 0x0019350C
	public BotOwner FirstOrDefault()
	{
		return this.HashSet_0.FirstOrDefault<BotOwner>();
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x00195319 File Offset: 0x00193519
	public GClass412 GetConnector()
	{
		return this.Gclass412_0;
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00195321 File Offset: 0x00193521
	public void AddPlayer(Player player)
	{
		if (player.Profile.Info.Side == EPlayerSide.Savage)
		{
			this.Gclass412_0.AddPerson(player);
		}
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x0032B454 File Offset: 0x00329654
	public void UpdateByUnity()
	{
		foreach (BotOwner botOwner in this.HashSet_0)
		{
			try
			{
				botOwner.UpdateManual();
			}
			catch (Exception)
			{
				if (!this.HashSet_1.Contains(botOwner.Id))
				{
					this.HashSet_1.Add(botOwner.Id);
				}
			}
		}
		this.AddFromList();
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x0032B4E4 File Offset: 0x003296E4
	public void Stop()
	{
		foreach (BotOwner botOwner in this.BotOwners)
		{
			botOwner.Dispose();
		}
		this.Clear();
	}

	// Token: 0x04002466 RID: 9318
	[NonSerialized]
	public HashSet<BotOwner> HashSet_0 = new HashSet<BotOwner>();

	// Token: 0x04002467 RID: 9319
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04002468 RID: 9320
	[NonSerialized]
	public HashSet<int> HashSet_1 = new HashSet<int>();

	// Token: 0x04002469 RID: 9321
	[CompilerGenerated]
	private Action<BotOwner> action_0;

	// Token: 0x0400246A RID: 9322
	[CompilerGenerated]
	private Action<BotOwner> action_1;

	// Token: 0x0400246B RID: 9323
	[CompilerGenerated]
	private Action<Player> action_2;

	// Token: 0x0400246C RID: 9324
	[NonSerialized]
	public List<BotOwner> List_0 = new List<BotOwner>();

	// Token: 0x02002360 RID: 9056
	[CompilerGenerated]
	public class Class348
	{
		// Token: 0x06011099 RID: 69785 RVA: 0x002315C6 File Offset: 0x0022F7C6
		public bool method_0(BotOwner x)
		{
			return x.Side != this.side;
		}

		// Token: 0x0400D412 RID: 54290
		public EPlayerSide side;
	}

	// Token: 0x02002361 RID: 9057
	[CompilerGenerated]
	public class Class349
	{
		// Token: 0x0601109B RID: 69787 RVA: 0x002315E1 File Offset: 0x0022F7E1
		public bool method_0(BotOwner x)
		{
			return this.BotsClass.method_0(x, this.owner, this.owner.Settings.FileSettings);
		}

		// Token: 0x0400D413 RID: 54291
		public BotsClass BotsClass;

		// Token: 0x0400D414 RID: 54292
		public BotOwner owner;
	}
}
