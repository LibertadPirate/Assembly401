using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000E6D RID: 3693
public class GClass308 : GClass177<GClass27>
{
	// Token: 0x0600724E RID: 29262 RVA: 0x0044F514 File Offset: 0x0044D714
	public GClass308(BotOwner bot) : base(bot)
	{
		this.DebugMarker_0 = UnityEngine.Object.FindObjectsByType<DebugMarker>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
		this.Transform_0 = this.DebugMarker_0.First(new Func<DebugMarker, bool>(GClass308.Class1007.class1007_0.method_0)).transform;
		this.Transform_1 = this.DebugMarker_0.First(new Func<DebugMarker, bool>(GClass308.Class1007.class1007_0.method_1)).transform;
		this.Gclass179_0 = new GClass179(bot);
	}

	// Token: 0x0600724F RID: 29263 RVA: 0x0044F5AC File Offset: 0x0044D7AC
	public override void UpdateNodeByBrain(GClass27 data)
	{
		if (this.Transform_0 == null || this.Transform_1 == null)
		{
			return;
		}
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.StopMove();
		if ((this.BotOwner_0.Position - this.Transform_0.position).sqrMagnitude >= 1f)
		{
			this.BotOwner_0.GetPlayer.Teleport(this.Transform_0.position, false);
		}
		if (!this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryEnable(null);
			return;
		}
		this.Gclass179_0.UpdateNodeByBrain(data);
		if (this.BotOwner_0.Memory.DangerData._place == null)
		{
			this.BotOwner_0.Memory.DangerData.SetTarget(new PlaceForCheck(this.Transform_1.position, PlaceForCheckType.simple), this.BotOwner_0);
		}
	}

	// Token: 0x04006357 RID: 25431
	[NonSerialized]
	public float Float_0;

	// Token: 0x04006358 RID: 25432
	[NonSerialized]
	public DebugMarker[] DebugMarker_0;

	// Token: 0x04006359 RID: 25433
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400635A RID: 25434
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x0400635B RID: 25435
	[NonSerialized]
	public GClass179 Gclass179_0;

	// Token: 0x02002831 RID: 10289
	[CompilerGenerated]
	[Serializable]
	public class Class1007
	{
		// Token: 0x06011F43 RID: 73539 RVA: 0x0023B22D File Offset: 0x0023942D
		public bool method_0(DebugMarker marker)
		{
			return marker.Marker == EObjectDebugMarker.BotShootPosition;
		}

		// Token: 0x06011F44 RID: 73540 RVA: 0x0023B238 File Offset: 0x00239438
		public bool method_1(DebugMarker marker)
		{
			return marker.Marker == EObjectDebugMarker.AimTarget;
		}

		// Token: 0x0400E786 RID: 59270
		public static readonly GClass308.Class1007 class1007_0 = new GClass308.Class1007();

		// Token: 0x0400E787 RID: 59271
		public static Func<DebugMarker, bool> func_0;

		// Token: 0x0400E788 RID: 59272
		public static Func<DebugMarker, bool> func_1;
	}
}
