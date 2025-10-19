using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Dialogs;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02001C35 RID: 7221
public class GClass3621 : GClass3620
{
	// Token: 0x0600DB06 RID: 56070 RVA: 0x00581DF4 File Offset: 0x0057FFF4
	public GClass3621(GClass3665 template, GInterface460 context) : base(context, template)
	{
		List<GClass3625> list = new List<GClass3625>();
		bool flag = false;
		foreach (GClass3666 gclass in template.Lines)
		{
			if (gclass.DialogSide != EDialogSide.Npc || !flag)
			{
				GClass3653 trigger = gclass.Trigger;
				if (trigger == null || trigger.Test(context))
				{
					IEnumerable<GClass3625> enumerable;
					if (!gclass.Actions.IsNullOrEmpty<GClass3629>())
					{
						GClass3635 gclass2 = null;
						GClass3638 gclass3 = null;
						GClass3640 gclass4 = null;
						GClass3633 gclass5 = null;
						GClass3641 gclass6 = null;
						GClass3644 gclass7 = null;
						GClass3631 gclass8 = null;
						foreach (GClass3629 gclass9 in gclass.Actions)
						{
							GClass3635 gclass10 = gclass9 as GClass3635;
							if (gclass10 == null)
							{
								GClass3638 gclass11 = gclass9 as GClass3638;
								if (gclass11 == null)
								{
									GClass3640 gclass12 = gclass9 as GClass3640;
									if (gclass12 == null)
									{
										GClass3633 gclass13 = gclass9 as GClass3633;
										if (gclass13 == null)
										{
											GClass3641 gclass14 = gclass9 as GClass3641;
											if (gclass14 == null)
											{
												GClass3644 gclass15 = gclass9 as GClass3644;
												if (gclass15 == null)
												{
													GClass3631 gclass16 = gclass9 as GClass3631;
													if (gclass16 != null)
													{
														gclass8 = gclass16;
													}
												}
												else
												{
													gclass7 = gclass15;
												}
											}
											else
											{
												gclass6 = gclass14;
											}
										}
										else
										{
											gclass5 = gclass13;
										}
									}
									else
									{
										gclass4 = gclass12;
									}
								}
								else
								{
									gclass3 = gclass11;
								}
							}
							else
							{
								gclass2 = gclass10;
							}
						}
						if (gclass2 != null)
						{
							enumerable = this.method_15(gclass, gclass2);
						}
						else if (gclass3 != null)
						{
							enumerable = this.method_14(gclass, gclass3).ToEnumerable<GClass3626>();
						}
						else if (gclass4 != null && gclass4.QuestId.IsNullOrEmpty())
						{
							enumerable = this.method_10(gclass);
						}
						else if (gclass5 != null)
						{
							enumerable = this.method_9(gclass, gclass5);
						}
						else if (gclass6 != null)
						{
							enumerable = this.method_5(gclass6.QuestId);
						}
						else if (gclass7 != null)
						{
							enumerable = this.method_7(gclass, gclass7);
						}
						else if (gclass8 != null)
						{
							enumerable = this.method_6(gclass);
						}
						else
						{
							enumerable = this.method_13(gclass);
						}
					}
					else
					{
						enumerable = this.method_13(gclass);
					}
					if (enumerable == null)
					{
						Debug.LogError(string.Format("Can't generate dialog lines for template: {0}", gclass.Id));
					}
					else
					{
						foreach (GClass3625 gclass17 in enumerable)
						{
							if (gclass17.DialogSide != EDialogSide.Npc || !flag)
							{
								if (gclass17.DialogSide == EDialogSide.Npc)
								{
									flag = true;
								}
								list.Add(gclass17);
							}
						}
					}
				}
			}
		}
		this.method_3(list);
		base.DialogSide = (flag ? EDialogSide.Npc : EDialogSide.Player);
		base.method_0(list);
	}

