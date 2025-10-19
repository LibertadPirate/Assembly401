using System;
using UnityEngine;

namespace MirzaBeig.Shaders.ImageEffects
{
	// Token: 0x02000C7E RID: 3198
	[ExecuteInEditMode]
	[Serializable]
	public class Sharpen : IEBase
	{
		// Token: 0x0600630D RID: 25357 RVA: 0x001BA022 File Offset: 0x001B8222
		public new void Awake()
		{
			base.shader = GClass872.Find("Hidden/Mirza Beig/Image Effects/Sharpen");
		}

		// Token: 0x0600630E RID: 25358 RVA: 0x001BA034 File Offset: 0x001B8234
		public new void Start()
		{
		}

		// Token: 0x0600630F RID: 25359 RVA: 0x001BA036 File Offset: 0x001B8236
		public new void Update()
		{
		}

		// Token: 0x06006310 RID: 25360 RVA: 0x001BA038 File Offset: 0x001B8238
		public new void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			base.material.SetFloat(Sharpen._strength, this.strength);
			base.material.SetFloat(Sharpen._edgeMult, this.edgeMult);
			base.blit(source, destination);
		}

		// Token: 0x0400583E RID: 22590
		[Range(-2f, 2f)]
		public float strength = 0.5f;

		// Token: 0x0400583F RID: 22591
		[Range(0f, 8f)]
		public float edgeMult = 0.2f;

		// Token: 0x04005840 RID: 22592
		private static readonly int _strength = Shader.PropertyToID("_strength");

		// Token: 0x04005841 RID: 22593
		private static readonly int _edgeMult = Shader.PropertyToID("_edgeMult");
	}
}
