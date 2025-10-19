using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001BE RID: 446
public class GClass304 : GClass177<GClass26>
{
	// Token: 0x06000A31 RID: 2609 RVA: 0x0017C55A File Offset: 0x0017A75A
	public GClass304(BotOwner bot) : base(bot)
	{
		this.Gclass179_0 = new GClass179(bot);
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x002908F8 File Offset: 0x0028EAF8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (!this.Bool_0)
		{
			this.method_0();
			return;
		}
		this.BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		this.Float_1 -= Time.deltaTime;
		if (this.Float_1 < 0f)
		{
			this.Float_1 = 1f;
			this.BotOwner_0.GoToPoint(this.Vector3_1, true, -1f, false, true, true, false, false);
			if (!this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
			{
				this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryEnable(null);
			}
		}
		Vector3 vector = this.Vector3_1 - this.BotOwner_0.Transform.position;
		vector.y = ((Mathf.Abs(vector.y) > 1f) ? vector.y : 0f);
		if (vector.magnitude > this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
		{
			if (this.Float_1 < 0f)
			{
				this.Float_1 = 1f;
				if (this.BotOwner_0.GoToPoint(this.Vector3_1, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
				{
					this.BotOwner_0.Mover.Teleport(this.Vector3_1);
					return;
				}
			}
		}
		else
		{
			this.method_1();
			this.Gclass179_0.UpdateNodeByBrain(data as GClass27);
			if (this.BotOwner_0.Memory.DangerData._place == null)
			{
				this.BotOwner_0.Memory.DangerData.SetTarget(new PlaceForCheck(this.Vector3_0, PlaceForCheckType.simple), this.BotOwner_0);
			}
		}
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x00290AC4 File Offset: 0x0028ECC4
	public void method_0()
	{
		DebugShootPractice debugShootPractice = UnityEngine.Object.FindObjectOfType<DebugShootPractice>();
		if (debugShootPractice != null)
		{
			this.Vector3_1 = debugShootPractice.ShootPracticePosition.position;
			this.Vector3_0 = debugShootPractice.ShootPracticeTarget.position;
			Debug.LogError(string.Format("DEBUG SHOOT NODE> OBJECT FOUND!  shootPoint:{0}   targetPoint:{1}", this.Vector3_1, this.Vector3_0));
		}
		else if (GameObject.Find("ShootPractice") != null)
		{
			GameObject gameObject = GameObject.Find("ShootPracticeTarget");
			this.Vector3_1 = gameObject.transform.position;
			GameObject gameObject2 = GameObject.Find("ShootPracticePosition");
			this.Vector3_0 = gameObject2.transform.position;
		}
		if (this.Vector3_1.sqrMagnitude > 0f && this.Vector3_0.sqrMagnitude > 0f)
		{
			this.Bool_0 = true;
		}
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0017C56F File Offset: 0x0017A76F
	public void method_1()
	{
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.SetPose(0f);
		this.BotOwner_0.StopMove();
	}

	// Token: 0x04000892 RID: 2194
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04000893 RID: 2195
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000894 RID: 2196
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04000895 RID: 2197
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000896 RID: 2198
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000897 RID: 2199
	[NonSerialized]
	public GClass179 Gclass179_0;
}
