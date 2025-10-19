using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x020008E2 RID: 2274
[CreateAssetMenu(fileName = "TextureArray", menuName = "Scriptable objects/TextureArray")]
[PreferBinarySerialization]
public class TexArraySO : ScriptableObject
{
	// Token: 0x060049A1 RID: 18849 RVA: 0x003A0DCC File Offset: 0x0039EFCC
	public static void smethod_0(Texture2DArray textureArray, Texture2D[] textures)
	{
		for (int i = 0; i < textures.Length; i++)
		{
			Color32[] colors = TexArraySO.smethod_1(textures[i], textureArray.width, textureArray.height);
			textureArray.SetPixels32(colors, i);
		}
		textureArray.Apply(true, true);
	}

	// Token: 0x060049A2 RID: 18850 RVA: 0x003A0E0C File Offset: 0x0039F00C
	public static Color32[] smethod_1(Texture2D texture, int width, int height)
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
		Graphics.Blit(texture, temporary);
		RenderTexture.active = temporary;
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.ARGB32, false);
		texture2D.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0, false);
		texture2D.Apply(false, false);
		Color32[] pixels = texture2D.GetPixels32();
		UnityEngine.Object.DestroyImmediate(texture2D);
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return pixels;
	}

	// Token: 0x060049A3 RID: 18851 RVA: 0x003A0E7C File Offset: 0x0039F07C
	public bool method_0(Texture2D[] textures, ref string errorMessage, ref InfoMessageType? messageType)
	{
		if (textures.Length < 1)
		{
			errorMessage = " Must be at least 1 texture";
			messageType = new InfoMessageType?(InfoMessageType.Error);
			return false;
		}
		HashSet<Texture2D> hashSet = new HashSet<Texture2D>();
		for (int i = 0; i < textures.Length; i++)
		{
			if (hashSet.Contains(textures[i]))
			{
				errorMessage = string.Format("The array contains entries of the same texture '{0}'", textures[i].name);
				messageType = new InfoMessageType?(InfoMessageType.Error);
				return false;
			}
			hashSet.Add(textures[i]);
		}
		return true;
	}

	// Token: 0x060049A4 RID: 18852 RVA: 0x003A0EF0 File Offset: 0x0039F0F0
	public bool method_1(Texture2D[] textures, ref string errorMessage, ref InfoMessageType? messageType)
	{
		new HashSet<Texture2D>();
		for (int i = 0; i < textures.Length; i++)
		{
			if (textures[i].width < this._width || textures[i].height < this._height)
			{
				errorMessage = string.Format("'{0}' texture have smaller resolution than the array, it will be scaled up", textures[i].name);
				messageType = new InfoMessageType?(InfoMessageType.Warning);
				return false;
			}
		}
		return true;
	}

	// Token: 0x04003F78 RID: 16248
	[Delayed]
	[SerializeField]
	private int _width = 256;

	// Token: 0x04003F79 RID: 16249
	[Delayed]
	[SerializeField]
	private int _height = 256;

	// Token: 0x04003F7A RID: 16250
	[SerializeField]
	private TextureFormat _format = TextureFormat.ARGB32;

	// Token: 0x04003F7B RID: 16251
	[SerializeField]
	private bool _mips = true;

	// Token: 0x04003F7C RID: 16252
	[SerializeField]
	private Texture2D[] _textures;

	// Token: 0x04003F7D RID: 16253
	[SerializeField]
	[HideInInspector]
	private Texture2DArray _textureArray;

	// Token: 0x04003F7E RID: 16254
	[SerializeField]
	[HideInInspector]
	private bool _hadMips;
}
