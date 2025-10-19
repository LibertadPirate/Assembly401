using System;
using UnityEngine;

// Token: 0x020008E0 RID: 2272
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class SSRReplacement : MonoBehaviour
{
	// Token: 0x06004999 RID: 18841 RVA: 0x003A0B8C File Offset: 0x0039ED8C
	public void method_0()
	{
		this.gameObject_0 = new GameObject("ShaderCamera", new Type[]
		{
			typeof(Camera)
		});
		Camera component = base.GetComponent<Camera>();
		this.camera_0 = this.gameObject_0.GetComponent<Camera>();
		this.camera_0.CopyFrom(component);
		this.camera_0.aspect = component.aspect;
		this.camera_0.SetReplacementShader(this.ssrReplacementShader, "RenderType");
		this.camera_0.targetTexture = this.tex;
		this.camera_0.renderingPath = RenderingPath.Forward;
		this.camera_0.backgroundColor = Color.black;
		this.camera_0.clearFlags = CameraClearFlags.Color;
		this.gameObject_0.hideFlags = HideFlags.HideAndDontSave;
		this.gameObject_0.transform.parent = base.transform;
		this.gameObject_0.transform.localEulerAngles = Vector3.zero;
		this.gameObject_0.transform.localPosition = Vector3.zero;
	}

	// Token: 0x0600499A RID: 18842 RVA: 0x001A8D2C File Offset: 0x001A6F2C
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.camera_0);
	}

	// Token: 0x0600499B RID: 18843 RVA: 0x003A0C90 File Offset: 0x0039EE90
	public void OnPostRender()
	{
		if (this.camera_0 == null)
		{
			this.method_0();
		}
		this.camera_0.RenderWithShader(this.ssrReplacementShader, "RenderType");
		this.gameObject_0.transform.position = base.transform.position;
		this.gameObject_0.transform.rotation = base.transform.rotation;
	}

	// Token: 0x04003F6E RID: 16238
	public Shader ssrReplacementShader;

	// Token: 0x04003F6F RID: 16239
	public RenderTexture tex;

	// Token: 0x04003F70 RID: 16240
	private GameObject gameObject_0;

	// Token: 0x04003F71 RID: 16241
	private Camera camera_0;
}
