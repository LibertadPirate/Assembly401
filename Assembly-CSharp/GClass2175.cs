using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using UnityEngine;

// Token: 0x02001159 RID: 4441
public class GClass2175
{
	// Token: 0x1700155F RID: 5471
	// (get) Token: 0x06008C65 RID: 35941 RVA: 0x001D5EED File Offset: 0x001D40ED
	// (set) Token: 0x06008C66 RID: 35942 RVA: 0x001D5EF5 File Offset: 0x001D40F5
	public float Speed
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			if (!Mathf.Approximately(value, this.Float_0))
			{
				this.Float_0 = value;
				Action<float> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.Float_0);
			}
		}
	}

	// Token: 0x14000208 RID: 520
	// (add) Token: 0x06008C67 RID: 35943 RVA: 0x0049FBA4 File Offset: 0x0049DDA4
	// (remove) Token: 0x06008C68 RID: 35944 RVA: 0x0049FBDC File Offset: 0x0049DDDC
	public event Action<float> OnSpeedChanged
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06008C69 RID: 35945 RVA: 0x001D5F22 File Offset: 0x001D4122
	public GClass2175(GClass2175.Config config, int maxStrengthLevel)
	{
		this.Config_0 = config;
		this.Int_0 = maxStrengthLevel;
	}

	// Token: 0x06008C6A RID: 35946 RVA: 0x0049FC14 File Offset: 0x0049DE14
	public GClass2175.PlayerStateLimits method_0(EPlayerState state)
	{
		GClass2175.PlayerStateLimits result;
		if (!this.Config_0.PlayerStateLimits.TryGetValue(state, out result))
		{
			return this.Config_0.DefaultPlayerStateLimits;
		}
		return result;
	}

	// Token: 0x06008C6B RID: 35947 RVA: 0x0049FC44 File Offset: 0x0049DE44
	public float method_1(EPlayerState state, int strengthLevel, float walkSpeedLimit)
	{
		GClass2175.PlayerStateLimits playerStateLimits = this.method_0(state);
		float sprintSpeedLowerLimit = Singleton<BackendConfigSettingsClass>.Instance.Stamina.SprintSpeedLowerLimit;
		return Mathf.Lerp(playerStateLimits.MinSpeed, playerStateLimits.MaxSpeed, (float)strengthLevel / (float)this.Int_0) * Mathf.Lerp(sprintSpeedLowerLimit, 1f, walkSpeedLimit);
	}

	// Token: 0x06008C6C RID: 35948 RVA: 0x001D5F43 File Offset: 0x001D4143
	public virtual void Update(EPlayerState state, int strengthLevel, float walkSpeedLimit)
	{
		this.Speed = this.method_1(state, strengthLevel, walkSpeedLimit);
	}

	// Token: 0x06008C6D RID: 35949 RVA: 0x001D5F54 File Offset: 0x001D4154
	public virtual void Update(float deltaTime)
	{
	}

	// Token: 0x06008C6E RID: 35950 RVA: 0x0049FC94 File Offset: 0x0049DE94
	public static float CalculateDistance(Vector3 from, Vector3 to, bool skipY = false)
	{
		Vector3 vector = to - from;
		if (skipY || vector.y < 0f)
		{
			vector.y = 0f;
		}
		return vector.magnitude;
	}

	// Token: 0x06008C6F RID: 35951 RVA: 0x0049FCCC File Offset: 0x0049DECC
	public static float CalculateSqrDistance(Vector3 from, Vector3 to, bool skipY = false)
	{
		Vector3 vector = to - from;
		if (skipY || vector.y < 0f)
		{
			vector.y = 0f;
		}
		return vector.sqrMagnitude;
	}

	// Token: 0x06008C70 RID: 35952 RVA: 0x001D5F56 File Offset: 0x001D4156
	public static float CalculateSpeed(float distance, float time)
	{
		if (!Mathf.Approximately(distance, 0f))
		{
			return distance / time;
		}
		return 0f;
	}

	// Token: 0x040073EF RID: 29679
	[NonSerialized]
	public GClass2175.Config Config_0;

	// Token: 0x040073F0 RID: 29680
	[NonSerialized]
	public int Int_0;

	// Token: 0x040073F1 RID: 29681
	[NonSerialized]
	public float Float_0 = -1f;

	// Token: 0x040073F2 RID: 29682
	[CompilerGenerated]
	private Action<float> action_0;

	// Token: 0x040073F3 RID: 29683
	[NonSerialized]
	public static GClass2175.PlayerStateLimits PlayerStateLimits_0 = new GClass2175.PlayerStateLimits
	{
		MinSpeed = 3.6f,
		MaxSpeed = 4.6f
	};

	// Token: 0x040073F4 RID: 29684
	[NonSerialized]
	public static GClass2175.PlayerStateLimits PlayerStateLimits_1 = new GClass2175.PlayerStateLimits
	{
		MinSpeed = 6.6f,
		MaxSpeed = 7.9f
	};

	// Token: 0x040073F5 RID: 29685
	[NonSerialized]
	public static GClass2175.PlayerStateLimits PlayerStateLimits_2 = new GClass2175.PlayerStateLimits
	{
		MinSpeed = 0.5f,
		MaxSpeed = 1.5f
	};

	// Token: 0x040073F6 RID: 29686
	public static readonly GClass2175.Config DefaultSpeedLimits = new GClass2175.Config
	{
		DefaultPlayerStateLimits = GClass2175.PlayerStateLimits_0,
		PlayerStateLimits = new Dictionary<EPlayerState, GClass2175.PlayerStateLimits>(GClass866<EPlayerState>.EqualityComparer)
		{
			{
				EPlayerState.None,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.Run,
				GClass2175.PlayerStateLimits_0
			},
			{
				EPlayerState.Sprint,
				GClass2175.PlayerStateLimits_1
			},
			{
				EPlayerState.Transition,
				GClass2175.PlayerStateLimits_1
			},
			{
				EPlayerState.ProneMove,
				new GClass2175.PlayerStateLimits
				{
					MinSpeed = 1.2f,
					MaxSpeed = 1.5f
				}
			},
			{
				EPlayerState.Idle,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.ProneIdle,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.Pickup,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.Plant,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.Jump,
				GClass2175.PlayerStateLimits_1
			},
			{
				EPlayerState.FallDown,
				GClass2175.PlayerStateLimits_1
			},
			{
				EPlayerState.BreachDoor,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.Loot,
				GClass2175.PlayerStateLimits_2
			},
			{
				EPlayerState.Sidestep,
				GClass2175.PlayerStateLimits_0
			},
			{
				EPlayerState.Roll,
				GClass2175.PlayerStateLimits_2
			}
		}
	};

	// Token: 0x02002A24 RID: 10788
	[Serializable]
	public struct PlayerStateLimits
	{
		// Token: 0x060128BF RID: 75967 RVA: 0x00241BB0 File Offset: 0x0023FDB0
		public void Serialize(EFTWriterClass writer)
		{
			writer.WriteFloat(this.MinSpeed);
			writer.WriteFloat(this.MaxSpeed);
		}

		// Token: 0x060128C0 RID: 75968 RVA: 0x00241BCA File Offset: 0x0023FDCA
		public void Deserialize(EFTReaderClass reader)
		{
			this.MinSpeed = reader.ReadFloat();
			this.MaxSpeed = reader.ReadFloat();
		}

		// Token: 0x0400EFBB RID: 61371
		public float MinSpeed;

		// Token: 0x0400EFBC RID: 61372
		public float MaxSpeed;
	}

	// Token: 0x02002A25 RID: 10789
	[Serializable]
	public class Config
	{
		// Token: 0x060128C1 RID: 75969 RVA: 0x00241BE4 File Offset: 0x0023FDE4
		public void Serialize(EFTWriterClass writer)
		{
			this.DefaultPlayerStateLimits.Serialize(writer);
			this.PlayerStateLimits.Serialize(writer);
		}

		// Token: 0x060128C2 RID: 75970 RVA: 0x00241BFE File Offset: 0x0023FDFE
		public void Deserialize(EFTReaderClass reader)
		{
			this.DefaultPlayerStateLimits.Deserialize(reader);
			this.PlayerStateLimits.Deserialize(reader);
		}

		// Token: 0x0400EFBD RID: 61373
		public GClass2175.PlayerStateLimits DefaultPlayerStateLimits;

		// Token: 0x0400EFBE RID: 61374
		public Dictionary<EPlayerState, GClass2175.PlayerStateLimits> PlayerStateLimits = GClass866<EPlayerState>.GetDictWith<GClass2175.PlayerStateLimits>();
	}
}
