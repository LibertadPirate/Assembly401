using System;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020010C7 RID: 4295
	public interface IKnifeController : GInterface199, IHandsController, GInterface197
	{
		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x0600867F RID: 34431
		KnifeComponent Knife { get; }

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x06008680 RID: 34432
		// (set) Token: 0x06008681 RID: 34433
		Action ComboPlanning { get; set; }

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x06008682 RID: 34434
		// (set) Token: 0x06008683 RID: 34435
		Action OnAttackEnd { get; set; }

		// Token: 0x06008684 RID: 34436
		void ExamineWeapon();

		// Token: 0x06008685 RID: 34437
		bool MakeKnifeKick();

		// Token: 0x06008686 RID: 34438
		bool MakeAlternativeKick();

		// Token: 0x06008687 RID: 34439
		void BrakeCombo();

		// Token: 0x06008688 RID: 34440
		void ContinueCombo();

		// Token: 0x06008689 RID: 34441
		void SetBotParameters();
	}
}