	// Token: 0x170025CF RID: 9679
	// (get) Token: 0x0600DB07 RID: 56071 RVA: 0x00208D65 File Offset: 0x00206F65
	public virtual bool CanBeEmpty
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB08 RID: 56072 RVA: 0x00208D68 File Offset: 0x00206F68
	public void method_3(List<GClass3625> lines)
	{
		if (this.CanBeEmpty)
		{
			return;
		}
		if (lines.Count == 0)
		{
			lines.Add(this.method_4());
		}
	}

	// Token: 0x0600DB09 RID: 56073 RVA: 0x005820C0 File Offset: 0x005802C0
	public GClass3626 method_4()
	{
		BackendConfigSettingsClass.TraderSettings traderSettings = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[this.Context.Trader.Id];
		GClass3629 gclass = (traderSettings.MainDialog != null) ? new GClass3645(traderSettings.MainDialog.Value) : new GClass3643();
		Debug.LogError(string.Format("Dialog {0} has no lines. Generating fallback line", base.Id));
		GClass3623 lineTextConstructor = new GClass3623("<color=red>" + "Back".Localized(null) + "</color>", this.Context, null, true);
		MongoID mongoID_ = this.MongoID_0;
		this.MongoID_0 = ++mongoID_;
		return new GClass3626(new GClass3666(mongoID_, EDialogSide.Player, GClass3666.EDialogLineIconType.QuestionMark, null, new GClass3629[]
		{
			gclass
		}, null), this.Context, lineTextConstructor);
	}

	// Token: 0x0600DB0A RID: 56074 RVA: 0x00208D87 File Offset: 0x00206F87
	public IEnumerable<GClass3625> method_5(string questId)
	{
		GClass3621.Class2624 @class = new GClass3621.Class2624(-2);
		@class.gclass3621_0 = this;
		@class.string_1 = questId;
		return @class;
	}

	// Token: 0x0600DB0B RID: 56075 RVA: 0x00208D9E File Offset: 0x00206F9E
	public IEnumerable<GClass3626> method_6(GClass3666 lineTemplate)
	{
		if (lineTemplate.DialogSide == EDialogSide.Player)
		{
			yield return new GClass3627(lineTemplate, this.Context);
		}
		else
		{
			yield return new GClass3626(lineTemplate, this.Context, null);
		}
		yield break;
	}

