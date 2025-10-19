using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C46 RID: 3142
	public class GPUInstancerBillboardAtlasBindings : ScriptableObject
	{
		// Token: 0x0600616D RID: 24941 RVA: 0x004067E8 File Offset: 0x004049E8
		public BillboardAtlasBinding GetBillboardAtlasBinding(GameObject prefab, int atlasResolution, int frameCount)
		{
			foreach (BillboardAtlasBinding billboardAtlasBinding in this.billboardAtlasBindings)
			{
				if (billboardAtlasBinding.prefab == prefab && billboardAtlasBinding.atlasResolution == atlasResolution && billboardAtlasBinding.frameCount == frameCount)
				{
					return billboardAtlasBinding;
				}
			}
			return null;
		}

		// Token: 0x0600616E RID: 24942 RVA: 0x001B90C7 File Offset: 0x001B72C7
		public void ResetBillboardAtlases()
		{
			if (this.billboardAtlasBindings == null)
			{
				this.billboardAtlasBindings = new List<BillboardAtlasBinding>();
				return;
			}
			this.billboardAtlasBindings.Clear();
		}

		// Token: 0x0600616F RID: 24943 RVA: 0x001B90E8 File Offset: 0x001B72E8
		public void ClearEmptyBillboardAtlases()
		{
		}

		// Token: 0x06006170 RID: 24944 RVA: 0x001B90EA File Offset: 0x001B72EA
		public void AddBillboardAtlas(GameObject prefab, int atlasResolution, int frameCount, Texture2D albedoAtlasTexture, Texture2D normalAtlasTexture, float quadSize, float yPivotOffset)
		{
			this.billboardAtlasBindings.Add(new BillboardAtlasBinding(prefab, atlasResolution, frameCount, albedoAtlasTexture, normalAtlasTexture, quadSize, yPivotOffset));
		}

		// Token: 0x06006171 RID: 24945 RVA: 0x001B9107 File Offset: 0x001B7307
		public void RemoveBillboardAtlas(BillboardAtlasBinding billboardAtlasBinding)
		{
			this.billboardAtlasBindings.Remove(billboardAtlasBinding);
		}

		// Token: 0x06006172 RID: 24946 RVA: 0x00406860 File Offset: 0x00404A60
		public bool IsBillboardAtlasExists(GameObject prefab)
		{
			using (List<BillboardAtlasBinding>.Enumerator enumerator = this.billboardAtlasBindings.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.prefab == prefab)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06006173 RID: 24947 RVA: 0x001B9116 File Offset: 0x001B7316
		public bool DeleteBillboardTextures(GPUInstancerPrototype selectedPrototype)
		{
			return false;
		}

		// Token: 0x04005622 RID: 22050
		public List<BillboardAtlasBinding> billboardAtlasBindings;
	}
}
