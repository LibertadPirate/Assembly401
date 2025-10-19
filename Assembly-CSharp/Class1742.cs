using System;
using EFT.InputSystem;
using EFT.InventoryLogic;

// Token: 0x020012C1 RID: 4801
public class Class1742 : GInterface232
{
	// Token: 0x06009AB8 RID: 39608 RVA: 0x001DEBB8 File Offset: 0x001DCDB8
	public Class1742(IHandsThrowController controller)
	{
		this.IHandsThrowController = controller;
	}

	// Token: 0x06009AB9 RID: 39609 RVA: 0x004CE304 File Offset: 0x004CC504
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command != ECommand.ExamineWeapon && !this.IHandsThrowController.CanThrow())
		{
			return InputNode.ETranslateResult.Ignore;
		}
		if (command != ECommand.ChangeWeaponMode)
		{
			if (command != ECommand.ExamineWeapon)
			{
				switch (command)
				{
				case ECommand.TryHighThrow:
					this.IHandsThrowController.HandleFireInput();
					break;
				case ECommand.FinishHighThrow:
					if (this.IHandsThrowController.WaitingForHighThrow)
					{
						this.IHandsThrowController.HighThrow();
					}
					break;
				case ECommand.TryLowThrow:
					this.IHandsThrowController.HandleAltFireInput();
					break;
				case ECommand.FinishLowThrow:
					if (this.IHandsThrowController.WaitingForLowThrow)
					{
						this.IHandsThrowController.LowThrow();
					}
					break;
				}
			}
			else
			{
				this.IHandsThrowController.ExamineWeapon();
			}
		}
		else
		{
			this.method_0();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009ABA RID: 39610 RVA: 0x001DEBC7 File Offset: 0x001DCDC7
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x06009ABB RID: 39611 RVA: 0x004CE3AC File Offset: 0x004CC5AC
	public void method_0()
	{
		Weapon.EFireMode fireMode = (this.IHandsThrowController.CurrentFireMode == Weapon.EFireMode.grenadeThrowing) ? Weapon.EFireMode.greanadePlanting : Weapon.EFireMode.grenadeThrowing;
		this.IHandsThrowController.ChangeFireMode(fireMode);
	}

	// Token: 0x04007DB5 RID: 32181
	[NonSerialized]
	public IHandsThrowController IHandsThrowController;
}
