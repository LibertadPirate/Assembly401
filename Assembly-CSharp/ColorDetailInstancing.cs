using System;
using UnityEngine;

// Token: 0x020008E1 RID: 2273
public class ColorDetailInstancing : MonoBehaviour
{
	// Token: 0x0600499D RID: 18845 RVA: 0x003A0D00 File Offset: 0x0039EF00
	public static void smethod_0(ColorDetailInstancing.MaterialControlls[] controlls)
	{
		if (ColorDetailInstancing.materialPropertyBlock_0 == null)
		{
			ColorDetailInstancing.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}
		for (int i = 0; i < controlls.Length; i++)
		{
			ColorDetailInstancing.materialPropertyBlock_0.SetColor(ColorDetailInstancing.int_0, controlls[i].Color);
			ColorDetailInstancing.materialPropertyBlock_0.SetVector(ColorDetailInstancing.int_1, new Vector4((float)controlls[i].DetailTexIndex, controlls[i].DetailScale));
			for (int j = 0; j < controlls[i].Links.Length; j++)
			{
				controlls[i].Links[j].MeshRenderer.SetPropertyBlock(ColorDetailInstancing.materialPropertyBlock_0, controlls[i].Links[j].MaterialIndex);
			}
		}
	}

	// Token: 0x0600499E RID: 18846 RVA: 0x001A8D41 File Offset: 0x001A6F41
	public void Awake()
	{
		ColorDetailInstancing.smethod_0(this._materials);
	}

	// Token: 0x04003F72 RID: 16242
	private static Shader shader_0;

	// Token: 0x04003F73 RID: 16243
	private static readonly int int_0 = Shader.PropertyToID("_DetailColor");

	// Token: 0x04003F74 RID: 16244
	private static readonly int int_1 = Shader.PropertyToID("_DetailValues");

	// Token: 0x04003F75 RID: 16245
	private static readonly int int_2 = Shader.PropertyToID("_DetailArray");

	// Token: 0x04003F76 RID: 16246
	private static MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003F77 RID: 16247
	[SerializeField]
	private ColorDetailInstancing.MaterialControlls[] _materials;

	// Token: 0x02002598 RID: 9624
	[Serializable]
	public struct MaterialLink
	{
		// Token: 0x0601175E RID: 71518 RVA: 0x0023575A File Offset: 0x0023395A
		public MaterialLink(MeshRenderer meshRenderer, int materialIndex)
		{
			this.MeshRenderer = meshRenderer;
			this.MaterialIndex = materialIndex;
		}

		// Token: 0x0400DD57 RID: 56663
		public MeshRenderer MeshRenderer;

		// Token: 0x0400DD58 RID: 56664
		public int MaterialIndex;
	}

	// Token: 0x02002599 RID: 9625
	[Serializable]
	public struct MaterialControlls
	{
		// Token: 0x0400DD59 RID: 56665
		public Material material;

		// Token: 0x0400DD5A RID: 56666
		public Color Color;

		// Token: 0x0400DD5B RID: 56667
		public int DetailTexIndex;

		// Token: 0x0400DD5C RID: 56668
		public float DetailScale;

		// Token: 0x0400DD5D RID: 56669
		[HideInInspector]
		public ColorDetailInstancing.MaterialLink[] Links;
	}
}
