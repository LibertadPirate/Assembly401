using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001E0B RID: 7691
	public class CompactCharacteristicDropdownPanel : CompactCharacteristicPanel
	{
		// Token: 0x0600EBF1 RID: 60401 RVA: 0x00215D5A File Offset: 0x00213F5A
		public override void Awake()
		{
			HoverTrigger hoverTrigger = this._dropdownImage.GetComponent<HoverTrigger>() ?? this._dropdownImage.AddComponent<HoverTrigger>();
			hoverTrigger.OnHoverStart += this.method_7;
			hoverTrigger.OnHoverEnd += this.method_8;
		}

		// Token: 0x0600EBF2 RID: 60402 RVA: 0x00215D99 File Offset: 0x00213F99
		public override void OnDisable()
		{
			base.OnDisable();
			if (!(ItemUiContext.Instance.MultiLineTooltip == null) && ItemUiContext.Instance.MultiLineTooltip.Displayed)
			{
				ItemUiContext.Instance.MultiLineTooltip.Close();
				return;
			}
		}

		// Token: 0x0600EBF3 RID: 60403 RVA: 0x005C01A4 File Offset: 0x005BE3A4
		public void method_5()
		{
			if (this.gclass3843_0 == null)
			{
				ItemUiContext.Instance.Tooltip.Show(this.string_1, null, 0f, null);
				return;
			}
			ItemUiContext.Instance.MultiLineTooltip.Show(this.gclass3843_0);
		}

		// Token: 0x0600EBF4 RID: 60404 RVA: 0x00215DD4 File Offset: 0x00213FD4
		public void method_6()
		{
			ItemUiContext.Instance.Tooltip.Close();
			ItemUiContext.Instance.MultiLineTooltip.Close();
		}

		// Token: 0x0600EBF5 RID: 60405 RVA: 0x005C01FC File Offset: 0x005BE3FC
		public override void SetValues()
		{
			base.SetValues();
			this.string_1 = string.Empty;
			this.string_1 += (this.Examined ? this.ItemAttribute.StringValue() : "???");
			this.gclass3843_0 = (this.Examined ? this.ItemAttribute.MultiLineInfo() : null);
		}

		// Token: 0x0600EBF7 RID: 60407 RVA: 0x00215DFC File Offset: 0x00213FFC
		[CompilerGenerated]
		public void method_7(PointerEventData arg)
		{
			this.method_5();
		}

		// Token: 0x0600EBF8 RID: 60408 RVA: 0x00215E04 File Offset: 0x00214004
		[CompilerGenerated]
		public void method_8(PointerEventData arg)
		{
			this.method_6();
		}

		// Token: 0x0400B398 RID: 45976
		[SerializeField]
		private GameObject _dropdownImage;

		// Token: 0x0400B399 RID: 45977
		private string string_1;

		// Token: 0x0400B39A RID: 45978
		private GClass3843 gclass3843_0;
	}
}
