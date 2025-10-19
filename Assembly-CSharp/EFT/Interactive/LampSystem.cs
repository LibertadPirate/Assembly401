using System;

namespace EFT.Interactive
{
	// Token: 0x02001CD9 RID: 7385
	public class LampSystem : ComponentSystem<LampController, LampSystem>
	{
		// Token: 0x170026E8 RID: 9960
		// (get) Token: 0x0600E1EC RID: 57836 RVA: 0x0020E47E File Offset: 0x0020C67E
		public override bool HasUpdate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170026E9 RID: 9961
		// (get) Token: 0x0600E1ED RID: 57837 RVA: 0x0020E481 File Offset: 0x0020C681
		public override bool HasLateUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E1EE RID: 57838 RVA: 0x0020E484 File Offset: 0x0020C684
		public override void UpdateComponent(LampController component)
		{
			component.ManualUpdate();
		}

		// Token: 0x0600E1EF RID: 57839 RVA: 0x0020E48C File Offset: 0x0020C68C
		public override void LateUpdateComponent(LampController component)
		{
			throw new NotImplementedException();
		}
	}
}
