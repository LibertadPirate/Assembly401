using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x020014A0 RID: 5280
	[Serializable]
	public class RailTargets : MonoBehaviour
	{
		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x0600A969 RID: 43369 RVA: 0x001E8D87 File Offset: 0x001E6F87
		public RailTarget[] Targets
		{
			get
			{
				return this._targets;
			}
		}

		// Token: 0x1400028B RID: 651
		// (add) Token: 0x0600A96A RID: 43370 RVA: 0x004FB614 File Offset: 0x004F9814
		// (remove) Token: 0x0600A96B RID: 43371 RVA: 0x004FB64C File Offset: 0x004F984C
		public event Action<RailTarget, TargetColliderType, int> OnHitTarget;

		// Token: 0x0600A96C RID: 43372 RVA: 0x004FB684 File Offset: 0x004F9884
		public void OnEnable()
		{
			RailTarget[] targets = this._targets;
			for (int i = 0; i < targets.Length; i++)
			{
				targets[i].OnHitTarget += this.method_0;
			}
		}

		// Token: 0x0600A96D RID: 43373 RVA: 0x004FB6BC File Offset: 0x004F98BC
		public void OnDisable()
		{
			RailTarget[] targets = this._targets;
			for (int i = 0; i < targets.Length; i++)
			{
				targets[i].OnHitTarget -= this.method_0;
			}
		}

		// Token: 0x0600A96E RID: 43374 RVA: 0x001E8D8F File Offset: 0x001E6F8F
		public void method_0(RailTarget target, TargetColliderType targetColliderType, int segmentTarget)
		{
			Action<RailTarget, TargetColliderType, int> onHitTarget = this.OnHitTarget;
			if (onHitTarget == null)
			{
				return;
			}
			onHitTarget(target, targetColliderType, segmentTarget);
		}

		// Token: 0x0600A96F RID: 43375 RVA: 0x001E8DA4 File Offset: 0x001E6FA4
		public Task Shooting(CancellationToken token)
		{
			return this.Shooting(this._targets, token);
		}

		// Token: 0x0600A970 RID: 43376 RVA: 0x001E8DB3 File Offset: 0x001E6FB3
		public Task Shooting(RailTarget[] targets, CancellationToken token)
		{
			return Task.WhenAll(this.method_1(targets, token));
		}

		// Token: 0x0600A971 RID: 43377 RVA: 0x004FB6F4 File Offset: 0x004F98F4
		public Task[] method_1(RailTarget[] targets, CancellationToken token)
		{
			List<Task> list = new List<Task>();
			for (int i = 0; i < targets.Length; i++)
			{
				Task item;
				if (targets[i].TryShooting(token, out item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A972 RID: 43378 RVA: 0x001E8DC2 File Offset: 0x001E6FC2
		public Task ResetShooting(CancellationToken token)
		{
			return this.ResetShooting(this._targets, token);
		}

		// Token: 0x0600A973 RID: 43379 RVA: 0x001E8DD1 File Offset: 0x001E6FD1
		public Task ResetShooting(RailTarget[] targets, CancellationToken token)
		{
			return Task.WhenAll(this.method_2(targets, token));
		}

		// Token: 0x0600A974 RID: 43380 RVA: 0x004FB734 File Offset: 0x004F9934
		public Task[] method_2(RailTarget[] targets, CancellationToken token)
		{
			List<Task> list = new List<Task>();
			for (int i = 0; i < targets.Length; i++)
			{
				Task item;
				if (targets[i].TryResetShooting(token, out item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A975 RID: 43381 RVA: 0x001E8DE0 File Offset: 0x001E6FE0
		public Task Inspect(CancellationToken token)
		{
			return this.Inspect(this._targets, token);
		}

		// Token: 0x0600A976 RID: 43382 RVA: 0x001E8DEF File Offset: 0x001E6FEF
		public Task Inspect(RailTarget[] targets, CancellationToken token)
		{
			return Task.WhenAll(this.method_3(targets, token));
		}

		// Token: 0x0600A977 RID: 43383 RVA: 0x004FB774 File Offset: 0x004F9974
		public Task[] method_3(RailTarget[] targets, CancellationToken token)
		{
			List<Task> list = new List<Task>();
			for (int i = 0; i < targets.Length; i++)
			{
				Task item;
				if (targets[i].TryInspect(token, out item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A978 RID: 43384 RVA: 0x001E8DFE File Offset: 0x001E6FFE
		public Task ResetInspect(CancellationToken token)
		{
			return this.ResetInspect(this._targets, token);
		}

		// Token: 0x0600A979 RID: 43385 RVA: 0x001E8E0D File Offset: 0x001E700D
		public Task ResetInspect(RailTarget[] targets, CancellationToken token)
		{
			return Task.WhenAll(this.method_4(targets, token));
		}

		// Token: 0x0600A97A RID: 43386 RVA: 0x004FB7B4 File Offset: 0x004F99B4
		public Task[] method_4(RailTarget[] targets, CancellationToken token)
		{
			List<Task> list = new List<Task>();
			for (int i = 0; i < targets.Length; i++)
			{
				Task item;
				if (targets[i].TryResetInspect(token, out item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A97B RID: 43387 RVA: 0x001E8E1C File Offset: 0x001E701C
		public Task RestoreInspect(CancellationToken token)
		{
			return this.RestoreInspect(this._targets, token);
		}

		// Token: 0x0600A97C RID: 43388 RVA: 0x001E8E2B File Offset: 0x001E702B
		public Task RestoreInspect(RailTarget[] targets, CancellationToken token)
		{
			return Task.WhenAll(this.method_5(targets, token));
		}

		// Token: 0x0600A97D RID: 43389 RVA: 0x004FB7F4 File Offset: 0x004F99F4
		public Task[] method_5(RailTarget[] targets, CancellationToken token)
		{
			List<Task> list = new List<Task>();
			for (int i = 0; i < targets.Length; i++)
			{
				Task item;
				if (targets[i].TryRestoreInspect(token, out item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A97E RID: 43390 RVA: 0x001E8E3A File Offset: 0x001E703A
		public void SetSpeed(int value)
		{
			this.SetSpeed(this._targets, value);
		}

		// Token: 0x0600A97F RID: 43391 RVA: 0x004FB834 File Offset: 0x004F9A34
		public void SetSpeed(RailTarget[] targets, int value)
		{
			for (int i = 0; i < targets.Length; i++)
			{
				targets[i].SetMovementSpeed(value);
			}
		}

		// Token: 0x0600A980 RID: 43392 RVA: 0x001E8E49 File Offset: 0x001E7049
		public Task Fold(CancellationToken token)
		{
			return Task.WhenAll(this.method_6(token));
		}

		// Token: 0x0600A981 RID: 43393 RVA: 0x001E8E57 File Offset: 0x001E7057
		public Task Fold(GInterface262 target, bool mute, CancellationToken token)
		{
			return target.Fold(mute, token);
		}

		// Token: 0x0600A982 RID: 43394 RVA: 0x004FB85C File Offset: 0x004F9A5C
		public Task[] method_6(CancellationToken token)
		{
			RailTargets.Class2037 @class = new RailTargets.Class2037();
			@class.railTargets_0 = this;
			@class.token = token;
			if (this._targets.Any(new Func<RailTarget, bool>(RailTargets.Class2036.class2036_0.method_0)))
			{
				this._foldAudio.Play();
			}
			return this._targets.Select(new Func<RailTarget, Task>(@class.method_0)).ToArray<Task>();
		}

		// Token: 0x0600A983 RID: 43395 RVA: 0x001E8E61 File Offset: 0x001E7061
		public Task Unfold(CancellationToken token)
		{
			return Task.WhenAll(this.method_7(token));
		}

		// Token: 0x0600A984 RID: 43396 RVA: 0x001E8E6F File Offset: 0x001E706F
		public Task Unfold(GInterface262 target, bool mute, CancellationToken token)
		{
			return target.Unfold(mute, token);
		}

		// Token: 0x0600A985 RID: 43397 RVA: 0x004FB8D0 File Offset: 0x004F9AD0
		public Task[] method_7(CancellationToken token)
		{
			RailTargets.Class2038 @class = new RailTargets.Class2038();
			@class.railTargets_0 = this;
			@class.token = token;
			if (this._targets.Any(new Func<RailTarget, bool>(RailTargets.Class2036.class2036_0.method_1)))
			{
				this._unfoldAudio.Play();
			}
			return this._targets.Select(new Func<RailTarget, Task>(@class.method_0)).ToArray<Task>();
		}

		// Token: 0x0600A986 RID: 43398 RVA: 0x001E8E79 File Offset: 0x001E7079
		public void method_8()
		{
			CancellationTokenSource cancellationToken = this._cancellationToken;
			if (cancellationToken != null)
			{
				cancellationToken.Cancel();
			}
			this._cancellationToken = new CancellationTokenSource();
		}

		// Token: 0x0600A987 RID: 43399 RVA: 0x004FB944 File Offset: 0x004F9B44
		public void method_9()
		{
			RailTargets.Struct758 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargets.Struct758>(ref @struct);
		}

		// Token: 0x0600A988 RID: 43400 RVA: 0x004FB97C File Offset: 0x004F9B7C
		public void method_10()
		{
			RailTargets.Struct763 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargets.Struct763>(ref @struct);
		}

		// Token: 0x0600A989 RID: 43401 RVA: 0x004FB9B4 File Offset: 0x004F9BB4
		public void method_11()
		{
			RailTargets.Struct762 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargets.Struct762>(ref @struct);
		}

		// Token: 0x0600A98A RID: 43402 RVA: 0x004FB9EC File Offset: 0x004F9BEC
		public void method_12()
		{
			RailTargets.Struct761 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargets.Struct761>(ref @struct);
		}

		// Token: 0x0600A98B RID: 43403 RVA: 0x004FBA24 File Offset: 0x004F9C24
		public void method_13()
		{
			RailTargets.Struct759 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargets.Struct759>(ref @struct);
		}

		// Token: 0x0600A98C RID: 43404 RVA: 0x004FBA5C File Offset: 0x004F9C5C
		public void method_14()
		{
			RailTargets.Struct760 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.railTargets_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RailTargets.Struct760>(ref @struct);
		}

		// Token: 0x040088CA RID: 35018
		[SerializeField]
		private RailTarget[] _targets;

		// Token: 0x040088CB RID: 35019
		[Space]
		[SerializeField]
		private AudioSource _foldAudio;

		// Token: 0x040088CC RID: 35020
		[SerializeField]
		private AudioSource _unfoldAudio;

		// Token: 0x040088CD RID: 35021
		private CancellationTokenSource _cancellationToken;

		// Token: 0x02002E7D RID: 11901
		[CompilerGenerated]
		[Serializable]
		public class Class2036
		{
			// Token: 0x0601366B RID: 79467 RVA: 0x0024AA9D File Offset: 0x00248C9D
			public bool method_0(RailTarget target)
			{
				return !target.Folded;
			}

			// Token: 0x0601366C RID: 79468 RVA: 0x0024AAA8 File Offset: 0x00248CA8
			public bool method_1(RailTarget target)
			{
				return !target.Unfolded;
			}

			// Token: 0x040101FF RID: 66047
			public static readonly RailTargets.Class2036 class2036_0 = new RailTargets.Class2036();

			// Token: 0x04010200 RID: 66048
			public static Func<RailTarget, bool> func_0;

			// Token: 0x04010201 RID: 66049
			public static Func<RailTarget, bool> func_1;
		}

		// Token: 0x02002E7E RID: 11902
		[CompilerGenerated]
		public class Class2037
		{
			// Token: 0x0601366E RID: 79470 RVA: 0x0024AABB File Offset: 0x00248CBB
			public Task method_0(RailTarget target)
			{
				return this.railTargets_0.Fold(target, true, this.token);
			}

			// Token: 0x04010202 RID: 66050
			public RailTargets railTargets_0;

			// Token: 0x04010203 RID: 66051
			public CancellationToken token;
		}

		// Token: 0x02002E7F RID: 11903
		[CompilerGenerated]
		public class Class2038
		{
			// Token: 0x06013670 RID: 79472 RVA: 0x0024AAD8 File Offset: 0x00248CD8
			public Task method_0(RailTarget target)
			{
				return this.railTargets_0.Unfold(target, true, this.token);
			}

			// Token: 0x04010204 RID: 66052
			public RailTargets railTargets_0;

			// Token: 0x04010205 RID: 66053
			public CancellationToken token;
		}
	}
}
