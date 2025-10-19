using System;
using EFT.InputSystem;

// Token: 0x020012BF RID: 4799
public class Class1729 : GInterface232
{
	// Token: 0x06009A9B RID: 39579 RVA: 0x001DEAC6 File Offset: 0x001DCCC6
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009A9C RID: 39580 RVA: 0x001DEAC9 File Offset: 0x001DCCC9
	public void TranslateAxes(ref float[] axes)
	{
	}
}
