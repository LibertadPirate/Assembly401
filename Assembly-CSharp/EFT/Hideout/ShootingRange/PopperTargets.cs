using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x0200149E RID: 5278
	[Serializable]
	public class PopperTargets : MonoBehaviour
	{
		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x0600A929 RID: 43305 RVA: 0x001E8A1E File Offset: 0x001E6C1E
		public PopperTarget[] Targets
		{
			get
			{
				return this._targets;
			}
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x0600A92A RID: 43306 RVA: 0x001E8A26 File Offset: 0x001E6C26
		public int Cols
		{
			get
			{
				return this._cols;
			}
		}

		// Token: 0x14000289 RID: 649
		// (add) Token: 0x0600A92B RID: 43307 RVA: 0x004FAE74 File Offset: 0x004F9074
		// (remove) Token: 0x0600A92C RID: 43308 RVA: 0x004FAEAC File Offset: 0x004F90AC
		public event Action<PopperTarget, int> OnHitTarget;

		// Token: 0x0600A92D RID: 43309 RVA: 0x004FAEE4 File Offset: 0x004F90E4
		public void OnEnable()
		{
			PopperTarget[] targets = this._targets;
			for (int i = 0; i < targets.Length; i++)
			{
				targets[i].OnHitTarget += this.method_0;
			}
		}

		// Token: 0x0600A92E RID: 43310 RVA: 0x004FAF1C File Offset: 0x004F911C
		public void OnDisable()
		{
			PopperTarget[] targets = this._targets;
			for (int i = 0; i < targets.Length; i++)
			{
				targets[i].OnHitTarget -= this.method_0;
			}
		}

		// Token: 0x0600A92F RID: 43311 RVA: 0x001E8A2E File Offset: 0x001E6C2E
		public void method_0(PopperTarget target, int segmentTarget)
		{
			Action<PopperTarget, int> onHitTarget = this.OnHitTarget;
			if (onHitTarget == null)
			{
				return;
			}
			onHitTarget(target, segmentTarget);
		}

		// Token: 0x0600A930 RID: 43312 RVA: 0x001E8A42 File Offset: 0x001E6C42
		public Task Fold(CancellationToken token)
		{
			return Task.WhenAll(this.method_1(token));
		}

		// Token: 0x0600A931 RID: 43313 RVA: 0x001E8A50 File Offset: 0x001E6C50
		public Task Fold(GInterface262 target, bool mute, CancellationToken token)
		{
			return target.Fold(mute, token);
		}

		// Token: 0x0600A932 RID: 43314 RVA: 0x004FAF54 File Offset: 0x004F9154
		public Task[] method_1(CancellationToken token)
		{
			PopperTargets.Class2034 @class = new PopperTargets.Class2034();
			@class.popperTargets_0 = this;
			@class.token = token;
			if (this._targets.Any(new Func<PopperTarget, bool>(PopperTargets.Class2033.class2033_0.method_0)))
			{
				this._foldAudio.Play();
			}
			return this._targets.Select(new Func<PopperTarget, Task>(@class.method_0)).ToArray<Task>();
		}

		// Token: 0x0600A933 RID: 43315 RVA: 0x001E8A5A File Offset: 0x001E6C5A
		public Task Unfold(CancellationToken token)
		{
			return Task.WhenAll(this.method_2(token));
		}

		// Token: 0x0600A934 RID: 43316 RVA: 0x001E8A68 File Offset: 0x001E6C68
		public Task Unfold(GInterface262 target, bool mute, CancellationToken token)
		{
			return target.Unfold(mute, token);
		}

		// Token: 0x0600A935 RID: 43317 RVA: 0x004FAFC8 File Offset: 0x004F91C8
		public Task[] method_2(CancellationToken token)
		{
			PopperTargets.Class2035 @class = new PopperTargets.Class2035();
			@class.popperTargets_0 = this;
			@class.token = token;
			if (this._targets.Any(new Func<PopperTarget, bool>(PopperTargets.Class2033.class2033_0.method_1)))
			{
				this._unfoldAudio.Play();
			}
			return this._targets.Select(new Func<PopperTarget, Task>(@class.method_0)).ToArray<Task>();
		}

		// Token: 0x0600A936 RID: 43318 RVA: 0x001E8A72 File Offset: 0x001E6C72
		public void method_3()
		{
			CancellationTokenSource cancellationToken = this._cancellationToken;
			if (cancellationToken != null)
			{
				cancellationToken.Cancel();
			}
			this._cancellationToken = new CancellationTokenSource();
		}

		// Token: 0x0600A937 RID: 43319 RVA: 0x004FB03C File Offset: 0x004F923C
		public void method_4()
		{
			PopperTargets.Struct756 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.popperTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PopperTargets.Struct756>(ref @struct);
		}

		// Token: 0x0600A938 RID: 43320 RVA: 0x004FB074 File Offset: 0x004F9274
		public void method_5()
		{
			PopperTargets.Struct757 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.popperTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PopperTargets.Struct757>(ref @struct);
		}

		// Token: 0x040088A8 RID: 34984
		[SerializeField]
		private int _rows;

		// Token: 0x040088A9 RID: 34985
		[SerializeField]
		private int _cols;

		// Token: 0x040088AA RID: 34986
		[Space]
		[SerializeField]
		private PopperTarget[] _targets;

		// Token: 0x040088AB RID: 34987
		[Space]
		[SerializeField]
		private AudioSource _foldAudio;

		// Token: 0x040088AC RID: 34988
		[SerializeField]
		private AudioSource _unfoldAudio;

		// Token: 0x040088AD RID: 34989
		private CancellationTokenSource _cancellationToken;

		// Token: 0x02002E74 RID: 11892
		[CompilerGenerated]
		[Serializable]
		public class Class2033
		{
			// Token: 0x0601365F RID: 79455 RVA: 0x0024AA1D File Offset: 0x00248C1D
			public bool method_0(PopperTarget target)
			{
				return !target.Folded;
			}

			// Token: 0x06013660 RID: 79456 RVA: 0x0024AA28 File Offset: 0x00248C28
			public bool method_1(PopperTarget target)
			{
				return !target.Unfolded;
			}

			// Token: 0x040101E2 RID: 66018
			public static readonly PopperTargets.Class2033 class2033_0 = new PopperTargets.Class2033();

			// Token: 0x040101E3 RID: 66019
			public static Func<PopperTarget, bool> func_0;

			// Token: 0x040101E4 RID: 66020
			public static Func<PopperTarget, bool> func_1;
		}

		// Token: 0x02002E75 RID: 11893
		[CompilerGenerated]
		public class Class2034
		{
			// Token: 0x06013662 RID: 79458 RVA: 0x0024AA3B File Offset: 0x00248C3B
			public Task method_0(PopperTarget target)
			{
				return this.popperTargets_0.Fold(target, true, this.token);
			}

			// Token: 0x040101E5 RID: 66021
			public PopperTargets popperTargets_0;

			// Token: 0x040101E6 RID: 66022
			public CancellationToken token;
		}

		// Token: 0x02002E76 RID: 11894
		[CompilerGenerated]
		public class Class2035
		{
			// Token: 0x06013664 RID: 79460 RVA: 0x0024AA58 File Offset: 0x00248C58
			public Task method_0(PopperTarget target)
			{
				return this.popperTargets_0.Unfold(target, true, this.token);
			}

			// Token: 0x040101E7 RID: 66023
			public PopperTargets popperTargets_0;

			// Token: 0x040101E8 RID: 66024
			public CancellationToken token;
		}
	}
}
