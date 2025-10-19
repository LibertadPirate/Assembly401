using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x0200149D RID: 5277
	[RequireComponent(typeof(FoldingPopperTarget))]
	public class PopperTarget : MonoBehaviour, GInterface262
	{
		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x0600A916 RID: 43286 RVA: 0x001E891E File Offset: 0x001E6B1E
		public int Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x0600A917 RID: 43287 RVA: 0x001E8926 File Offset: 0x001E6B26
		public void Awake()
		{
			this._foldingPopperTarget = base.GetComponent<FoldingPopperTarget>();
		}

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x0600A918 RID: 43288 RVA: 0x001E8934 File Offset: 0x001E6B34
		public bool Unfolded
		{
			get
			{
				return this._foldingPopperTarget.Unfolded;
			}
		}

		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x0600A919 RID: 43289 RVA: 0x001E8941 File Offset: 0x001E6B41
		public bool Folded
		{
			get
			{
				return this._foldingPopperTarget.Folded;
			}
		}

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x0600A91A RID: 43290 RVA: 0x001E894E File Offset: 0x001E6B4E
		public bool Ready
		{
			get
			{
				return this._foldingPopperTarget.Unfolded;
			}
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x0600A91B RID: 43291 RVA: 0x001E895B File Offset: 0x001E6B5B
		public float ReadyTime
		{
			get
			{
				return this._foldingPopperTarget.StateTime;
			}
		}

		// Token: 0x14000288 RID: 648
		// (add) Token: 0x0600A91C RID: 43292 RVA: 0x004FAD5C File Offset: 0x004F8F5C
		// (remove) Token: 0x0600A91D RID: 43293 RVA: 0x004FAD94 File Offset: 0x004F8F94
		public event Action<PopperTarget, int> OnHitTarget;

		// Token: 0x0600A91E RID: 43294 RVA: 0x001E8968 File Offset: 0x001E6B68
		public void OnEnable()
		{
			if (this._paperTarget == null)
			{
				return;
			}
			this._paperTarget.OnHitTarget += this.method_0;
		}

		// Token: 0x0600A91F RID: 43295 RVA: 0x001E8990 File Offset: 0x001E6B90
		public void OnDisable()
		{
			if (this._paperTarget == null)
			{
				return;
			}
			this._paperTarget.OnHitTarget -= this.method_0;
		}

		// Token: 0x0600A920 RID: 43296 RVA: 0x001E89B8 File Offset: 0x001E6BB8
		public void method_0(TargetColliderType targetColliderType, int segmentTarget)
		{
			Action<PopperTarget, int> onHitTarget = this.OnHitTarget;
			if (onHitTarget == null)
			{
				return;
			}
			onHitTarget(this, segmentTarget);
		}

		// Token: 0x0600A921 RID: 43297 RVA: 0x001E89CC File Offset: 0x001E6BCC
		public Task Fold(bool mute, CancellationToken token)
		{
			return this._foldingPopperTarget.Fold(mute, token);
		}

		// Token: 0x0600A922 RID: 43298 RVA: 0x001E89DB File Offset: 0x001E6BDB
		public Task Unfold(bool mute, CancellationToken token)
		{
			return this._foldingPopperTarget.Unfold(mute, token);
		}

		// Token: 0x0600A923 RID: 43299 RVA: 0x001E89EA File Offset: 0x001E6BEA
		public Task Rocking(CancellationToken token)
		{
			return this._foldingPopperTarget.Rocking(token);
		}

		// Token: 0x0600A924 RID: 43300 RVA: 0x001E89F8 File Offset: 0x001E6BF8
		public void method_1()
		{
			CancellationTokenSource cancellationToken = this._cancellationToken;
			if (cancellationToken != null)
			{
				cancellationToken.Cancel();
			}
			this._cancellationToken = new CancellationTokenSource();
		}

		// Token: 0x0600A925 RID: 43301 RVA: 0x004FADCC File Offset: 0x004F8FCC
		public void method_2()
		{
			PopperTarget.Struct753 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.popperTarget_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PopperTarget.Struct753>(ref @struct);
		}

		// Token: 0x0600A926 RID: 43302 RVA: 0x004FAE04 File Offset: 0x004F9004
		public void method_3()
		{
			PopperTarget.Struct755 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.popperTarget_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PopperTarget.Struct755>(ref @struct);
		}

		// Token: 0x0600A927 RID: 43303 RVA: 0x004FAE3C File Offset: 0x004F903C
		public void method_4()
		{
			PopperTarget.Struct754 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.popperTarget_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PopperTarget.Struct754>(ref @struct);
		}

		// Token: 0x040088A3 RID: 34979
		[SerializeField]
		private int _row;

		// Token: 0x040088A4 RID: 34980
		[Space]
		[SerializeField]
		private PaperTarget _paperTarget;

		// Token: 0x040088A5 RID: 34981
		private FoldingPopperTarget _foldingPopperTarget;

		// Token: 0x040088A7 RID: 34983
		private CancellationTokenSource _cancellationToken;
	}
}
