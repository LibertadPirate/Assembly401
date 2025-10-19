using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E74 RID: 7796
	[Serializable]
	public class PrestigeObtainAnimationState : GClass3745
	{
		// Token: 0x170028EC RID: 10476
		// (get) Token: 0x0600F094 RID: 61588 RVA: 0x002196DB File Offset: 0x002178DB
		public PrestigeAnimationPlayer AnimationPlayer
		{
			get
			{
				return this._animationPlayer;
			}
		}

		// Token: 0x0600F095 RID: 61589 RVA: 0x002196E3 File Offset: 0x002178E3
		public void Init(int prestigeLevelToSet)
		{
			this.PrestigeLevelToSet = prestigeLevelToSet;
		}

		// Token: 0x0600F096 RID: 61590 RVA: 0x005D3BB8 File Offset: 0x005D1DB8
		public override Task ShowState()
		{
			PrestigeObtainAnimationState.Struct1101 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.prestigeObtainAnimationState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeObtainAnimationState.Struct1101>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F098 RID: 61592 RVA: 0x002196F4 File Offset: 0x002178F4
		[CompilerGenerated]
		public void method_0()
		{
			this._animationPlayer.Close();
		}

		// Token: 0x0600F099 RID: 61593 RVA: 0x00219701 File Offset: 0x00217901
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_1()
		{
			return base.ShowState();
		}

		// Token: 0x0400B766 RID: 46950
		[SerializeField]
		public PrestigeAnimationPlayer _animationPlayer;

		// Token: 0x0400B767 RID: 46951
		[NonSerialized]
		public string CurrentAnimation;

		// Token: 0x0400B768 RID: 46952
		[NonSerialized]
		public int PrestigeLevelToSet;
	}
}
