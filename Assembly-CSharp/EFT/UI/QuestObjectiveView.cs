using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001EF3 RID: 7923
	public class QuestObjectiveView : ObjectiveView<QuestObjectiveView>
	{
		// Token: 0x0600F3AA RID: 62378 RVA: 0x0021BE37 File Offset: 0x0021A037
		public override void Awake()
		{
			if (this._handoverButton != null)
			{
				this._handoverButton.OnClick.AddListener(new UnityAction(this.method_1));
			}
		}

		// Token: 0x0600F3AB RID: 62379 RVA: 0x0021BE63 File Offset: 0x0021A063
		public void Show(QuestClass quest, Condition condition, AbstractQuestControllerClass questController, TraderControllerClass itemController, [CanBeNull] Sprite icon, bool childCondition = false)
		{
			this.handoverQuestItemsWindow_0 = ItemUiContext.Instance.HandoverQuestItemsWindow;
			this.questClass = quest;
			this.abstractQuestControllerClass = questController;
			base.ShowObjective<QuestClass>(quest, condition, questController.Profile, itemController, icon, childCondition);
		}

		// Token: 0x0600F3AC RID: 62380 RVA: 0x0021BE97 File Offset: 0x0021A097
		public override void CreateViewList()
		{
			this.WaitOneFrame(new Action(this.method_3));
		}

		// Token: 0x0600F3AD RID: 62381 RVA: 0x005E0ED0 File Offset: 0x005DF0D0
		public override bool OnConditionChanged(ConditionProgressChecker conditionProgressChecker)
		{
			bool flag = this.questClass.IsConditionDone(this.Condition);
			if (this._handoverButton != null && !this.abstractQuestControllerClass.FromServer)
			{
				Condition condition = conditionProgressChecker.Condition;
				ConditionHandoverItem conditionHandoverItem = condition as ConditionHandoverItem;
				if (conditionHandoverItem == null)
				{
					ConditionWeaponAssembly conditionWeaponAssembly = condition as ConditionWeaponAssembly;
					if (conditionWeaponAssembly != null)
					{
						int count = Inventory.GetWeaponAssembly(this.Profile.Inventory.GetPlayerItems(EPlayerItems.NonQuestItemsExceptHideoutStashes), conditionWeaponAssembly, true).Count;
						this._handoverButton.gameObject.SetActive(this.questClass.QuestStatus == EQuestStatus.Started && !flag && (float)count >= conditionWeaponAssembly.value);
					}
				}
				else if (Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(conditionHandoverItem.target.First<string>()))
				{
					bool active;
					if (Singleton<ItemFactoryClass>.Instance.ItemTemplates[conditionHandoverItem.target.First<string>()] is MoneyTemplateClass)
					{
						Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.Profile.Inventory.Stash.Grid.ContainedItems.Keys);
						ECurrencyType currencyTypeById = GClass3130.GetCurrencyTypeById(conditionHandoverItem.target[0]);
						active = (this.questClass.QuestStatus == EQuestStatus.Started && !flag && moneySums[currencyTypeById] > 0);
					}
					else
					{
						int num = GClass3999<QuestClass>.GetItemsForCondition(this.Profile.Inventory, conditionHandoverItem).Length;
						active = (this.questClass.QuestStatus == EQuestStatus.Started && !flag && num > 0);
					}
					this._handoverButton.gameObject.SetActive(active);
				}
				else
				{
					ConditionHandoverItem conditionHandoverItem2 = conditionHandoverItem;
					Debug.LogError("Item not found in item templates: " + conditionHandoverItem2.target.First<string>());
					this._handoverButton.gameObject.SetActive(false);
				}
			}
			return base.OnConditionChanged(conditionProgressChecker);
		}

		// Token: 0x0600F3AE RID: 62382 RVA: 0x0021BEAC File Offset: 0x0021A0AC
		public void method_1()
		{
			this.method_2(this.questClass).HandleExceptions();
		}

		// Token: 0x0600F3AF RID: 62383 RVA: 0x005E10B0 File Offset: 0x005DF2B0
		public Task method_2(QuestClass selectedQuest)
		{
			QuestObjectiveView.Struct1126 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.questObjectiveView_0 = this;
			@struct.selectedQuest = selectedQuest;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<QuestObjectiveView.Struct1126>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F3B0 RID: 62384 RVA: 0x0021BEBF File Offset: 0x0021A0BF
		public override void Close()
		{
			if (this.handoverQuestItemsWindow_0 != null && this.handoverQuestItemsWindow_0.gameObject.activeSelf)
			{
				this.handoverQuestItemsWindow_0.Close();
			}
			base.Close();
		}

		// Token: 0x0600F3B2 RID: 62386 RVA: 0x005E10FC File Offset: 0x005DF2FC
		[CompilerGenerated]
		public void method_3()
		{
			GClass3823<Condition, QuestObjectiveView> viewList = this.ViewList;
			if (viewList != null)
			{
				viewList.Dispose();
			}
			if (this._childObjectivePrefab != null)
			{
				this.ViewList = this.UI.AddDisposable<GClass3823<Condition, QuestObjectiveView>>(new GClass3823<Condition, QuestObjectiveView>(this.Condition.ChildConditions.BindWhere(new Predicate<Condition>(this.questClass.CheckVisibilityStatus)), this._childObjectivePrefab, this._container, new Action<Condition, QuestObjectiveView>(this.method_4)));
			}
		}

		// Token: 0x0600F3B3 RID: 62387 RVA: 0x0021BEFA File Offset: 0x0021A0FA
		[CompilerGenerated]
		public void method_4(Condition item, QuestObjectiveView view)
		{
			view.Show(this.questClass, item, this.abstractQuestControllerClass, this.Controller, EFTHardSettings.Instance.StaticIcons.GetQuestIcon(item), true);
		}

		// Token: 0x0400BA9A RID: 47770
		[SerializeField]
		private DefaultUIButton _handoverButton;

		// Token: 0x0400BA9B RID: 47771
		private HandoverQuestItemsWindow handoverQuestItemsWindow_0;

		// Token: 0x0400BA9C RID: 47772
		private QuestClass questClass;

		// Token: 0x0400BA9D RID: 47773
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400BA9E RID: 47774
		private bool bool_0;

		// Token: 0x020035E3 RID: 13795
		[CompilerGenerated]
		[Serializable]
		public class Class3088
		{
			// Token: 0x06014FDC RID: 85980 RVA: 0x0025C0EC File Offset: 0x0025A2EC
			public bool method_0(Item item)
			{
				return item.QuestItem || GClass3130.IsCurrencyId(item.TemplateId);
			}

			// Token: 0x04011B55 RID: 72533
			public static readonly QuestObjectiveView.Class3088 class3088_0 = new QuestObjectiveView.Class3088();

			// Token: 0x04011B56 RID: 72534
			public static Func<Item, bool> func_0;
		}

		// Token: 0x020035E4 RID: 13796
		[CompilerGenerated]
		public class Class3089
		{
			// Token: 0x06014FDE RID: 85982 RVA: 0x0025C10B File Offset: 0x0025A30B
			public void method_0()
			{
				this.taskSource.SetResult(null);
				this.context.OnDecline -= this.method_0;
			}

			// Token: 0x04011B57 RID: 72535
			public TaskCompletionSource<Item[]> taskSource;

			// Token: 0x04011B58 RID: 72536
			public GClass3834 context;
		}
	}
}
