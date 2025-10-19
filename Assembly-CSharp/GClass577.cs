using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000467 RID: 1127
public abstract class GClass577
{
	// Token: 0x060024DB RID: 9435 RVA: 0x0030AFF0 File Offset: 0x003091F0
	public static AIGreanageThrowData CanThrowGrenade2(Vector3 from, Vector3 trg, BotGrenadeController bot, AIGreandeAng greandeAng, float maxThrowDistSqrt = -1f)
	{
		if (bot.HaveGrenade)
		{
			float maxPower = bot.MaxPower;
			return GClass577.CanThrowGrenade2(from, trg, maxPower, greandeAng, maxThrowDistSqrt, 0.5f);
		}
		return new AIGreanageThrowData();
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x0030B024 File Offset: 0x00309224
	public static AIGreanageThrowData GetSuicideData(Vector3 from, Vector3 curLookDir)
	{
		return new AIGreanageThrowData(45f, 1E-05f, curLookDir, from, from + curLookDir, true, null);
	}

	// Token: 0x060024DD RID: 9437 RVA: 0x0030B054 File Offset: 0x00309254
	public static AIGreanageThrowData CanThrowGrenade2(Vector3 from, Vector3 trg, float maxPower, AIGreandeAng greandeAng, float minThrowDistSqrt = -1f, float maxPercent = 0.5f)
	{
		if (minThrowDistSqrt > 0f && (from - trg).sqrMagnitude < minThrowDistSqrt)
		{
			return new AIGreanageThrowData();
		}
		GClass576 gclass = GClass577.Dictionary_0[greandeAng];
		float cos = gclass.Cos;
		float sin = gclass.Sin;
		float sin2 = gclass.Sin2;
		float tan = gclass.Tan;
		float ang = gclass.Ang;
		Vector3 vector = trg - from;
		float y = from.y;
		float num = Mathf.Abs(Physics.gravity.y);
		float x = vector.x;
		float z = vector.z;
		float y2 = vector.y;
		float num2 = Mathf.Sqrt(x * x + z * z);
		float num3 = num * num2 * num2;
		float num4 = num2 * tan - y2;
		float num5 = 2f * cos * cos;
		float num6 = num3 / (num4 * num5);
		if (num6 < 0f)
		{
			return new AIGreanageThrowData();
		}
		float num7 = Mathf.Sqrt(num6);
		if (num7 > maxPower)
		{
			return new AIGreanageThrowData();
		}
		float d = num7 * num7 * sin2 / num;
		Vector3 vector2 = vector;
		vector2.y = 0f;
		vector2 = GClass855.NormalizeFastSelf(vector2);
		Vector3 a = vector2 * d;
		if ((from - trg).magnitude / a.magnitude < maxPercent)
		{
			return new AIGreanageThrowData();
		}
		float num8 = num7 * num7 * sin * sin / (2f * num);
		(from + a / 2f).y = y + num8;
		float duration = 4f;
		int num9 = Application.isPlaying ? LocalBotSettingsProviderClass.Core.GRENADE_PRECISION : 10;
		Vector3[] array = new Vector3[num9 + 2];
		for (int i = 0; i < num9; i++)
		{
			float num10 = (float)(i + 1) * num2 / (float)num9;
			float num11 = GClass577.smethod_0(num10, num7, tan, cos);
			Vector3 vector3 = from + num10 * vector2;
			vector3.y += num11;
			array[i + 1] = vector3;
		}
		array[0] = from;
		array[array.Length - 1] = trg;
		for (int j = 0; j < array.Length - 1; j++)
		{
			Vector3 vector4 = array[j];
			Vector3 vector5 = array[j + 1];
			Vector3 direction = vector5 - vector4;
			float magnitude = direction.magnitude;
			RaycastHit raycastHit;
			bool flag = Physics.Raycast(new Ray(vector4, direction), out raycastHit, magnitude, LayerMaskClass.HighPolyWithTerrainMask);
			Debug.DrawLine(vector4, vector5, flag ? Color.red : Color.green, duration);
			if (flag)
			{
				return new AIGreanageThrowData(raycastHit.collider.gameObject);
			}
		}
		return new AIGreanageThrowData(ang, num7 * 1.3f, vector, from, trg, false, null);
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x0030B314 File Offset: 0x00309514
	public static Vector3 FindDangerPoint(Vector3 position, Vector3 force, float mass)
	{
		force /= mass;
		Vector3 vector = GClass577.smethod_3(position, force);
		Vector3 midPoint = (position + vector) / 2f;
		Vector3 result;
		GClass577.CheckThreePoints(position, midPoint, vector, out result);
		return result;
	}

	// Token: 0x060024DF RID: 9439 RVA: 0x0030B354 File Offset: 0x00309554
	public static bool CheckThreePoints(Vector3 from, Vector3 midPoint, Vector3 target, out Vector3 hitPos)
	{
		Vector3 direction = midPoint - from;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(from, direction), out raycastHit, direction.magnitude, LayerMaskClass.HighPolyWithTerrainMask))
		{
			Debug.DrawLine(from, raycastHit.point, Color.red, 6f);
			hitPos = raycastHit.point;
			return false;
		}
		Vector3 direction2 = midPoint - target;
		if (Physics.Raycast(new Ray(midPoint, direction2), out raycastHit, direction2.magnitude, LayerMaskClass.HighPolyWithTerrainMask))
		{
			Debug.DrawLine(midPoint, raycastHit.point, Color.red, 6f);
			hitPos = raycastHit.point;
			return false;
		}
		hitPos = target;
		return true;
	}

