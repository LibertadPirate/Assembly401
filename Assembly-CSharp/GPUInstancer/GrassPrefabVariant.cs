using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C77 RID: 3191
	public class GrassPrefabVariant : MonoBehaviour
	{
		// Token: 0x060062DF RID: 25311 RVA: 0x001B9CB1 File Offset: 0x001B7EB1
		public void OnValidate()
		{
			if (Application.isPlaying)
			{
				return;
			}
			this.method_0();
		}

		// Token: 0x060062E0 RID: 25312 RVA: 0x00416194 File Offset: 0x00414394
		public void method_0()
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>();
			materialPropertyBlock.SetInt(GrassPrefabVariant.string_0, this.ArrayIndex);
			materialPropertyBlock.SetColor(GrassPrefabVariant.string_1, this.DryColor);
			materialPropertyBlock.SetColor(GrassPrefabVariant.string_2, this.HealthyColor);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetPropertyBlock(materialPropertyBlock);
			}
		}

		// Token: 0x04005813 RID: 22547
		[SerializeField]
		public int ArrayIndex;

		// Token: 0x04005814 RID: 22548
		[SerializeField]
		private Color DryColor = new Color(0.47f, 0.5f, 0.3f, 1f);

		// Token: 0x04005815 RID: 22549
		[SerializeField]
		private Color HealthyColor = Color.white;

		// Token: 0x04005816 RID: 22550
		private static readonly string string_0 = "_ArrayIndex";

		// Token: 0x04005817 RID: 22551
		private static readonly string string_1 = "_DryColor";

		// Token: 0x04005818 RID: 22552
		private static readonly string string_2 = "_HealthyColor";
	}
}
