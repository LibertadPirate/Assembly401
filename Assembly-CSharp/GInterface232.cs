using System;
using EFT.InputSystem;

// Token: 0x020012BE RID: 4798
public interface GInterface232
{
	// Token: 0x06009A99 RID: 39577
	InputNode.ETranslateResult TranslateCommand(ECommand command);

	// Token: 0x06009A9A RID: 39578
	void TranslateAxes(ref float[] axes);
}
