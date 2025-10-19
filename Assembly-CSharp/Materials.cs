using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020006E1 RID: 1761
public class Materials : MonoBehaviour
{
	// Token: 0x06003A36 RID: 14902 RVA: 0x00352D84 File Offset: 0x00350F84
	public void Start()
	{
		Material material = this.target.GetComponent<Renderer>().material;
		this.tween_0 = material.DOColor(this.toColor, 1f).SetLoops(-1, LoopType.Yoyo).Pause<TweenerCore<Color, Color, ColorOptions>>();
		this.tween_1 = material.DOColor(new Color(0f, 0f, 0f, 0f), "_EmissionColor", 1f).SetLoops(-1, LoopType.Yoyo).Pause<TweenerCore<Color, Color, ColorOptions>>();
		this.tween_2 = material.DOOffset(new Vector2(1f, 1f), 1f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental).Pause<TweenerCore<Vector2, Vector2, VectorOptions>>();
	}

	// Token: 0x06003A37 RID: 14903 RVA: 0x0019E0C2 File Offset: 0x0019C2C2
	public void ToggleColor()
	{
		this.tween_0.TogglePause();
	}

	// Token: 0x06003A38 RID: 14904 RVA: 0x0019E0CF File Offset: 0x0019C2CF
	public void ToggleEmission()
	{
		this.tween_1.TogglePause();
	}

	// Token: 0x06003A39 RID: 14905 RVA: 0x0019E0DC File Offset: 0x0019C2DC
	public void ToggleOffset()
	{
		this.tween_2.TogglePause();
	}

	// Token: 0x04002E8C RID: 11916
	public GameObject target;

	// Token: 0x04002E8D RID: 11917
	public Color toColor;

	// Token: 0x04002E8E RID: 11918
	private Tween tween_0;

	// Token: 0x04002E8F RID: 11919
	private Tween tween_1;

	// Token: 0x04002E90 RID: 11920
	private Tween tween_2;
}
