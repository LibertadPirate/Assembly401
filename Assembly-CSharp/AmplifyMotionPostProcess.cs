using System;
using UnityEngine;

// Token: 0x02000065 RID: 101
[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class AmplifyMotionPostProcess : MonoBehaviour
{
	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060002E9 RID: 745 RVA: 0x001771EF File Offset: 0x001753EF
	// (set) Token: 0x060002EA RID: 746 RVA: 0x001771F7 File Offset: 0x001753F7
	public AmplifyMotionEffectBase Instance
	{
		get
		{
			return this.amplifyMotionEffectBase_0;
		}
		set
		{
			this.amplifyMotionEffectBase_0 = value;
		}
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00177200 File Offset: 0x00175400
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.amplifyMotionEffectBase_0 != null)
		{
			this.amplifyMotionEffectBase_0.PostProcess(source, destination);
		}
	}

	// Token: 0x0400015E RID: 350
	private AmplifyMotionEffectBase amplifyMotionEffectBase_0;
}
