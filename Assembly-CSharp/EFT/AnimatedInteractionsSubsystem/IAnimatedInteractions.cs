using System;

namespace EFT.AnimatedInteractionsSubsystem
{
	// Token: 0x0200167C RID: 5756
	public interface IAnimatedInteractions
	{
		// Token: 0x17001CFF RID: 7423
		// (get) Token: 0x0600B684 RID: 46724
		bool IsInteractionPlaying { get; }

		// Token: 0x17001D00 RID: 7424
		// (get) Token: 0x0600B685 RID: 46725
		bool IsScheduleDenied { get; }

		// Token: 0x17001D01 RID: 7425
		// (get) Token: 0x0600B686 RID: 46726
		bool CanInteract { get; }

		// Token: 0x0600B687 RID: 46727
		void SetInteraction(EInteraction interaction);

		// Token: 0x0600B688 RID: 46728
		void ForceStopInteractions();

		// Token: 0x0600B689 RID: 46729
		void Dispose();
	}
}
