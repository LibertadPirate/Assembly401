using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001BAF RID: 7087
public class GClass3567 : GClass3542
{
	// Token: 0x170024AE RID: 9390
	// (get) Token: 0x0600D6F9 RID: 55033 RVA: 0x002065D1 File Offset: 0x002047D1
	// (set) Token: 0x0600D6FA RID: 55034 RVA: 0x002065D9 File Offset: 0x002047D9
	public new string ID { get; set; }

	// Token: 0x170024AF RID: 9391
	// (get) Token: 0x0600D6FB RID: 55035 RVA: 0x002065E2 File Offset: 0x002047E2
	// (set) Token: 0x0600D6FC RID: 55036 RVA: 0x002065EA File Offset: 0x002047EA
	public Vector3 PlayingPosition { get; set; }

	// Token: 0x170024B0 RID: 9392
	// (get) Token: 0x0600D6FD RID: 55037 RVA: 0x002065F3 File Offset: 0x002047F3
	// (set) Token: 0x0600D6FE RID: 55038 RVA: 0x002065FB File Offset: 0x002047FB
	public BetterSource Source { get; set; }

	// Token: 0x170024B1 RID: 9393
	// (get) Token: 0x0600D6FF RID: 55039 RVA: 0x00206604 File Offset: 0x00204804
	// (set) Token: 0x0600D700 RID: 55040 RVA: 0x0020660C File Offset: 0x0020480C
	public EOcclusionTest OcclusionTest { get; set; }

	// Token: 0x0600D701 RID: 55041 RVA: 0x00206615 File Offset: 0x00204815
	public void Invoke(string id, Vector3 originalPosition, BetterSource source, EOcclusionTest occlusionTest)
	{
		this.ID = id;
		this.PlayingPosition = originalPosition;
		this.Source = source;
		this.OcclusionTest = occlusionTest;
		base.Invoke();
	}

	// Token: 0x0600D702 RID: 55042 RVA: 0x0020663A File Offset: 0x0020483A
	public override void Reset()
	{
		this.ID = string.Empty;
		this.PlayingPosition = Vector3.zero;
		this.Source = null;
		this.OcclusionTest = EOcclusionTest.None;
	}

	// Token: 0x0400A568 RID: 42344
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A569 RID: 42345
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400A56A RID: 42346
	[CompilerGenerated]
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x0400A56B RID: 42347
	[CompilerGenerated]
	[NonSerialized]
	public EOcclusionTest EocclusionTest_0;
}
