using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;

// Token: 0x0200021B RID: 539
public class GClass412
{
	// Token: 0x06000CE3 RID: 3299 RVA: 0x0017E2B4 File Offset: 0x0017C4B4
	public GClass412()
	{
		this.Dictionary_1 = new Dictionary<IPlayer, Dictionary<IPlayer, GClass413>>();
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0029B7EC File Offset: 0x002999EC
	public void Activate()
	{
		this.Bool_1 = true;
		this.IBotTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(2.0), true);
		this.IBotTimer.OnTimer += this.method_0;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0017E2DD File Offset: 0x0017C4DD
	public void Stop()
	{
		this.Bool_1 = false;
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x0029B83C File Offset: 0x00299A3C
	public void ManualUpdate()
	{
		foreach (GClass413 gclass in this.List_0)
		{
			gclass.ManualUpdate();
		}
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0029B890 File Offset: 0x00299A90
	public void AddPerson(IPlayer gamePerson)
	{
		GClass412.Class154 @class = new GClass412.Class154();
		@class.gclass412_0 = this;
		Dictionary<IPlayer, GClass413> dictionary = new Dictionary<IPlayer, GClass413>();
		if (gamePerson.IsAI)
		{
			@class.bot = gamePerson.AIData.BotOwner;
			if (@class.bot.Boss.IamBoss)
			{
				@class.bot.Boss.OnFollowerStatusChange += @class.method_0;
			}
			else
			{
				@class.bot.Boss.OnBecomeBoss += @class.method_1;
			}
		}
		foreach (KeyValuePair<IPlayer, Dictionary<IPlayer, GClass413>> keyValuePair in this.Dictionary_1)
		{
			GClass413 gclass = new GClass413(gamePerson, keyValuePair.Key);
			this.List_0.Add(gclass);
			dictionary.Add(keyValuePair.Key, gclass);
			keyValuePair.Value.Add(gamePerson, gclass);
		}
		this.Dictionary_1.Add(gamePerson, dictionary);
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x0017E2E6 File Offset: 0x0017C4E6
	public void Remove(IPlayer gamePerson)
	{
		this.Bool_0 = true;
		this.HashSet_0.Add(gamePerson);
		this.method_4();
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x0029B99C File Offset: 0x00299B9C
	[CanBeNull]
	public GClass413 GetClosest(IPlayer gamePerson)
	{
		Dictionary<IPlayer, GClass413> dictionary;
		if (this.Dictionary_1.TryGetValue(gamePerson, out dictionary))
		{
			GClass413 result = null;
			float num = float.MaxValue;
			foreach (KeyValuePair<IPlayer, GClass413> keyValuePair in dictionary)
			{
				if (keyValuePair.Value.CanInteract && keyValuePair.Value.Dist < num)
				{
					num = keyValuePair.Value.Dist;
					result = keyValuePair.Value;
				}
			}
			return result;
		}
		return null;
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0029BA34 File Offset: 0x00299C34
	public List<GClass413> GetClosest(IPlayer gamePerson, float dist)
	{
		Dictionary<IPlayer, GClass413> dictionary;
		if (this.Dictionary_1.TryGetValue(gamePerson, out dictionary))
		{
			List<GClass413> list = new List<GClass413>();
			foreach (KeyValuePair<IPlayer, GClass413> keyValuePair in dictionary)
			{
				if (keyValuePair.Value.Dist < dist)
				{
					list.Add(keyValuePair.Value);
				}
			}
			return list;
		}
		return null;
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0017E302 File Offset: 0x0017C502
	public void method_0()
	{
		if (!this.Bool_1)
		{
			return;
		}
		this.method_4();
		this.ManualUpdate();
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0029BAB4 File Offset: 0x00299CB4
	public void method_1(BotOwner boss)
	{
		foreach (GClass413 gclass in this.List_0)
		{
			if (gclass.Person1 == boss)
			{
				this.method_2(gclass, boss);
			}
			else if (gclass.Person2 == boss)
			{
				this.method_2(gclass, boss);
			}
		}
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x0029BB28 File Offset: 0x00299D28
	public void method_2(GClass413 botsPairData, BotOwner boss)
	{
		if (botsPairData.Person1 == boss)
		{
			foreach (BotOwner botOwner in boss.Boss.Followers)
			{
				if (botsPairData.Person2 == botOwner)
				{
					botsPairData.StopPosibleInteractions();
				}
			}
		}
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x0029BB94 File Offset: 0x00299D94
	public void method_3(BotOwner follower, BotOwner boss, FollowerStatusChange status)
	{
		if (status == FollowerStatusChange.Add)
		{
			foreach (GClass413 gclass in this.List_0)
			{
				if (gclass.Person1 == follower && gclass.Person2 == boss)
				{
					gclass.StopPosibleInteractions();
				}
				else if (gclass.Person2 == follower && gclass.Person1 == boss)
				{
					gclass.StopPosibleInteractions();
				}
			}
		}
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x0029BC18 File Offset: 0x00299E18
	public void method_4()
	{
		if (!this.Bool_0)
		{
			return;
		}
		foreach (IPlayer key in this.HashSet_0)
		{
			foreach (KeyValuePair<IPlayer, Dictionary<IPlayer, GClass413>> keyValuePair in this.Dictionary_1)
			{
				keyValuePair.Value.Remove(key);
			}
			if (this.Dictionary_1.ContainsKey(key))
			{
				foreach (KeyValuePair<IPlayer, GClass413> keyValuePair2 in this.Dictionary_1[key])
				{
					this.List_0.Remove(keyValuePair2.Value);
				}
				this.Dictionary_1.Remove(key);
			}
		}
		this.Bool_0 = false;
		this.HashSet_0.Clear();
	}

	// Token: 0x04000B47 RID: 2887
	[NonSerialized]
	public const float Float_0 = 2f;

	// Token: 0x04000B48 RID: 2888
	[NonSerialized]
	public Dictionary<BotOwner, List<BotOwner>> Dictionary_0;

	// Token: 0x04000B49 RID: 2889
	[NonSerialized]
	public GClass641.IBotTimer IBotTimer;

	// Token: 0x04000B4A RID: 2890
	[NonSerialized]
	public Dictionary<IPlayer, Dictionary<IPlayer, GClass413>> Dictionary_1;

	// Token: 0x04000B4B RID: 2891
	[NonSerialized]
	public List<GClass413> List_0 = new List<GClass413>();

	// Token: 0x04000B4C RID: 2892
	[NonSerialized]
	public HashSet<IPlayer> HashSet_0 = new HashSet<IPlayer>();

	// Token: 0x04000B4D RID: 2893
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000B4E RID: 2894
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0200224B RID: 8779
	[CompilerGenerated]
	public class Class154
	{
		// Token: 0x06010DF5 RID: 69109 RVA: 0x0022F764 File Offset: 0x0022D964
		public void method_0(BotOwner follower, FollowerStatusChange status)
		{
			this.gclass412_0.method_3(follower, this.bot, status);
		}

		// Token: 0x06010DF6 RID: 69110 RVA: 0x00644BD8 File Offset: 0x00642DD8
		public void method_1(BotOwner owner)
		{
			this.gclass412_0.method_1(this.bot);
			BotBoss boss = this.bot.Boss;
			Action<BotOwner, FollowerStatusChange> value;
			if ((value = this.action_0) == null)
			{
				value = (this.action_0 = new Action<BotOwner, FollowerStatusChange>(this.method_2));
			}
			boss.OnFollowerStatusChange += value;
		}

		// Token: 0x06010DF7 RID: 69111 RVA: 0x0022F779 File Offset: 0x0022D979
		public void method_2(BotOwner follower, FollowerStatusChange b)
		{
			this.gclass412_0.method_3(follower, this.bot, b);
		}

		// Token: 0x0400D058 RID: 53336
		public GClass412 gclass412_0;

		// Token: 0x0400D059 RID: 53337
		public BotOwner bot;

		// Token: 0x0400D05A RID: 53338
		public Action<BotOwner, FollowerStatusChange> action_0;
	}
}
