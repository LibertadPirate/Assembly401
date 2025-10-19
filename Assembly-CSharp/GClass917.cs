using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200078E RID: 1934
public class GClass917 : IDisposable
{
	// Token: 0x17000A02 RID: 2562
	// (get) Token: 0x06004024 RID: 16420 RVA: 0x001A263A File Offset: 0x001A083A
	public bool IsVisible
	{
		get
		{
			return this.Emode_0 == GClass917.EMode.Disabled || this.Emode_0 == GClass917.EMode.Visible || (this.Emode_0 == GClass917.EMode.Auto && this.Class560_0.State);
		}
	}

	// Token: 0x17000A03 RID: 2563
	// (get) Token: 0x06004025 RID: 16421 RVA: 0x001A2665 File Offset: 0x001A0865
	public bool IsCloseToMyPlayerCamera
	{
		get
		{
			return this.Gclass999_0.SqrCameraDistance < this.Gclass999_0.CullDistanceSqr;
		}
	}

	// Token: 0x17000A04 RID: 2564
	// (get) Token: 0x06004026 RID: 16422 RVA: 0x001A267F File Offset: 0x001A087F
	public GClass917.EMode Mode
	{
		get
		{
			return this.Emode_0;
		}
	}

	// Token: 0x06004027 RID: 16423 RVA: 0x001A2687 File Offset: 0x001A0887
	public virtual bool SetMode(GClass917.EMode mode)
	{
		if (this.Emode_0 == mode)
		{
			return false;
		}
		this.Emode_0 = mode;
		this.ApplyVisibleState();
		return true;
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x0036C92C File Offset: 0x0036AB2C
	public void method_0(PlayerBones playerBones)
	{
		this.Gclass999_0 = new GClass999(playerBones.BodyTransform.Original, EFTHardSettings.Instance.CULLING_PLAYER_SPHERE_RADIUS, EFTHardSettings.Instance.CULLING_PLAYER_DISTANCE);
		this.Class560_0 = new GClass917.Class560(this.Gclass999_0, EFTHardSettings.Instance.CULLING_PLAYER_DISTANCE * EFTHardSettings.Instance.CULLING_PLAYER_DISTANCE);
		GClass917.Class560 class560_ = this.Class560_0;
		class560_.OnChange = (Action<bool>)Delegate.Combine(class560_.OnChange, new Action<bool>(this.method_1));
		this.Gclass999_0.Register();
		this.ApplyVisibleState();
	}

	// Token: 0x06004029 RID: 16425 RVA: 0x001A26A2 File Offset: 0x001A08A2
	public void method_1(bool state)
	{
		this.ApplyVisibleState();
	}

	// Token: 0x0600402A RID: 16426 RVA: 0x001A26AA File Offset: 0x001A08AA
	public virtual void ApplyVisibleState()
	{
	}

	// Token: 0x0600402B RID: 16427 RVA: 0x001A26AC File Offset: 0x001A08AC
	public void ManualUpdate(float dt)
	{
		if (this.Emode_0 == GClass917.EMode.Disabled)
		{
			return;
		}
		this.Class560_0.ManualUpdate();
	}

	// Token: 0x0600402C RID: 16428 RVA: 0x001A26C2 File Offset: 0x001A08C2
	public void Enable()
	{
		this.SetMode(GClass917.EMode.Auto);
	}

	// Token: 0x0600402D RID: 16429 RVA: 0x001A26CC File Offset: 0x001A08CC
	public void Hide()
	{
		this.SetMode(GClass917.EMode.Hidden);
	}

	// Token: 0x0600402E RID: 16430 RVA: 0x001A26D6 File Offset: 0x001A08D6
	public void Disable()
	{
		this.SetMode(GClass917.EMode.Disabled);
	}

	// Token: 0x0600402F RID: 16431 RVA: 0x001A26E0 File Offset: 0x001A08E0
	public void DisableCullingOnDead()
	{
		this.Disable();
		if (this.Gclass999_0 == null)
		{
			return;
		}
		this.Gclass999_0.Dispose();
	}

	// Token: 0x06004030 RID: 16432 RVA: 0x0036C9C4 File Offset: 0x0036ABC4
	public virtual void Dispose()
	{
		if (this.Gclass999_0 == null)
		{
			return;
		}
		this.Emode_0 = GClass917.EMode.Disabled;
		GClass917.Class560 class560_ = this.Class560_0;
		class560_.OnChange = (Action<bool>)Delegate.Remove(class560_.OnChange, new Action<bool>(this.method_1));
		this.Class560_0.Dispose();
		this.Gclass999_0.Dispose();
		this.Gclass999_0 = null;
		this.List_0.Clear();
	}

	// Token: 0x04003459 RID: 13401
	[NonSerialized]
	public GClass999 Gclass999_0;

	// Token: 0x0400345A RID: 13402
	[NonSerialized]
	public GClass917.Class560 Class560_0;

	// Token: 0x0400345B RID: 13403
	[NonSerialized]
	public List<Renderer> List_0 = new List<Renderer>(256);

	// Token: 0x0400345C RID: 13404
	[NonSerialized]
	public GClass917.EMode Emode_0 = GClass917.EMode.Auto;

	// Token: 0x020024C3 RID: 9411
	public enum EMode
	{
		// Token: 0x0400D968 RID: 55656
		Disabled,
		// Token: 0x0400D969 RID: 55657
		Hidden,
		// Token: 0x0400D96A RID: 55658
		Visible,
		// Token: 0x0400D96B RID: 55659
		Auto
	}

	// Token: 0x020024C4 RID: 9412
	public class Class560 : IDisposable
	{
		// Token: 0x17002D8F RID: 11663
		// (get) Token: 0x0601155D RID: 71005 RVA: 0x002342C0 File Offset: 0x002324C0
		public bool State
		{
			get
			{
				return this.Bool_2;
			}
		}

		// Token: 0x0601155E RID: 71006 RVA: 0x002342C8 File Offset: 0x002324C8
		public Class560(GClass999 cullingObject, float cullingDistanceSqrt)
		{
			this.Gclass999_0 = cullingObject;
			this.Float_1 = cullingDistanceSqrt;
			this.Gclass999_0.OnVisibilityChanged += this.method_1;
		}

		// Token: 0x0601155F RID: 71007 RVA: 0x00659654 File Offset: 0x00657854
		public void ManualUpdate()
		{
			this.method_0();
			bool flag;
			if ((flag = (this.Bool_0 || this.Bool_1)) != this.Bool_2 && ((!flag && Time.time - this.Float_2 > 5f) || flag))
			{
				this.Bool_2 = flag;
				this.Float_2 = Time.time;
				Action<bool> onChange = this.OnChange;
				if (onChange == null)
				{
					return;
				}
				onChange(this.Bool_2);
			}
		}

		// Token: 0x06011560 RID: 71008 RVA: 0x006596C8 File Offset: 0x006578C8
		public void method_0()
		{
			if (Singleton<GameWorld>.Instantiated)
			{
				ISharedBallisticsCalculator sharedBallisticsCalculator = Singleton<GameWorld>.Instance.SharedBallisticsCalculator;
				if (sharedBallisticsCalculator != null)
				{
					this.Bool_1 = this.method_2(sharedBallisticsCalculator);
				}
			}
		}

		// Token: 0x06011561 RID: 71009 RVA: 0x002342F5 File Offset: 0x002324F5
		public void method_1(bool isVisible)
		{
			this.Bool_0 = isVisible;
		}

		// Token: 0x06011562 RID: 71010 RVA: 0x006596F8 File Offset: 0x006578F8
		public bool method_2(ISharedBallisticsCalculator ballisticsCalculator)
		{
			bool result = false;
			for (int i = 0; i < ballisticsCalculator.ActiveShotsCount; i++)
			{
				EftBulletClass activeShot = ballisticsCalculator.GetActiveShot(i);
				if ((this.Gclass999_0.Position - activeShot.CurrentPosition).sqrMagnitude <= this.Float_1 && (result = (Mathf.Abs(GClass917.Class560.smethod_0(activeShot.CurrentPosition, this.Gclass999_0.Position, activeShot.CurrentDirection)) < EFTHardSettings.Instance.CULLING_PLAYER_BALLISTICS_ANGLE)))
				{
					break;
				}
			}
			return result;
		}

		// Token: 0x06011563 RID: 71011 RVA: 0x002342FE File Offset: 0x002324FE
		public void Dispose()
		{
			this.Gclass999_0.OnVisibilityChanged -= this.method_1;
		}

		// Token: 0x06011564 RID: 71012 RVA: 0x00659778 File Offset: 0x00657978
		public static float smethod_0(Vector3 fromPoint, Vector3 toPoint, Vector3 zeroDirection)
		{
			Vector3 vector = toPoint - fromPoint;
			float num = Mathf.Sign(zeroDirection.x * vector.y - zeroDirection.y * vector.x);
			return Vector3.Angle(zeroDirection, vector) * num;
		}

		// Token: 0x0400D96C RID: 55660
		[NonSerialized]
		public const float Float_0 = 5f;

		// Token: 0x0400D96D RID: 55661
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400D96E RID: 55662
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400D96F RID: 55663
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x0400D970 RID: 55664
		[NonSerialized]
		public float Float_2;

		// Token: 0x0400D971 RID: 55665
		[NonSerialized]
		public bool Bool_2;

		// Token: 0x0400D972 RID: 55666
		[NonSerialized]
		public GClass999 Gclass999_0;

		// Token: 0x0400D973 RID: 55667
		public Action<bool> OnChange;
	}
}
