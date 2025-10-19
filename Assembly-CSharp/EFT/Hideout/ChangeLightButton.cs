using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x02001464 RID: 5220
	public class ChangeLightButton : ComplementaryButton
	{
		// Token: 0x0600A735 RID: 42805 RVA: 0x004F5D7C File Offset: 0x004F3F7C
		public void Show()
		{
			this._changeLightPanel.OnButtonSelected += this.method_3;
			this.UI.AddDisposable(new Action(this.method_5));
			this._changeLightPanel.Show();
			base.Show(new Action<bool>(this.method_6), new Action<PointerEventData>(this.method_7), new Action(this.method_8), true, 0);
		}

		// Token: 0x0600A736 RID: 42806 RVA: 0x001E7101 File Offset: 0x001E5301
		public void method_3(Sprite sprite)
		{
			this.PointerExit();
			this.method_4();
			base.SetIcon(sprite);
		}

		// Token: 0x0600A737 RID: 42807 RVA: 0x001E7116 File Offset: 0x001E5316
		public void method_4()
		{
			this._changeLightPanel.Hide();
		}

		// Token: 0x0600A738 RID: 42808 RVA: 0x001E7123 File Offset: 0x001E5323
		public override void SetSelectedStatus(bool selected)
		{
		}

		// Token: 0x0600A739 RID: 42809 RVA: 0x001E7125 File Offset: 0x001E5325
		public override void Close()
		{
			this.method_4();
			base.Close();
		}

		// Token: 0x0600A73B RID: 42811 RVA: 0x001E713B File Offset: 0x001E533B
		[CompilerGenerated]
		public void method_5()
		{
			this._changeLightPanel.OnButtonSelected -= this.method_3;
		}

		// Token: 0x0600A73C RID: 42812 RVA: 0x001E7154 File Offset: 0x001E5354
		[CompilerGenerated]
		public void method_6(bool arg)
		{
			this.PointerExit();
			this.method_4();
		}

		// Token: 0x0600A73D RID: 42813 RVA: 0x001E7162 File Offset: 0x001E5362
		[CompilerGenerated]
		public void method_7(PointerEventData arg)
		{
			this._trigger.raycastTarget = true;
			this._changeLightPanel.Display();
		}

		// Token: 0x0600A73E RID: 42814 RVA: 0x001E717B File Offset: 0x001E537B
		[CompilerGenerated]
		public void method_8()
		{
			this._trigger.raycastTarget = false;
			this.method_4();
		}

		// Token: 0x04008728 RID: 34600
		[SerializeField]
		private ChangeLightPanel _changeLightPanel;

		// Token: 0x04008729 RID: 34601
		[SerializeField]
		private Image _trigger;
	}
}
