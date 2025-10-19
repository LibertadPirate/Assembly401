using System;
using Comfort.Common;
using EFT.InputSystem;

// Token: 0x02001E18 RID: 7704
public class GClass3778 : ItemInfoInteractionsAbstractClass<ECommand>
{
	// Token: 0x0600EC86 RID: 60550 RVA: 0x0021649C File Offset: 0x0021469C
	public GClass3778(Action<ECommand> onSelected) : base(null)
	{
		this.Action_4 = onSelected;
	}

	// Token: 0x0600EC87 RID: 60551 RVA: 0x002164AC File Offset: 0x002146AC
	public override bool IsActive(ECommand button)
	{
		return button >= ECommand.F1 && button <= ECommand.F12;
	}

	// Token: 0x0600EC88 RID: 60552 RVA: 0x002164BD File Offset: 0x002146BD
	public override IResult IsInteractive(ECommand button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x0600EC89 RID: 60553 RVA: 0x002164C4 File Offset: 0x002146C4
	public override void ExecuteInteractionInternal(ECommand interaction)
	{
		this.Action_4(interaction);
	}

	// Token: 0x0400B3C4 RID: 46020
	[NonSerialized]
	public Action<ECommand> Action_4;
}