	// Token: 0x0600DB0C RID: 56076 RVA: 0x00208DB5 File Offset: 0x00206FB5
	public IEnumerable<GClass3626> method_7(GClass3666 lineTemplate, GClass3644 selectSubServiceAction)
	{
		if (lineTemplate.DialogSide != EDialogSide.Player)
		{
			goto IL_5E;
		}
		IEnumerable<GClass3626> enumerable = this.method_8(lineTemplate);
		IEnumerator<GClass3626> enumerator = enumerable.GetEnumerator();
		for (;;)
		{
			try
			{
				IL_89:
				if (!enumerator.MoveNext())
				{
					break;
				}
				goto IL_A5;
				IL_5E:
				yield return new GClass3626(lineTemplate, this.Context, null);
				goto IL_EA;
				IL_81:
				goto IL_89;
			}
			finally
			{
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			break;
			IL_A5:
			GClass3626 gclass = enumerator.Current;
			if (this.Context.Trader.IsServiceAlreadyPurchased(selectSubServiceAction.ServiceType))
			{
				gclass.IsActiveAndInteractive = false;
			}
			yield return gclass;
			goto IL_81;
		}
		enumerator = null;
		IL_EA:
		yield break;
		yield break;
	}

	// Token: 0x0600DB0D RID: 56077 RVA: 0x00208DD3 File Offset: 0x00206FD3
	public IEnumerable<GClass3626> method_8(GClass3666 lineTemplate)
	{
		GClass3621.Class2626 @class = new GClass3621.Class2626(-2);
		@class.gclass3621_0 = this;
		@class.gclass3666_1 = lineTemplate;
		return @class;
	}

	// Token: 0x0600DB0E RID: 56078 RVA: 0x00208DEA File Offset: 0x00206FEA
	public IEnumerable<GClass3626> method_9(GClass3666 lineTemplate, GClass3633 dialogAcceptQuestAction)
	{
		GClass3621.Class2621 @class = new GClass3621.Class2621();
		@class.dialogAcceptQuestAction = dialogAcceptQuestAction;
		if (lineTemplate.DialogSide == EDialogSide.Player)
		{
			QuestClass questClass = this.Context.QuestController.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
			if (questClass == null)
			{
				Debug.LogError(string.Format("Can't generate accept quest dialog lines for line template: {0}, quest is null", lineTemplate.Id));
				yield break;
			}
			string arg = string.Format("Trading/Dialog/PlayerAcceptQuest{0}".Localized(null), questClass.Template.Name);
			GClass3623 lineTextConstructor = new GClass3623(string.Format(lineTemplate.DescriptionLocalized, arg), this.Context, null, true);
			yield return new GClass3626(lineTemplate, this.Context, lineTextConstructor);
		}
		else
		{
			yield return new GClass3626(lineTemplate, this.Context, null);
		}
		yield break;
	}

	// Token: 0x0600DB0F RID: 56079 RVA: 0x00208E08 File Offset: 0x00207008
	public IEnumerable<GClass3626> method_10(GClass3666 lineTemplate)
	{
		if (lineTemplate.DialogSide != EDialogSide.Player)
		{
			goto IL_70;
		}
		IEnumerator<QuestClass> enumerator = this.Context.QuestController.NewQuests(this.Context.Trader.Id).GetEnumerator();
		for (;;)
		{
			try
			{
				IL_A3:
				if (!enumerator.MoveNext())
				{
					break;
				}
				goto IL_BF;
				IL_70:
				if (lineTemplate.DialogSide != EDialogSide.Npc)
				{
					goto IL_F0;
				}
				yield return this.method_12(lineTemplate);
				goto IL_E9;
				IL_9B:
				goto IL_A3;
			}
			finally
			{
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			break;
			IL_BF:
			QuestClass quest = enumerator.Current;
			yield return this.method_11(quest, lineTemplate);
			goto IL_9B;
		}
		enumerator = null;
		IL_E9:
		IL_F0:
		yield break;
		yield break;
	}

	// Token: 0x0600DB10 RID: 56080 RVA: 0x0058218C File Offset: 0x0058038C
	public GClass3626 method_11(QuestClass quest, GClass3666 lineTemplate)
	{
		GClass3623 lineTextConstructor = new GClass3623(quest.Template.NameLocaleKey, this.Context, null, true);
		IEnumerable<GClass3629> source = lineTemplate.Actions.Where(new Func<GClass3629, bool>(GClass3621.Class2617.class2617_0.method_1));
		GClass3640 element = new GClass3640(quest.Id);
		MongoID mongoID_ = this.MongoID_0;
		this.MongoID_0 = ++mongoID_;
		return new GClass3626(new GClass3666(mongoID_, lineTemplate.DialogSide, lineTemplate.IconType, lineTemplate.Trigger, source.Append(element).ToArray<GClass3629>(), lineTemplate.AnimationData), this.Context, lineTextConstructor);
	}

	// Token: 0x0600DB11 RID: 56081 RVA: 0x00582234 File Offset: 0x00580434
	public GClass3626 method_12(GClass3666 lineTemplate)
	{
		GClass3621.Class2618 @class = new GClass3621.Class2618();
		@class.selectedQuestId = this.Context.SelectedQuestId;
		if (@class.selectedQuestId.IsNullOrEmpty())
		{
			Debug.LogError(string.Format("Can't generate select quest lines for line template: {0}, selectedQuestId is null or empty", lineTemplate.Id));
			return new GClass3626(lineTemplate, this.Context, null);
		}
		QuestClass questClass = this.Context.QuestController.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
		if (questClass == null)
		{
			Debug.LogError(string.Format("Can't generate select quest lines for line template: {0}, quest is null", lineTemplate.Id));
			return new GClass3626(lineTemplate, this.Context, null);
		}
		GClass3623 lineTextConstructor = new GClass3623(questClass.Template.DescriptionKey, this.Context, null, true);
		IEnumerable<GClass3629> source = lineTemplate.Actions.Where(new Func<GClass3629, bool>(GClass3621.Class2617.class2617_0.method_2));
		MongoID mongoID_ = this.MongoID_0;
		this.MongoID_0 = ++mongoID_;
		return new GClass3626(new GClass3666(mongoID_, lineTemplate.DialogSide, lineTemplate.IconType, lineTemplate.Trigger, source.ToArray<GClass3629>(), lineTemplate.AnimationData), this.Context, lineTextConstructor);
	}

	// Token: 0x0600DB12 RID: 56082 RVA: 0x00208E1F File Offset: 0x0020701F
	public IEnumerable<GClass3626> method_13(GClass3666 lineTemplate)
	{
		GClass3621.Class2623 @class = new GClass3621.Class2623(-2);
		@class.gclass3621_0 = this;
		@class.gclass3666_1 = lineTemplate;
		return @class;
	}

	// Token: 0x0600DB13 RID: 56083 RVA: 0x00582364 File Offset: 0x00580564
	public GClass3626 method_14(GClass3666 lineTemplate, GClass3638 handoverItemAction)
	{
		GClass3621.Class2619 @class = new GClass3621.Class2619();
		@class.handoverItemAction = handoverItemAction;
		QuestClass questClass = this.Context.QuestController.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
		if (questClass == null)
		{
			Debug.LogError(string.Format("Can't generate handover item lines for line template: {0}, quest is null", lineTemplate.Id));
			return new GClass3626(lineTemplate, this.Context, null);
		}
		if (questClass.QuestStatus != EQuestStatus.Started)
		{
			return new GClass3626(lineTemplate, this.Context, null);
		}
		Condition condition;
		ConditionProgressChecker conditionProgressChecker;
		questClass.ProgressCheckers.FirstOrDefault(new Func<KeyValuePair<Condition, ConditionProgressChecker>, bool>(@class.method_1)).Deconstruct(out condition, out conditionProgressChecker);
		Condition condition2 = condition;
		ConditionProgressChecker conditionProgressChecker2 = conditionProgressChecker;
		ConditionItem conditionItem = condition2 as ConditionItem;
		if (conditionItem == null)
		{
			Debug.LogError(string.Format("Condition {0} not found in quest {1}", @class.handoverItemAction.ConditionId, questClass.Id));
			return new GClass3626(lineTemplate, this.Context, null);
		}
		Item[] itemsForCondition = this.Context.QuestController.GetItemsForCondition(conditionItem);
		if (itemsForCondition.IsNullOrEmpty<Item>())
		{
			return new GClass3626(lineTemplate, this.Context, null);
		}
		double currentValue = conditionProgressChecker2.CurrentValue;
		double val = (double)conditionItem.value - currentValue;
		double num = Math.Min((double)itemsForCondition.Sum(new Func<Item, int>(GClass3621.Class2617.class2617_0.method_3)), val);
		string arg = (conditionItem.target[0] + " ShortName").Localized(null) + string.Format(" ({0})", num);
		string arg2 = string.Format("Trading/Dialog/PlayerHandoverItem{0}".Localized(null), arg);
		GClass3623 lineTextConstructor = new GClass3623(string.Format(lineTemplate.DescriptionLocalized, arg2), this.Context, null, true);
		return new GClass3626(lineTemplate, this.Context, lineTextConstructor);
	}

	// Token: 0x0600DB14 RID: 56084 RVA: 0x00208E36 File Offset: 0x00207036
	public IEnumerable<GClass3626> method_15(GClass3666 template, GClass3635 finishQuestAction)
	{
		GClass3621.Class2620 @class = new GClass3621.Class2620();
		@class.finishQuestAction = finishQuestAction;
		if (template.DialogSide != EDialogSide.Player)
		{
			yield return new GClass3626(template, this.Context, null);
			yield break;
		}
		QuestClass questClass = this.Context.QuestController.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
		if (questClass == null)
		{
			Debug.LogError(string.Format("Can't generate finish quest lines for line template: {0}, quest is null", template.Id));
			yield break;
		}
		string arg = string.Format("Trading/Dialog/PlayerFinishQuest{0}".Localized(null), questClass.Template.Name);
		GClass3623 lineTextConstructor = new GClass3623(string.Format(template.DescriptionLocalized, arg), this.Context, null, true);
		yield return new GClass3626(template, this.Context, lineTextConstructor);
		yield break;
	}

	// Token: 0x020032F5 RID: 13045
	[CompilerGenerated]
	[Serializable]
	public class Class2617
	{
		// Token: 0x0601467E RID: 83582 RVA: 0x00255C42 File Offset: 0x00253E42
		public bool method_0(GClass3629 action)
		{
			return action.Type != GClass3629.EActionType.SelectSubService;
		}

		// Token: 0x0601467F RID: 83583 RVA: 0x00255C51 File Offset: 0x00253E51
		public bool method_1(GClass3629 action)
		{
			return action.Type != GClass3629.EActionType.SelectQuest;
		}

		// Token: 0x06014680 RID: 83584 RVA: 0x00255C5F File Offset: 0x00253E5F
		public bool method_2(GClass3629 action)
		{
			return action.Type != GClass3629.EActionType.SelectQuest;
		}

		// Token: 0x06014681 RID: 83585 RVA: 0x00255C6D File Offset: 0x00253E6D
		public int method_3(Item item)
		{
			return item.StackObjectsCount;
		}

		// Token: 0x040110C7 RID: 69831
		public static readonly GClass3621.Class2617 class2617_0 = new GClass3621.Class2617();

		// Token: 0x040110C8 RID: 69832
		public static Func<GClass3629, bool> func_0;

		// Token: 0x040110C9 RID: 69833
		public static Func<GClass3629, bool> func_1;

		// Token: 0x040110CA RID: 69834
		public static Func<GClass3629, bool> func_2;

		// Token: 0x040110CB RID: 69835
		public static Func<Item, int> func_3;
	}

	// Token: 0x020032F6 RID: 13046
	[CompilerGenerated]
	public class Class2618
	{
		// Token: 0x06014683 RID: 83587 RVA: 0x00255C7D File Offset: 0x00253E7D
		public bool method_0(QuestClass quest)
		{
			return quest.Id == this.selectedQuestId;
		}

		// Token: 0x040110CC RID: 69836
		public string selectedQuestId;
	}

	// Token: 0x020032F7 RID: 13047
	[CompilerGenerated]
	public class Class2619
	{
		// Token: 0x06014685 RID: 83589 RVA: 0x00255C98 File Offset: 0x00253E98
		public bool method_0(QuestClass quest)
		{
			return quest.Id == this.handoverItemAction.QuestId;
		}

		// Token: 0x06014686 RID: 83590 RVA: 0x006EBE90 File Offset: 0x006EA090
		public bool method_1(KeyValuePair<Condition, ConditionProgressChecker> checker)
		{
			return checker.Key.id == this.handoverItemAction.ConditionId;
		}

		// Token: 0x040110CD RID: 69837
		public GClass3638 handoverItemAction;
	}

	// Token: 0x020032F8 RID: 13048
	[CompilerGenerated]
	public class Class2620
	{
		// Token: 0x06014688 RID: 83592 RVA: 0x00255CB8 File Offset: 0x00253EB8
		public bool method_0(QuestClass quest)
		{
			return quest.Id == this.finishQuestAction.QuestId;
		}

		// Token: 0x040110CE RID: 69838
		public GClass3635 finishQuestAction;
	}

	// Token: 0x020032F9 RID: 13049
	[CompilerGenerated]
	public class Class2621
	{
		// Token: 0x0601468A RID: 83594 RVA: 0x00255CD8 File Offset: 0x00253ED8
		public bool method_0(QuestClass quest)
		{
			return quest.Id == this.dialogAcceptQuestAction.QuestId;
		}

		// Token: 0x040110CF RID: 69839
		public GClass3633 dialogAcceptQuestAction;
	}
}
