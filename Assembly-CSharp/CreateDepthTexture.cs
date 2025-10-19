using System;
using UnityEngine;

// Token: 0x02000931 RID: 2353
public class CreateDepthTexture : MonoBehaviour
{
	// Token: 0x06004C44 RID: 19524 RVA: 0x003B13B8 File Offset: 0x003AF5B8
	public void Start()
	{
		this.material_0 = new Material(GClass872.Find("Hidden/ShowDepth"));
		this._rt = new RenderTexture(1024, 1024, 0)
		{
			name = "CreateDepthTexture _rt",
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Point,
			format = RenderTextureFormat.RHalf
		};
	}

	// Token: 0x06004C45 RID: 19525 RVA: 0x001AAA69 File Offset: 0x001A8C69
	public void OnRenderImage(RenderTexture s, RenderTexture d)
	{
		Graphics.Blit(s, this._rt, this.material_0);
		Shader.SetGlobalTexture(CreateDepthTexture.int_0, this._rt);
		Graphics.CopyTexture(s, d);
	}

	// Token: 0x0400439F RID: 17311
	private Material material_0;

	// Token: 0x040043A0 RID: 17312
	public RenderTexture _rt;

	// Token: 0x040043A1 RID: 17313
	private static readonly int int_0 = Shader.PropertyToID("_CameraDepthTextureDeferred");
}
