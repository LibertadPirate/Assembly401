using System;
using UnityEngine;

// Token: 0x020006F4 RID: 1780
[RequireComponent(typeof(Light))]
public class LightShadowCasterDistance : MonoBehaviour
{
	// Token: 0x06003AA2 RID: 15010 RVA: 0x003540E8 File Offset: 0x003522E8
	public void method_0()
	{
		if (this.light_0 == null)
		{
			this.light_0 = base.GetComponent<Light>();
		}
		if (this.float_0 == null)
		{
			this.float_0 = new float[32];
		}
		for (int i = 0; i < this.float_0.Length; i++)
		{
			this.float_0[i] = this._cullDistance;
		}
		this.light_0.layerShadowCullDistances = this.float_0;
	}

	// Token: 0x06003AA3 RID: 15011 RVA: 0x0019E5DB File Offset: 0x0019C7DB
	public void Update()
	{
		this.method_0();
	}

	// Token: 0x04002EDC RID: 11996
	[SerializeField]
	private float _cullDistance = 100f;

	// Token: 0x04002EDD RID: 11997
	private Light light_0;

	// Token: 0x04002EDE RID: 11998
	private float[] float_0;
}