	// Token: 0x060024E0 RID: 9440 RVA: 0x0018F5FE File Offset: 0x0018D7FE
	public static float smethod_0(float x, float power, float tan, float cos)
	{
		return tan * x - LocalBotSettingsProviderClass.Core.G * x * x / (2f * power * power * cos * cos);
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x0030B408 File Offset: 0x00309608
	public static Vector3 smethod_1(Vector3 trg, float dist, float grenadePerMeter)
	{
		float num = grenadePerMeter * dist;
		float num2 = GClass856.Random(-num, num);
		float num3 = GClass856.Random(-num, num);
		Vector3 result = trg;
		result.x += num2;
		result.z += num3;
		return result;
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x0030B448 File Offset: 0x00309648
	public static float smethod_2(float angRad, float power, float xDist, float percent)
	{
		float num = xDist * percent;
		float num2 = Mathf.Cos(angRad);
		return num * Mathf.Tan(angRad) - LocalBotSettingsProviderClass.Core.G * num * num / (2f * power * power * num2 * num2);
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x0030B488 File Offset: 0x00309688
	public static Vector3 smethod_3(Vector3 from, Vector3 force)
	{
		Vector3 v = new Vector3(force.x, 0f, force.z);
		if (v.sqrMagnitude <= 1E-05f)
		{
			v = new Vector3(0.01f, 0f, 0f);
		}
		Vector2 vector = new Vector2(v.magnitude, force.y);
		float num = 2f * vector.x * vector.y / LocalBotSettingsProviderClass.Core.G;
		if (vector.y < 0f)
		{
			num = -num;
		}
		return GClass855.NormalizeFastSelf(v) * num + from;
	}

	// Token: 0x04001A1C RID: 6684
	public static float tan45 = Mathf.Tan(0.7853982f);

	// Token: 0x04001A1D RID: 6685
	[NonSerialized]
	public static Dictionary<AIGreandeAng, GClass576> Dictionary_0 = new Dictionary<AIGreandeAng, GClass576>
	{
		{
			AIGreandeAng.ang25,
			new GClass576(25f)
		},
		{
			AIGreandeAng.ang45,
			new GClass576(45f)
		},
		{
			AIGreandeAng.ang65,
			new GClass576(65f)
		},
		{
			AIGreandeAng.ang5,
			new GClass576(5f)
		},
		{
			AIGreandeAng.ang15,
			new GClass576(15f)
		},
		{
			AIGreandeAng.ang35,
			new GClass576(35f)
		},
		{
			AIGreandeAng.ang55,
			new GClass576(55f)
		}
	};
}
