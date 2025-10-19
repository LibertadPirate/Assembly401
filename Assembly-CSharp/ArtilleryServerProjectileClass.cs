using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000E63 RID: 3683
public class ArtilleryServerProjectileClass
{
	// Token: 0x1400014A RID: 330
	// (add) Token: 0x060071FE RID: 29182 RVA: 0x0044E20C File Offset: 0x0044C40C
	// (remove) Token: 0x060071FF RID: 29183 RVA: 0x0044E244 File Offset: 0x0044C444
	public event Action<ArtilleryServerProjectileClass> ExplosionEvent
	{
		[CompilerGenerated]
		add
		{
			Action<ArtilleryServerProjectileClass> action = this.action_0;
			Action<ArtilleryServerProjectileClass> action2;
			do
			{
				action2 = action;
				Action<ArtilleryServerProjectileClass> value2 = (Action<ArtilleryServerProjectileClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ArtilleryServerProjectileClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ArtilleryServerProjectileClass> action = this.action_0;
			Action<ArtilleryServerProjectileClass> action2;
			do
			{
				action2 = action;
				Action<ArtilleryServerProjectileClass> value2 = (Action<ArtilleryServerProjectileClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ArtilleryServerProjectileClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06007200 RID: 29184 RVA: 0x0044E27C File Offset: 0x0044C47C
	public ArtilleryServerProjectileClass()
	{
		(Singleton<AbstractGame>.Instance as LocalGame).UpdateByUnity += this.OnUpdate;
		this.MineDataClass = new MineDataClass();
	}

	// Token: 0x06007201 RID: 29185 RVA: 0x001C47B2 File Offset: 0x001C29B2
	public void OnUpdate()
	{
		this.method_0();
	}

	// Token: 0x06007202 RID: 29186 RVA: 0x001C47BA File Offset: 0x001C29BA
	public void SetExplosiveItemParams(BackendConfigSettingsClass.ArtilleryProjectileExplosionParams explosiveParams)
	{
		this.MineDataClass.SetExplosiveItemParams(explosiveParams);
	}

	// Token: 0x06007203 RID: 29187 RVA: 0x0044E2F0 File Offset: 0x0044C4F0
	public void InitFly(Vector3 startPos, Vector3 finalPos, Vector2 ExplosionDistnace, string idZone, bool firstInShellingZone, bool lastInShellingZone, bool firstInRound, bool lastInRound)
	{
		this.explosionDistnaceRange = ExplosionDistnace;
		float d = UnityEngine.Random.Range(this.explosionDistnaceRange.x, this.explosionDistnaceRange.y);
		this.finalPosition = finalPos + Vector3.up * d;
		this.startPosition = startPos;
		this.currentPosition = this.startPosition;
		this.zoneID = idZone;
		this.firstInShellingForZone = firstInShellingZone;
		this.lastInShellingForZone = lastInShellingZone;
		this.firstInRoundForZone = firstInRound;
		this.lastInRoundForZone = lastInRound;
		this.Bool_0 = true;
	}

	// Token: 0x06007204 RID: 29188 RVA: 0x0044E37C File Offset: 0x0044C57C
	public void Deactivate()
	{
		this.finalPosition = Vector3.zero;
		this.startPosition = Vector3.zero;
		this.firstInShellingForZone = false;
		this.lastInShellingForZone = false;
		this.firstInRoundForZone = false;
		this.lastInRoundForZone = false;
		this.explosion = false;
		this.Bool_0 = false;
	}

	// Token: 0x06007205 RID: 29189 RVA: 0x0044E3CC File Offset: 0x0044C5CC
	public ArtilleryPacketStruct GetNetPacket()
	{
		return new ArtilleryPacketStruct
		{
			id = this.id,
			position = this.currentPosition
		};
	}

	// Token: 0x06007206 RID: 29190 RVA: 0x0044E3FC File Offset: 0x0044C5FC
	public void method_0()
	{
		if (this.Bool_0)
		{
			Vector3 rhs = this.currentPosition;
			Vector2 current = new Vector2(this.currentPosition.x, this.currentPosition.z);
			Vector2 b = new Vector2(this.startPosition.x, this.startPosition.z);
			Vector2 vector = new Vector2(this.finalPosition.x, this.finalPosition.z);
			float num = Vector2.Distance(vector, b);
			Vector2 vector2 = Vector2.MoveTowards(current, vector, this.speed * Time.deltaTime);
			float num2 = Vector2.Distance(vector2, b);
			float num3 = Vector2.Distance(vector2, vector);
			float num4 = Mathf.Lerp(this.startPosition.y, this.finalPosition.y, Vector2.Distance(vector2, b) / num);
			float num5 = this.arcHeight * num2 * num3 / (-0.25f * num * num);
			rhs = new Vector3(vector2.x, num4 + num5, vector2.y);
			this.currentPosition = rhs;
			if (this.finalPosition == rhs)
			{
				this.method_1();
			}
		}
	}

	// Token: 0x06007207 RID: 29191 RVA: 0x001C47C8 File Offset: 0x001C29C8
	public void method_1()
	{
		this.Bool_0 = false;
		Action<ArtilleryServerProjectileClass> action = this.action_0;
		if (action != null)
		{
			action(this);
		}
		this.method_2(this.MineDataClass, this.currentPosition, ArtilleryServerProjectileClass.Lazy_0.Value);
	}

	// Token: 0x06007208 RID: 29192 RVA: 0x0044E514 File Offset: 0x0044C714
	public void method_2(MineDataClass mineData, Vector3 explosionPosition, ISharedBallisticsCalculator ballisticsCalculator)
	{
		if (mineData.IsDummy)
		{
			return;
		}
		mineData.Explosion(explosionPosition, null, ballisticsCalculator, null, new Func<DamageInfoStruct>(this.method_3), mineData.GetDirectionalDamageMultiplier, mineData.GetDirectionalDamageAngle, new Vector3?(this.Vector3_0), false);
	}

	// Token: 0x06007209 RID: 29193 RVA: 0x0044E558 File Offset: 0x0044C758
	public DamageInfoStruct method_3()
	{
		return new DamageInfoStruct
		{
			DamageType = EDamageType.Artillery,
			ArmorDamage = this.MineDataClass.ArmorDamage,
			StaminaBurnRate = this.MineDataClass.StaminaBurnRate,
			PenetrationPower = this.MineDataClass.PenetrationPower,
			Direction = Vector3.zero,
			Player = null,
			IsForwardHit = true
		};
	}

	// Token: 0x04006302 RID: 25346
	public int id;

	// Token: 0x04006303 RID: 25347
	public Vector3 finalPosition;

	// Token: 0x04006304 RID: 25348
	public Vector3 startPosition;

	// Token: 0x04006305 RID: 25349
	public Vector3 currentPosition;

	// Token: 0x04006306 RID: 25350
	public bool explosion;

	// Token: 0x04006307 RID: 25351
	public bool firstInShellingForZone;

	// Token: 0x04006308 RID: 25352
	public bool lastInShellingForZone;

	// Token: 0x04006309 RID: 25353
	public bool firstInRoundForZone;

	// Token: 0x0400630A RID: 25354
	public bool lastInRoundForZone;

	// Token: 0x0400630B RID: 25355
	public float speed = 50f;

	// Token: 0x0400630C RID: 25356
	public float arcHeight = -150f;

	// Token: 0x0400630D RID: 25357
	public Vector2 explosionDistnaceRange = new Vector3(3f, 5f);

	// Token: 0x0400630E RID: 25358
	public string zoneID = "";

	// Token: 0x0400630F RID: 25359
	[CompilerGenerated]
	private Action<ArtilleryServerProjectileClass> action_0;

	// Token: 0x04006310 RID: 25360
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006311 RID: 25361
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04006312 RID: 25362
	[NonSerialized]
	public MineDataClass MineDataClass;

	// Token: 0x04006313 RID: 25363
	[NonSerialized]
	public static Lazy<ISharedBallisticsCalculator> Lazy_0 = new Lazy<ISharedBallisticsCalculator>(new Func<ISharedBallisticsCalculator>(ArtilleryServerProjectileClass.Class1001.class1001_0.method_0));

	// Token: 0x02002829 RID: 10281
	[CompilerGenerated]
	[Serializable]
	public class Class1001
	{
		// Token: 0x06011F28 RID: 73512 RVA: 0x0023B142 File Offset: 0x00239342
		public ISharedBallisticsCalculator method_0()
		{
			return Singleton<GInterface169>.Instance.CreateBallisticCalculator(0);
		}

		// Token: 0x0400E762 RID: 59234
		public static readonly ArtilleryServerProjectileClass.Class1001 class1001_0 = new ArtilleryServerProjectileClass.Class1001();
	}
}
