using System;
using EFT.Vaulting.Debug.View;
using UnityEngine;

namespace EFT.Vaulting.Debug
{
	// Token: 0x0200160A RID: 5642
	public class VaultingDebugTool : MonoBehaviour
	{
		// Token: 0x0600B291 RID: 45713 RVA: 0x001EE676 File Offset: 0x001EC876
		public void Initialize(Player player)
		{
			this.ivaultingComponentDebug_0 = player.VaultingComponentDebug;
			this.method_0();
			this.method_1();
		}

		// Token: 0x0600B292 RID: 45714 RVA: 0x001EE690 File Offset: 0x001EC890
		public void method_0()
		{
			this.vaultingDebugToolView_0 = base.gameObject.AddComponent<VaultingDebugToolView>();
			this.vaultingDebugToolView_0.enabled = true;
		}

		// Token: 0x0600B293 RID: 45715 RVA: 0x001EE6AF File Offset: 0x001EC8AF
		public void method_1()
		{
			this.gclass2697_0 = new GClass2697(this.vaultingDebugToolView_0, this.ivaultingComponentDebug_0.VaultingModelDebug, this.ivaultingComponentDebug_0.VaultingController);
		}

		// Token: 0x0600B294 RID: 45716 RVA: 0x001EE6D8 File Offset: 0x001EC8D8
		public void OnDestroy()
		{
			UnityEngine.Object.Destroy(this.vaultingDebugToolView_0);
		}

		// Token: 0x04009007 RID: 36871
		private VaultingDebugToolView vaultingDebugToolView_0;

		// Token: 0x04009008 RID: 36872
		private GClass2697 gclass2697_0;

		// Token: 0x04009009 RID: 36873
		private IVaultingComponentDebug ivaultingComponentDebug_0;
	}
}
