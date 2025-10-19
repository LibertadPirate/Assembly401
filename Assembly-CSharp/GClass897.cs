using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x02000729 RID: 1833
public abstract class GClass897
{
	// Token: 0x140000BD RID: 189
	// (add) Token: 0x06003CBB RID: 15547 RVA: 0x00362918 File Offset: 0x00360B18
	// (remove) Token: 0x06003CBC RID: 15548 RVA: 0x0036294C File Offset: 0x00360B4C
	public static event Action<SonicBulletSoundPlayer.GClass898> OnShoot
	{
		[CompilerGenerated]
		add
		{
			Action<SonicBulletSoundPlayer.GClass898> action = GClass897.action_0;
			Action<SonicBulletSoundPlayer.GClass898> action2;
			do
			{
				action2 = action;
				Action<SonicBulletSoundPlayer.GClass898> value2 = (Action<SonicBulletSoundPlayer.GClass898>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<SonicBulletSoundPlayer.GClass898>>(ref GClass897.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SonicBulletSoundPlayer.GClass898> action = GClass897.action_0;
			Action<SonicBulletSoundPlayer.GClass898> action2;
			do
			{
				action2 = action;
				Action<SonicBulletSoundPlayer.GClass898> value2 = (Action<SonicBulletSoundPlayer.GClass898>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<SonicBulletSoundPlayer.GClass898>>(ref GClass897.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000BE RID: 190
	// (add) Token: 0x06003CBD RID: 15549 RVA: 0x00362980 File Offset: 0x00360B80
	// (remove) Token: 0x06003CBE RID: 15550 RVA: 0x003629B4 File Offset: 0x00360BB4
	public static event Action<SonicBulletSoundPlayer.GClass898> OnSniperZoneShoot
	{
		[CompilerGenerated]
		add
		{
			Action<SonicBulletSoundPlayer.GClass898> action = GClass897.action_1;
			Action<SonicBulletSoundPlayer.GClass898> action2;
			do
			{
				action2 = action;
				Action<SonicBulletSoundPlayer.GClass898> value2 = (Action<SonicBulletSoundPlayer.GClass898>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<SonicBulletSoundPlayer.GClass898>>(ref GClass897.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SonicBulletSoundPlayer.GClass898> action = GClass897.action_1;
			Action<SonicBulletSoundPlayer.GClass898> action2;
			do
			{
				action2 = action;
				Action<SonicBulletSoundPlayer.GClass898> value2 = (Action<SonicBulletSoundPlayer.GClass898>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<SonicBulletSoundPlayer.GClass898>>(ref GClass897.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000BF RID: 191
	// (add) Token: 0x06003CBF RID: 15551 RVA: 0x003629E8 File Offset: 0x00360BE8
	// (remove) Token: 0x06003CC0 RID: 15552 RVA: 0x00362A1C File Offset: 0x00360C1C
	public static event Action<IPlayer, IPlayer, Vector3> OnArmorHit
	{
		[CompilerGenerated]
		add
		{
			Action<IPlayer, IPlayer, Vector3> action = GClass897.action_2;
			Action<IPlayer, IPlayer, Vector3> action2;
			do
			{
				action2 = action;
				Action<IPlayer, IPlayer, Vector3> value2 = (Action<IPlayer, IPlayer, Vector3>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayer, IPlayer, Vector3>>(ref GClass897.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPlayer, IPlayer, Vector3> action = GClass897.action_2;
			Action<IPlayer, IPlayer, Vector3> action2;
			do
			{
				action2 = action;
				Action<IPlayer, IPlayer, Vector3> value2 = (Action<IPlayer, IPlayer, Vector3>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayer, IPlayer, Vector3>>(ref GClass897.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06003CC1 RID: 15553 RVA: 0x0019FC97 File Offset: 0x0019DE97
	public static void HitArmor(IPlayer player, IPlayer enemy, Vector3 direction)
	{
		Action<IPlayer, IPlayer, Vector3> action = GClass897.action_2;
		if (action == null)
		{
			return;
		}
		action(player, enemy, direction);
	}

	// Token: 0x06003CC2 RID: 15554 RVA: 0x0019FCAB File Offset: 0x0019DEAB
	public static void SniperZoneShoot(SonicBulletSoundPlayer.GClass898 sonicInfo)
	{
		Action<SonicBulletSoundPlayer.GClass898> action = GClass897.action_1;
		if (action == null)
		{
			return;
		}
		action(sonicInfo);
	}

	// Token: 0x06003CC3 RID: 15555 RVA: 0x0019FCBD File Offset: 0x0019DEBD
	public static void Shoot(SonicBulletSoundPlayer.GClass898 sonicInfo)
	{
		Action<SonicBulletSoundPlayer.GClass898> action = GClass897.action_0;
		if (action == null)
		{
			return;
		}
		action(sonicInfo);
	}

	// Token: 0x06003CC4 RID: 15556 RVA: 0x00362A50 File Offset: 0x00360C50
	public static bool SphereIntersection(Vector3 start, Vector3 end, Vector3 center, float radius)
	{
		float num = Mathf.Sqrt(Mathf.Pow(Vector3.Dot((end - start).normalized, start - center), 2f) - (start - center).sqrMagnitude + Mathf.Pow(radius, 2f));
		return !float.IsNaN(num) && num >= 0f;
	}

	// Token: 0x06003CC5 RID: 15557 RVA: 0x00362ABC File Offset: 0x00360CBC
	public static Vector3 CalculateNormalFromPoint(Vector3 start, Vector3 end, Vector3 center)
	{
		Vector3 vector = end - start;
		Vector3 normalized = vector.normalized;
		float num = Vector3.Dot(normalized, center - start);
		Vector3 a = num * normalized + start;
		if (num < 0f && num > vector.magnitude)
		{
			return Vector3.zero;
		}
		return a - center;
	}

	// Token: 0x06003CC6 RID: 15558 RVA: 0x00362B14 File Offset: 0x00360D14
	public static float CalculateRadAngle(Vector3 forward, Vector3 bullet)
	{
		Vector2 vector = new Vector2(forward.x, forward.z);
		Vector2 vector2 = new Vector2(bullet.x, bullet.z);
		float num = Vector3.Angle(vector, vector2);
		num *= 0.017453292f;
		if (vector2.x * vector.y - vector2.y * vector.x < 0f)
		{
			num = -num;
		}
		return num;
	}

	// Token: 0x06003CC7 RID: 15559 RVA: 0x0019FCCF File Offset: 0x0019DECF
	public static float CalculatePan(Vector3 forward, Vector3 bullet)
	{
		return Mathf.Clamp(Mathf.Sin(GClass897.CalculateRadAngle(forward, bullet)), -0.9f, 0.9f);
	}

	// Token: 0x06003CC8 RID: 15560 RVA: 0x0019FCEC File Offset: 0x0019DEEC
	public static float CalculateInversePan(Vector3 forward, Vector3 bullet)
	{
		return Mathf.Clamp(Mathf.Cos(GClass897.CalculateRadAngle(forward, bullet)), -0.9f, 0.9f);
	}

	// Token: 0x040031E5 RID: 12773
	[CompilerGenerated]
	private static Action<SonicBulletSoundPlayer.GClass898> action_0;

	// Token: 0x040031E6 RID: 12774
	[CompilerGenerated]
	private static Action<SonicBulletSoundPlayer.GClass898> action_1;

	// Token: 0x040031E7 RID: 12775
	[CompilerGenerated]
	private static Action<IPlayer, IPlayer, Vector3> action_2;
}
