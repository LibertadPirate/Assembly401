using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;

// Token: 0x02001BD2 RID: 7122
public abstract class GClass3585
{
	// Token: 0x0600D7F0 RID: 55280 RVA: 0x00577CF0 File Offset: 0x00575EF0
	public static IEnumerable<IPlayer> GroupPlayers(this IEnumerable<IPlayer> persons, [CanBeNull] string groupId = null, [CanBeNull] string teamId = null)
	{
		if (persons != null && !string.IsNullOrEmpty(groupId))
		{
			List<IPlayer> list = new List<IPlayer>();
			foreach (IPlayer player in persons)
			{
				if (player.GroupId == groupId && (teamId.IsNullOrEmpty() || player.TeamId == teamId))
				{
					list.Add(player);
				}
			}
			return list;
		}
		return Enumerable.Empty<IPlayer>();
	}

	// Token: 0x0600D7F1 RID: 55281 RVA: 0x00577D78 File Offset: 0x00575F78
	public static IEnumerable<IPlayer> Except(this IEnumerable<IPlayer> persons, [CanBeNull] IPlayer exceptPerson = null)
	{
		GClass3585.Class2534 @class = new GClass3585.Class2534();
		@class.exceptPerson = exceptPerson;
		if (persons != null && @class.exceptPerson != null)
		{
			return persons.Where(new Func<IPlayer, bool>(@class.method_0));
		}
		return persons;
	}

	// Token: 0x0600D7F2 RID: 55282 RVA: 0x002070AC File Offset: 0x002052AC
	public static IEnumerable<IPlayer> ExceptAI(this IEnumerable<IPlayer> persons)
	{
		if (persons == null)
		{
			return null;
		}
		return persons.Where(new Func<IPlayer, bool>(GClass3585.Class2533.class2533_0.method_0));
	}

	// Token: 0x0600D7F3 RID: 55283 RVA: 0x002070D8 File Offset: 0x002052D8
	public static IEnumerable<IPlayer> CarePlayers(this IEnumerable<IPlayer> persons)
	{
		if (persons == null)
		{
			return null;
		}
		return persons.Where(new Func<IPlayer, bool>(GClass3585.Class2533.class2533_0.method_1));
	}

	// Token: 0x02003272 RID: 12914
	[CompilerGenerated]
	[Serializable]
	public class Class2533
	{
		// Token: 0x0601445F RID: 83039 RVA: 0x0025484B File Offset: 0x00252A4B
		public bool method_0(IPlayer person)
		{
			return !person.IsAI;
		}

		// Token: 0x06014460 RID: 83040 RVA: 0x006E96E8 File Offset: 0x006E78E8
		public bool method_1(IPlayer player)
		{
			return !player.IsAI || player.Side != EPlayerSide.Savage || (player.IsAI && player.AIData != null && player.AIData.BotOwner.Profile.Info.Settings.IsBossOrFollower());
		}

		// Token: 0x04010F2B RID: 69419
		public static readonly GClass3585.Class2533 class2533_0 = new GClass3585.Class2533();

		// Token: 0x04010F2C RID: 69420
		public static Func<IPlayer, bool> func_0;

		// Token: 0x04010F2D RID: 69421
		public static Func<IPlayer, bool> func_1;
	}

	// Token: 0x02003273 RID: 12915
	[CompilerGenerated]
	public class Class2534
	{
		// Token: 0x06014462 RID: 83042 RVA: 0x0025485E File Offset: 0x00252A5E
		public bool method_0(IPlayer person)
		{
			return this.exceptPerson != person;
		}

		// Token: 0x04010F2E RID: 69422
		public IPlayer exceptPerson;
	}
}
