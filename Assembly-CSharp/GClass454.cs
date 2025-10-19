using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000271 RID: 625
public class GClass454 : BotFollower
{
	// Token: 0x06001099 RID: 4249 RVA: 0x00180A3A File Offset: 0x0017EC3A
	public GClass454([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x002AA088 File Offset: 0x002A8288
	public override void SetToFollow(IBossToFollow boss, int index, bool changeLogicMode = false)
	{
		base.Index = index;
		if (base.BossToFollow == null || changeLogicMode)
		{
			base.BossToFollow = boss;
			base.PatrolDataFollower.Activate();
			base.PatrolDataFollower.SetIndex(base.Index);
			PatrolPointChooserBasic pointChooser;
			if (this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.followerGluharSecurity)
			{
				pointChooser = new GClass557(this.BotOwner_0);
			}
			else
			{
				pointChooser = new GClass556(this.BotOwner_0, this.BotOwner_0.SpawnProfileData, this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWER_PATH_NAME, this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWER_PATH_NAME + "2", base.BossToFollow);
			}
			this.BotOwner_0.PatrollingData.SetMode(PatrolMode.byNameAndStay, pointChooser);
			BotsGroup.BotCurrentTactic tactic = (this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.followerGluharSecurity) ? BotsGroup.BotCurrentTactic.Protect : BotsGroup.BotCurrentTactic.Attack;
			this.BotOwner_0.Tactic.SetTactic(tactic, false, -1f);
			base.BossFindAction();
		}
	}
}
