using System;
using System.Collections.Generic;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;

namespace UI.Hideout
{
	// Token: 0x020009D8 RID: 2520
	public abstract class HideoutCustomizationOptionsPanel : UIElement
	{
		// Token: 0x06005280 RID: 21120 RVA: 0x001AF067 File Offset: 0x001AD267
		public GameObject CreateNewCellsRowIfNeeded(GameObject currentCellsRow)
		{
			if (currentCellsRow == null || currentCellsRow.transform.childCount >= 5)
			{
				currentCellsRow = UnityEngine.Object.Instantiate<GameObject>(this._cellsRowContainerTemplate, this._allCellsContainer.transform);
				currentCellsRow.SetActive(true);
			}
			return currentCellsRow;
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x003D4D1C File Offset: 0x003D2F1C
		public HideoutCustomizationCell CreateCell(Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociations, GameObject currentCellsRow, string spriteId, string areaName, bool isLocked, int? cellNumber = null)
		{
			Sprite sprite = this._icons.GetSprite(spriteId);
			HideoutCustomizationCell hideoutCustomizationCell = UnityEngine.Object.Instantiate<HideoutCustomizationCell>(this._cellTemplate, currentCellsRow.transform);
			hideoutCustomizationCell.Init(new HideoutCustomizationOptionsPanel.Class3062(this, hideoutCustomizationCell));
			hideoutCustomizationCell.Show(offerSlotAssociations, sprite, areaName, isLocked, cellNumber);
			this._cells.Add(hideoutCustomizationCell);
			return hideoutCustomizationCell;
		}

		// Token: 0x06005282 RID: 21122 RVA: 0x003D4D70 File Offset: 0x003D2F70
		public virtual void OnCellSelected(HideoutCustomizationCell selectedCell)
		{
			foreach (HideoutCustomizationCell hideoutCustomizationCell in this._cells)
			{
				if (!(hideoutCustomizationCell == selectedCell))
				{
					hideoutCustomizationCell.SetShaded(true);
				}
			}
		}

		// Token: 0x06005283 RID: 21123 RVA: 0x003D4DD0 File Offset: 0x003D2FD0
		public void CreateTabGroup(Tab initialTab)
		{
			if (this._cells.Count <= 0)
			{
				return;
			}
			Tab[] tabs = this._cells.ToArray();
			this.gclass3808_0 = new GClass3808(tabs, initialTab, false);
			this.gclass3808_0.Show(initialTab, true);
		}

		// Token: 0x06005284 RID: 21124 RVA: 0x003D4E14 File Offset: 0x003D3014
		public override void Close()
		{
			foreach (HideoutCustomizationCell hideoutCustomizationCell in this._cells)
			{
				if (hideoutCustomizationCell != null)
				{
					hideoutCustomizationCell.Close();
				}
			}
			this._allCellsContainer.DestroyAllChildren(false);
			base.Close();
		}

		// Token: 0x06005285 RID: 21125 RVA: 0x001AF0A2 File Offset: 0x001AD2A2
		public HideoutCustomizationOptionsPanel()
		{
		}

		// Token: 0x040048F1 RID: 18673
		private const int int_0 = 5;

		// Token: 0x040048F2 RID: 18674
		[SerializeField]
		private HideoutCustomizationCell _cellTemplate;

		// Token: 0x040048F3 RID: 18675
		[SerializeField]
		private GameObject _cellsRowContainerTemplate;

		// Token: 0x040048F4 RID: 18676
		[SerializeField]
		protected GameObject _allCellsContainer;

		// Token: 0x040048F5 RID: 18677
		[SerializeField]
		protected TMP_Text _header;

		// Token: 0x040048F6 RID: 18678
		protected HideoutCustomizationIcons _icons;

		// Token: 0x040048F7 RID: 18679
		private GClass3808 gclass3808_0;

		// Token: 0x040048F8 RID: 18680
		protected List<HideoutCustomizationCell> _cells = new List<HideoutCustomizationCell>();

		// Token: 0x040048F9 RID: 18681
		protected Action<HideoutCustomizationOffer> _slotClickHandler;

		// Token: 0x040048FA RID: 18682
		private GClass2421 gclass2421_0;

		// Token: 0x02002628 RID: 9768
		public class Class3062 : GClass3799
		{
			// Token: 0x060118D3 RID: 71891 RVA: 0x002369F7 File Offset: 0x00234BF7
			public Class3062(HideoutCustomizationOptionsPanel screen, HideoutCustomizationCell selfCell)
			{
				this.HideoutCustomizationOptionsPanel_0 = screen;
				this.HideoutCustomizationCell_0 = selfCell;
			}

			// Token: 0x060118D4 RID: 71892 RVA: 0x00236A0D File Offset: 0x00234C0D
			public override void Show()
			{
				this.HideoutCustomizationOptionsPanel_0.OnCellSelected(this.HideoutCustomizationCell_0);
			}

			// Token: 0x0400DF91 RID: 57233
			[NonSerialized]
			public HideoutCustomizationOptionsPanel HideoutCustomizationOptionsPanel_0;

			// Token: 0x0400DF92 RID: 57234
			[NonSerialized]
			public HideoutCustomizationCell HideoutCustomizationCell_0;
		}
	}
}
