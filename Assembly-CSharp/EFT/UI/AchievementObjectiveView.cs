using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EE7 RID: 7911
	public class AchievementObjectiveView : ObjectiveView<AchievementObjectiveView>
	{
		// Token: 0x0600F369 RID: 62313 RVA: 0x0021BADC File Offset: 0x00219CDC
		public void Show(AchievementTaskClass achievement, Condition condition, AbstractAchievementControllerClass achievementsController, TraderControllerClass controller, [CanBeNull] Sprite icon, bool childCondition = false)
		{
			this.achievementTaskClass = achievement;
			this.abstractAchievementControllerClass = achievementsController;
			base.ShowObjective<AchievementTaskClass>(achievement, condition, achievementsController.Profile, controller, icon, childCondition);
		}

		// Token: 0x0600F36A RID: 62314 RVA: 0x005DF828 File Offset: 0x005DDA28
		public override void CreateViewList()
		{
			GClass3823<Condition, AchievementObjectiveView> viewList = this.ViewList;
			if (viewList != null)
			{
				viewList.Dispose();
			}
			if (this._childObjectivePrefab != null)
			{
				this.ViewList = this.UI.AddDisposable<GClass3823<Condition, AchievementObjectiveView>>(new GClass3823<Condition, AchievementObjectiveView>(this.Condition.ChildConditions.BindWhere(new Predicate<Condition>(this.achievementTaskClass.CheckVisibilityStatus)), this._childObjectivePrefab, this._container, new Action<Condition, AchievementObjectiveView>(this.method_1)));
			}
		}

		// Token: 0x0600F36C RID: 62316 RVA: 0x0021BB08 File Offset: 0x00219D08
		[CompilerGenerated]
		public void method_1(Condition item, AchievementObjectiveView view)
		{
			view.Show(this.achievementTaskClass, item, this.abstractAchievementControllerClass, this.Controller, EFTHardSettings.Instance.StaticIcons.GetQuestIcon(item), true);
		}

		// Token: 0x0400BA4A RID: 47690
		private AchievementTaskClass achievementTaskClass;

		// Token: 0x0400BA4B RID: 47691
		private AbstractAchievementControllerClass abstractAchievementControllerClass;
	}
}
