using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;
using UnityEngine;

// Token: 0x0200148A RID: 5258
public class GClass2461 : GClass2460, GInterface261
{
	// Token: 0x0600A87D RID: 43133 RVA: 0x001E82EF File Offset: 0x001E64EF
	public GClass2461(PopperTargets popperTargets, GClass2461.Setting setting, float duration)
	{
		this.PopperTargets_0 = popperTargets;
		this.Setting_0 = setting;
		this.Float_0 = duration;
		this.PopperTargets_0.OnHitTarget += this.method_0;
	}

	// Token: 0x0600A87E RID: 43134 RVA: 0x001E8323 File Offset: 0x001E6523
	public void Destroy()
	{
		this.PopperTargets_0.OnHitTarget -= this.method_0;
	}

	// Token: 0x0600A87F RID: 43135 RVA: 0x004F96BC File Offset: 0x004F78BC
	public void method_0(PopperTarget target, int segmentTarget)
	{
		GClass2461.Struct712 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2461_0 = this;
		@struct.target = target;
		@struct.segmentTarget = segmentTarget;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2461.Struct712>(ref @struct);
	}

	// Token: 0x0600A880 RID: 43136 RVA: 0x001E833C File Offset: 0x001E653C
	public int Score()
	{
		return this.Int_0 + this.Int_1;
	}

	// Token: 0x0600A881 RID: 43137 RVA: 0x001E834B File Offset: 0x001E654B
	public void ResetScore()
	{
		this.Int_0 = 0;
		this.Int_1 = 0;
	}

	// Token: 0x0600A882 RID: 43138 RVA: 0x001E835B File Offset: 0x001E655B
	public void method_1(int segmentTarget)
	{
		if (segmentTarget == 0)
		{
			this.Int_0 += this.Setting_0.ShotScore;
		}
	}

	// Token: 0x0600A883 RID: 43139 RVA: 0x001E8378 File Offset: 0x001E6578
	public void method_2(PopperTarget target)
	{
		this.Int_0 += this.Setting_0.RowBonus * target.Row;
	}

	// Token: 0x0600A884 RID: 43140 RVA: 0x004F9704 File Offset: 0x004F7904
	public void method_3(PopperTarget target)
	{
		if (target.ReadyTime > this.Setting_0.TimeBonus.Time)
		{
			return;
		}
		this.Int_1 = Mathf.Min(this.Int_1 + this.Setting_0.TimeBonus.Score, this.Setting_0.TimeBonus.MaxScore);
	}

	// Token: 0x0600A885 RID: 43141 RVA: 0x001E8399 File Offset: 0x001E6599
	public void method_4(PopperTarget target)
	{
		if (!target.Ready)
		{
			return;
		}
		this.Int_0 -= this.Setting_0.FailScore;
	}

