using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000748 RID: 1864
[ExecuteInEditMode]
public class PlaceAndScreenObject : MonoBehaviour
{
	// Token: 0x06003DFB RID: 15867 RVA: 0x003652DC File Offset: 0x003634DC
	public void Init(List<Vector3> screenshotAngles)
	{
		if (!this._camera)
		{
			this._camera = Camera.main;
		}
		this.list_0 = new List<Quaternion>();
		foreach (Vector3 euler in screenshotAngles)
		{
			this.list_0.Add(Quaternion.Euler(euler));
		}
	}

	// Token: 0x06003DFC RID: 15868 RVA: 0x00365358 File Offset: 0x00363558
	public void PlaceObject(GameObject prefab)
	{
		if (this.gameObject_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.gameObject_0);
			this.gameObject_0 = null;
		}
		this.gameObject_0 = UnityEngine.Object.Instantiate<GameObject>(prefab, Vector3.zero, Quaternion.identity);
		this.gameObject_0.name = prefab.name;
	}

	// Token: 0x06003DFD RID: 15869 RVA: 0x003653AC File Offset: 0x003635AC
	public string TakeScreenshot(string filePath, int texWidth, int texHeight)
	{
		if (this.gameObject_0 == null)
		{
			return null;
		}
		if (!Directory.Exists(filePath))
		{
			Directory.CreateDirectory(filePath);
		}
		string text = string.Empty;
		List<string> list = new List<string>();
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.gameObject_0.transform.rotation = this.list_0[i];
			GClass926.CenterByBounds(this.gameObject_0, this._camera, 1f, new PreviewPivot.IconSettings());
			string text2 = string.Format("{0}/{1}{2}.png", filePath, this.gameObject_0.name, i);
			list.Add(text2);
			this.method_0(text2, texWidth, texHeight);
			if (string.IsNullOrEmpty(text))
			{
				text = text2;
			}
		}
		return text;
	}

	// Token: 0x06003DFE RID: 15870 RVA: 0x001A0BCE File Offset: 0x0019EDCE
	public void ClearScene()
	{
		if (this.gameObject_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.gameObject_0);
		}
	}

	// Token: 0x06003DFF RID: 15871 RVA: 0x0036546C File Offset: 0x0036366C
	public void method_0(string filePath, int texWidth, int texHeight)
	{
		this._camera.clearFlags = CameraClearFlags.Color;
		this._camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
		this._camera.useOcclusionCulling = false;
		RenderTexture renderTexture = new RenderTexture(texWidth, texHeight, 24)
		{
			name = "PlaceAndScreenObject RT"
		};
		this._camera.targetTexture = renderTexture;
		Texture2D texture2D = new Texture2D(texWidth, texHeight, TextureFormat.RGB24, false);
		texture2D.name = "ScreenshotPlaceAndScreen";
		this._camera.Render();
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, (float)texWidth, (float)texHeight), 0, 0);
		this._camera.targetTexture = null;
		RenderTexture.active = null;
		UnityEngine.Object.DestroyImmediate(renderTexture);
		byte[] bytes = texture2D.EncodeToPNG();
		File.WriteAllBytes(filePath, bytes);
	}

	// Token: 0x0400326F RID: 12911
	private List<Quaternion> list_0;

	// Token: 0x04003270 RID: 12912
	private GameObject gameObject_0;

	// Token: 0x04003271 RID: 12913
	[SerializeField]
	private Camera _camera;
}
