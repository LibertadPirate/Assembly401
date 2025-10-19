using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200134F RID: 4943
	public class ThermalVisionDevice : MonoBehaviour, GInterface236
	{
		// Token: 0x06009E7D RID: 40573 RVA: 0x001E14C0 File Offset: 0x001DF6C0
		public void Init(Item item, bool isAnimated)
		{
			this.thermalVisionComponent_0 = item.GetItemComponent<ThermalVisionComponent>();
			this.action_0 = this.thermalVisionComponent_0.Togglable.OnChanged.Bind(new Action(this.method_0));
		}

		// Token: 0x06009E7E RID: 40574 RVA: 0x001E14F5 File Offset: 0x001DF6F5
		public void Deinit()
		{
			this.action_0();
		}

		// Token: 0x06009E80 RID: 40576 RVA: 0x001E150A File Offset: 0x001DF70A
		[CompilerGenerated]
		public void method_0()
		{
			this._light.enabled = this.thermalVisionComponent_0.Togglable.On;
		}

		// Token: 0x040080BE RID: 32958
		[SerializeField]
		private Light _light;

		// Token: 0x040080BF RID: 32959
		private Action action_0;

		// Token: 0x040080C0 RID: 32960
		private ThermalVisionComponent thermalVisionComponent_0;
	}
}