	// Token: 0x0600A886 RID: 43142 RVA: 0x004F975C File Offset: 0x004F795C
	public override Task Start(CancellationToken token)
	{
		GClass2461.Struct714 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2461_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2461.Struct714>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A887 RID: 43143 RVA: 0x004F97A8 File Offset: 0x004F79A8
	public override Task Complete(CancellationToken token)
	{
		GClass2461.Struct710 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2461_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2461.Struct710>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A888 RID: 43144 RVA: 0x004F97F4 File Offset: 0x004F79F4
	public Task method_5(PopperTarget[] prevTargets, CancellationToken token)
	{
		GClass2461.Struct713 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.prevTargets = prevTargets;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2461.Struct713>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A889 RID: 43145 RVA: 0x004F9840 File Offset: 0x004F7A40
	public Task method_6(PopperTarget[] prevTargets, CancellationToken token)
	{
		GClass2461.Struct715 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2461_0 = this;
		@struct.prevTargets = prevTargets;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2461.Struct715>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A88A RID: 43146 RVA: 0x004F9894 File Offset: 0x004F7A94
	public Task method_7(CancellationToken token)
	{
		GClass2461.Struct711 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2461_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2461.Struct711>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A88B RID: 43147 RVA: 0x001E83BC File Offset: 0x001E65BC
	public int[] method_8(int amount)
	{
		int[] array = Enumerable.Range(0, amount).ToArray<int>();
		GClass8.Shuffle<int>(array);
		return array;
	}

	// Token: 0x0600A88C RID: 43148 RVA: 0x004F98E0 File Offset: 0x004F7AE0
	public void method_9(PopperTarget target, int duration, CancellationToken token)
	{
		GClass2461.Struct716 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2461_0 = this;
		@struct.target = target;
		@struct.duration = duration;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2461.Struct716>(ref @struct);
	}

	// Token: 0x0600A88D RID: 43149 RVA: 0x001E83D0 File Offset: 0x001E65D0
	[CompilerGenerated]
	public int method_10(PopperTarget target)
	{
		return this.PopperTargets_0.Targets.IndexOf(target);
	}

	// Token: 0x0600A88E RID: 43150 RVA: 0x001E83E3 File Offset: 0x001E65E3
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_11(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x0600A88F RID: 43151 RVA: 0x001E83EC File Offset: 0x001E65EC
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_12(CancellationToken token)
	{
		return base.Complete(token);
	}

	// Token: 0x04008852 RID: 34898
	[NonSerialized]
	public PopperTargets PopperTargets_0;

	// Token: 0x04008853 RID: 34899
	[NonSerialized]
	public GClass2461.Setting Setting_0;

	// Token: 0x04008854 RID: 34900
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008855 RID: 34901
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008856 RID: 34902
	[NonSerialized]
	public int Int_1;

	// Token: 0x02002E38 RID: 11832
	[Serializable]
	public class Setting
	{
		// Token: 0x040100C7 RID: 65735
		public bool Enabled;

		// Token: 0x040100C8 RID: 65736
		[Space]
		public int Rows;

		// Token: 0x040100C9 RID: 65737
		public int Amount;

		// Token: 0x040100CA RID: 65738
		[Min(0.1f)]
		public float ShowInterval = 0.1f;

		// Token: 0x040100CB RID: 65739
		public float HideDelay;

		// Token: 0x040100CC RID: 65740
		[Space]
		public int ShotScore;

		// Token: 0x040100CD RID: 65741
		public int FailScore;

		// Token: 0x040100CE RID: 65742
		[Space]
		public int RowBonus;

		// Token: 0x040100CF RID: 65743
		public GClass2461.TimeBonusSetting TimeBonus;
	}

	// Token: 0x02002E39 RID: 11833
	[Serializable]
	public class TimeBonusSetting
	{
		// Token: 0x040100D0 RID: 65744
		public float Time;

		// Token: 0x040100D1 RID: 65745
		public int Score;

		// Token: 0x040100D2 RID: 65746
		public int MaxScore;
	}

	// Token: 0x02002E3A RID: 11834
	[CompilerGenerated]
	[Serializable]
	public class Class2026
	{
		// Token: 0x060135EE RID: 79342 RVA: 0x0024A6A8 File Offset: 0x002488A8
		public bool method_0(PopperTarget target)
		{
			return !target.Folded;
		}

		// Token: 0x040100D3 RID: 65747
		public static readonly GClass2461.Class2026 class2026_0 = new GClass2461.Class2026();

		// Token: 0x040100D4 RID: 65748
		public static Func<PopperTarget, bool> func_0;
	}

	// Token: 0x02002E3B RID: 11835
	[CompilerGenerated]
	public class Class2027
	{
		// Token: 0x060135F0 RID: 79344 RVA: 0x0024A6BB File Offset: 0x002488BB
		public Task method_0(PopperTarget target)
		{
			return target.Fold(false, this.token);
		}

		// Token: 0x040100D5 RID: 65749
		public CancellationToken token;
	}
}
