using System;
using UnityEngine;

// Token: 0x02000897 RID: 2199
public class PostprocessGrayscale : Posteffect
{
	// Token: 0x060047AB RID: 18347 RVA: 0x001A77AA File Offset: 0x001A59AA
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x060047AC RID: 18348 RVA: 0x00392ED8 File Offset: 0x003910D8
	public override void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		base.OnRenderImage(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04003CE3 RID: 15587
	private SSAAPropagator ssaapropagator_0;
}
