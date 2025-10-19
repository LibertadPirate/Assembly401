using System;
using UnityEngine;

// Token: 0x0200092A RID: 2346
public class WeaponCubeMapper : CubeMapper
{
	// Token: 0x06004C05 RID: 19461 RVA: 0x003AFE20 File Offset: 0x003AE020
	public override void Update()
	{
		float num = Vector3.Dot(-base.transform.up, -Vector3.up);
		Shader.SetGlobalFloat(WeaponCubeMapper.int_4, num);
		Shader.SetGlobalFloat(WeaponCubeMapper.int_5, num - this.float_0);
		this.float_0 = num;
		base.Update();
	}

	// Token: 0x04004331 RID: 17201
	private float float_0;

	// Token: 0x04004332 RID: 17202
	private static readonly int int_4 = Shader.PropertyToID("_WeaponDirection");

	// Token: 0x04004333 RID: 17203
	private static readonly int int_5 = Shader.PropertyToID("_WeaponDelta");
}
