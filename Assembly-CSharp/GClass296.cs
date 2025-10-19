using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001AE RID: 430
public class GClass296 : GClass177<GClass26>
{
	// Token: 0x06000A02 RID: 2562 RVA: 0x0017C37A File Offset: 0x0017A57A
	public GClass296(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x0028F24C File Offset: 0x0028D44C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.Bool_1)
		{
			this.method_0();
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Grenades.HaveGrenade)
		{
			this.BotOwner_0.StopMove();
			return;
		}
		if (!this.Bool_0)
		{
			this.method_2();
			this.BotOwner_0.StopMove();
			if (this.Bool_2)
			{
				this.method_0();
			}
			return;
		}
		this.method_1();
		if (this.BotOwner_0.WeaponManager.Grenades.ReadyToThrow)
		{
			this.BotOwner_0.WeaponManager.Grenades.DoThrow();
			return;
		}
		BotGrenadeController grenades = this.BotOwner_0.WeaponManager.Grenades;
		if (!grenades.HaveGrenade)
		{
			return;
		}
		if (this.Bool_2 && this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 5f;
			if (this.Func_0 != null)
			{
				Vector3 vector = this.Func_0();
				AIGreandeAng greandeAng = this.List_0.RandomElement<AIGreandeAng>();
				AIGreanageThrowData aigreanageThrowData = GClass577.CanThrowGrenade2(this.Vector3_0 + BotOwner.STAY_HEIGHT, vector, 100f, greandeAng, -1f, 0.5f);
				if (!aigreanageThrowData.CanThrow)
				{
					Debug.LogError(string.Format("can' thow:{0}  to:{1}", greandeAng.ToString(), vector));
					return;
				}
				grenades.SetThrowData(aigreanageThrowData);
				Debug.LogError(string.Format("TryThrowNow3 ang:{0} to:{1}", greandeAng.ToString(), vector));
				this.BotOwner_0.WeaponManager.Grenades.DoThrow();
			}
		}
		if (grenades.ReadyToThrow && grenades.AIGreanageThrowData.IsUpToDate() && this.BotOwner_0.Settings.FileSettings.Grenade.STOP_WHEN_THROW_GRENADE)
		{
			this.BotOwner_0.StopMove();
		}
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x0028F420 File Offset: 0x0028D620
	public void method_0()
	{
		if (this.BotOwner_0.WeaponManager.Grenades.ReadyToThrow)
		{
			Debug.LogError("TryThrowNow");
			this.BotOwner_0.WeaponManager.Grenades.DoThrow();
			return;
		}
		BotGrenadeController grenades = this.BotOwner_0.WeaponManager.Grenades;
		if (!grenades.HaveGrenade)
		{
			return;
		}
		this.BotOwner_0.StopMove();
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 5f;
			AIGreanageThrowData aigreanageThrowData = GClass577.CanThrowGrenade2(this.BotOwner_0.Position, this.BotOwner_0.Position + Vector3.up * 5f + Vector3.forward * 10f, 100f, AIGreandeAng.ang45, -1f, 0.5f);
			if (aigreanageThrowData.CanThrow)
			{
				grenades.SetThrowData(aigreanageThrowData);
				Debug.LogError("TryThrowNow2");
				this.BotOwner_0.WeaponManager.Grenades.DoThrow();
			}
		}
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x0028F530 File Offset: 0x0028D730
	public void method_1()
	{
		if (this.Float_3 > Time.time)
		{
			return;
		}
		this.Float_3 = Time.time + 1f;
		if ((this.BotOwner_0.Position - this.Vector3_0).sqrMagnitude > 0.5f)
		{
			this.BotOwner_0.SetPose(1f);
			this.BotOwner_0.GoToPoint(this.Vector3_0, true, -1f, false, true, true, false, false);
			return;
		}
		this.Bool_2 = true;
		this.BotOwner_0.StopMove();
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x0028F5C4 File Offset: 0x0028D7C4
	public void method_2()
	{
		if (GameObject.Find("ShootPractice") != null)
		{
			GClass296.Class119 @class = new GClass296.Class119();
			@class.tr = GameObject.Find("ShootPracticeTarget");
			this.Func_0 = new Func<Vector3>(@class.method_0);
			GameObject gameObject = GameObject.Find("ShootPracticePosition");
			this.Vector3_0 = gameObject.transform.position;
			this.BotOwner_0.Mover.Teleport(this.Vector3_0);
		}
		this.Bool_0 = true;
	}

	// Token: 0x04000848 RID: 2120
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04000849 RID: 2121
	[NonSerialized]
	public Func<Vector3> Func_0;

	// Token: 0x0400084A RID: 2122
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400084B RID: 2123
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400084C RID: 2124
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400084D RID: 2125
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400084E RID: 2126
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400084F RID: 2127
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04000850 RID: 2128
	[NonSerialized]
	public List<AIGreandeAng> List_0 = new List<AIGreandeAng>
	{
		AIGreandeAng.ang15,
		AIGreandeAng.ang25,
		AIGreandeAng.ang35,
		AIGreandeAng.ang45,
		AIGreandeAng.ang55,
		AIGreandeAng.ang65
	};

	// Token: 0x04000851 RID: 2129
	[NonSerialized]
	public float Float_3;

	// Token: 0x02002222 RID: 8738
	[CompilerGenerated]
	public class Class119
	{
		// Token: 0x06010D8A RID: 69002 RVA: 0x0022F237 File Offset: 0x0022D437
		public Vector3 method_0()
		{
			return this.tr.transform.position;
		}

		// Token: 0x0400D008 RID: 53256
		public GameObject tr;
	}
}
