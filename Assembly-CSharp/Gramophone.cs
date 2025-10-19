using System;
using EFT;
using UnityEngine;

// Token: 0x0200072C RID: 1836
public class Gramophone : MonoBehaviour
{
	// Token: 0x06003CDC RID: 15580 RVA: 0x00362F68 File Offset: 0x00361168
	public void Update()
	{
		if (this.Bank == null)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, this.Bank, CameraClass.Instance.Distance(base.transform.position), this.Bank.RandomVolume, this.BlendOverride, this.Environment, EOcclusionTest.None, true, false);
		}
	}

	// Token: 0x040031FC RID: 12796
	public SoundBank Bank;

	// Token: 0x040031FD RID: 12797
	public float BlendOverride = -1f;

	// Token: 0x040031FE RID: 12798
	public EnvironmentType Environment;

	// Token: 0x040031FF RID: 12799
	private SoundBank soundBank_0;
}
