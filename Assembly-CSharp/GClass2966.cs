using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.NextObservedPlayer;
using Systems.Effects;
using UnityEngine;

// Token: 0x02001798 RID: 6040
public class GClass2966 : GClass2963
{
	// Token: 0x0600BE98 RID: 48792 RVA: 0x001F65BE File Offset: 0x001F47BE
	public static GClass2966 CreateInstance(GameObject gameObject, IPlayer player, PlayerBones playerBones, HandsControllerClass handsController)
	{
		return new GClass2966(gameObject.AddComponent<GrenadeAnimationHandsController>(), player, playerBones, handsController);
	}

	// Token: 0x0600BE99 RID: 48793 RVA: 0x00536B18 File Offset: 0x00534D18
	public GClass2966(GrenadeAnimationHandsController handsAnimationController, IPlayer player, PlayerBones playerBones, HandsControllerClass handsController)
	{
		GClass2966.Class2189 @class = new GClass2966.Class2189();
		@class.playerBones = playerBones;
		base..ctor(handsAnimationController);
		this.Bool_0 = false;
		this.EthrowState_0 = GClass2966.EThrowState.Idling;
		this.GrenadeAnimationHandsController_0 = handsAnimationController;
		this.Iplayer_0 = player;
		this.PlayerBones_0 = @class.playerBones;
		this.HandsControllerClass = handsController;
		GrenadePrefab component = handsController.ItemGameObject.GetComponent<GrenadePrefab>();
		this.Transform_0 = component.ThrowingParts.Select(new Func<string, Transform>(@class.method_0)).ToArray<Transform>();
		for (int i = 0; i < this.Transform_0.Length; i++)
		{
			this.Transform_0[i].gameObject.SetActive(true);
		}
	}

