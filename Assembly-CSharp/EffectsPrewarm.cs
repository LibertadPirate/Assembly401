using System;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using Systems.Effects;
using UnityEngine;

// Token: 0x0200088A RID: 2186
public class EffectsPrewarm : MonoBehaviour
{
	// Token: 0x0600470D RID: 18189 RVA: 0x001A6ED5 File Offset: 0x001A50D5
	public void Start()
	{
		this.method_0();
		this.method_1();
		this.method_2();
	}

	// Token: 0x0600470E RID: 18190 RVA: 0x0038DE90 File Offset: 0x0038C090
	public void method_0()
	{
		if (this.gameObject_0 == null)
		{
			this.gameObject_0 = new GameObject("EffectsPrewarmCamera", new Type[]
			{
				typeof(Camera)
			});
			this.gameObject_0.transform.SetParent(base.transform);
			this.gameObject_0.transform.position = new Vector3(0f, -1000f, 0f);
		}
		this.camera_0 = this.gameObject_0.GetComponent<Camera>();
		this.renderTexture_0 = new RenderTexture(this.camera_0.pixelWidth, this.camera_0.pixelHeight, 24);
		this.camera_0.name = "Effects Prewarm Camera RT";
		this.camera_0.targetTexture = this.renderTexture_0;
	}

	// Token: 0x0600470F RID: 18191 RVA: 0x0038DF60 File Offset: 0x0038C160
	public void method_1()
	{
		ParticleSystem[] array = GClass870.FindUnityObjectsOfType<ParticleSystem>();
		Vector3 position = this.camera_0.transform.position + this.camera_0.transform.forward;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Emit(new ParticleSystem.EmitParams
			{
				position = position,
				startLifetime = 1f,
				velocity = Vector3.zero,
				startColor = Color.white,
				startSize = 1f
			}, 1);
		}
		foreach (MaterialType material in Enum.GetValues(typeof(MaterialType)).Cast<MaterialType>())
		{
			Singleton<Effects>.Instance.PrewarmEmit(material, null, position, Vector3.one, 1f, false, true, EPointOfView.ThirdPerson);
		}
	}

	// Token: 0x06004710 RID: 18192 RVA: 0x001A6EE9 File Offset: 0x001A50E9
	public void method_2()
	{
		UnityEngine.Object.DestroyImmediate(this.gameObject_0);
		UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
	}

	// Token: 0x04003B7C RID: 15228
	private GameObject gameObject_0;

	// Token: 0x04003B7D RID: 15229
	private Camera camera_0;

	// Token: 0x04003B7E RID: 15230
	private RenderTexture renderTexture_0;
}
