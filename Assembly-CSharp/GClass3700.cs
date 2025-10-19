using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;

// Token: 0x02001CB5 RID: 7349
public class GClass3700 : ExfiltrationRequirement
{
	// Token: 0x0600E0A9 RID: 57513 RVA: 0x0020D7D4 File Offset: 0x0020B9D4
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		return point.Status == EExfiltrationStatus.Countdown;
	}

	// Token: 0x0600E0AA RID: 57514 RVA: 0x00597D94 File Offset: 0x00595F94
	public override void Start(ExfiltrationPoint point)
	{
		GClass3700.Class2659 @class = new GClass3700.Class2659();
		@class.point = point;
		this.Action_0 = @class.point.Entered.CountChanged.Bind(new Action<int>(@class.method_0));
	}

	// Token: 0x0600E0AB RID: 57515 RVA: 0x0020D7DF File Offset: 0x0020B9DF
	public override void OnDestroy()
	{
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600E0AC RID: 57516 RVA: 0x00597DD8 File Offset: 0x00595FD8
	public override string GetLocalizedTip(string profileId)
	{
		GClass3700.Class2660 @class = new GClass3700.Class2660();
		@class.profileId = profileId;
		IPlayer player = Singleton<GameWorld>.Instance.RegisteredPlayers.FirstOrDefault(new Func<IPlayer, bool>(@class.method_0));
		string str = (player == null || player.Side == EPlayerSide.Savage) ? "_Scav" : "_PMC";
		return (this.RequirementTip + str).Localized(null);
	}

	// Token: 0x0600E0AD RID: 57517 RVA: 0x0020D7F1 File Offset: 0x0020B9F1
	public override void Enter(Player player, ExfiltrationPoint point)
	{
		player.OnPlayerDead += point.CooperationPlayerDied;
		this.UpdateStatus(point);
	}

	// Token: 0x0600E0AE RID: 57518 RVA: 0x0020D80C File Offset: 0x0020BA0C
	public override void Exit(Player player, ExfiltrationPoint point)
	{
		player.OnPlayerDead -= point.CooperationPlayerDied;
		this.UpdateStatus(point);
	}

	// Token: 0x0600E0AF RID: 57519 RVA: 0x00597E3C File Offset: 0x0059603C
	public void UpdateStatus(ExfiltrationPoint point)
	{
		bool flag = point.Entered.Any(new Func<Player, bool>(GClass3700.Class2658.class2658_0.method_0));
		bool flag2 = point.Entered.Any(new Func<Player, bool>(GClass3700.Class2658.class2658_0.method_1));
		point.SetStatusLogged((flag2 && flag) ? EExfiltrationStatus.Countdown : EExfiltrationStatus.UncompleteRequirements, "CooperationRequirement");
	}

	// Token: 0x0400A9C5 RID: 43461
	[NonSerialized]
	public Action Action_0;

	// Token: 0x02003339 RID: 13113
	[CompilerGenerated]
	[Serializable]
	public class Class2658
	{
		// Token: 0x06014765 RID: 83813 RVA: 0x00256455 File Offset: 0x00254655
		public bool method_0(Player x)
		{
			return x.Profile.Info.Side == EPlayerSide.Savage;
		}

		// Token: 0x06014766 RID: 83814 RVA: 0x0025646A File Offset: 0x0025466A
		public bool method_1(Player x)
		{
			return x.Profile.Info.Side != EPlayerSide.Savage;
		}

		// Token: 0x040111ED RID: 70125
		public static readonly GClass3700.Class2658 class2658_0 = new GClass3700.Class2658();

		// Token: 0x040111EE RID: 70126
		public static Func<Player, bool> func_0;

		// Token: 0x040111EF RID: 70127
		public static Func<Player, bool> func_1;
	}

	// Token: 0x0200333A RID: 13114
	[CompilerGenerated]
	public class Class2659
	{
		// Token: 0x06014768 RID: 83816 RVA: 0x006EEEE4 File Offset: 0x006ED0E4
		public void method_0(int count)
		{
			foreach (Player player in this.point.Entered)
			{
				this.point.Proceed(player, false);
			}
		}

		// Token: 0x040111F0 RID: 70128
		public ExfiltrationPoint point;
	}

	// Token: 0x0200333B RID: 13115
	[CompilerGenerated]
	public class Class2660
	{
		// Token: 0x0601476A RID: 83818 RVA: 0x00256492 File Offset: 0x00254692
		public bool method_0(IPlayer x)
		{
			return x.ProfileId == this.profileId;
		}

		// Token: 0x040111F1 RID: 70129
		public string profileId;
	}
}
