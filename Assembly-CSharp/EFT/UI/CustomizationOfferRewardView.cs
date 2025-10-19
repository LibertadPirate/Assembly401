using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EEC RID: 7916
	public class CustomizationOfferRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F37C RID: 62332 RVA: 0x005DFCC8 File Offset: 0x005DDEC8
		public void Show(QuestRewardDataClass reward)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			GClass3672 anyCustomizationItem = Singleton<CustomizationSolverClass>.Instance.GetAnyCustomizationItem(reward.target);
			if (anyCustomizationItem == null)
			{
				Debug.LogError("Can't get customization item with id " + reward.target);
				return;
			}
			this.string_0 = (ERewardType.CustomizationDirect.ToString() + "Reward/Description").Localized(null);
			if (!(anyCustomizationItem is GClass3682))
			{
				if (!(anyCustomizationItem is GClass3679))
				{
					this.gclass3685_0 = new GClass3685(anyCustomizationItem.Id.GetHashCode());
				}
				else
				{
					Sprite hideoutCustomizationIcon = EFTHardSettings.Instance.StaticIcons.GetHideoutCustomizationIcon(anyCustomizationItem.Name);
					this.gclass3685_0 = new GClass3685(anyCustomizationItem.Id.GetHashCode());
					this.gclass3685_0.Sprite = hideoutCustomizationIcon;
				}
			}
			else
			{
				GClass3677 clothing = this.method_1(reward);
				Rect rect = this._icon.rectTransform.rect;
				this.gclass3685_0 = Singleton<GClass925>.Instance.GetIcon(clothing, new XYCellSizeStruct((int)rect.width, (int)rect.height));
				this.string_0 = (ERewardType.CustomizationOffer.ToString() + "Reward/Description").Localized(null);
			}
			if (this.gclass3685_0.Sprite == null)
			{
				this.method_0().HandleExceptions();
			}
			else
			{
				this._icon.sprite = this.gclass3685_0.Sprite;
			}
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			if (this._rewardTypeName != null)
			{
				this._rewardTypeName.text = text;
			}
			this._suitName.text = text2;
			base.ShowGameObject();
		}

		// Token: 0x0600F37D RID: 62333 RVA: 0x005DFE88 File Offset: 0x005DE088
		public Task method_0()
		{
			CustomizationOfferRewardView.Struct1124 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.customizationOfferRewardView_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CustomizationOfferRewardView.Struct1124>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F37E RID: 62334 RVA: 0x005DFECC File Offset: 0x005DE0CC
		public GClass3677 method_1(QuestRewardDataClass reward)
		{
			CustomizationSolverClass instance = Singleton<CustomizationSolverClass>.Instance;
			GClass3682 suite = instance.GetSuite(reward.target);
			if (suite == null)
			{
				Debug.LogError("Can't get suit with id " + reward.target);
				return null;
			}
			GClass3677 item = instance.GetItem(suite.MainBodyPartItem);
			if (item == null)
			{
				Debug.LogError("Can't get clothing with suit id " + reward.target);
				return null;
			}
			return item;
		}

		// Token: 0x0600F37F RID: 62335 RVA: 0x005DFF34 File Offset: 0x005DE134
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Show(this.string_0.Localized(null), null, 0f, null);
			}
		}

		// Token: 0x0600F380 RID: 62336 RVA: 0x0021BC11 File Offset: 0x00219E11
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null && this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400BA58 RID: 47704
		[SerializeField]
		private TMP_Text _suitName;

		// Token: 0x0400BA59 RID: 47705
		[SerializeField]
		private TMP_Text _rewardTypeName;

		// Token: 0x0400BA5A RID: 47706
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BA5B RID: 47707
		[SerializeField]
		private GameObject _iconLoader;

		// Token: 0x0400BA5C RID: 47708
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400BA5D RID: 47709
		private GClass3685 gclass3685_0;

		// Token: 0x0400BA5E RID: 47710
		private string string_0;
	}
}
