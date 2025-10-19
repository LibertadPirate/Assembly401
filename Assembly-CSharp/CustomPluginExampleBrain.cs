using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020006DB RID: 1755
public class CustomPluginExampleBrain : MonoBehaviour
{
	// Token: 0x06003A17 RID: 14871 RVA: 0x0019DE94 File Offset: 0x0019C094
	public void Start()
	{
		DOTween.To<GStruct56, GStruct56, NoOptions>(CustomPluginExampleBrain.gclass873_0, new DOGetter<GStruct56>(this.method_0), new DOSetter<GStruct56>(this.method_1), new GStruct56(20f, 100f), 4f);
	}

	// Token: 0x06003A18 RID: 14872 RVA: 0x0019DECD File Offset: 0x0019C0CD
	public void Update()
	{
		this.txtCustomRange.text = this.gstruct56_0.min.ToString() + "\n" + this.gstruct56_0.max.ToString();
	}

	// Token: 0x06003A1B RID: 14875 RVA: 0x0019DF2D File Offset: 0x0019C12D
	[CompilerGenerated]
	public GStruct56 method_0()
	{
		return this.gstruct56_0;
	}

	// Token: 0x06003A1C RID: 14876 RVA: 0x0019DF35 File Offset: 0x0019C135
	[CompilerGenerated]
	public void method_1(GStruct56 x)
	{
		this.gstruct56_0 = x;
	}

	// Token: 0x04002E7B RID: 11899
	public Text txtCustomRange;

	// Token: 0x04002E7C RID: 11900
	private GStruct56 gstruct56_0 = new GStruct56(0f, 10f);

	// Token: 0x04002E7D RID: 11901
	private static GClass873 gclass873_0 = new GClass873();
}
