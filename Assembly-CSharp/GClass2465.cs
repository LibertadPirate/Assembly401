using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;
using UnityEngine;

// Token: 0x0200148E RID: 5262
public class GClass2465 : GClass2460, GInterface261
{
	// Token: 0x0600A89D RID: 43165 RVA: 0x001E847D File Offset: 0x001E667D
	public GClass2465(RailTargets railTargets, GClass2465.Setting setting, float duration)
	{
		this.RailTargets_0 = railTargets;
		this.Setting_0 = setting;
		this.Float_0 = duration;
		this.RailTargets_0.OnHitTarget += this.method_0;
	}

	// Token: 0x0600A89E RID: 43166 RVA: 0x001E84B1 File Offset: 0x001E66B1
	public void Destroy()
	{
		this.RailTargets_0.OnHitTarget -= this.method_0;
	}

	// Token: 0x0600A89F RID: 43167 RVA: 0x004F9AA8 File Offset: 0x004F7CA8
	public void method_0(RailTarget target, TargetColliderType targetColliderType, int ring)
	{
		GClass2465.Struct724 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2465_0 = this;
		@struct.target = target;
		@struct.targetColliderType = targetColliderType;
		@struct.ring = ring;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2465.Struct724>(ref @struct);
	}

	// Token: 0x0600A8A0 RID: 43168 RVA: 0x001E84CA File Offset: 0x001E66CA
	public int Score()
	{
		return this.Int_0 + this.Int_1;
	}

	// Token: 0x0600A8A1 RID: 43169 RVA: 0x001E84D9 File Offset: 0x001E66D9
	public void ResetScore()
	{
		this.Int_0 = 0;
		this.Int_1 = 0;
	}

	// Token: 0x0600A8A2 RID: 43170 RVA: 0x004F9AF8 File Offset: 0x004F7CF8
	public void method_1(TargetColliderType targetColliderType, int shotRing)
	{
		int num = 0;
		if (targetColliderType == TargetColliderType.Head)
		{
			num = this.Setting_0.HeadShotScore;
		}
		if (shotRing == 0)
		{
			this.Int_0 += num;
			return;
		}
		this.Int_0 += num - shotRing;
	}

	// Token: 0x0600A8A3 RID: 43171 RVA: 0x001E84E9 File Offset: 0x001E66E9
	public void method_2(RailTarget target)
	{
		this.Int_1 = Mathf.Min(this.Int_1 + this.Setting_0.RowBonus.Score * target.Row, this.Setting_0.RowBonus.MaxScore);
	}

	// Token: 0x0600A8A4 RID: 43172 RVA: 0x001E8524 File Offset: 0x001E6724
	public void method_3(RailTarget target)
	{
		if (!target.Ready)
		{
			return;
		}
		this.Int_0 -= this.Setting_0.FailScore;
	}

	// Token: 0x0600A8A5 RID: 43173 RVA: 0x004F9B3C File Offset: 0x004F7D3C
	public override Task Start(CancellationToken token)
	{
		GClass2465.Struct725 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2465_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2465.Struct725>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8A6 RID: 43174 RVA: 0x004F9B88 File Offset: 0x004F7D88
	public override Task Complete(CancellationToken token)
	{
		GClass2465.Struct722 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2465_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2465.Struct722>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8A7 RID: 43175 RVA: 0x004F9BD4 File Offset: 0x004F7DD4
	public Task method_4(CancellationToken token)
	{
		GClass2465.Struct726 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2465_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2465.Struct726>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8A8 RID: 43176 RVA: 0x004F9C20 File Offset: 0x004F7E20
	public Task method_5(CancellationToken token)
	{
		GClass2465.Struct723 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2465_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2465.Struct723>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8A9 RID: 43177 RVA: 0x004F9C6C File Offset: 0x004F7E6C
	public void method_6(RailTarget target, int duration, CancellationToken token)
	{
		GClass2465.Struct727 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2465_0 = this;
		@struct.target = target;
		@struct.duration = duration;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2465.Struct727>(ref @struct);
	}

	// Token: 0x0600A8AA RID: 43178 RVA: 0x001E8547 File Offset: 0x001E6747
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_7(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x0600A8AB RID: 43179 RVA: 0x001E8550 File Offset: 0x001E6750
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_8(CancellationToken token)
	{
		return base.Complete(token);
	}

	// Token: 0x0400885C RID: 34908
	[NonSerialized]
	public RailTargets RailTargets_0;

	// Token: 0x0400885D RID: 34909
	[NonSerialized]
	public GClass2465.Setting Setting_0;

	// Token: 0x0400885E RID: 34910
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400885F RID: 34911
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008860 RID: 34912
	[NonSerialized]
	public int Int_1;

	// Token: 0x02002E49 RID: 11849
	[Serializable]
	public class Setting
	{
		// Token: 0x0401011B RID: 65819
		public bool Enabled;

		// Token: 0x0401011C RID: 65820
		[Space]
		public int Rows;

		// Token: 0x0401011D RID: 65821
		[Min(0.1f)]
		public float ShowInterval = 0.1f;

		// Token: 0x0401011E RID: 65822
		public float HideDelay;

		// Token: 0x0401011F RID: 65823
		[Space]
		public RailTarget.MovementSpeed[] Speeds;

		// Token: 0x04010120 RID: 65824
		public float MinSpeedDuration;

		// Token: 0x04010121 RID: 65825
		public float MaxSpeedDuration;

		// Token: 0x04010122 RID: 65826
		[Space]
		public int HeadShotScore;

		// Token: 0x04010123 RID: 65827
		public int FailScore;

		// Token: 0x04010124 RID: 65828
		[Space]
		public GClass2465.RowBonusSetting RowBonus;
	}

	// Token: 0x02002E4A RID: 11850
	[Serializable]
	public class RowBonusSetting
	{
		// Token: 0x04010125 RID: 65829
		public int Score;

		// Token: 0x04010126 RID: 65830
		public int MaxScore;
	}
}
