using System;
using EFT.InputSystem;

// Token: 0x02001380 RID: 4992
public class DeleteNoteDescriptorClass : KeyBindingClass
{
	// Token: 0x06009FAF RID: 40879 RVA: 0x001E228C File Offset: 0x001E048C
	public DeleteNoteDescriptorClass(EGameKey gameKey, ECommand toggleCommand, ECommand disableCommand, int priority = -1) : base(gameKey, toggleCommand, priority)
	{
		this.Ecommand_1 = disableCommand;
		this.KeyCombinationState_1[2] = new DeleteNoteDescriptorClass.Class1876(this);
		this.KeyCombinationState_1[3] = new DeleteNoteDescriptorClass.Class1877(this);
	}

	// Token: 0x06009FB0 RID: 40880 RVA: 0x001E22BB File Offset: 0x001E04BB
	public override KeyBindingClass Clone()
	{
		return new DeleteNoteDescriptorClass(this.GameKey, this.Ecommand_0, this.Ecommand_1, -1)
		{
			DoubleClickTimeout = this.DoubleClickTimeout,
			OnSetKeys = this.OnSetKeys,
			Priority = base.Priority
		};
	}

	// Token: 0x06009FB1 RID: 40881 RVA: 0x001E22F9 File Offset: 0x001E04F9
	public override string ToString()
	{
		return string.Format("{0} => [{1}, {2}]", this.GameKey, this.Ecommand_0, this.Ecommand_1);
	}

	// Token: 0x04008295 RID: 33429
	[NonSerialized]
	public ECommand Ecommand_1;

	// Token: 0x02002D1F RID: 11551
	public class Class1876 : KeyBindingClass.ContinuousIdlingState
	{
		// Token: 0x060132BB RID: 78523 RVA: 0x00248215 File Offset: 0x00246415
		public Class1876(DeleteNoteDescriptorClass keyCombination) : base(keyCombination)
		{
			this.DeleteNoteDescriptorClass = keyCombination;
		}

		// Token: 0x060132BC RID: 78524 RVA: 0x00248225 File Offset: 0x00246425
		public override ECommand GetCommand(float deltaTime)
		{
			if (!base.CanProcess())
			{
				return ECommand.None;
			}
			base.HandleKeys(false);
			this.DeleteNoteDescriptorClass.method_0(KeyBindingClass.EKeyState.ContinuousPressed);
			return this.GetCommandInternal();
		}

		// Token: 0x0400FC92 RID: 64658
		[NonSerialized]
		public DeleteNoteDescriptorClass DeleteNoteDescriptorClass;
	}

	// Token: 0x02002D20 RID: 11552
	public class Class1877 : KeyBindingClass.ContinuousPressedState
	{
		// Token: 0x060132BD RID: 78525 RVA: 0x0024824A File Offset: 0x0024644A
		public Class1877(DeleteNoteDescriptorClass keyCombination) : base(keyCombination)
		{
			this.DeleteNoteDescriptorClass = keyCombination;
		}

		// Token: 0x060132BE RID: 78526 RVA: 0x0024825A File Offset: 0x0024645A
		public override ECommand GetCommandInternal()
		{
			return this.DeleteNoteDescriptorClass.Ecommand_1;
		}

		// Token: 0x0400FC93 RID: 64659
		[NonSerialized]
		public DeleteNoteDescriptorClass DeleteNoteDescriptorClass;
	}
}
