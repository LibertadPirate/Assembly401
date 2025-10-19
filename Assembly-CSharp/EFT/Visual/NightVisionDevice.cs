using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200134B RID: 4939
	public class NightVisionDevice : MonoBehaviour, GInterface236
	{
		// Token: 0x06009E66 RID: 40550 RVA: 0x001E134D File Offset: 0x001DF54D
		public void Init(Item item, bool isAnimated)
		{
			this.nightVisionComponent_0 = item.GetItemComponent<NightVisionComponent>();
			this.action_0 = this.nightVisionComponent_0.Togglable.OnChanged.Bind(new Action(this.method_0));
		}

		// Token: 0x06009E67 RID: 40551 RVA: 0x001E1382 File Offset: 0x001DF582
		public void Deinit()
		{
			this.action_0();
		}

		// Token: 0x06009E69 RID: 40553 RVA: 0x001E1397 File Offset: 0x001DF597
		[CompilerGenerated]
		public void method_0()
		{
			this._light.enabled = this.nightVisionComponent_0.Togglable.On;
		}

		// Token: 0x040080B1 RID: 32945
		[SerializeField]
		private Light _light;

		// Token: 0x040080B2 RID: 32946
		private Action action_0;

		// Token: 0x040080B3 RID: 32947
		private NightVisionComponent nightVisionComponent_0;
	}
}
