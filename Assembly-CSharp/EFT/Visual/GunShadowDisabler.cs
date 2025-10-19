using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Visual
{
	// Token: 0x0200135D RID: 4957
	public class GunShadowDisabler : MonoBehaviour
	{
		// Token: 0x06009EAD RID: 40621 RVA: 0x004DDB30 File Offset: 0x004DBD30
		public void Awake()
		{
			this.commandBuffer_1 = new CommandBuffer
			{
				name = "DisableGunShadow"
			};
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "EnableGunShadow"
			};
			this.commandBuffer_1.SetGlobalFloat(GunShadowDisabler.int_0, 1f);
			this.commandBuffer_0.SetGlobalFloat(GunShadowDisabler.int_0, 0f);
		}

		// Token: 0x06009EAE RID: 40622 RVA: 0x004DDB94 File Offset: 0x004DBD94
		[ContextMenu("DisableGunShadow")]
		public void DisableGunShadow()
		{
			for (int i = 0; i < this.Lights.Count; i++)
			{
				Light light = this.Lights[i];
				light.RemoveCommandBuffer(LightEvent.BeforeShadowMap, this.commandBuffer_1);
				light.RemoveCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
				light.AddCommandBuffer(LightEvent.BeforeShadowMap, this.commandBuffer_1);
				light.AddCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
			}
		}

		// Token: 0x06009EAF RID: 40623 RVA: 0x004DDBF8 File Offset: 0x004DBDF8
		[ContextMenu("EnableGunShadow")]
		public void EnableGunShadow()
		{
			for (int i = 0; i < this.Lights.Count; i++)
			{
				Light light = this.Lights[i];
				light.RemoveCommandBuffer(LightEvent.BeforeShadowMap, this.commandBuffer_1);
				light.RemoveCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
			}
		}

		// Token: 0x040080DF RID: 32991
		[SerializeField]
		private List<Light> Lights;

		// Token: 0x040080E0 RID: 32992
		private CommandBuffer commandBuffer_0;

		// Token: 0x040080E1 RID: 32993
		private CommandBuffer commandBuffer_1;

		// Token: 0x040080E2 RID: 32994
		private static readonly int int_0 = Shader.PropertyToID("_HideGunShadow");
	}
}
