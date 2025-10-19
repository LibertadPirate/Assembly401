using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Hideout
{
	// Token: 0x020009D7 RID: 2519
	public class HideoutCustomizationCell : Tab
	{
		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x0600526B RID: 21099 RVA: 0x001AEF53 File Offset: 0x001AD153
		// (set) Token: 0x0600526C RID: 21100 RVA: 0x001AEF5B File Offset: 0x001AD15B
		public bool IsLocked { get; set; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x0600526D RID: 21101 RVA: 0x001AEF64 File Offset: 0x001AD164
		// (set) Token: 0x0600526E RID: 21102 RVA: 0x001AEF6C File Offset: 0x001AD16C
		public Dictionary<HideoutCustomizationOffer, Slot> OfferSlotAssociations { get; set; }

		// Token: 0x0600526F RID: 21103 RVA: 0x003D4908 File Offset: 0x003D2B08
		public void Show(Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociations, Sprite sprite = null, string cellName = null, bool isLocked = false, int? cellNumber = null)
		{
			this.OfferSlotAssociations = offerSlotAssociations;
			if (this._cellNumberObject != null)
			{
				this._cellNumberText.text = ((cellNumber != null) ? cellNumber.Value.ToString() : "-1");
				this._cellNumberObject.SetActive(cellNumber != null);
			}
			if (sprite != null)
			{
				if (this._imageIdle != null)
				{
					this._imageIdle.sprite = sprite;
				}
				if (this._imageSelected != null)
				{
					this._imageSelected.sprite = sprite;
				}
			}
			if (!cellName.IsNullOrEmpty<char>())
			{
				this._name.text = cellName;
			}
			this.SetLocked(isLocked);
			this.method_2();
			this.method_4();
			this.taskConditionsTooltip_0 = ItemUiContext.Instance.TaskConditionsTooltip;
			base.gameObject.SetActive(true);
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x003D49E8 File Offset: 0x003D2BE8
		public void method_1()
		{
			if (this.OfferSlotAssociations.Count > 0 && !(this._slotsNumberText == null))
			{
				foreach (KeyValuePair<HideoutCustomizationOffer, Slot> keyValuePair in this.OfferSlotAssociations)
				{
					HideoutCustomizationOffer hideoutCustomizationOffer;
					Slot slot;
					keyValuePair.Deconstruct(out hideoutCustomizationOffer, out slot);
					Slot slot2 = slot;
					if (slot2 != null)
					{
						slot2.OnAddOrRemoveItem -= this.method_3;
					}
				}
				return;
			}
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x003D4A78 File Offset: 0x003D2C78
		public void method_2()
		{
			if (this.OfferSlotAssociations.Count > 0 && !(this._slotsNumberText == null))
			{
				foreach (KeyValuePair<HideoutCustomizationOffer, Slot> keyValuePair in this.OfferSlotAssociations)
				{
					HideoutCustomizationOffer hideoutCustomizationOffer;
					Slot slot;
					keyValuePair.Deconstruct(out hideoutCustomizationOffer, out slot);
					Slot slot2 = slot;
					if (slot2 != null)
					{
						slot2.OnAddOrRemoveItem += this.method_3;
					}
				}
				return;
			}
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x001AEF75 File Offset: 0x001AD175
		public void method_3(Item _)
		{
			this.method_4();
		}

		// Token: 0x06005273 RID: 21107 RVA: 0x001AEF7D File Offset: 0x001AD17D
		public override void Init(GInterface486 controller)
		{
			base.Init(controller);
			this.Hover(false);
			this.UpdateVisual(false, false);
			this.SetShaded(false);
		}

		// Token: 0x06005274 RID: 21108 RVA: 0x001AEF9C File Offset: 0x001AD19C
		public override void Select(bool sendCallback = true, bool uiOnly = false)
		{
			base.Select(sendCallback, uiOnly);
			if (this._cellNumberObject != null)
			{
				this._cellNumberImage.sprite = this._cellNumberSelectedSprite;
			}
			this.SetShaded(false);
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x003D4B08 File Offset: 0x003D2D08
		public override Task<bool> Deselect()
		{
			HideoutCustomizationCell.Struct187 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.hideoutCustomizationCell_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutCustomizationCell.Struct187>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06005276 RID: 21110 RVA: 0x003D4B4C File Offset: 0x003D2D4C
		public override void OnPointerEnter(PointerEventData eventData)
		{
			HideoutCustomizationOffer key = this.OfferSlotAssociations.First<KeyValuePair<HideoutCustomizationOffer, Slot>>().Key;
			if (this.IsLocked)
			{
				if (this.OfferSlotAssociations.Count > 0 && key.QuestStatus != EQuestStatus.Success)
				{
					this.taskConditionsTooltip_0.Show((key is HideoutCustomizationGlobalOffer) ? key.Title : this._name.text, key.ProgressCheckers, key.Conditions[EQuestStatus.AvailableForFinish], key.QuestStatus == EQuestStatus.Success);
				}
			}
			else if (key is HideoutCustomizationGlobalOffer)
			{
				this.taskConditionsTooltip_0.Show(key.Title, null, null, true);
			}
			if (!this.Interactable)
			{
				return;
			}
			base.OnPointerEnter(eventData);
			if (this.bool_1)
			{
				this.Shade(false);
			}
		}

		// Token: 0x06005277 RID: 21111 RVA: 0x001AEFCC File Offset: 0x001AD1CC
		public override void OnPointerExit(PointerEventData eventData)
		{
			this.taskConditionsTooltip_0.Close();
			if (!this.Interactable)
			{
				return;
			}
			base.OnPointerExit(eventData);
			if (this.bool_1)
			{
				this.Shade(true);
			}
		}

		// Token: 0x06005278 RID: 21112 RVA: 0x001AEFF8 File Offset: 0x001AD1F8
		public override void HandlePointerClick(bool isSelectedNow)
		{
			if (!this.Interactable)
			{
				return;
			}
			base.HandlePointerClick(isSelectedNow);
		}

		// Token: 0x06005279 RID: 21113 RVA: 0x003D4C0C File Offset: 0x003D2E0C
		public void SetLocked(bool isLocked)
		{
			this.IsLocked = isLocked;
			this._lockedImage.gameObject.SetActive(isLocked);
			this._lockedBorderImage.gameObject.SetActive(isLocked);
			if (this._name != null)
			{
				this._name.gameObject.SetActive(!isLocked);
			}
			if (this._slotsNumberText != null)
			{
				this._slotsNumberText.gameObject.SetActive(!isLocked);
			}
			this.vmethod_0(!isLocked);
		}

		// Token: 0x0600527A RID: 21114 RVA: 0x001AF00A File Offset: 0x001AD20A
		public void SetShaded(bool shaded)
		{
			if (this.IsLocked)
			{
				return;
			}
			this.bool_1 = shaded;
			this.Shade(this.bool_1);
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x001AF028 File Offset: 0x001AD228
		public void Shade(bool shade)
		{
			this._canvasGroup.alpha = (shade ? 0.7f : 1f);
		}

		// Token: 0x0600527C RID: 21116 RVA: 0x003D4C90 File Offset: 0x003D2E90
		public void method_4()
		{
			if (this.OfferSlotAssociations.Count > 0 && this._slotsNumberText != null)
			{
				int num = this.OfferSlotAssociations.Values.Count(new Func<Slot, bool>(HideoutCustomizationCell.Class726.class726_0.method_0));
				this._slotsNumberText.text = string.Format("{0} / {1}", num, this.OfferSlotAssociations.Values.Count);
			}
		}

		// Token: 0x0600527D RID: 21117 RVA: 0x001AF044 File Offset: 0x001AD244
		public void Close()
		{
			this.method_1();
			this.taskConditionsTooltip_0.Close();
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x001AF05F File Offset: 0x001AD25F
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_5()
		{
			return base.Deselect();
		}

		// Token: 0x040048E2 RID: 18658
		[Space(10f)]
		[SerializeField]
		private Image _imageIdle;

		// Token: 0x040048E3 RID: 18659
		[SerializeField]
		private Image _imageSelected;

		// Token: 0x040048E4 RID: 18660
		[SerializeField]
		private TMP_Text _name;

		// Token: 0x040048E5 RID: 18661
		[Space(10f)]
		[SerializeField]
		private Image _lockedImage;

		// Token: 0x040048E6 RID: 18662
		[SerializeField]
		private Image _lockedBorderImage;

		// Token: 0x040048E7 RID: 18663
		[Space(10f)]
		[SerializeField]
		private GameObject _cellNumberObject;

		// Token: 0x040048E8 RID: 18664
		[SerializeField]
		private Image _cellNumberImage;

		// Token: 0x040048E9 RID: 18665
		[SerializeField]
		private Sprite _cellNumberIdleSprite;

		// Token: 0x040048EA RID: 18666
		[SerializeField]
		private Sprite _cellNumberSelectedSprite;

		// Token: 0x040048EB RID: 18667
		[SerializeField]
		private TMP_Text _cellNumberText;

		// Token: 0x040048EC RID: 18668
		[Space(10f)]
		[SerializeField]
		private TMP_Text _slotsNumberText;

		// Token: 0x040048ED RID: 18669
		private TaskConditionsTooltip taskConditionsTooltip_0;

		// Token: 0x040048EE RID: 18670
		private bool bool_1;

		// Token: 0x040048EF RID: 18671
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x040048F0 RID: 18672
		[CompilerGenerated]
		private Dictionary<HideoutCustomizationOffer, Slot> dictionary_0;

		// Token: 0x02002626 RID: 9766
		[CompilerGenerated]
		[Serializable]
		public class Class726
		{
			// Token: 0x060118D0 RID: 71888 RVA: 0x002369D9 File Offset: 0x00234BD9
			public bool method_0(Slot s)
			{
				return s != null && s.ContainedItem != null;
			}

			// Token: 0x0400DF8B RID: 57227
			public static readonly HideoutCustomizationCell.Class726 class726_0 = new HideoutCustomizationCell.Class726();

			// Token: 0x0400DF8C RID: 57228
			public static Func<Slot, bool> func_0;
		}
	}
}
