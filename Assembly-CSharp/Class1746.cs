using System;
using EFT;
using EFT.InputSystem;

// Token: 0x020012C5 RID: 4805
public class Class1746 : GInterface232
{
	// Token: 0x06009AC5 RID: 39621 RVA: 0x001DEC49 File Offset: 0x001DCE49
	public Class1746(GInterface203 controller)
	{
		this.Ginterface203_0 = controller;
	}

	// Token: 0x06009AC6 RID: 39622 RVA: 0x004CE428 File Offset: 0x004CC628
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		switch (command)
		{
		case ECommand.ToggleShooting:
		case ECommand.ToggleAlternativeShooting:
			this.Ginterface203_0.Remove();
			break;
		case ECommand.ChangeScope:
			if (this.Ginterface203_0 is Player.MedsController)
			{
				this.Ginterface203_0.Remove();
			}
			break;
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009AC7 RID: 39623 RVA: 0x001DEC58 File Offset: 0x001DCE58
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x04007DB9 RID: 32185
	[NonSerialized]
	public GInterface203 Ginterface203_0;
}
