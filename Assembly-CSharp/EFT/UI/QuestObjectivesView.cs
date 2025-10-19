using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EF2 RID: 7922
	public class QuestObjectivesView : ConditionalObjectivesView<QuestObjectiveView>
	{
		// Token: 0x0600F3A5 RID: 62373 RVA: 0x005E0D08 File Offset: 0x005DEF08
		public override void Show<TConditional>(GClass3999<TConditional> controller, TraderControllerClass itemController, GClass1631 conditions, IConditional conditional)
		{
			this.abstractQuestControllerClass = (controller as AbstractQuestControllerClass);
			this.traderControllerClass = itemController;
			this.questClass = (conditional as QuestClass);
			base.Show<TConditional>(controller, itemController, conditions, conditional);
			if (this.questClass.QuestStatus == EQuestStatus.Started)
			{
				this.ienumerator_0 = this.StartBehaviourTimer(1f, true, new Action(this.method_3));
			}
			this.method_3();
			this._penaltyIcon.gameObject.SetActive(this.questClass.Template.Rewards[EQuestStatus.Fail].Count > 0);
		}

		// Token: 0x0600F3A6 RID: 62374 RVA: 0x005E0DA0 File Offset: 0x005DEFA0
		public override void CreateViewList(GClass1631 conditions)
		{
			QuestObjectivesView.Struct1125 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.questObjectivesView_0 = this;
			@struct.conditions = conditions;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<QuestObjectivesView.Struct1125>(ref @struct);
		}

		// Token: 0x0600F3A7 RID: 62375 RVA: 0x005E0DE0 File Offset: 0x005DEFE0
		public void method_3()
		{
			int failTime = this.questClass.FailTime;
			bool flag = this.questClass.QuestStatus != EQuestStatus.AvailableForFinish && this.questClass.QuestStatus != EQuestStatus.Success && failTime > 0;
			this._failtyBlock.gameObject.SetActive(flag);
			if (flag)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds((double)failTime);
				this._timer.SetMonospaceText(timeSpan.DailyQuestFormat(), true);
				return;
			}
			this.StopBehaviourTimer(ref this.ienumerator_0);
		}

		// Token: 0x0600F3A8 RID: 62376 RVA: 0x005E0E58 File Offset: 0x005DF058
		public Task<GClass3822<Condition, QuestObjectiveView>> method_4(GClass1631 conditions)
		{
			QuestObjectivesView.Class3087 @class = new QuestObjectivesView.Class3087();
			@class.conditions = conditions;
			@class.questObjectivesView_0 = this;
			GClass3822<Condition, QuestObjectiveView> viewList = this.ViewList;
			if (viewList != null)
			{
				viewList.Dispose();
			}
			return Task.FromResult<GClass3822<Condition, QuestObjectiveView>>(this.UI.AddDisposable<GClass3823<Condition, QuestObjectiveView>>(new GClass3823<Condition, QuestObjectiveView>(@class.conditions.BindWhere(new Predicate<Condition>(@class.method_0)), this._objectivePrefab, this._container, new Action<Condition, QuestObjectiveView>(@class.method_1))));
		}

		// Token: 0x0400BA91 RID: 47761
		[SerializeField]
		private QuestObjectiveView _objectivePrefab;

		// Token: 0x0400BA92 RID: 47762
		[SerializeField]
		private GameObject _failtyBlock;

		// Token: 0x0400BA93 RID: 47763
		[SerializeField]
		private TextMeshProUGUI _timer;

		// Token: 0x0400BA94 RID: 47764
		[SerializeField]
		private Image _penaltyIcon;

		// Token: 0x0400BA95 RID: 47765
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400BA96 RID: 47766
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400BA97 RID: 47767
		private QuestClass questClass;

		// Token: 0x0400BA98 RID: 47768
		private IEnumerator ienumerator_0;

		// Token: 0x0400BA99 RID: 47769
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x020035E1 RID: 13793
		[CompilerGenerated]
		public class Class3087
		{
			// Token: 0x06014FD6 RID: 85974 RVA: 0x0025C062 File Offset: 0x0025A262
			public bool method_0(Condition x)
			{
				return !ConditionalObjectivesView<QuestObjectiveView>.GetChildConditions(this.conditions).Contains(x) && this.questObjectivesView_0.questClass.CheckVisibilityStatus(x);
			}

			// Token: 0x06014FD7 RID: 85975 RVA: 0x0025C08A File Offset: 0x0025A28A
			public void method_1(Condition condition, QuestObjectiveView view)
			{
				view.Show(this.questObjectivesView_0.questClass, condition, this.questObjectivesView_0.abstractQuestControllerClass, this.questObjectivesView_0.traderControllerClass, EFTHardSettings.Instance.StaticIcons.GetQuestIcon(condition), condition.IsNecessary);
			}

			// Token: 0x04011B4D RID: 72525
			public GClass1631 conditions;

			// Token: 0x04011B4E RID: 72526
			public QuestObjectivesView questObjectivesView_0;
		}
	}
}
