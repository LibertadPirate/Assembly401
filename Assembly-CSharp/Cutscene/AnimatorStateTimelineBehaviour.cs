using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009F7 RID: 2551
	public class AnimatorStateTimelineBehaviour : StateMachineBehaviour
	{
		// Token: 0x06005313 RID: 21267 RVA: 0x001AF740 File Offset: 0x001AD940
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_1(animator);
			this.method_0(animator, stateInfo, layerIndex);
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x001AF752 File Offset: 0x001AD952
		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_1(animator);
			this.method_0(animator, stateInfo, layerIndex);
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x001AF764 File Offset: 0x001AD964
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_1(animator);
			this.int_0 = 0;
			this.gclass1047_0.OnStateExit(-1f, stateInfo.length);
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x003D736C File Offset: 0x003D556C
		public void method_0(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = (int)stateInfo.normalizedTime;
			float num2 = stateInfo.normalizedTime - (float)num;
			if (num != this.int_0)
			{
				if (num2 > 0f)
				{
					this.gclass1047_0.OnStateUpdate(0f, stateInfo.length);
				}
				this.int_0 = num;
			}
			this.gclass1047_0.OnStateUpdate(num2, stateInfo.length);
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x001AF78B File Offset: 0x001AD98B
		public void method_1(Animator animator)
		{
			if (this.gclass1047_0 != null)
			{
				return;
			}
			this.gclass1047_0 = new GClass1047(animator.gameObject, GClass1047.ESyncTime.AudioSystem, this.data.events.Where(new Func<AnimationEvent, bool>(this.method_2)).ToArray<AnimationEvent>());
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x001AF7D1 File Offset: 0x001AD9D1
		[CompilerGenerated]
		public bool method_2(AnimationEvent e)
		{
			return e.stateHash == this.stateHash;
		}

		// Token: 0x040049A4 RID: 18852
		public int stateHash;

		// Token: 0x040049A5 RID: 18853
		public AnimatorStateTimelineData data;

		// Token: 0x040049A6 RID: 18854
		private GClass1047 gclass1047_0;

		// Token: 0x040049A7 RID: 18855
		private int int_0;
	}
}
