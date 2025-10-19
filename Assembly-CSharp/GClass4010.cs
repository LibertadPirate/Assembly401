using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x020021A6 RID: 8614
public abstract class GClass4010 : AbstractAchievementControllerClass
{
	// Token: 0x06010BB1 RID: 68529 RVA: 0x0022DF73 File Offset: 0x0022C173
	public GClass4010(Profile profile, InventoryController inventoryController, IBackEndSession session, bool updateAchievements) : base(profile, inventoryController)
	{
		this.IBackEndSession = session;
		this.Bool_0 = updateAchievements;
	}

	// Token: 0x06010BB2 RID: 68530
	public abstract Task<GStruct154<GStruct426<AchievementTaskClass>>> FinishAchievement(AchievementTaskClass achievement, bool runNetworkTransaction);

	// Token: 0x06010BB3 RID: 68531 RVA: 0x0022DF8C File Offset: 0x0022C18C
	public override void TryNotifyConditionalStatusChanged(AchievementTaskClass achievement)
	{
		if (achievement.IsDone() && Singleton<NotificationManagerClass>.Instantiated)
		{
			if (achievement.Sprite == null)
			{
				this.method_5(achievement).HandleExceptions();
				return;
			}
			this.method_4(achievement.Template);
		}
	}

	// Token: 0x06010BB4 RID: 68532 RVA: 0x0063A2DC File Offset: 0x006384DC
	public void method_4(GClass4061 template)
	{
		NotificationManagerClass.DisplayNotification(new GClass2556
		{
			Title = template.Title.Localized(null),
			Text = template.Description.Localized(null),
			Rarity = template.Rarity,
			Sprite = template.Sprite,
			SoundType = new EUISoundType?(EUISoundType.AchievementCompleted)
		});
	}

	// Token: 0x06010BB5 RID: 68533 RVA: 0x0063A33C File Offset: 0x0063853C
	public Task method_5(AchievementTaskClass achievement)
	{
		GClass4010.Struct1305 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass4010_0 = this;
		@struct.achievement = achievement;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4010.Struct1305>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010BB6 RID: 68534 RVA: 0x0022DFC4 File Offset: 0x0022C1C4
	public override void TryNotifyConditionChanged(AchievementTaskClass achievement)
	{
	}

	// Token: 0x06010BB7 RID: 68535 RVA: 0x0022DFC6 File Offset: 0x0022C1C6
	public override void TryToInstantComplete(AchievementTaskClass conditional)
	{
	}

	// Token: 0x0400CD24 RID: 52516
	[NonSerialized]
	public IBackEndSession IBackEndSession;

	// Token: 0x0400CD25 RID: 52517
	[NonSerialized]
	public GClass4024<AchievementTaskClass> Gclass4024_0;
}
