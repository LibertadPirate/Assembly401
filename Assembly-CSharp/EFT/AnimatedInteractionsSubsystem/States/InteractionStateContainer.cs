using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.AnimatedInteractionsSubsystem.States
{
	// Token: 0x020016B7 RID: 5815
	public class InteractionStateContainer : StateMachineBehaviour, GInterface311, IStateBehaviour
	{
		// Token: 0x17001D25 RID: 7461
		// (get) Token: 0x0600B71A RID: 46874 RVA: 0x001F077C File Offset: 0x001EE97C
		public EInteraction Interaction
		{
			get
			{
				return this._interactionName;
			}
		}

		// Token: 0x17001D26 RID: 7462
		// (get) Token: 0x0600B71B RID: 46875 RVA: 0x001F0784 File Offset: 0x001EE984
		// (set) Token: 0x0600B71C RID: 46876 RVA: 0x001F078C File Offset: 0x001EE98C
		public GClass2738 EncapsulatedState { get; set; }

		// Token: 0x0600B71D RID: 46877 RVA: 0x00523740 File Offset: 0x00521940
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (this.EncapsulatedState == null)
			{
				return;
			}
			GStruct326 callback = new GStruct326
			{
				Interaction = this._interactionName,
				Status = EInteractionStatus.Started
			};
			this.EncapsulatedState.OnStateEnter(callback);
		}

		// Token: 0x0600B71E RID: 46878 RVA: 0x00523784 File Offset: 0x00521984
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (this.EncapsulatedState == null)
			{
				return;
			}
			GStruct326 callback = new GStruct326
			{
				Interaction = this._interactionName,
				Status = EInteractionStatus.Finished
			};
			this.EncapsulatedState.OnStateExit(callback);
		}

		// Token: 0x040092B6 RID: 37558
		[SerializeField]
		private EInteraction _interactionName;

		// Token: 0x040092B7 RID: 37559
		[CompilerGenerated]
		private GClass2738 gclass2738_0;
	}
}
