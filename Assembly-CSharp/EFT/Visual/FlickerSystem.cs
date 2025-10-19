using System;

namespace EFT.Visual
{
	// Token: 0x0200135B RID: 4955
	public class FlickerSystem : ComponentSystem<Flicker, FlickerSystem>
	{
		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06009EA5 RID: 40613 RVA: 0x001E16E2 File Offset: 0x001DF8E2
		public override bool HasUpdate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06009EA6 RID: 40614 RVA: 0x001E16E5 File Offset: 0x001DF8E5
		public override bool HasLateUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06009EA7 RID: 40615 RVA: 0x001E16E8 File Offset: 0x001DF8E8
		public override void UpdateComponent(Flicker component)
		{
			component.ManualUpdate();
		}

		// Token: 0x06009EA8 RID: 40616 RVA: 0x001E16F0 File Offset: 0x001DF8F0
		public override void LateUpdateComponent(Flicker component)
		{
			throw new NotImplementedException();
		}
	}
}
