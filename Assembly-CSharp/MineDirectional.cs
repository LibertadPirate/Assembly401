using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using Systems.Effects;
using UnityEngine;

// Token: 0x020005C2 RID: 1474
public class MineDirectional : MonoBehaviour, IPhysicsTrigger
{
	// Token: 0x17000816 RID: 2070
	// (get) Token: 0x0600303B RID: 12347 RVA: 0x001969B0 File Offset: 0x00194BB0
	public string Tag
	{
		get
		{
			return this._mineData.Tag;
		}
	}

	// Token: 0x17000817 RID: 2071
	// (get) Token: 0x0600303C RID: 12348 RVA: 0x001969BD File Offset: 0x00194BBD
	public string Description
	{
		get
		{
			return "MineDirectional";
		}
	}

	// Token: 0x0600303D RID: 12349 RVA: 0x001969C4 File Offset: 0x00194BC4
	public void Awake()
	{
		MineDirectional.Mines.Add(this);
	}

	// Token: 0x0600303E RID: 12350 RVA: 0x00332FC4 File Offset: 0x003311C4
	public bool method_0(Player player)
	{
		if (Singleton<AbstractGame>.Instance.GameType != EGameType.Offline)
		{
			return false;
		}
		LighthouseTraderZone lighthouseTraderZone = Singleton<GameWorld>.Instance.RestrictableZones.OfType<LighthouseTraderZone>().FirstOrDefault<LighthouseTraderZone>();
		return !(lighthouseTraderZone == null) && lighthouseTraderZone.IsAllowedPlayer(player);
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x001969D1 File Offset: 0x00194BD1
	public void OnTriggerEnter(Collider other)
	{
		if (this.bool_0 || this.bool_1)
		{
			return;
		}
		if (this.method_1(other))
		{
			return;
		}
		if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
		{
			this.Explosion();
		}
	}

	// Token: 0x06003040 RID: 12352 RVA: 0x00333008 File Offset: 0x00331208
	public bool method_1(Collider other)
	{
		try
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(other);
			if (playerByCollider == null)
			{
				return true;
			}
			if (!playerByCollider.IsAI)
			{
				return this.method_0(playerByCollider);
			}
			IAIData aidata = playerByCollider.AIData;
			if (aidata == null)
			{
				return false;
			}
			if (this._mineData.IgnoreRole.Equals(null))
			{
				return false;
			}
			return aidata.BotOwner.IsRole(this._mineData.IgnoreRole);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return false;
	}

	// Token: 0x06003041 RID: 12353 RVA: 0x00196A00 File Offset: 0x00194C00
	public void OnTriggerExit(Collider collider)
	{
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x00196A02 File Offset: 0x00194C02
	public void SetArmed(bool isArmed)
	{
		this.bool_0 = !isArmed;
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x003330A4 File Offset: 0x003312A4
	public void Explosion()
	{
		Singleton<GameWorld>.Instance.MineManager.OnMineExplosion(this);
		if (!string.IsNullOrEmpty(this._mineData.FXName))
		{
			Singleton<Effects>.Instance.EmitGrenade(this._mineData.FXName, base.transform.position, Vector3.up, 1f);
		}
		this.method_2(this._mineData, base.transform.position, MineDirectional.lazy_0.Value);
		this.bool_0 = true;
		this.bool_1 = true;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x00333138 File Offset: 0x00331338
	public void method_2(MineDirectional.MineSettings mineData, Vector3 explosionPosition, ISharedBallisticsCalculator ballisticsCalculator)
	{
		if (!mineData.IsDummy && !this.bool_0 && !this.bool_1)
		{
			mineData.Explosion(explosionPosition, null, ballisticsCalculator, null, new Func<DamageInfoStruct>(this.method_3), mineData.GetDirectionalDamageMultiplier, mineData.GetDirectionalDamageAngle, new Vector3?(base.transform.forward), false);
			return;
		}
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x0033319C File Offset: 0x0033139C
	public DamageInfoStruct method_3()
	{
		return new DamageInfoStruct
		{
			DamageType = EDamageType.Landmine,
			ArmorDamage = this._mineData.ArmorDamage,
			StaminaBurnRate = this._mineData.StaminaBurnRate,
			PenetrationPower = this._mineData.PenetrationPower,
			Direction = Vector3.zero,
			Player = null,
			IsForwardHit = true
		};
	}

	// Token: 0x17000818 RID: 2072
	// (get) Token: 0x06003048 RID: 12360 RVA: 0x00196A3C File Offset: 0x00194C3C
	// (set) Token: 0x06003049 RID: 12361 RVA: 0x00196A44 File Offset: 0x00194C44
	public bool enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x0400261F RID: 9759
	private static int int_0;

	// Token: 0x04002620 RID: 9760
	public static List<MineDirectional> Mines = new List<MineDirectional>();

	// Token: 0x04002621 RID: 9761
	private static Lazy<ISharedBallisticsCalculator> lazy_0 = new Lazy<ISharedBallisticsCalculator>(new Func<ISharedBallisticsCalculator>(MineDirectional.Class367.class367_0.method_0));

	// Token: 0x04002622 RID: 9762
	[SerializeField]
	private MineDirectional.MineSettings _mineData;

	// Token: 0x04002623 RID: 9763
	private bool bool_0;

	// Token: 0x04002624 RID: 9764
	private bool bool_1;

	// Token: 0x0200239C RID: 9116
	public class GClass704
	{
		// Token: 0x06011168 RID: 69992 RVA: 0x0023199B File Offset: 0x0022FB9B
		public GClass704()
		{
			this.ArrayPool_0 = ArrayPool<byte>.Shared;
			this.ArrayPool_0.Preallocate(59392, 2);
		}

		// Token: 0x06011169 RID: 69993 RVA: 0x002319BF File Offset: 0x0022FBBF
		public byte[] Serialize(MineDirectional mineDirectional)
		{
			EFTWriterClass eftwriterClass = new EFTWriterClass();
			eftwriterClass.WriteVector3(mineDirectional.transform.position);
			return eftwriterClass.ToArray();
		}

		// Token: 0x0601116A RID: 69994 RVA: 0x002319DC File Offset: 0x0022FBDC
		public static Vector3 Deserialize(byte[] data)
		{
			return new EFTReaderClass(data).ReadVector3();
		}

		// Token: 0x0400D4B2 RID: 54450
		[NonSerialized]
		public ArrayPool<byte> ArrayPool_0;
	}

	// Token: 0x0200239D RID: 9117
	[Serializable]
	public struct MineSettings : IExplosiveItem
	{
		// Token: 0x17002CE3 RID: 11491
		// (get) Token: 0x0601116B RID: 69995 RVA: 0x002319EE File Offset: 0x0022FBEE
		public WildSpawnType IgnoreRole
		{
			get
			{
				return this._ignoreRole;
			}
		}

		// Token: 0x17002CE4 RID: 11492
		// (get) Token: 0x0601116C RID: 69996 RVA: 0x002319F6 File Offset: 0x0022FBF6
		public float ArmorDamage
		{
			get
			{
				return this._armorDamage;
			}
		}

		// Token: 0x17002CE5 RID: 11493
		// (get) Token: 0x0601116D RID: 69997 RVA: 0x002319FE File Offset: 0x0022FBFE
		public float StaminaBurnRate
		{
			get
			{
				return this._staminaBurnRate;
			}
		}

		// Token: 0x17002CE6 RID: 11494
		// (get) Token: 0x0601116E RID: 69998 RVA: 0x00231A06 File Offset: 0x0022FC06
		public float PenetrationPower
		{
			get
			{
				return this._penetrationPower;
			}
		}

		// Token: 0x17002CE7 RID: 11495
		// (get) Token: 0x0601116F RID: 69999 RVA: 0x00231A0E File Offset: 0x0022FC0E
		public string FXName
		{
			get
			{
				return this._fxName;
			}
		}

		// Token: 0x17002CE8 RID: 11496
		// (get) Token: 0x06011170 RID: 70000 RVA: 0x00231A16 File Offset: 0x0022FC16
		public Vector3 Blindness
		{
			get
			{
				return this._blindness;
			}
		}

		// Token: 0x17002CE9 RID: 11497
		// (get) Token: 0x06011171 RID: 70001 RVA: 0x00231A1E File Offset: 0x0022FC1E
		public Vector3 Contusion
		{
			get
			{
				return this._contusion;
			}
		}

		// Token: 0x17002CEA RID: 11498
		// (get) Token: 0x06011172 RID: 70002 RVA: 0x00231A26 File Offset: 0x0022FC26
		public Vector3 ArmorDistanceDistanceDamage
		{
			get
			{
				return this._armorDistanceDistanceDamage;
			}
		}

		// Token: 0x17002CEB RID: 11499
		// (get) Token: 0x06011173 RID: 70003 RVA: 0x00231A2E File Offset: 0x0022FC2E
		public float MinExplosionDistance
		{
			get
			{
				return this._minExplosionDistance;
			}
		}

		// Token: 0x17002CEC RID: 11500
		// (get) Token: 0x06011174 RID: 70004 RVA: 0x00231A36 File Offset: 0x0022FC36
		public float MaxExplosionDistance
		{
			get
			{
				return this._maxExplosionDistance;
			}
		}

		// Token: 0x17002CED RID: 11501
		// (get) Token: 0x06011175 RID: 70005 RVA: 0x00231A3E File Offset: 0x0022FC3E
		public int FragmentsCount
		{
			get
			{
				return this._fragmentsCount;
			}
		}

		// Token: 0x17002CEE RID: 11502
		// (get) Token: 0x06011176 RID: 70006 RVA: 0x00231A46 File Offset: 0x0022FC46
		public float GetStrength
		{
			get
			{
				return this._strength;
			}
		}

		// Token: 0x17002CEF RID: 11503
		// (get) Token: 0x06011177 RID: 70007 RVA: 0x00231A4E File Offset: 0x0022FC4E
		public float GetDirectionalDamageAngle
		{
			get
			{
				return this._directionalDamageAngle;
			}
		}

		// Token: 0x17002CF0 RID: 11504
		// (get) Token: 0x06011178 RID: 70008 RVA: 0x00231A56 File Offset: 0x0022FC56
		public float GetDirectionalDamageMultiplier
		{
			get
			{
				return this._directionalDamageMultiplier;
			}
		}

		// Token: 0x17002CF1 RID: 11505
		// (get) Token: 0x06011179 RID: 70009 RVA: 0x00231A5E File Offset: 0x0022FC5E
		public string Tag
		{
			get
			{
				return this._tag;
			}
		}

		// Token: 0x0601117A RID: 70010 RVA: 0x0064FF24 File Offset: 0x0064E124
		public AmmoItemClass CreateFragment()
		{
			if (!Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(this.FragmentType))
			{
				return null;
			}
			return (AmmoItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), this.FragmentType, null);
		}

		// Token: 0x17002CF2 RID: 11506
		// (get) Token: 0x0601117B RID: 70011 RVA: 0x00231A66 File Offset: 0x0022FC66
		public string FragmentType
		{
			get
			{
				return this._fragmentType;
			}
		}

		// Token: 0x17002CF3 RID: 11507
		// (get) Token: 0x0601117C RID: 70012 RVA: 0x00231A6E File Offset: 0x0022FC6E
		public readonly bool IsDummy { get; }

		// Token: 0x0400D4B3 RID: 54451
		[SerializeField]
		public Vector3 _blindness;

		// Token: 0x0400D4B4 RID: 54452
		[SerializeField]
		public Vector3 _contusion;

		// Token: 0x0400D4B5 RID: 54453
		[SerializeField]
		public Vector3 _armorDistanceDistanceDamage;

		// Token: 0x0400D4B6 RID: 54454
		[SerializeField]
		public float _minExplosionDistance;

		// Token: 0x0400D4B7 RID: 54455
		[SerializeField]
		public float _maxExplosionDistance;

		// Token: 0x0400D4B8 RID: 54456
		[SerializeField]
		public int _fragmentsCount;

		// Token: 0x0400D4B9 RID: 54457
		[SerializeField]
		public float _strength;

		// Token: 0x0400D4BA RID: 54458
		[SerializeField]
		public string _tag;

		// Token: 0x0400D4BB RID: 54459
		[SerializeField]
		public float _armorDamage;

		// Token: 0x0400D4BC RID: 54460
		[SerializeField]
		public float _staminaBurnRate;

		// Token: 0x0400D4BD RID: 54461
		[SerializeField]
		public float _penetrationPower;

		// Token: 0x0400D4BE RID: 54462
		[SerializeField]
		public string _fragmentType;

		// Token: 0x0400D4BF RID: 54463
		[SerializeField]
		public string _fxName;

		// Token: 0x0400D4C0 RID: 54464
		[SerializeField]
		public WildSpawnType _ignoreRole;

		// Token: 0x0400D4C1 RID: 54465
		[SerializeField]
		public float _directionalDamageAngle;

		// Token: 0x0400D4C2 RID: 54466
		[SerializeField]
		public float _directionalDamageMultiplier;
	}

	// Token: 0x0200239E RID: 9118
	[CompilerGenerated]
	[Serializable]
	public class Class367
	{
		// Token: 0x0601117F RID: 70015 RVA: 0x00231A8A File Offset: 0x0022FC8A
		public ISharedBallisticsCalculator method_0()
		{
			return Singleton<GInterface169>.Instance.CreateBallisticCalculator(0);
		}

		// Token: 0x0400D4C4 RID: 54468
		public static readonly MineDirectional.Class367 class367_0 = new MineDirectional.Class367();
	}
}
