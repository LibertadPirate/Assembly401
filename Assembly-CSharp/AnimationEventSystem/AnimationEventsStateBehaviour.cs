using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D84 RID: 3460
	[GAttribute19(typeof(GClass1334))]
	public class AnimationEventsStateBehaviour : StateMachineBehaviour, GInterface137, IStateBehaviour
	{
		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06006A31 RID: 27185 RVA: 0x001BEBD6 File Offset: 0x001BCDD6
		[CanBeNull]
		public List<AnimationEvent> AnimationEvents
		{
			get
			{
				return this.EventsData.GetEventsByIndex(this.EventsListId);
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06006A32 RID: 27186 RVA: 0x001BEBE9 File Offset: 0x001BCDE9
		// (set) Token: 0x06006A33 RID: 27187 RVA: 0x001BEBF1 File Offset: 0x001BCDF1
		public AnimationEventsContainer EventsContainer
		{
			get
			{
				return this.EventsContainer;
			}
			set
			{
				this.EventsContainer = value;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06006A34 RID: 27188 RVA: 0x001BEBFA File Offset: 0x001BCDFA
		public int FullNameHash
		{
			get
			{
				return this.FullNameHash;
			}
		}

		// Token: 0x06006A35 RID: 27189 RVA: 0x001BEC02 File Offset: 0x001BCE02
		public void method_0(Animator animator)
		{
			if (this.gclass1446_0 == null)
			{
				this.gclass1446_0 = GClass1446.Create();
			}
			if (animator != this.gclass1446_0.Animator)
			{
				this.gclass1446_0.SetAnimator(animator);
			}
		}

		// Token: 0x06006A36 RID: 27190 RVA: 0x0042D274 File Offset: 0x0042B474
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_0(animator);
			AnimationEventsContainer eventsContainer = this.EventsContainer;
			IAnimator animator2 = this.gclass1446_0;
			AnimatorStateInfoWrapper animatorStateInfoWrapper = GClass1446.CreateAnimatorStateInfoWrapper(stateInfo);
			eventsContainer.OnStateEnter(animator2, animatorStateInfoWrapper, layerIndex, this.AnimationEvents);
		}

		// Token: 0x06006A37 RID: 27191 RVA: 0x0042D2AC File Offset: 0x0042B4AC
		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_0(animator);
			AnimationEventsContainer eventsContainer = this.EventsContainer;
			IAnimator animator2 = this.gclass1446_0;
			AnimatorStateInfoWrapper animatorStateInfoWrapper = GClass1446.CreateAnimatorStateInfoWrapper(stateInfo);
			eventsContainer.OnStateUpdate(animator2, animatorStateInfoWrapper, layerIndex, this.AnimationEvents);
		}

		// Token: 0x06006A38 RID: 27192 RVA: 0x0042D2E4 File Offset: 0x0042B4E4
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_0(animator);
			AnimationEventsContainer eventsContainer = this.EventsContainer;
			IAnimator animator2 = this.gclass1446_0;
			AnimatorStateInfoWrapper animatorStateInfoWrapper = GClass1446.CreateAnimatorStateInfoWrapper(stateInfo);
			eventsContainer.OnStateExit(animator2, animatorStateInfoWrapper, layerIndex, this.AnimationEvents);
		}

		// Token: 0x04005D67 RID: 23911
		public AnimationEventsContainer EventsContainer;

		// Token: 0x04005D68 RID: 23912
		public string FullName;

		// Token: 0x04005D69 RID: 23913
		public int FullNameHash;

		// Token: 0x04005D6A RID: 23914
		public AnimatorControllerStaticData EventsData;

		// Token: 0x04005D6B RID: 23915
		public int EventsListId = -1;

		// Token: 0x04005D6C RID: 23916
		private GClass1446 gclass1446_0;
	}
}
