using System;
using EFT.InputSystem;

// Token: 0x020012BA RID: 4794
public interface GInterface231
{
	// Token: 0x14000243 RID: 579
	// (add) Token: 0x06009A60 RID: 39520
	// (remove) Token: 0x06009A61 RID: 39521
	event Action<bool> OnMumbleStatusChanged;

	// Token: 0x14000244 RID: 580
	// (add) Token: 0x06009A62 RID: 39522
	// (remove) Token: 0x06009A63 RID: 39523
	event Action<int, bool> OnMakeBindAction;

	// Token: 0x14000245 RID: 581
	// (add) Token: 0x06009A64 RID: 39524
	// (remove) Token: 0x06009A65 RID: 39525
	event Action<bool> OnMumbleDropdownStatusChanged;

	// Token: 0x14000246 RID: 582
	// (add) Token: 0x06009A66 RID: 39526
	// (remove) Token: 0x06009A67 RID: 39527
	event Action OnQuickMumble;

	// Token: 0x06009A68 RID: 39528
	InputNode.ETranslateResult TranslateCommand(ECommand command);

	// Token: 0x06009A69 RID: 39529
	void TranslateAxes(ref float[] axes);
}
