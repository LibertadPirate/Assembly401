using System;
using EFT.InputSystem;

// Token: 0x020012B7 RID: 4791
public class Class1716 : GInterface232
{
	// Token: 0x060099FC RID: 39420 RVA: 0x001DE419 File Offset: 0x001DC619
	public Class1716(IHandsThrowController controller)
	{
		this.IHandsThrowController = controller;
	}

	// Token: 0x060099FD RID: 39421 RVA: 0x001DE428 File Offset: 0x001DC628
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.ExamineWeapon)
		{
			this.IHandsThrowController.ExamineWeapon();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x060099FE RID: 39422 RVA: 0x001DE43B File Offset: 0x001DC63B
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x04007D7D RID: 32125
	[NonSerialized]
	public IHandsThrowController IHandsThrowController;
}
