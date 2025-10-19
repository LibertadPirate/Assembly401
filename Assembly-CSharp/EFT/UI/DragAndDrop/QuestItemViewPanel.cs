using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200202A RID: 8234
	public class QuestItemViewPanel : UIElement
	{
		// Token: 0x06010012 RID: 65554 RVA: 0x002258B6 File Offset: 0x00223AB6
		public void Awake()
		{
			HoverTrigger orAddComponent = base.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_1;
			orAddComponent.OnHoverEnd += this.method_2;
		}

		// Token: 0x06010013 RID: 65555 RVA: 0x0060D994 File Offset: 0x0060BB94
		public void Show(Profile profile, Item item, [CanBeNull] SimpleTooltip tooltip)
		{
			base.HideGameObject();
			bool questItem;
			if (!(questItem = item.QuestItem) && !item.MarkedAsSpawnedInSession && !(item is Weapon))
			{
				return;
			}
			if (this._questItemLabel != null)
			{
				this._questItemLabel.gameObject.SetActive(questItem);
				if (questItem)
				{
					this._questItemLabel.text = "QUEST ITEM".Localized(null);
				}
			}
			this.simpleTooltip_0 = tooltip;
			switch (this.method_0(profile, item))
			{
			case QuestItemViewPanel.EPanelViewType.None:
				return;
			case QuestItemViewPanel.EPanelViewType.Quest:
			case QuestItemViewPanel.EPanelViewType.QuestFoundInRaid:
				base.ShowGameObject();
				this._questIconImage.sprite = this._questItemSprite;
				return;
			case QuestItemViewPanel.EPanelViewType.FoundInRaid:
				base.ShowGameObject();
				this._questIconImage.sprite = this._foundInRaidSprite;
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06010014 RID: 65556 RVA: 0x0060DA58 File Offset: 0x0060BC58
		public QuestItemViewPanel.EPanelViewType method_0(Profile profile, Item item)
		{
			RawQuestClass rawQuestClass;
			ConditionItem conditionItem;
			if (QuestItemViewPanel.smethod_0(profile.QuestsData, item, out rawQuestClass, out conditionItem))
			{
				string arg = "<color=#dd831a>" + rawQuestClass.Name + "</color>";
				if (item.QuestItem)
				{
					this.string_5 = string.Format("Item is related to an active {0} quest".Localized(null), arg);
					return QuestItemViewPanel.EPanelViewType.Quest;
				}
				Weapon weapon = item as Weapon;
				if (weapon != null)
				{
					ConditionWeaponAssembly conditionWeaponAssembly = conditionItem as ConditionWeaponAssembly;
					if (conditionWeaponAssembly != null && Inventory.IsWeaponFitsCondition(weapon, conditionWeaponAssembly, false))
					{
						this.string_5 = string.Format("Item fits the active {0} quest requirements".Localized(null), arg);
						return QuestItemViewPanel.EPanelViewType.Quest;
					}
				}
				if (item.MarkedAsSpawnedInSession)
				{
					this.string_5 = string.Format("Item that has been found in raid for the {0} quest".Localized(null), arg);
					return QuestItemViewPanel.EPanelViewType.QuestFoundInRaid;
				}
			}
			if (item.MarkedAsSpawnedInSession)
			{
				this.string_5 = "Item found in raid".Localized(null);
				return QuestItemViewPanel.EPanelViewType.FoundInRaid;
			}
			return QuestItemViewPanel.EPanelViewType.None;
		}

		// Token: 0x06010015 RID: 65557 RVA: 0x0060DB28 File Offset: 0x0060BD28
		public static bool smethod_0(IEnumerable<QuestDataClass> quests, Item item, out RawQuestClass questWithItem, out ConditionItem conditionItem)
		{
			questWithItem = null;
			conditionItem = null;
			foreach (QuestDataClass questDataClass in quests)
			{
				if (questDataClass.Status == EQuestStatus.Started && questDataClass.Template != null)
				{
					foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in questDataClass.Template.Conditions)
					{
						EQuestStatus equestStatus;
						GClass1631 gclass;
						keyValuePair.Deconstruct(out equestStatus, out gclass);
						foreach (Condition condition in gclass)
						{
							if (!questDataClass.CompletedConditions.Contains(condition.id))
							{
								ConditionItem conditionItem2 = condition as ConditionItem;
								if (conditionItem2 != null && conditionItem2.target.Contains(item.StringTemplateId))
								{
									questWithItem = questDataClass.Template;
									conditionItem = conditionItem2;
									return true;
								}
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06010017 RID: 65559 RVA: 0x0060DC64 File Offset: 0x0060BE64
		[CompilerGenerated]
		public void method_1(PointerEventData arg)
		{
			if (!(this.simpleTooltip_0 == null) && !string.IsNullOrEmpty(this.string_5))
			{
				this.simpleTooltip_0.Show(this.string_5, null, 0f, null);
				return;
			}
		}

		// Token: 0x06010018 RID: 65560 RVA: 0x002258EE File Offset: 0x00223AEE
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			if (!(this.simpleTooltip_0 == null) && !string.IsNullOrEmpty(this.string_5))
			{
				this.simpleTooltip_0.Close();
				return;
			}
		}

		// Token: 0x0400C43E RID: 50238
		private const string string_0 = "Item found in raid";

		// Token: 0x0400C43F RID: 50239
		private const string string_1 = "QUEST ITEM";

		// Token: 0x0400C440 RID: 50240
		private const string string_2 = "Item is related to an active {0} quest";

		// Token: 0x0400C441 RID: 50241
		private const string string_3 = "Item fits the active {0} quest requirements";

		// Token: 0x0400C442 RID: 50242
		private const string string_4 = "Item that has been found in raid for the {0} quest";

		// Token: 0x0400C443 RID: 50243
		[SerializeField]
		private Image _questIconImage;

		// Token: 0x0400C444 RID: 50244
		[SerializeField]
		private Sprite _questItemSprite;

		// Token: 0x0400C445 RID: 50245
		[SerializeField]
		private Sprite _foundInRaidSprite;

		// Token: 0x0400C446 RID: 50246
		[SerializeField]
		private TextMeshProUGUI _questItemLabel;

		// Token: 0x0400C447 RID: 50247
		[CanBeNull]
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C448 RID: 50248
		private string string_5;

		// Token: 0x02003781 RID: 14209
		public enum EPanelViewType
		{
			// Token: 0x040120DA RID: 73946
			None,
			// Token: 0x040120DB RID: 73947
			Quest,
			// Token: 0x040120DC RID: 73948
			QuestFoundInRaid,
			// Token: 0x040120DD RID: 73949
			FoundInRaid
		}
	}
}
