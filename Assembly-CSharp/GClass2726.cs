using System;
using EFT.AnimatedInteractionsSubsystem;

// Token: 0x0200167B RID: 5755
public class GClass2726 : IAnimatedInteractions
{
	// Token: 0x17001CFC RID: 7420
	// (get) Token: 0x0600B67D RID: 46717 RVA: 0x001F0363 File Offset: 0x001EE563
	public bool IsScheduleDenied
	{
		get
		{
			return this.Ginterface312_0.IsScheduleDenied;
		}
	}

	// Token: 0x17001CFD RID: 7421
	// (get) Token: 0x0600B67E RID: 46718 RVA: 0x001F0370 File Offset: 0x001EE570
	public bool CanInteract
	{
		get
		{
			return this.Ginterface312_0.CanInteract;
		}
	}

	// Token: 0x17001CFE RID: 7422
	// (get) Token: 0x0600B67F RID: 46719 RVA: 0x001F037D File Offset: 0x001EE57D
	public bool IsInteractionPlaying
	{
		get
		{
			return this.Ginterface312_0.IsInteractionPlaying;
		}
	}

	// Token: 0x0600B680 RID: 46720 RVA: 0x001F038A File Offset: 0x001EE58A
	public GClass2726(int interactionsLayerIndex, IAnimator animator)
	{
		this.Ginterface312_0 = new GClass2783(interactionsLayerIndex, animator);
	}

	// Token: 0x0600B681 RID: 46721 RVA: 0x001F039F File Offset: 0x001EE59F
	public void SetInteraction(EInteraction interaction)
	{
		this.Ginterface312_0.SetInteraction(interaction);
	}

	// Token: 0x0600B682 RID: 46722 RVA: 0x001F03AD File Offset: 0x001EE5AD
	public void ForceStopInteractions()
	{
		this.Ginterface312_0.ForceStopInteractions();
	}

	// Token: 0x0600B683 RID: 46723 RVA: 0x001F03BA File Offset: 0x001EE5BA
	public void Dispose()
	{
		this.Ginterface312_0.Dispose();
	}

	// Token: 0x04009296 RID: 37526
	[NonSerialized]
	public GInterface312 Ginterface312_0;
}
