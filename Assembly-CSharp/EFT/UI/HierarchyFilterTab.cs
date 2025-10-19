using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EA6 RID: 7846
	public class HierarchyFilterTab : FilterTab
	{
		// Token: 0x170028F3 RID: 10483
		// (get) Token: 0x0600F1DC RID: 61916 RVA: 0x0021A739 File Offset: 0x00218939
		// (set) Token: 0x0600F1DD RID: 61917 RVA: 0x0021A741 File Offset: 0x00218941
		public IEnumerable<Tab> SubTabs { get; set; }

		// Token: 0x0600F1DE RID: 61918 RVA: 0x0021A74A File Offset: 0x0021894A
		public void Init(IEnumerable<Tab> subTabs)
		{
			this.SubTabs = subTabs;
			this._subgroupArrow.color = this._normalArrowColor;
		}

		// Token: 0x0600F1DF RID: 61919 RVA: 0x005D8D80 File Offset: 0x005D6F80
		public void Init(HierarchyFilterTab parent)
		{
			this.hierarchyFilterTab_0 = parent;
			if (parent == null)
			{
				return;
			}
			this._normalSprite = this._subtabNormal;
			this._hoverSprite = this._subtabHover;
			base.GetComponent<LayoutElement>().minWidth = 37f;
			Image component = this._normalVersion.GetComponent<Image>();
			component.sprite = this._normalSprite;
			this._normalVersion.GetComponent<RectTransform>().sizeDelta = new Vector2(component.preferredWidth, component.preferredHeight);
			Image component2 = this._selectedVersion.GetComponent<Image>();
			component2.sprite = this._subtabSelected;
			RectTransform component3 = this._selectedVersion.GetComponent<RectTransform>();
			component3.sizeDelta = new Vector2(component2.preferredWidth, component2.preferredHeight);
			component3.anchoredPosition = new Vector2(1f, component3.anchoredPosition.y);
			this.Init(new Tab[0]);
		}

		// Token: 0x0600F1E0 RID: 61920 RVA: 0x005D8E64 File Offset: 0x005D7064
		public override void Select(bool sendCallback = true, bool uiOnly = true)
		{
			HierarchyFilterTab hierarchyFilterTab = this.hierarchyFilterTab_0;
			while (hierarchyFilterTab != null)
			{
				hierarchyFilterTab.UpdateVisual(true, uiOnly);
				hierarchyFilterTab = hierarchyFilterTab.hierarchyFilterTab_0;
			}
			this.UpdateVisual(true, false);
			if (sendCallback)
			{
				GInterface486 controller = this.Controller;
				if (controller == null)
				{
					return;
				}
				controller.Show();
			}
		}

		// Token: 0x0600F1E1 RID: 61921 RVA: 0x005D8EB0 File Offset: 0x005D70B0
		public override void Hover(bool isHovered)
		{
			base.Hover(isHovered);
			if (this.hierarchyFilterTab_0 != null)
			{
				this.hierarchyFilterTab_0.Hover(isHovered);
			}
			this._subgroupArrow.gameObject.SetActive(isHovered && this.Interactable && this.SubTabs != null && this.SubTabs.Count<Tab>() > 0);
		}

		// Token: 0x0600F1E2 RID: 61922 RVA: 0x0021A764 File Offset: 0x00218964
		public override void UpdateVisual(bool selected, bool uiOnly = false)
		{
			base.UpdateVisual(selected, uiOnly);
			this._subgroupArrow.color = (selected ? this._selectedArrowColor : this._normalArrowColor);
		}

		// Token: 0x0600F1E3 RID: 61923 RVA: 0x005D8F14 File Offset: 0x005D7114
		public override Task<bool> Deselect()
		{
			HierarchyFilterTab.Struct1114 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.hierarchyFilterTab_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HierarchyFilterTab.Struct1114>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B87A RID: 47226
		[SerializeField]
		private Sprite _subtabNormal;

		// Token: 0x0400B87B RID: 47227
		[SerializeField]
		private Sprite _subtabHover;

		// Token: 0x0400B87C RID: 47228
		[SerializeField]
		private Sprite _subtabSelected;

		// Token: 0x0400B87D RID: 47229
		[SerializeField]
		private Image _subgroupArrow;

		// Token: 0x0400B87E RID: 47230
		[SerializeField]
		private Color _normalArrowColor = new Color(1f, 1f, 1f, 0.5f);

		// Token: 0x0400B87F RID: 47231
		[SerializeField]
		private Color _selectedArrowColor = new Color(1f, 1f, 1f, 1f);

		// Token: 0x0400B880 RID: 47232
		private HierarchyFilterTab hierarchyFilterTab_0;

		// Token: 0x0400B881 RID: 47233
		[CompilerGenerated]
		private IEnumerable<Tab> ienumerable_0;
	}
}
