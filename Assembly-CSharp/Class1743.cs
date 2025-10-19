using System;
using EFT;
using EFT.InputSystem;

// Token: 0x020012C2 RID: 4802
public class Class1743 : GInterface232
{
	// Token: 0x06009ABC RID: 39612 RVA: 0x001DEBC9 File Offset: 0x001DCDC9
	public Class1743(IKnifeController controller)
	{
		this.IknifeController_0 = controller;
	}

	// Token: 0x06009ABD RID: 39613 RVA: 0x004CE3D8 File Offset: 0x004CC5D8
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		switch (command)
		{
		case ECommand.ToggleShooting:
			this.IknifeController_0.MakeKnifeKick();
			break;
		case ECommand.EndShooting:
			break;
		case ECommand.ToggleAlternativeShooting:
			this.IknifeController_0.MakeAlternativeKick();
			break;
		default:
			if (command == ECommand.ExamineWeapon)
			{
				this.IknifeController_0.ExamineWeapon();
			}
			break;
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009ABE RID: 39614 RVA: 0x001DEBD8 File Offset: 0x001DCDD8
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x04007DB6 RID: 32182
	[NonSerialized]
	public IKnifeController IknifeController_0;
}
