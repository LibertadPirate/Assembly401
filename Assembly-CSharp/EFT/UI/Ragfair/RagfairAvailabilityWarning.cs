using System;
using TMPro;
using UnityEngine;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A7 RID: 8359
	public class RagfairAvailabilityWarning : UIElement
	{
		// Token: 0x06010506 RID: 66822 RVA: 0x00229870 File Offset: 0x00227A70
		public void Show(RagFairClass ragFair)
		{
			this.ragFairClass = ragFair;
			this.double_0 = 0.0;
			this.method_0();
			base.ShowGameObject();
		}

		// Token: 0x06010507 RID: 66823 RVA: 0x00229894 File Offset: 0x00227A94
		public void Update()
		{
			if (EFTDateTimeClass.UtcNowUnix < this.double_0)
			{
				return;
			}
			this.method_0();
		}

		// Token: 0x06010508 RID: 66824 RVA: 0x00623EB8 File Offset: 0x006220B8
		public void method_0()
		{
			this.double_0 = EFTDateTimeClass.UtcNowUnix + 1.0;
			TMP_Text textField = this._textField;
			RagFairClass ragFairClass = this.ragFairClass;
			textField.SetMonospaceText((ragFairClass != null && !ragFairClass.Available) ? this.ragFairClass.GetRawStatusDescription() : string.Empty, true);
		}

		// Token: 0x06010509 RID: 66825 RVA: 0x002298AA File Offset: 0x00227AAA
		public override void Close()
		{
			this.ragFairClass = null;
			this.double_0 = 0.0;
			base.Close();
		}

		// Token: 0x0400C8FA RID: 51450
		private const float float_0 = 1f;

		// Token: 0x0400C8FB RID: 51451
		[SerializeField]
		private TextMeshProUGUI _textField;

		// Token: 0x0400C8FC RID: 51452
		private RagFairClass ragFairClass;

		// Token: 0x0400C8FD RID: 51453
		private double double_0;
	}
}
