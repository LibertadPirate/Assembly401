using System;
using UnityEngine;

// Token: 0x02000971 RID: 2417
public class PreviewFilter : MonoBehaviour
{
	// Token: 0x06004ECE RID: 20174 RVA: 0x001AC6F4 File Offset: 0x001AA8F4
	public void OnEnable()
	{
		Camera component = base.GetComponent<Camera>();
		component.clearFlags = CameraClearFlags.Color;
		component.backgroundColor = new Color(1f, 0f, 1f, 0f);
	}

	// Token: 0x06004ECF RID: 20175 RVA: 0x001AC721 File Offset: 0x001AA921
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, this.material);
	}

	// Token: 0x04004603 RID: 17923
	public Material material;
}
