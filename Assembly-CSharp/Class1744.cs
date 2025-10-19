using System;
using EFT.InputSystem;

// Token: 0x020012C3 RID: 4803
public class Class1744 : GInterface232
{
	// Token: 0x06009ABF RID: 39615 RVA: 0x001DEBDA File Offset: 0x001DCDDA
	public Class1744(GInterface202 controller)
	{
		this.Ginterface202_0 = controller;
	}

	// Token: 0x06009AC0 RID: 39616 RVA: 0x001DEBE9 File Offset: 0x001DCDE9
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command != ECommand.ToggleAlternativeShooting)
		{
			if (command != ECommand.ExamineWeapon)
			{
				if (command == ECommand.EndAlternativeShooting)
				{
					this.Ginterface202_0.SetAim(false);
				}
			}
			else
			{
				this.Ginterface202_0.ExamineWeapon();
			}
		}
		else
		{
			this.Ginterface202_0.ToggleAim();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009AC1 RID: 39617 RVA: 0x001DEC23 File Offset: 0x001DCE23
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x04007DB7 RID: 32183
	[NonSerialized]
	public GInterface202 Ginterface202_0;
}
