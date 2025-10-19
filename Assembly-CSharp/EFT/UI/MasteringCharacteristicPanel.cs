using System;

namespace EFT.UI
{
	// Token: 0x02001E36 RID: 7734
	public class MasteringCharacteristicPanel : CharacteristicPanel
	{
		// Token: 0x0600ED62 RID: 60770 RVA: 0x0021711E File Offset: 0x0021531E
		public override void SetValues()
		{
			base.SetValues();
			this.ValueText.text = string.Format("{0}/{1}", this.ItemAttribute.Base(), this.MaxVal);
		}

		// Token: 0x0400B45E RID: 46174
		public int MaxVal = 1500;
	}
}
