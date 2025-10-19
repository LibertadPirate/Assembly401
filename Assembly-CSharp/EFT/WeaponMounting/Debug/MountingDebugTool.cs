using System;
using UnityEngine;

namespace EFT.WeaponMounting.Debug
{
	// Token: 0x020015E3 RID: 5603
	public class MountingDebugTool : MonoBehaviour
	{
		// Token: 0x0600B19E RID: 45470 RVA: 0x001EDF57 File Offset: 0x001EC157
		public void Initialize(Player player)
		{
			this.method_0(player);
		}

		// Token: 0x0600B19F RID: 45471 RVA: 0x001EDF60 File Offset: 0x001EC160
		public void method_0(Player player)
		{
			this.gclass2669_0 = new GClass2669(player);
		}

		// Token: 0x0600B1A0 RID: 45472 RVA: 0x001EDF6E File Offset: 0x001EC16E
		public void OnGUI()
		{
			this.gclass2669_0.Update();
		}

		// Token: 0x0600B1A1 RID: 45473 RVA: 0x001EDF7B File Offset: 0x001EC17B
		public void OnDestroy()
		{
		}

		// Token: 0x04008F8A RID: 36746
		private GClass2669 gclass2669_0;

		// Token: 0x04008F8B RID: 36747
		private WeaponMountingView weaponMountingView_0;
	}
}
