using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E06 RID: 7686
	public class ResourceSelectionCell : ItemSelectionCell
	{
		// Token: 0x17002848 RID: 10312
		// (get) Token: 0x0600EBC1 RID: 60353 RVA: 0x00215A5C File Offset: 0x00213C5C
		public ResourceComponent ResourceComponent_0
		{
			get
			{
				return this.CurrentItem.GetItemComponent<ResourceComponent>();
			}
		}

		// Token: 0x0600EBC2 RID: 60354 RVA: 0x00215A69 File Offset: 0x00213C69
		public void Show(Item currentSelectedItem, IEnumerable<MongoID> filters, Func<Item, bool> selectionChecker, Action<Item> selectionHandler)
		{
			base.SelectingItems = filters;
			base.Show(currentSelectedItem, selectionChecker, selectionHandler);
		}

		// Token: 0x0600EBC3 RID: 60355 RVA: 0x00215A7C File Offset: 0x00213C7C
		public override void SetItem(Item item)
		{
			base.SetItem(item);
			this.method_5();
		}

		// Token: 0x0600EBC4 RID: 60356 RVA: 0x005BEFF4 File Offset: 0x005BD1F4
		public void method_5()
		{
			ResourceComponent resourceComponent_ = this.ResourceComponent_0;
			this._details.text = this.method_6(resourceComponent_);
			this.int_0 = Mathf.CeilToInt((resourceComponent_ != null) ? resourceComponent_.Value : 0f);
		}

		// Token: 0x0600EBC5 RID: 60357 RVA: 0x005BF038 File Offset: 0x005BD238
		public override string GetDetails(Item item)
		{
			ResourceComponent itemComponent = item.GetItemComponent<ResourceComponent>();
			if (itemComponent == null)
			{
				return string.Empty;
			}
			return this.method_6(itemComponent);
		}

		// Token: 0x0600EBC6 RID: 60358 RVA: 0x005BF05C File Offset: 0x005BD25C
		public string method_6(ResourceComponent resourceHolder)
		{
			int num = 0;
			float num2 = 100f;
			if (resourceHolder != null)
			{
				num = (int)resourceHolder.Value;
				num2 = resourceHolder.MaxResource;
			}
			return string.Format("<color={0}><b>{1}</b>/{2}</color>", this._defaultDetailsColor.GetRichTextColor(), num, num2);
		}

		// Token: 0x0600EBC7 RID: 60359 RVA: 0x00215A8B File Offset: 0x00213C8B
		public void Update()
		{
			if (this.int_0 > 0 && this.ResourceComponent_0 != null)
			{
				if (Mathf.CeilToInt(this.ResourceComponent_0.Value) != this.int_0)
				{
					this.method_5();
				}
				return;
			}
		}

		// Token: 0x0400B36B RID: 45931
		[SerializeField]
		private TextMeshProUGUI _details;

		// Token: 0x0400B36C RID: 45932
		[SerializeField]
		private Color _defaultDetailsColor;

		// Token: 0x0400B36D RID: 45933
		private int int_0;
	}
}
