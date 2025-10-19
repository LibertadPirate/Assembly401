using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EF5 RID: 3829
	public interface IInternalUse
	{
		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x0600771D RID: 30493
		// (set) Token: 0x0600771E RID: 30494
		CategoryLabels CategoryLabels { get; set; }

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x0600771F RID: 30495
		// (set) Token: 0x06007720 RID: 30496
		ItemLabels ItemLabels { get; set; }

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06007721 RID: 30497
		// (set) Token: 0x06007722 RID: 30498
		GroupLabels GroupLabels { get; set; }

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06007723 RID: 30499
		// (set) Token: 0x06007724 RID: 30500
		HorizontalAxis HorizontalAxis { get; set; }

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06007725 RID: 30501
		// (set) Token: 0x06007726 RID: 30502
		VerticalAxis VerticalAxis { get; set; }

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06007727 RID: 30503
		Camera InternalTextCamera { get; }

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06007728 RID: 30504
		float InternalTextIdleDistance { get; }

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06007729 RID: 30505
		TextController InternalTextController { get; }

		// Token: 0x0600772A RID: 30506
		bool InternalHasValues(AxisBase axis);

		// Token: 0x0600772B RID: 30507
		double InternalMaxValue(AxisBase axis);

		// Token: 0x0600772C RID: 30508
		double InternalMinValue(AxisBase axis);

		// Token: 0x0600772D RID: 30509
		void InternalItemSelected(object userData);

		// Token: 0x0600772E RID: 30510
		void InternalItemLeave(object userData);

		// Token: 0x0600772F RID: 30511
		void InternalItemHovered(object userData);

		// Token: 0x06007730 RID: 30512
		void CallOnValidate();

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06007731 RID: 30513
		float InternalTotalWidth { get; }

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06007732 RID: 30514
		float InternalTotalDepth { get; }

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06007733 RID: 30515
		float InternalTotalHeight { get; }

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06007734 RID: 30516
		bool InternalSupportsItemLabels { get; }

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06007735 RID: 30517
		bool InternalSupportsCategoryLables { get; }

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06007736 RID: 30518
		bool InternalSupportsGroupLabels { get; }

		// Token: 0x14000186 RID: 390
		// (add) Token: 0x06007737 RID: 30519
		// (remove) Token: 0x06007738 RID: 30520
		event Action Generated;

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06007739 RID: 30521
		bool HideHierarchy { get; }
	}
}
