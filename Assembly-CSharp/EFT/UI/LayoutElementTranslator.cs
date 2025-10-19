using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F3A RID: 7994
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public class LayoutElementTranslator : UIBehaviour, ILayoutElement
	{
		// Token: 0x17002950 RID: 10576
		// (get) Token: 0x0600F65A RID: 63066 RVA: 0x005EAD2C File Offset: 0x005E8F2C
		public ILayoutElement ILayoutElement_0
		{
			get
			{
				if (this.ilayoutElement_0 != null && this.Source == this.object_0)
				{
					return this.ilayoutElement_0;
				}
				this.object_0 = this.Source;
				this.ilayoutElement_0 = (this.object_0 as ILayoutElement);
				return this.ilayoutElement_0;
			}
		}

		// Token: 0x17002951 RID: 10577
		// (get) Token: 0x0600F65B RID: 63067 RVA: 0x0021DF52 File Offset: 0x0021C152
		public bool Boolean_0
		{
			get
			{
				return this.ILayoutElement_0 != null;
			}
		}

		// Token: 0x17002952 RID: 10578
		// (get) Token: 0x0600F65C RID: 63068 RVA: 0x0021DF5D File Offset: 0x0021C15D
		public bool Boolean_1
		{
			get
			{
				return this.ILayoutElement_0 == null;
			}
		}

		// Token: 0x0600F65D RID: 63069 RVA: 0x0021DF68 File Offset: 0x0021C168
		public void CalculateLayoutInputHorizontal()
		{
			if (this.Boolean_0)
			{
				this.ILayoutElement_0.CalculateLayoutInputHorizontal();
			}
		}

		// Token: 0x0600F65E RID: 63070 RVA: 0x0021DF7D File Offset: 0x0021C17D
		public void CalculateLayoutInputVertical()
		{
			if (this.Boolean_0)
			{
				this.ILayoutElement_0.CalculateLayoutInputVertical();
			}
		}

		// Token: 0x17002953 RID: 10579
		// (get) Token: 0x0600F65F RID: 63071 RVA: 0x0021DF92 File Offset: 0x0021C192
		public float minWidth
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0f;
				}
				return this.ILayoutElement_0.minWidth;
			}
		}

		// Token: 0x17002954 RID: 10580
		// (get) Token: 0x0600F660 RID: 63072 RVA: 0x0021DFAD File Offset: 0x0021C1AD
		public float preferredWidth
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0f;
				}
				return this.ILayoutElement_0.preferredWidth;
			}
		}

		// Token: 0x17002955 RID: 10581
		// (get) Token: 0x0600F661 RID: 63073 RVA: 0x0021DFC8 File Offset: 0x0021C1C8
		public float flexibleWidth
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0f;
				}
				return this.ILayoutElement_0.flexibleWidth;
			}
		}

		// Token: 0x17002956 RID: 10582
		// (get) Token: 0x0600F662 RID: 63074 RVA: 0x0021DFE3 File Offset: 0x0021C1E3
		public float minHeight
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0f;
				}
				return this.ILayoutElement_0.minHeight;
			}
		}

		// Token: 0x17002957 RID: 10583
		// (get) Token: 0x0600F663 RID: 63075 RVA: 0x0021DFFE File Offset: 0x0021C1FE
		public float preferredHeight
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0f;
				}
				return this.ILayoutElement_0.preferredHeight;
			}
		}

		// Token: 0x17002958 RID: 10584
		// (get) Token: 0x0600F664 RID: 63076 RVA: 0x0021E019 File Offset: 0x0021C219
		public float flexibleHeight
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0f;
				}
				return this.ILayoutElement_0.flexibleHeight;
			}
		}

		// Token: 0x17002959 RID: 10585
		// (get) Token: 0x0600F665 RID: 63077 RVA: 0x0021E034 File Offset: 0x0021C234
		public int layoutPriority
		{
			get
			{
				if (!this.Boolean_0)
				{
					return 0;
				}
				return this.ILayoutElement_0.layoutPriority;
			}
		}

		// Token: 0x0600F666 RID: 63078 RVA: 0x0021E04B File Offset: 0x0021C24B
		public override void OnEnable()
		{
			base.OnEnable();
			this.method_0();
		}

		// Token: 0x0600F667 RID: 63079 RVA: 0x0021E059 File Offset: 0x0021C259
		public override void OnTransformParentChanged()
		{
			this.method_0();
		}

		// Token: 0x0600F668 RID: 63080 RVA: 0x0021E061 File Offset: 0x0021C261
		public override void OnDisable()
		{
			this.method_0();
			base.OnDisable();
		}

		// Token: 0x0600F669 RID: 63081 RVA: 0x0021E06F File Offset: 0x0021C26F
		public override void OnDidApplyAnimationProperties()
		{
			this.method_0();
		}

		// Token: 0x0600F66A RID: 63082 RVA: 0x0021E077 File Offset: 0x0021C277
		public override void OnBeforeTransformParentChanged()
		{
			this.method_0();
		}

		// Token: 0x0600F66B RID: 63083 RVA: 0x0021E07F File Offset: 0x0021C27F
		public void method_0()
		{
			if (!this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(base.transform as RectTransform);
		}

		// Token: 0x0400BCF4 RID: 48372
		public Component Source;

		// Token: 0x0400BCF5 RID: 48373
		private UnityEngine.Object object_0;

		// Token: 0x0400BCF6 RID: 48374
		private ILayoutElement ilayoutElement_0;
	}
}
