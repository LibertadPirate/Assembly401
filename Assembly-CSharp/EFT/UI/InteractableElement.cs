using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E3F RID: 7743
	public class InteractableElement : UIElement
	{
		// Token: 0x1700289F RID: 10399
		// (get) Token: 0x0600EDC2 RID: 60866 RVA: 0x005C7B90 File Offset: 0x005C5D90
		public CanvasGroup CanvasGroup
		{
			get
			{
				if (!(this.canvasGroup_0 != null))
				{
					return this.canvasGroup_0 = base.gameObject.GetOrAddComponent<CanvasGroup>();
				}
				return this.canvasGroup_0;
			}
		}

		// Token: 0x170028A0 RID: 10400
		// (get) Token: 0x0600EDC3 RID: 60867 RVA: 0x005C7BC8 File Offset: 0x005C5DC8
		public HoverTooltipArea HoverTooltipArea_0
		{
			get
			{
				if (!(this.hoverTooltipArea_0 != null))
				{
					return this.hoverTooltipArea_0 = base.gameObject.GetOrAddComponent<HoverTooltipArea>();
				}
				return this.hoverTooltipArea_0;
			}
		}

		// Token: 0x170028A1 RID: 10401
		// (get) Token: 0x0600EDC4 RID: 60868 RVA: 0x0021764F File Offset: 0x0021584F
		// (set) Token: 0x0600EDC5 RID: 60869 RVA: 0x0021765A File Offset: 0x0021585A
		public virtual bool Interactable
		{
			get
			{
				return !this._unavailable;
			}
			set
			{
				this._unavailable = !value;
				this.CanvasGroup.alpha = (value ? 1f : 0.3f);
				this.method_0();
			}
		}

		// Token: 0x0600EDC6 RID: 60870 RVA: 0x005C7C00 File Offset: 0x005C5E00
		public void SetEnabledTooltip(string tooltip, bool rawText = false)
		{
			InteractableElement.Class2900 @class = new InteractableElement.Class2900();
			@class.rawText = rawText;
			@class.tooltip = tooltip;
			this.func_0 = ((!string.IsNullOrEmpty(@class.tooltip)) ? new Func<string>(@class.method_0) : null);
			this.method_0();
		}

		// Token: 0x0600EDC7 RID: 60871 RVA: 0x005C7C4C File Offset: 0x005C5E4C
		public void SetDisabledTooltip(string tooltip, bool rawText = false)
		{
			InteractableElement.Class2901 @class = new InteractableElement.Class2901();
			@class.rawText = rawText;
			@class.tooltip = tooltip;
			this.func_1 = ((!string.IsNullOrEmpty(@class.tooltip)) ? new Func<string>(@class.method_0) : null);
			this.method_0();
		}

		// Token: 0x0600EDC8 RID: 60872 RVA: 0x005C7C98 File Offset: 0x005C5E98
		public void SetEnabledTooltip(Func<string> tooltipGetter, bool rawText = false)
		{
			InteractableElement.Class2902 @class = new InteractableElement.Class2902();
			@class.tooltipGetter = tooltipGetter;
			this.func_0 = ((@class.tooltipGetter == null || rawText) ? @class.tooltipGetter : new Func<string>(@class.method_0));
			this.method_0();
		}

		// Token: 0x0600EDC9 RID: 60873 RVA: 0x00217686 File Offset: 0x00215886
		public void SetDisabledTooltip(Func<string> tooltipGetter)
		{
			this.func_1 = tooltipGetter;
			this.method_0();
		}

		// Token: 0x0600EDCA RID: 60874 RVA: 0x005C7CE0 File Offset: 0x005C5EE0
		public void method_0()
		{
			Func<string> func = this.Interactable ? this.func_0 : this.func_1;
			this.HoverTooltipArea_0.enabled = (func != null);
			this.HoverTooltipArea_0.SetMessageText(func);
		}

		// Token: 0x0400B4D6 RID: 46294
		[SerializeField]
		protected bool _unavailable;

		// Token: 0x0400B4D7 RID: 46295
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400B4D8 RID: 46296
		private HoverTooltipArea hoverTooltipArea_0;

		// Token: 0x0400B4D9 RID: 46297
		private Func<string> func_0;

		// Token: 0x0400B4DA RID: 46298
		private Func<string> func_1;

		// Token: 0x020034CD RID: 13517
		[CompilerGenerated]
		public class Class2900
		{
			// Token: 0x06014CB3 RID: 85171 RVA: 0x00259C11 File Offset: 0x00257E11
			public string method_0()
			{
				if (!this.rawText)
				{
					return this.tooltip.Localized(null);
				}
				return this.tooltip;
			}

			// Token: 0x040117BD RID: 71613
			public bool rawText;

			// Token: 0x040117BE RID: 71614
			public string tooltip;
		}

		// Token: 0x020034CE RID: 13518
		[CompilerGenerated]
		public class Class2901
		{
			// Token: 0x06014CB5 RID: 85173 RVA: 0x00259C36 File Offset: 0x00257E36
			public string method_0()
			{
				if (!this.rawText)
				{
					return this.tooltip.Localized(null);
				}
				return this.tooltip;
			}

			// Token: 0x040117BF RID: 71615
			public bool rawText;

			// Token: 0x040117C0 RID: 71616
			public string tooltip;
		}

		// Token: 0x020034CF RID: 13519
		[CompilerGenerated]
		public class Class2902
		{
			// Token: 0x06014CB7 RID: 85175 RVA: 0x00259C5B File Offset: 0x00257E5B
			public string method_0()
			{
				return this.tooltipGetter().Localized(null);
			}

			// Token: 0x040117C1 RID: 71617
			public Func<string> tooltipGetter;
		}
	}
}
