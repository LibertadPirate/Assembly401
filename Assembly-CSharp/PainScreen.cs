using System;
using UnityEngine;

// Token: 0x020008DC RID: 2268
public class PainScreen : MonoBehaviour
{
	// Token: 0x06004979 RID: 18809 RVA: 0x001A8B30 File Offset: 0x001A6D30
	public void Start()
	{
	}

	// Token: 0x0600497A RID: 18810 RVA: 0x001A8B32 File Offset: 0x001A6D32
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this._mat.SetFloat(PainScreen.int_0, this._value);
		Graphics.Blit(source, destination, this._mat);
	}

	// Token: 0x04003F4C RID: 16204
	[Range(0f, 1f)]
	[SerializeField]
	private float _value;

	// Token: 0x04003F4D RID: 16205
	[SerializeField]
	private Material _mat;

	// Token: 0x04003F4E RID: 16206
	private static readonly int int_0 = Shader.PropertyToID("_Value");
}
