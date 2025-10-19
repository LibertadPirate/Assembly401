using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200095D RID: 2397
[ExecuteInEditMode]
public class EditorScreenshoter : MonoBehaviour
{
	// Token: 0x06004E0C RID: 19980 RVA: 0x003B6F50 File Offset: 0x003B5150
	public static Texture2D MakeScreenshot(Camera camera, int width, int height)
	{
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.name = "EditorScreenshoter";
		texture2D.filterMode = FilterMode.Point;
		RenderTexture targetTexture = camera.targetTexture;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
		temporary.filterMode = FilterMode.Point;
		CommandBuffer[] commandBuffers = camera.GetCommandBuffers(CameraEvent.AfterLighting);
		foreach (CommandBuffer buffer in commandBuffers)
		{
			camera.RemoveCommandBuffer(CameraEvent.AfterLighting, buffer);
		}
		camera.targetTexture = temporary;
		camera.Render();
		RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
		temporary2.filterMode = FilterMode.Point;
		GClass972.TransformTexture(temporary, new Color(0f, 0f, 0f, 1f), new Color(1f, 1f, 1f, 0f), temporary2);
		RenderTexture.active = temporary2;
		texture2D.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0);
		texture2D.Apply();
		camera.targetTexture = targetTexture;
		RenderTexture.active = null;
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		foreach (CommandBuffer buffer2 in commandBuffers)
		{
			camera.AddCommandBuffer(CameraEvent.AfterLighting, buffer2);
		}
		return texture2D;
	}

	// Token: 0x06004E0D RID: 19981 RVA: 0x003B7084 File Offset: 0x003B5284
	public void MakeScreenshotAndSave()
	{
		string str = Application.dataPath.Substring(0, Application.dataPath.Length - 7);
		if (!Directory.Exists(str + "/EFT_Screenshots/"))
		{
			Directory.CreateDirectory(str + "/EFT_Screenshots/");
		}
		this._screenshot = EditorScreenshoter.MakeScreenshot(this._camera, (int)this._textureDimensions.x, (int)this._textureDimensions.y);
		string text = str + "/EFT_Screenshots/eft_screenshot" + EFTDateTimeClass.Now.ToString("[HH-mm-ss]dd-MM-yyyy") + ".png";
		File.WriteAllBytes(text, this._screenshot.EncodeToPNG());
		Debug.Log("Screenshot saved at " + text);
	}

	// Token: 0x04004501 RID: 17665
	[SerializeField]
	private Camera _camera;

	// Token: 0x04004502 RID: 17666
	[SerializeField]
	private Vector2 _textureDimensions = new Vector2(4096f, 4096f);

	// Token: 0x04004503 RID: 17667
	[SerializeField]
	private Texture2D _screenshot;

	// Token: 0x04004504 RID: 17668
	public const string ScreenshotsDirectory = "/EFT_Screenshots/";
}
