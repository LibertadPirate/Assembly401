using System;
using UnityEngine;

// Token: 0x020008E8 RID: 2280
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class StuckFPS : MonoBehaviour
{
	// Token: 0x060049DB RID: 18907 RVA: 0x003A2C14 File Offset: 0x003A0E14
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.renderTexture_0 == null)
		{
			this.renderTexture_0 = new RenderTexture(source.width, source.height, source.depth)
			{
				name = "Last Frame"
			};
		}
		int num = UnityEngine.Random.Range(this._minFramerate, this._maxFramerate);
		if (Time.time - this.float_0 > 1f / (float)num)
		{
			Graphics.Blit(source, this.renderTexture_0);
			this.float_0 = Time.time;
		}
		Graphics.Blit(this.renderTexture_0, destination);
	}

	// Token: 0x060049DC RID: 18908 RVA: 0x001A8F71 File Offset: 0x001A7171
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
	}

	// Token: 0x04003FB5 RID: 16309
	[SerializeField]
	private int _minFramerate = 60;

	// Token: 0x04003FB6 RID: 16310
	[SerializeField]
	private int _maxFramerate = 60;

	// Token: 0x04003FB7 RID: 16311
	private RenderTexture renderTexture_0;

	// Token: 0x04003FB8 RID: 16312
	private float float_0;
}
