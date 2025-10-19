using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.NextObservedPlayer;
using Systems.Effects;
using UnityEngine;

// Token: 0x0200179A RID: 6042
public class GClass2967 : GClass2963
{
	// Token: 0x0600BF0F RID: 48911 RVA: 0x001F6ACA File Offset: 0x001F4CCA
	public static GClass2967 CreateInstance(GameObject gameObject, HandsControllerClass handsController)
	{
		return new GClass2967(gameObject.AddComponent<KnifeAnimationHandsController>(), handsController);
	}

	// Token: 0x0600BF10 RID: 48912 RVA: 0x00538C58 File Offset: 0x00536E58
	public GClass2967(KnifeAnimationHandsController handsAnimationController, HandsControllerClass handsController)
	{
		GClass2967.Class2197 @class = new GClass2967.Class2197();
		@class.handsController = handsController;
		base..ctor(handsAnimationController);
		this.KnifeAnimationHandsController_0 = handsAnimationController;
		this.KnifeCollider_0 = @class.handsController.CurrentWeaponPrefab.Hierarchy.Self.GetComponentInChildren<KnifeCollider>();
		this.KnifeItemClass = (@class.handsController.ItemInHands as KnifeItemClass);
		this.KnifeCollider_0.OnHit = null;
		this.KnifeCollider_0._hitMask = LayerMask.GetMask(new string[]
		{
			"HitCollider",
			"HighPolyCollider",
			"TransparentCollider",
			"Water"
		});
		this.KnifeCollider_0.GetPlayerOrientation = new Func<Vector3>(@class.method_0);
		this.KnifeCollider_0.GetPlayerBones = new Func<PlayerBones>(@class.method_1);
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x0600BF11 RID: 48913 RVA: 0x00538D48 File Offset: 0x00536F48
	public Task method_0(CancellationToken cToken)
	{
		GClass2967.Struct876 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2967_0 = this;
		@struct.cToken = cToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2967.Struct876>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF12 RID: 48914 RVA: 0x00538D94 File Offset: 0x00536F94
	public void method_1(Player.GStruct182 kHitInfo)
	{
		KnifeCollider knifeCollider_ = this.KnifeCollider_0;
		knifeCollider_.OnHit = (Action<Player.GStruct182>)Delegate.Remove(knifeCollider_.OnHit, new Action<Player.GStruct182>(this.method_1));
		BallisticCollider component = kHitInfo.collider.GetComponent<BallisticCollider>();
		if (component != null)
		{
			kHitInfo.point = ((kHitInfo.point.sqrMagnitude < 0.1f) ? kHitInfo.collider.transform.position : kHitInfo.point);
			Singleton<Effects>.Instance.EffectsCommutator.PlayKnifeHitEffect(component, kHitInfo.point, kHitInfo.normal, this.KnifeItemClass);
			this.method_2(true);
		}
	}

	// Token: 0x0600BF13 RID: 48915 RVA: 0x001F6AD8 File Offset: 0x001F4CD8
	public void method_2(bool deflected)
	{
		this.KnifeAnimationHandsController_0.HandsAnimator.SetDeflected(deflected);
		this.KnifeAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.DEFLECTED_HASH, deflected ? 1f : 0f);
	}

	// Token: 0x0600BF14 RID: 48916 RVA: 0x001F6B0F File Offset: 0x001F4D0F
	public override Task Unspawn(float animationSpeed, bool fastHide)
	{
		this.method_8().HandleExceptions();
		return base.Unspawn(animationSpeed, fastHide);
	}

	// Token: 0x0600BF15 RID: 48917 RVA: 0x00538E38 File Offset: 0x00537038
	public override void Destroy()
	{
		this.Bool_0 = false;
		KnifeCollider knifeCollider_ = this.KnifeCollider_0;
		knifeCollider_.OnHit = (Action<Player.GStruct182>)Delegate.Remove(knifeCollider_.OnHit, new Action<Player.GStruct182>(this.method_1));
		this.CancellationTokenSource_0.Cancel();
		base.Destroy();
	}

	// Token: 0x0600BF16 RID: 48918 RVA: 0x00538E84 File Offset: 0x00537084
	public override Task Execute(ICommandMessage command)
	{
		GClass2967.Struct875 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2967_0 = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2967.Struct875>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF17 RID: 48919 RVA: 0x001F6B24 File Offset: 0x001F4D24
	public Task method_3(GClass2871 command)
	{
		this.Bool_0 = true;
		command.ActionOnFireBullet = new Action(this.method_9);
		command.ActionOnFireEnd = new Action(this.method_10);
		return this.KnifeAnimationHandsController_0.InitiateOperation<GClass2934, GClass2871, GInterface320>(command).Complete;
	}

	// Token: 0x0600BF18 RID: 48920 RVA: 0x001F6B62 File Offset: 0x001F4D62
	public Task method_4(GClass2892 command)
	{
		this.Bool_0 = true;
		return this.KnifeAnimationHandsController_0.InitiateOperation<GClass2952, GClass2892, GInterface320>(command).Complete;
	}

	// Token: 0x0600BF19 RID: 48921 RVA: 0x001F6B7C File Offset: 0x001F4D7C
	public Task method_5(GClass2863 command)
	{
		this.Bool_0 = false;
		return this.KnifeAnimationHandsController_0.InitiateOperation<GClass2926, bool, GInterface320>(command.InInventory).Complete;
	}

	// Token: 0x0600BF1A RID: 48922 RVA: 0x00538ED0 File Offset: 0x005370D0
	public Task method_6(GClass2862 command)
	{
		GClass2967.Struct877 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2967_0 = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2967.Struct877>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF1B RID: 48923 RVA: 0x00538F1C File Offset: 0x0053711C
	public Task method_7(GClass2856 command)
	{
		GClass2967.Struct878 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2967_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2967.Struct878>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF1C RID: 48924 RVA: 0x00538F60 File Offset: 0x00537160
	public Task method_8()
	{
		GClass2967.Struct874 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2967_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2967.Struct874>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF1D RID: 48925 RVA: 0x001F6B9B File Offset: 0x001F4D9B
	[CompilerGenerated]
	public void method_9()
	{
		KnifeCollider knifeCollider_ = this.KnifeCollider_0;
		knifeCollider_.OnHit = (Action<Player.GStruct182>)Delegate.Combine(knifeCollider_.OnHit, new Action<Player.GStruct182>(this.method_1));
	}

	// Token: 0x0600BF1E RID: 48926 RVA: 0x001F6BC4 File Offset: 0x001F4DC4
	[CompilerGenerated]
	public void method_10()
	{
		KnifeCollider knifeCollider_ = this.KnifeCollider_0;
		knifeCollider_.OnHit = (Action<Player.GStruct182>)Delegate.Remove(knifeCollider_.OnHit, new Action<Player.GStruct182>(this.method_1));
	}

	// Token: 0x04009803 RID: 38915
	[NonSerialized]
	public KnifeAnimationHandsController KnifeAnimationHandsController_0;

	// Token: 0x04009804 RID: 38916
	[NonSerialized]
	public const float Float_0 = 0.9f;

	// Token: 0x04009805 RID: 38917
	public Vector3 GlobalSwingDirection;

	// Token: 0x04009806 RID: 38918
	[NonSerialized]
	public KnifeCollider KnifeCollider_0;

	// Token: 0x04009807 RID: 38919
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04009808 RID: 38920
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04009809 RID: 38921
	[NonSerialized]
	public KnifeItemClass KnifeItemClass;

	// Token: 0x0400980A RID: 38922
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FA9 RID: 12201
	[CompilerGenerated]
	public class Class2197
	{
		// Token: 0x0601399C RID: 80284 RVA: 0x0024CC87 File Offset: 0x0024AE87
		public Vector3 method_0()
		{
			return this.handsController.PlayerView.LookDirection;
		}

		// Token: 0x0601399D RID: 80285 RVA: 0x0024CC99 File Offset: 0x0024AE99
		public PlayerBones method_1()
		{
			return this.handsController.PlayerView.PlayerBones;
		}

		// Token: 0x0401068B RID: 67211
		public HandsControllerClass handsController;
	}
}
