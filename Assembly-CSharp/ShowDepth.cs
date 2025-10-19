using System;
using UnityEngine;

// Token: 0x02000933 RID: 2355
public class ShowDepth : MonoBehaviour
{
	// Token: 0x06004C54 RID: 19540 RVA: 0x001AAB51 File Offset: 0x001A8D51
	public void Start()
	{
		this.material_0 = new Material(GClass872.Find("Hidden/ShowDepth"));
	}

	// Token: 0x06004C55 RID: 19541 RVA: 0x001AAB68 File Offset: 0x001A8D68
	public void OnRenderImage(RenderTexture s, RenderTexture d)
	{
		Graphics.Blit(s, d, this.material_0);
	}

	// Token: 0x040043B3 RID: 17331
	private Material material_0;
}
