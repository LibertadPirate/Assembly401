using System;
using EFT.InputSystem;

// Token: 0x020012C4 RID: 4804
public class Class1745 : GInterface232
{
	// Token: 0x06009AC2 RID: 39618 RVA: 0x001DEC25 File Offset: 0x001DCE25
	public Class1745(GInterface198 controller)
	{
		this.Ginterface198_0 = controller;
	}

	// Token: 0x06009AC3 RID: 39619 RVA: 0x001DEC34 File Offset: 0x001DCE34
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.ExamineWeapon)
		{
			this.Ginterface198_0.ExamineWeapon();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009AC4 RID: 39620 RVA: 0x001DEC47 File Offset: 0x001DCE47
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x04007DB8 RID: 32184
	[NonSerialized]
	public GInterface198 Ginterface198_0;
}
