using System;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E03 RID: 7683
	public class FuelSelectionCell : ItemSelectionCell
	{
		// Token: 0x17002841 RID: 10305
		// (get) Token: 0x0600EB96 RID: 60310 RVA: 0x002156EC File Offset: 0x002138EC
		public override EContextPriorDirection Direction
		{
			get
			{
				return EContextPriorDirection.RightUpDown;
			}
		}

		// Token: 0x17002842 RID: 10306
		// (get) Token: 0x0600EB97 RID: 60311 RVA: 0x002156EF File Offset: 0x002138EF
		public ResourceComponent ResourceComponent_0
		{
			get
			{
				Item currentItem = this.CurrentItem;
				if (currentItem == null)
				{
					return null;
				}
				return currentItem.GetItemComponent<ResourceComponent>();
			}
		}

		// Token: 0x0600EB98 RID: 60312 RVA: 0x00215702 File Offset: 0x00213902
		public override void Awake()
		{
			base.Awake();
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this._timePanel.GetOrAddComponent<HoverTrigger>().Init(new Action<PointerEventData>(this.method_8), new Action<PointerEventData>(this.method_9));
		}

		// Token: 0x0600EB99 RID: 60313 RVA: 0x00215742 File Offset: 0x00213942
		public void Show([CanBeNull] Item currentSelectedItem, IHideoutConsumer consumer, Func<Item, bool> selectionChecker, Action<Item> selectionHandler)
		{
			this.iHideoutConsumer = consumer;
			base.SelectingItems = this.iHideoutConsumer.Slots.Filters;
			base.Show(currentSelectedItem, selectionChecker, selectionHandler);
		}

		// Token: 0x0600EB9A RID: 60314 RVA: 0x0021576B File Offset: 0x0021396B
		public override void SetItem(Item item)
		{
			this.method_5(item);
			base.SetItem(item);
			this.method_6();
		}

		// Token: 0x0600EB9B RID: 60315 RVA: 0x00215781 File Offset: 0x00213981
		public void SetProductionState(EProductionState productionState)
		{
			this.eproductionState_0 = productionState;
			this.method_6();
		}

		// Token: 0x0600EB9C RID: 60316 RVA: 0x005BEBE8 File Offset: 0x005BCDE8
		public void method_5(Item selectedItem)
		{
			bool flag = selectedItem == null || this.iHideoutConsumer.Changeable;
			this._lockIcon.gameObject.SetActive(!flag);
			base.DropdownButton.gameObject.SetActive(flag);
		}

		// Token: 0x0600EB9D RID: 60317 RVA: 0x005BEC2C File Offset: 0x005BCE2C
		public void method_6()
		{
			ResourceComponent resourceComponent_ = this.ResourceComponent_0;
			this._details.text = this.method_7(resourceComponent_);
			float num = (resourceComponent_ != null) ? resourceComponent_.Value : 0f;
			bool flag = num > Mathf.Epsilon;
			if (resourceComponent_ != null)
			{
				if (this._noFuelPanel != null)
				{
					this._noFuelPanel.SetActive(!flag);
				}
				this._timePanel.SetActive(flag && this.eproductionState_0 != EProductionState.Error);
				if (flag)
				{
					int num2 = Mathf.FloorToInt(num / this.iHideoutConsumer.Consumption);
					string arg = "s";
					if (num2 >= 60)
					{
						num2 = Mathf.FloorToInt((float)num2 / 60f);
						arg = "m";
						if (num2 >= 60)
						{
							num2 = Mathf.FloorToInt((float)num2 / 60f);
							arg = "h";
						}
					}
					this._timeText.text = string.Format("{0}{1}", num2, arg);
				}
			}
			else
			{
				if (this._noFuelPanel != null)
				{
					this._noFuelPanel.SetActive(false);
				}
				this._timePanel.SetActive(false);
			}
			this.float_0 = num;
		}

		// Token: 0x0600EB9E RID: 60318 RVA: 0x005BED4C File Offset: 0x005BCF4C
		public override string GetDetails(Item item)
		{
			ResourceComponent itemComponent = item.GetItemComponent<ResourceComponent>();
			if (itemComponent == null)
			{
				return string.Empty;
			}
			return this.method_7(itemComponent);
		}

		// Token: 0x0600EB9F RID: 60319 RVA: 0x005BED70 File Offset: 0x005BCF70
		public string method_7(ResourceComponent resourceHolderItem)
		{
			int num = 0;
			float num2 = 100f;
			Color color = this._noItemDetailsColor;
			if (resourceHolderItem != null)
			{
				num = Mathf.CeilToInt(resourceHolderItem.Value);
				num2 = resourceHolderItem.MaxResource;
				color = (((float)num > this._lowCountLevel) ? this._defaultDetailsColor : this._lowCountDetailsColor);
			}
			return string.Format("<color={0}><b>{1}</b>/{2}</color>", color.GetRichTextColor(), num, num2);
		}

		// Token: 0x0600EBA0 RID: 60320 RVA: 0x00215790 File Offset: 0x00213990
		public void Update()
		{
			if (this.float_0 > 0f && this.ResourceComponent_0 != null)
			{
				if (!this.ResourceComponent_0.Value.ApproxEquals(this.float_0))
				{
					this.method_6();
				}
				return;
			}
		}

		// Token: 0x0600EBA1 RID: 60321 RVA: 0x002157C6 File Offset: 0x002139C6
		public override void Close()
		{
			this.simpleTooltip_0.Close();
			base.Close();
		}

		// Token: 0x0600EBA3 RID: 60323 RVA: 0x005BEDD8 File Offset: 0x005BCFD8
		[CompilerGenerated]
		public void method_8(PointerEventData arg)
		{
			if (this.iHideoutConsumer.ConsumptionReduction.ZeroOrNegative())
			{
				return;
			}
			this.simpleTooltip_0.Show(string.Format("Consumption reduced by {0:0.##%}".Localized(null), this.iHideoutConsumer.ConsumptionReduction), null, 0f, null);
		}

		// Token: 0x0600EBA4 RID: 60324 RVA: 0x002157EC File Offset: 0x002139EC
		[CompilerGenerated]
		public void method_9(PointerEventData arg)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0400B347 RID: 45895
		[SerializeField]
		private TextMeshProUGUI _details;

		// Token: 0x0400B348 RID: 45896
		[SerializeField]
		private Color _defaultDetailsColor;

		// Token: 0x0400B349 RID: 45897
		[SerializeField]
		private Color _lowCountDetailsColor;

		// Token: 0x0400B34A RID: 45898
		[SerializeField]
		private Color _noItemDetailsColor;

		// Token: 0x0400B34B RID: 45899
		[SerializeField]
		private float _lowCountLevel = 10f;

		// Token: 0x0400B34C RID: 45900
		[SerializeField]
		private GameObject _noFuelPanel;

		// Token: 0x0400B34D RID: 45901
		[SerializeField]
		private GameObject _timePanel;

		// Token: 0x0400B34E RID: 45902
		[SerializeField]
		private TextMeshProUGUI _timeText;

		// Token: 0x0400B34F RID: 45903
		[SerializeField]
		private Image _lockIcon;

		// Token: 0x0400B350 RID: 45904
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B351 RID: 45905
		private float float_0;

		// Token: 0x0400B352 RID: 45906
		private IHideoutConsumer iHideoutConsumer;

		// Token: 0x0400B353 RID: 45907
		private EProductionState eproductionState_0;
	}
}
