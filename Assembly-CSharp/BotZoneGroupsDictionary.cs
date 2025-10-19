using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;

// Token: 0x0200045E RID: 1118
public class BotZoneGroupsDictionary : Dictionary<BotZone, GClass575>
{
	// Token: 0x1400004B RID: 75
	// (add) Token: 0x06002446 RID: 9286 RVA: 0x00308BCC File Offset: 0x00306DCC
	// (remove) Token: 0x06002447 RID: 9287 RVA: 0x00308C04 File Offset: 0x00306E04
	public event Action<BotsGroup> OnAddGroup
	{
		[CompilerGenerated]
		add
		{
			Action<BotsGroup> action = this.action_0;
			Action<BotsGroup> action2;
			do
			{
				action2 = action;
				Action<BotsGroup> value2 = (Action<BotsGroup>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotsGroup>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotsGroup> action = this.action_0;
			Action<BotsGroup> action2;
			do
			{
				action2 = action;
				Action<BotsGroup> value2 = (Action<BotsGroup>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotsGroup>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x00308C3C File Offset: 0x00306E3C
	public bool TryGetValue(BotZone zone, EPlayerSide side, WildSpawnType spawnType, out BotsGroup group, bool isBossOrFollower)
	{
		GClass575 gclass;
		if (base.TryGetValue(zone, out gclass))
		{
			if (gclass.GetGroups(true).Sum(new Func<BotsGroup, int>(BotZoneGroupsDictionary.Class271.class271_0.method_0)) >= zone.MaxPersons)
			{
				int maxPersons = zone.MaxPersons;
			}
			BotsGroup botsGroup = gclass.Group(isBossOrFollower, spawnType);
			if (botsGroup != null && !botsGroup.Locked)
			{
				group = botsGroup;
				return true;
			}
		}
		group = null;
		return false;
	}

	// Token: 0x06002449 RID: 9289 RVA: 0x00308CB0 File Offset: 0x00306EB0
	public void Add(BotZone zone, EPlayerSide side, BotsGroup gr, bool isBossOrFollower)
	{
		GClass575 gclass;
		if (!base.TryGetValue(zone, out gclass))
		{
			gclass = new GClass575();
			gclass.Set(side, gr, isBossOrFollower);
			base.Add(zone, gclass);
		}
		else
		{
			gclass.Set(side, gr, isBossOrFollower);
		}
		Action<BotsGroup> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(gr);
	}

	// Token: 0x0600244A RID: 9290 RVA: 0x00308D00 File Offset: 0x00306F00
	public void AddNoKey(BotsGroup gr, BotZone zone)
	{
		GClass575 gclass;
		if (!base.TryGetValue(zone, out gclass))
		{
			gclass = new GClass575();
			gclass.AddNoKey(gr);
			base.Add(zone, gclass);
		}
		else
		{
			gclass.AddNoKey(gr);
		}
		Action<BotsGroup> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(gr);
	}

	// Token: 0x0400199C RID: 6556
	[CompilerGenerated]
	private Action<BotsGroup> action_0;

	// Token: 0x020022D7 RID: 8919
	[CompilerGenerated]
	[Serializable]
	public class Class271
	{
		// Token: 0x06010F34 RID: 69428 RVA: 0x0023060A File Offset: 0x0022E80A
		public int method_0(BotsGroup x)
		{
			return x.MembersCount;
		}

		// Token: 0x0400D1CC RID: 53708
		public static readonly BotZoneGroupsDictionary.Class271 class271_0 = new BotZoneGroupsDictionary.Class271();

		// Token: 0x0400D1CD RID: 53709
		public static Func<BotsGroup, int> func_0;
	}
}
