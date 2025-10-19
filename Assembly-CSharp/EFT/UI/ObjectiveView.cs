using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EEF RID: 7919
	public abstract class ObjectiveView<TObjectiveView> : UIElement where TObjectiveView : ObjectiveView<TObjectiveView>
	{
		// Token: 0x0600F38D RID: 62349 RVA: 0x0021BCB8 File Offset: 0x00219EB8
		public virtual void Awake()
		{
		}

		// Token: 0x0600F38E RID: 62350 RVA: 0x005E0424 File Offset: 0x005DE624
		public void ShowObjective<TConditional>(TConditional conditional, Condition condition, Profile profile, TraderControllerClass controller, [CanBeNull] Sprite icon, bool childCondition = false) where TConditional : AbstractQuestClass<TConditional>
		{
			ObjectiveView<TObjectiveView>.Class3086<TConditional> @class = new ObjectiveView<TObjectiveView>.Class3086<TConditional>();
			@class.conditional = conditional;
			base.ShowGameObject();
			this.Condition = condition;
			this.Profile = profile;
			this.Controller = controller;
			this.ConditionProgressChecker = @class.conditional.ProgressCheckers[this.Condition];
			this.func_0 = new Func<EQuestStatus>(@class.method_0);
			this.func_1 = new Func<bool>(@class.conditional.IsDone);
			this.func_2 = new Func<Condition, bool>(@class.conditional.IsConditionDone);
			this._counter.gameObject.SetActive(false);
			this._progressBlock.gameObject.SetActive(false);
			this.ConditionProgressChecker.OnConditionChanged += this.method_0;
			this.CreateViewList();
			bool isNecessary = condition.IsNecessary;
			this._description.fontSize = (float)(isNecessary ? 18 : 16);
			this._counter.fontSize = (float)(isNecessary ? 18 : 16);
			this._description.fontStyle = (isNecessary ? FontStyles.Bold : FontStyles.Normal);
			this._counter.fontStyle = this._description.fontStyle;
			this._description.text = ((!isNecessary) ? ("(optional)".Localized(null) + " ") : "") + this.Condition.FormattedDescription;
			this._icon.sprite = icon;
			this._icon.gameObject.SetActive(icon != null);
			if (childCondition)
			{
				this._progressBlock.SetActive(false);
			}
			this.method_0(this.ConditionProgressChecker);
		}

		// Token: 0x0600F38F RID: 62351
		public abstract void CreateViewList();

		// Token: 0x0600F390 RID: 62352 RVA: 0x0021BCBA File Offset: 0x00219EBA
		public void method_0(ConditionProgressChecker conditionProgressChecker)
		{
			this.OnConditionChanged(conditionProgressChecker);
		}

		// Token: 0x0600F391 RID: 62353 RVA: 0x005E05DC File Offset: 0x005DE7DC
		public virtual bool OnConditionChanged(ConditionProgressChecker conditionProgressChecker)
		{
			if (this._back == null || this._doneIcon == null)
			{
				return false;
			}
			EQuestStatus equestStatus = this.func_0();
			bool flag = this.func_2(this.Condition);
			bool flag2 = GClass4013.ConditionIsCounter(this.Condition);
			this._progressBlock.gameObject.SetActive(flag2 && this.Condition.value > 1f && !this.Condition.IsHiddenValue);
			this._counter.gameObject.SetActive(flag2 && this.Condition.value > 1f);
			Graphic back = this._back;
			Color color;
			if (flag && equestStatus != EQuestStatus.Success)
			{
				if (equestStatus != EQuestStatus.Fail)
				{
					color = this._backColors["done"];
					goto IL_DF;
				}
			}
			color = this._backColors["normal"];
			IL_DF:
			back.color = color;
			this._doneIcon.gameObject.SetActive(flag);
			double num;
			if (!GClass4013.GetConditionCurrentValue(this.Condition, this.ConditionProgressChecker, this.func_1(), out num))
			{
				return false;
			}
			this._counter.text = ((!this.Condition.IsHiddenValue) ? string.Format("{0}/{1:0.##}", num, this.Condition.value) : string.Format("({0} {1})", "QuestCount/Transferred".Localized(EStringCase.Lower), num));
			this._progress.fillAmount = (float)(num / (double)this.Condition.value);
			return true;
		}

		// Token: 0x0600F392 RID: 62354 RVA: 0x0021BCC4 File Offset: 0x00219EC4
		public override void Close()
		{
			if (this.ConditionProgressChecker != null)
			{
				this.ConditionProgressChecker.OnConditionChanged -= this.method_0;
			}
			base.Close();
		}

		// Token: 0x0600F393 RID: 62355 RVA: 0x0021BCEB File Offset: 0x00219EEB
		public ObjectiveView()
		{
		}

		// Token: 0x0400BA69 RID: 47721
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BA6A RID: 47722
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400BA6B RID: 47723
		[SerializeField]
		private Image _progress;

		// Token: 0x0400BA6C RID: 47724
		[SerializeField]
		private GameObject _progressBlock;

		// Token: 0x0400BA6D RID: 47725
		[SerializeField]
		private Image _doneIcon;

		// Token: 0x0400BA6E RID: 47726
		[SerializeField]
		private TextMeshProUGUI _counter;

		// Token: 0x0400BA6F RID: 47727
		[SerializeField]
		private Image _back;

		// Token: 0x0400BA70 RID: 47728
		[SerializeField]
		private ColorMap _backColors;

		// Token: 0x0400BA71 RID: 47729
		[SerializeField]
		protected TObjectiveView _childObjectivePrefab;

		// Token: 0x0400BA72 RID: 47730
		[SerializeField]
		protected RectTransform _container;

		// Token: 0x0400BA73 RID: 47731
		protected GClass3823<Condition, TObjectiveView> ViewList;

		// Token: 0x0400BA74 RID: 47732
		protected Condition Condition;

		// Token: 0x0400BA75 RID: 47733
		protected ConditionProgressChecker ConditionProgressChecker;

		// Token: 0x0400BA76 RID: 47734
		protected Profile Profile;

		// Token: 0x0400BA77 RID: 47735
		protected TraderControllerClass Controller;

		// Token: 0x0400BA78 RID: 47736
		private Func<EQuestStatus> func_0;

		// Token: 0x0400BA79 RID: 47737
		private Func<bool> func_1;

		// Token: 0x0400BA7A RID: 47738
		private Func<Condition, bool> func_2;

		// Token: 0x020035DF RID: 13791
		[CompilerGenerated]
		public class Class3086<U> where U : AbstractQuestClass<U>
		{
			// Token: 0x06014FD2 RID: 85970 RVA: 0x0025C03A File Offset: 0x0025A23A
			public EQuestStatus method_0()
			{
				return this.conditional.QuestStatus;
			}

			// Token: 0x04011B47 RID: 72519
			public U conditional;
		}
	}
}
