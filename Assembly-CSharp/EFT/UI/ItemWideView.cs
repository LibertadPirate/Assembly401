using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EEE RID: 7918
	public class ItemWideView : ItemIconView, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F384 RID: 62340 RVA: 0x005DFF80 File Offset: 0x005DE180
		public void Show(QuestRewardDataClass reward)
		{
			base.ShowGameObject();
			Item item = reward.GetItem();
			if (item is MoneyItemClass)
			{
				item.StackObjectsCount = (int)Singleton<BonusController>.Instance.Calculate(EBonusType.QuestMoneyReward, (double)item.StackObjectsCount);
			}
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this.erewardType_0 = reward.type;
			this.method_3(reward);
			ERewardType erewardType = this.erewardType_0;
			if (erewardType != ERewardType.Item && erewardType != ERewardType.AssortmentUnlock && erewardType != ERewardType.ProductionScheme)
			{
				Debug.LogError("Wrong reward type!");
				return;
			}
			if (item == null)
			{
				Debug.LogError("Item is null. Type: " + this.erewardType_0.ToString());
				return;
			}
			GameObject gameObject = this._unlockRewardIcon.gameObject;
			erewardType = this.erewardType_0;
			gameObject.SetActive(erewardType == ERewardType.AssortmentUnlock || erewardType == ERewardType.ProductionScheme);
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._name.text = text2;
			this._count.text = text3;
			if (this._itemTypeName)
			{
				erewardType = this.erewardType_0;
				if (erewardType != ERewardType.AssortmentUnlock)
				{
					if (erewardType != ERewardType.ProductionScheme)
					{
						this._itemTypeName.text = text;
					}
					else
					{
						string arg = ((EAreaType)int.Parse(reward.traderId)).LocalizeAreaName();
						this._itemTypeName.text = string.Format(text, arg, reward.loyaltyLevel);
					}
				}
				else
				{
					string arg2 = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[reward.traderId].Nickname.Localized(null);
					this._itemTypeName.text = string.Format(text, arg2, reward.loyaltyLevel);
				}
			}
			this.ItemIcon = ItemViewFactory.LoadItemIcon(item, 1, false);
			if (this.ItemIcon == null)
			{
				Debug.LogError("Item icon on " + item.Name.Localized(null) + " is null!");
				return;
			}
			this.method_4(reward.findInRaid);
			if (this.ItemIcon.Sprite != null)
			{
				if (base.IconLoader != null)
				{
					base.IconLoader.SetActive(this.ItemIcon.Sprite == null);
				}
				base.MainImage.sprite = this.ItemIcon.Sprite;
				return;
			}
			base.Show(item, new Action<bool, PointerEventData>(ItemWideView.Class3085.class3085_0.method_0), null);
		}

		// Token: 0x0600F385 RID: 62341 RVA: 0x005E01DC File Offset: 0x005DE3DC
		public void method_3(QuestRewardDataClass reward)
		{
			ERewardType erewardType = this.erewardType_0;
			if (erewardType == ERewardType.AssortmentUnlock)
			{
				BackendConfigSettingsClass.TraderSettings traderSettings = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[reward.traderId];
				this.string_0 = string.Format((this.erewardType_0.ToString() + "Reward/Description").Localized(null), string.Concat(new string[]
				{
					traderSettings.Nickname.Localized(null),
					" (",
					reward.loyaltyLevel.ToString(),
					"LL".Localized(null),
					")"
				}));
				return;
			}
			if (erewardType != ERewardType.ProductionScheme)
			{
				this.string_0 = (this.erewardType_0.ToString() + "Reward/Description").Localized(null);
				return;
			}
			EAreaType type = (EAreaType)int.Parse(reward.traderId);
			this.string_0 = string.Format((this.erewardType_0.ToString() + "Reward/Description").Localized(null), string.Concat(new string[]
			{
				type.LocalizeAreaName(),
				" (",
				reward.loyaltyLevel.ToString(),
				" ",
				"LEVEL".Localized(null),
				")"
			}));
			this._unlockRewardIcon.sprite = this._schemeUnlockSprite;
		}

		// Token: 0x0600F386 RID: 62342 RVA: 0x0021BC46 File Offset: 0x00219E46
		public void method_4(bool state)
		{
			if (this._foundInRaid == null)
			{
				return;
			}
			this._foundInRaid.SetActive(state);
		}

		// Token: 0x0600F387 RID: 62343 RVA: 0x005E0344 File Offset: 0x005DE544
		public override void UpdateScale()
		{
			if (!base.MainImage.gameObject.activeSelf)
			{
				return;
			}
			RectTransform rectTransform = base.MainImage.rectTransform;
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.offsetMin = new Vector2(0f, 0f);
			rectTransform.offsetMax = new Vector2(0f, 0f);
			base.MainImage.transform.localScale = Vector3.one;
		}

		// Token: 0x0600F388 RID: 62344 RVA: 0x0021BC63 File Offset: 0x00219E63
		public void method_5()
		{
			if (!(this.simpleTooltip_0 == null) && this.simpleTooltip_0.gameObject.activeSelf && this.bool_0)
			{
				this.simpleTooltip_0.Close();
				this.bool_0 = false;
				return;
			}
		}

		// Token: 0x0600F389 RID: 62345 RVA: 0x005E03D8 File Offset: 0x005DE5D8
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 == null)
			{
				return;
			}
			this.simpleTooltip_0.Show(this.string_0, null, 0f, null);
			this.bool_0 = true;
		}

		// Token: 0x0600F38A RID: 62346 RVA: 0x0021BCA0 File Offset: 0x00219EA0
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.method_5();
		}

		// Token: 0x0600F38B RID: 62347 RVA: 0x0021BCA8 File Offset: 0x00219EA8
		public void OnDisable()
		{
			this.method_5();
		}

		// Token: 0x0400BA5F RID: 47711
		[SerializeField]
		private TMP_Text _name;

		// Token: 0x0400BA60 RID: 47712
		[SerializeField]
		private TMP_Text _itemTypeName;

		// Token: 0x0400BA61 RID: 47713
		[SerializeField]
		private TMP_Text _count;

		// Token: 0x0400BA62 RID: 47714
		[SerializeField]
		private Image _unlockRewardIcon;

		// Token: 0x0400BA63 RID: 47715
		[SerializeField]
		private GameObject _foundInRaid;

		// Token: 0x0400BA64 RID: 47716
		[SerializeField]
		private Sprite _schemeUnlockSprite;

		// Token: 0x0400BA65 RID: 47717
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400BA66 RID: 47718
		private ERewardType erewardType_0;

		// Token: 0x0400BA67 RID: 47719
		private string string_0;

		// Token: 0x0400BA68 RID: 47720
		private bool bool_0;

		// Token: 0x020035DE RID: 13790
		[CompilerGenerated]
		[Serializable]
		public class Class3085
		{
			// Token: 0x06014FD0 RID: 85968 RVA: 0x0025C030 File Offset: 0x0025A230
			public void method_0(bool _, PointerEventData _)
			{
			}

			// Token: 0x04011B45 RID: 72517
			public static readonly ItemWideView.Class3085 class3085_0 = new ItemWideView.Class3085();

			// Token: 0x04011B46 RID: 72518
			public static Action<bool, PointerEventData> action_0;
		}
	}
}