	// Token: 0x0600BE9A RID: 48794 RVA: 0x00536BC0 File Offset: 0x00534DC0
	public override Task Execute(ICommandMessage command)
	{
		GClass2966.Struct861 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2966_0 = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2966.Struct861>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE9B RID: 48795 RVA: 0x00536C0C File Offset: 0x00534E0C
	public Task method_0(GClass2857 commandMessage)
	{
		GClass2966.Struct862 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2966_0 = this;
		@struct.commandMessage = commandMessage;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2966.Struct862>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE9C RID: 48796 RVA: 0x00536C58 File Offset: 0x00534E58
	public Task method_1(GClass2840 commandMessage)
	{
		if ((this.EthrowState_0 == GClass2966.EThrowState.Throwing || this.EthrowState_0 == GClass2966.EThrowState.Threw) && commandMessage.Variation != EGrenadeAttackVariation.Discard)
		{
			return Task.CompletedTask;
		}
		switch (commandMessage.Variation)
		{
		case EGrenadeAttackVariation.Discard:
			this.EthrowState_0 = GClass2966.EThrowState.Idling;
			return this.GrenadeAnimationHandsController_0.InitiateOperation<GClass2915, GStruct334, GInterface320>(default(GStruct334)).Complete;
		case EGrenadeAttackVariation.High:
			this.EthrowState_0 = GClass2966.EThrowState.Throwing;
			return this.GrenadeAnimationHandsController_0.InitiateOperation<GClass2922, GStruct334, GInterface320>(default(GStruct334)).Complete;
		case EGrenadeAttackVariation.Low:
			this.EthrowState_0 = GClass2966.EThrowState.Throwing;
			return this.GrenadeAnimationHandsController_0.InitiateOperation<GClass2923, GStruct334, GInterface320>(default(GStruct334)).Complete;
		case EGrenadeAttackVariation.Planting:
			this.EthrowState_0 = GClass2966.EThrowState.Threw;
			return this.GrenadeAnimationHandsController_0.InitiateOperation<GClass2935, GStruct334, GInterface320>(default(GStruct334)).Complete;
		}
		return Task.CompletedTask;
	}

	// Token: 0x0600BE9D RID: 48797 RVA: 0x00536D38 File Offset: 0x00534F38
	public Task method_2(GClass2841 commandMessage)
	{
		GClass2966.Struct863 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2966_0 = this;
		@struct.commandMessage = commandMessage;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2966.Struct863>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE9E RID: 48798 RVA: 0x00536D84 File Offset: 0x00534F84
	public void method_3()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		GrenadePrefab component = this.HandsControllerClass.ItemGameObject.GetComponent<GrenadePrefab>();
		Transform transform = TransformHelperClass.FindTransformRecursive(this.PlayerBones_0.WeaponRoot.Original, component.ThrowingParts[0], false);
		GrenadeSettings grenadeSettings = UnityEngine.Object.Instantiate<GrenadeSettings>(component.GrenadeItself);
		Vector3 position = transform.position + transform.rotation * component.GrenadeItself.Offset;
		Quaternion rotation = transform.rotation;
		Vector3 force = -this.PlayerBones_0.WeaponRoot.Original.up * (EFTHardSettings.Instance.GrenadeForce * 1f);
		ThrowWeapItemClass item = this.HandsControllerClass.ItemInHands as ThrowWeapItemClass;
		Grenade grenade = Singleton<GInterface169>.Instance.GrenadeFactory.Create(grenadeSettings, position, rotation, force, item, this.Iplayer_0.ProfileId, 0f, true, false);
		Singleton<GInterface169>.Instance.RegisterGrenade(grenade);
		SmokeGrenade smokeGrenade = grenade as SmokeGrenade;
		if (smokeGrenade != null)
		{
			this.method_4();
			this.GrenadeEmission_0.AttachTo(smokeGrenade.transform, component.GrenadeItself.Offset);
			SmokeGrenade smokeGrenade2 = smokeGrenade;
			smokeGrenade2.EmissionEnd = (Action<Grenade>)Delegate.Combine(smokeGrenade2.EmissionEnd, new Action<Grenade>(this.GrenadeEmission_0.StopEmission));
		}
		for (int i = 0; i < this.Transform_0.Length; i++)
		{
			this.Transform_0[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x0600BE9F RID: 48799 RVA: 0x00536F04 File Offset: 0x00535104
	public void method_4()
	{
		if (this.GrenadeEmission_0 != null)
		{
			return;
		}
		GrenadePrefab component = this.HandsControllerClass.ItemGameObject.GetComponent<GrenadePrefab>();
		Transform t = TransformHelperClass.FindTransformRecursive(this.PlayerBones_0.WeaponRoot.Original, component.ThrowingParts[0], false);
		ThrowWeapItemClass throwWeapItemClass = this.HandsControllerClass.ItemInHands as ThrowWeapItemClass;
		this.GrenadeEmission_0 = Singleton<Effects>.Instance.GetEmissionEffect(component.GrenadeItself.EmmisionEffect);
		if (this.GrenadeEmission_0 == null)
		{
			return;
		}
		this.GrenadeEmission_0.AttachTo(t, component.GrenadeItself.Offset);
		this.GrenadeEmission_0.SetFillParams(0f, throwWeapItemClass.EmitTime);
		this.GrenadeEmission_0.StartEmission(0f);
	}

	// Token: 0x040097D1 RID: 38865
	[NonSerialized]
	public GClass2966.EThrowState EthrowState_0;

	// Token: 0x040097D2 RID: 38866
	[NonSerialized]
	public Transform[] Transform_0;

	// Token: 0x040097D3 RID: 38867
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040097D4 RID: 38868
	[NonSerialized]
	public GrenadeAnimationHandsController GrenadeAnimationHandsController_0;

	// Token: 0x040097D5 RID: 38869
	[NonSerialized]
	public new HandsControllerClass HandsControllerClass;

	// Token: 0x040097D6 RID: 38870
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x040097D7 RID: 38871
	[NonSerialized]
	public PlayerBones PlayerBones_0;

	// Token: 0x040097D8 RID: 38872
	[NonSerialized]
	public GrenadeEmission GrenadeEmission_0;

	// Token: 0x02002F93 RID: 12179
	public enum EThrowState
	{
		// Token: 0x0401062C RID: 67116
		None,
		// Token: 0x0401062D RID: 67117
		Idling,
		// Token: 0x0401062E RID: 67118
		Throwing,
		// Token: 0x0401062F RID: 67119
		Threw
	}

	// Token: 0x02002F94 RID: 12180
	[CompilerGenerated]
	public class Class2189
	{
		// Token: 0x0601396D RID: 80237 RVA: 0x0024CAC0 File Offset: 0x0024ACC0
		public Transform method_0(string x)
		{
			return TransformHelperClass.FindTransformRecursive(this.playerBones.WeaponRoot.Original, x, false);
		}

		// Token: 0x04010630 RID: 67120
		public PlayerBones playerBones;
	}
}
