using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006E8 RID: 1768
public class CultistSignEffect : HalloweenEffect
{
	// Token: 0x06003A50 RID: 14928 RVA: 0x0019E1E6 File Offset: 0x0019C3E6
	public void Initialize()
	{
		this.meshRenderer_0 = base.GetComponent<MeshRenderer>();
		this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		this.method_0();
	}

	// Token: 0x06003A51 RID: 14929 RVA: 0x0019E205 File Offset: 0x0019C405
	public void SetValue(bool value)
	{
		this.bool_0 = value;
	}

	// Token: 0x06003A52 RID: 14930 RVA: 0x0019E20E File Offset: 0x0019C40E
	public override IEnumerator RunProcess()
	{
		CultistSignEffect.Class495 @class = new CultistSignEffect.Class495(0);
		@class.cultistSignEffect_0 = this;
		return @class;
	}

	// Token: 0x06003A53 RID: 14931 RVA: 0x0019E21D File Offset: 0x0019C41D
	public void OnDestroy()
	{
		base.Abort();
		this.method_0();
	}

	// Token: 0x06003A54 RID: 14932 RVA: 0x00353304 File Offset: 0x00351504
	public void method_0()
	{
		this._dissolvePower = 1f;
		if (this.materialPropertyBlock_0 != null)
		{
			this.materialPropertyBlock_0.SetFloat(CultistSignEffect.int_0, this._dissolvePower);
		}
		if (this.meshRenderer_0 != null)
		{
			this.meshRenderer_0.SetPropertyBlock(this.materialPropertyBlock_0);
		}
	}

	// Token: 0x04002EAC RID: 11948
	private static readonly int int_0 = Shader.PropertyToID("_Dissolve");

	// Token: 0x04002EAD RID: 11949
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04002EAE RID: 11950
	private MeshRenderer meshRenderer_0;

	// Token: 0x04002EAF RID: 11951
	private bool bool_0;

	// Token: 0x04002EB0 RID: 11952
	[SerializeField]
	[Range(0f, 1f)]
	private float _dissolvePower;

	// Token: 0x04002EB1 RID: 11953
	[SerializeField]
	[Range(1f, 5f)]
	private float _interpolateTime = 1f;
}
