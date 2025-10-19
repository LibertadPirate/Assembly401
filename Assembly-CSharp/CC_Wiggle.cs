using System;
using UnityEngine;

// Token: 0x0200008A RID: 138
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Wiggle")]
public class CC_Wiggle : CC_Base
{
	// Token: 0x06000376 RID: 886 RVA: 0x00177CFF File Offset: 0x00175EFF
	public virtual void Update()
	{
		if (this.autoTimer)
		{
			this.timer += this.speed * Time.deltaTime;
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x002756D0 File Offset: 0x002738D0
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		base.material.SetFloat(CC_Wiggle.int_0, this.timer);
		base.material.SetFloat(CC_Wiggle.int_1, this.scale);
		base.material.SetFloat(CC_Wiggle.int_2, this.str);
		Graphics.Blit(source, destination, base.material);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x0400028C RID: 652
	public float timer;

	// Token: 0x0400028D RID: 653
	public float speed = 1f;

	// Token: 0x0400028E RID: 654
	public float scale = 12f;

	// Token: 0x0400028F RID: 655
	public float str = 1f;

	// Token: 0x04000290 RID: 656
	public bool autoTimer = true;

	// Token: 0x04000291 RID: 657
	private static readonly int int_0 = Shader.PropertyToID("_Timer");

	// Token: 0x04000292 RID: 658
	private static readonly int int_1 = Shader.PropertyToID("_Scale");

	// Token: 0x04000293 RID: 659
	private static readonly int int_2 = Shader.PropertyToID("_Str");
}
