using System;

// Token: 0x020016BE RID: 5822
public class GClass2783 : GInterface312
{
	// Token: 0x17001D2B RID: 7467
	// (get) Token: 0x0600B72A RID: 46890 RVA: 0x001F07CD File Offset: 0x001EE9CD
	public bool IsScheduleDenied
	{
		get
		{
			return this.Ginterface307_0.IsScheduleDenied;
		}
	}

	// Token: 0x17001D2C RID: 7468
	// (get) Token: 0x0600B72B RID: 46891 RVA: 0x001F07DA File Offset: 0x001EE9DA
	public bool CanInteract
	{
		get
		{
			return this.Ginterface307_0.CanInteract;
		}
	}

	// Token: 0x17001D2D RID: 7469
	// (get) Token: 0x0600B72C RID: 46892 RVA: 0x001F07E7 File Offset: 0x001EE9E7
	public bool IsInteractionPlaying
	{
		get
		{
			return this.Ginterface307_0.IsInteractionPlaying;
		}
	}

	// Token: 0x0600B72D RID: 46893 RVA: 0x005238A0 File Offset: 0x00521AA0
	public GClass2783(int interactionsLayerIndex, IAnimator animator)
	{
		GInterface311[] behaviours = animator.GetBehaviours<GInterface311>();
		this.Ginterface306_0 = new GClass2727(animator);
		this.Ginterface307_0 = new GClass2728(behaviours);
		this.method_0();
	}

	// Token: 0x0600B72E RID: 46894 RVA: 0x001F07F4 File Offset: 0x001EE9F4
	public void SetInteraction(EInteraction interaction)
	{
		this.Ginterface307_0.SetInteraction(interaction);
	}

	// Token: 0x0600B72F RID: 46895 RVA: 0x001F0802 File Offset: 0x001EEA02
	public void Dispose()
	{
		this.method_1();
		this.Ginterface307_0.Dispose();
		this.Ginterface306_0.Dispose();
	}

	// Token: 0x0600B730 RID: 46896 RVA: 0x005238D8 File Offset: 0x00521AD8
	public void method_0()
	{
		this.Ginterface307_0.OnInteractionForceResetEvent += this.method_4;
		this.Ginterface307_0.OnInteractionNeededPlayEvent += this.method_2;
		this.Ginterface307_0.OnInteractionStatusChangedEvent += this.method_3;
	}

	// Token: 0x0600B731 RID: 46897 RVA: 0x0052392C File Offset: 0x00521B2C
	public void method_1()
	{
		this.Ginterface307_0.OnInteractionForceResetEvent -= this.method_4;
		this.Ginterface307_0.OnInteractionNeededPlayEvent -= this.method_2;
		this.Ginterface307_0.OnInteractionStatusChangedEvent -= this.method_3;
	}

	// Token: 0x0600B732 RID: 46898 RVA: 0x001F0820 File Offset: 0x001EEA20
	public void method_2(byte interactionIndex)
	{
		this.Ginterface306_0.ShowInteraction(interactionIndex);
	}

	// Token: 0x0600B733 RID: 46899 RVA: 0x001F082E File Offset: 0x001EEA2E
	public void method_3(GStruct326 callback)
	{
		if (callback.Status == EInteractionStatus.Finished)
		{
			this.Ginterface306_0.StopInteraction();
		}
	}

	// Token: 0x0600B734 RID: 46900 RVA: 0x001F0844 File Offset: 0x001EEA44
	public void method_4()
	{
		this.Ginterface306_0.ResetInteraction();
	}

	// Token: 0x0600B735 RID: 46901 RVA: 0x001F0851 File Offset: 0x001EEA51
	public void ForceStopInteractions()
	{
		this.Ginterface307_0.ForceReset();
	}

	// Token: 0x040092B8 RID: 37560
	[NonSerialized]
	public GInterface307 Ginterface307_0;

	// Token: 0x040092B9 RID: 37561
	[NonSerialized]
	public GInterface306 Ginterface306_0;
}
