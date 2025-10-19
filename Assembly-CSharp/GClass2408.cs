using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;

// Token: 0x0200137B RID: 4987
public abstract class GClass2408
{
	// Token: 0x1700177E RID: 6014
	// (get) Token: 0x06009F85 RID: 40837 RVA: 0x001E20FC File Offset: 0x001E02FC
	// (set) Token: 0x06009F86 RID: 40838 RVA: 0x001E2104 File Offset: 0x001E0304
	public int Priority { get; set; } = -1;

	// Token: 0x06009F87 RID: 40839
	public abstract int GetInputCount();

	// Token: 0x06009F88 RID: 40840
	public abstract ECommand UpdateCommand(float deltaTime);

	// Token: 0x06009F89 RID: 40841 RVA: 0x001E210D File Offset: 0x001E030D
	public virtual bool IsLowerPriority(GClass2408 combination)
	{
		return combination.IsImportant || combination.GetInputCount() >= this.GetInputCount();
	}

	// Token: 0x06009F8A RID: 40842 RVA: 0x001E212A File Offset: 0x001E032A
	public GClass2408()
	{
	}

	// Token: 0x0400827E RID: 33406
	public const int SIMULTANEOUS_FIRST_PRIORITY = -2;

	// Token: 0x0400827F RID: 33407
	public const int NO_SPECIAL_PRIORITY = -1;

	// Token: 0x04008280 RID: 33408
	public int Order;

	// Token: 0x04008281 RID: 33409
	public bool IsImportant;

	// Token: 0x04008282 RID: 33410
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008283 RID: 33411
	public static EKeyPress[,] MergeMatrix = new EKeyPress[,]
	{
		{
			EKeyPress.None,
			EKeyPress.None,
			EKeyPress.None,
			EKeyPress.None
		},
		{
			EKeyPress.None,
			EKeyPress.Down,
			EKeyPress.Down,
			EKeyPress.Up
		},
		{
			EKeyPress.None,
			EKeyPress.Down,
			EKeyPress.Hold,
			EKeyPress.Up
		},
		{
			EKeyPress.None,
			EKeyPress.Up,
			EKeyPress.Up,
			EKeyPress.Up
		}
	};
}
