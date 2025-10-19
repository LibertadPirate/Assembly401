using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Health
{
	// Token: 0x0200205E RID: 8286
	public class DamageIcon : UIElement
	{
		// Token: 0x060101CE RID: 65998 RVA: 0x0061456C File Offset: 0x0061276C
		public void Awake()
		{
			this.hoverTrigger_0 = base.gameObject.GetOrAddComponent<HoverTrigger>();
			this.hoverTrigger_0.OnHoverStart += this.method_0;
			this.hoverTrigger_0.OnHoverEnd += this.method_1;
		}

		// Token: 0x060101CF RID: 65999 RVA: 0x006145B8 File Offset: 0x006127B8
		public void Show(GClass2200.EDamageResult iconType, List<GClass2200> damageList)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			Sprite sprite;
			if (EFTHardSettings.Instance.StaticIcons.DamageResultSprites.TryGetValue(iconType, out sprite))
			{
				this._icon.sprite = sprite;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GClass2200 gclass in damageList)
			{
				stringBuilder.AppendLine(gclass.ToString());
			}
			this.string_0 = stringBuilder.ToString();
			base.ShowGameObject();
		}

		// Token: 0x060101D0 RID: 66000 RVA: 0x002271F0 File Offset: 0x002253F0
		public override void Close()
		{
			base.Close();
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
			this._icon.sprite = null;
		}

		// Token: 0x060101D2 RID: 66002 RVA: 0x0061465C File Offset: 0x0061285C
		[CompilerGenerated]
		public void method_0(PointerEventData arg)
		{
			if (this.simpleTooltip_0 != null && !string.IsNullOrEmpty(this.string_0))
			{
				SimpleTooltip simpleTooltip = this.simpleTooltip_0;
				string text = this.string_0;
				float? maxWidth = new float?(-1f);
				simpleTooltip.Show(text, null, 0f, maxWidth);
			}
		}

		// Token: 0x060101D3 RID: 66003 RVA: 0x00227225 File Offset: 0x00225425
		[CompilerGenerated]
		public void method_1(PointerEventData _)
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400C601 RID: 50689
		[SerializeField]
		private Image _icon;

		// Token: 0x0400C602 RID: 50690
		private HoverTrigger hoverTrigger_0;

		// Token: 0x0400C603 RID: 50691
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C604 RID: 50692
		private string string_0;
	}
}
