using System;
using System.IO;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000D8B RID: 3467
public class GClass1331 : GClass1328, IPlayerStateContainerBehaviour, IStateBehaviour
{
	// Token: 0x17000F19 RID: 3865
	// (get) Token: 0x06006A69 RID: 27241 RVA: 0x001BEF29 File Offset: 0x001BD129
	// (set) Token: 0x06006A6A RID: 27242 RVA: 0x001BEF31 File Offset: 0x001BD131
	public bool DefaultState
	{
		get
		{
			return this.IsDefaultState;
		}
		set
		{
			this.IsDefaultState = value;
		}
	}

	// Token: 0x17000F1A RID: 3866
	// (get) Token: 0x06006A6B RID: 27243 RVA: 0x001BEF3A File Offset: 0x001BD13A
	// (set) Token: 0x06006A6C RID: 27244 RVA: 0x001BEF42 File Offset: 0x001BD142
	public EPlayerState PlayerStateName
	{
		get
		{
			return this.Name;
		}
		set
		{
			this.Name = value;
		}
	}

	// Token: 0x17000F1B RID: 3867
	// (get) Token: 0x06006A6D RID: 27245 RVA: 0x001BEF4B File Offset: 0x001BD14B
	// (set) Token: 0x06006A6E RID: 27246 RVA: 0x001BEF53 File Offset: 0x001BD153
	public BaseMovementState EncapsulatedState { get; set; }

	// Token: 0x17000F1C RID: 3868
	// (get) Token: 0x06006A6F RID: 27247 RVA: 0x001BEF5C File Offset: 0x001BD15C
	public int FullNameHash
	{
		get
		{
			return this.StateFullNameHash;
		}
	}

	// Token: 0x06006A70 RID: 27248 RVA: 0x0042DA14 File Offset: 0x0042BC14
	public void Init(Func<EPlayerState, int, bool, BaseMovementState> newStateFunc)
	{
		if (this.StateFullNameHash == 0)
		{
			throw new Exception("no StateFullNameHash for PlayerStateContainer: " + this.Name.ToString());
		}
		this.EncapsulatedState = newStateFunc(this.Name, this.StateFullNameHash, this.CreateUniqueMovementStateObject);
		if (this.EncapsulatedState == null)
		{
			return;
		}
		this.EncapsulatedState.RotationSpeedClamp = this.RotationSpeedClamp;
		this.EncapsulatedState.StateSensitivity = this.StateSensitivity;
		this.EncapsulatedState.CanInteract = this.CanInteract;
		this.EncapsulatedState.AnimationAuthority = this.AnimationAuthority;
		this.EncapsulatedState.AuthoritySpeed = this.AuthoritySpeed;
		this.EncapsulatedState.Name = this.Name;
		this.EncapsulatedState.AnimatorStateName = this.StateFullName;
		this.EncapsulatedState.AnimatorStateHash = this.StateFullNameHash;
		this.EncapsulatedState.StateLength = this.StateLength;
		this.EncapsulatedState.Type = this.Type;
	}

	// Token: 0x06006A71 RID: 27249 RVA: 0x001BEF64 File Offset: 0x001BD164
	public void Deinit()
	{
		this.EncapsulatedState = null;
	}

	// Token: 0x06006A72 RID: 27250 RVA: 0x0042DB1C File Offset: 0x0042BD1C
	public override GClass1328 Clone()
	{
		return new GClass1331
		{
			IsDefaultState = this.IsDefaultState,
			Name = this.Name,
			RotationSpeedClamp = this.RotationSpeedClamp,
			StateSensitivity = this.StateSensitivity,
			CanInteract = this.CanInteract,
			DisableRootMotion = this.DisableRootMotion,
			CreateUniqueMovementStateObject = this.CreateUniqueMovementStateObject,
			AnimationAuthority = this.AnimationAuthority,
			AuthoritySpeed = this.AuthoritySpeed,
			StateFullName = this.StateFullName,
			StateLength = this.StateLength,
			StateFullNameHash = this.StateFullNameHash
		};
	}

	// Token: 0x06006A73 RID: 27251 RVA: 0x0042DBC0 File Offset: 0x0042BDC0
	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(this.IsDefaultState);
		writer.Write((short)this.Name);
		writer.Write(this.RotationSpeedClamp);
		writer.Write(this.StateSensitivity);
		writer.Write(this.CanInteract);
		writer.Write(this.DisableRootMotion);
		writer.Write(this.CreateUniqueMovementStateObject);
		writer.Write(this.AnimationAuthority);
		writer.Write(this.AuthoritySpeed);
		writer.Write(this.StateFullName);
		writer.Write(this.StateLength);
		writer.Write(this.StateFullNameHash);
	}

	// Token: 0x06006A74 RID: 27252 RVA: 0x0042DC60 File Offset: 0x0042BE60
	public override void Deserialize(BinaryReader reader)
	{
		this.IsDefaultState = reader.ReadBoolean();
		this.Name = (EPlayerState)reader.ReadInt16();
		this.RotationSpeedClamp = reader.ReadSingle();
		this.StateSensitivity = reader.ReadSingle();
		this.CanInteract = reader.ReadBoolean();
		this.DisableRootMotion = reader.ReadBoolean();
		this.CreateUniqueMovementStateObject = reader.ReadBoolean();
		this.AnimationAuthority = reader.ReadSingle();
		this.AuthoritySpeed = reader.ReadSingle();
		this.StateFullName = reader.ReadString();
		this.StateLength = reader.ReadSingle();
		this.StateFullNameHash = reader.ReadInt32();
	}

	// Token: 0x06006A75 RID: 27253 RVA: 0x0042DD00 File Offset: 0x0042BF00
	public override void OnStateEnter(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		if (this.EncapsulatedState != null)
		{
			this.EncapsulatedState.AnimatorStateHash = this.StateFullNameHash;
			this.EncapsulatedState.AnimatorStateName = this.StateFullName;
			this.EncapsulatedState.RotationSpeedClamp = this.RotationSpeedClamp;
			this.EncapsulatedState.StateSensitivity = this.StateSensitivity;
			this.EncapsulatedState.CanInteract = this.CanInteract;
			this.EncapsulatedState.Type = this.Type;
			this.EncapsulatedState.OnStateEnter(layerInfo.normalizedTime);
			if (this.DisableRootMotion)
			{
				this.EncapsulatedState.DisableRootMotion = true;
			}
		}
	}

	// Token: 0x06006A76 RID: 27254 RVA: 0x001BEF6D File Offset: 0x001BD16D
	public override void OnStateUpdate(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
	}

	// Token: 0x06006A77 RID: 27255 RVA: 0x001BEF6F File Offset: 0x001BD16F
	public override void OnStateExit(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		if (this.EncapsulatedState != null)
		{
			this.EncapsulatedState.OnStateExit(layerInfo.normalizedTime);
			if (this.DisableRootMotion)
			{
				this.EncapsulatedState.DisableRootMotion = false;
			}
		}
	}

	// Token: 0x06006A78 RID: 27256 RVA: 0x001BEF9E File Offset: 0x001BD19E
	public override void OnStateMove(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		BaseMovementState encapsulatedState = this.EncapsulatedState;
		if (encapsulatedState == null)
		{
			return;
		}
		encapsulatedState.OnStateMove(layerInfo.normalizedTime);
	}

	// Token: 0x06006A79 RID: 27257 RVA: 0x001BEFB6 File Offset: 0x001BD1B6
	public override bool Equals(object obj)
	{
		return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1331)obj)));
	}

	// Token: 0x06006A7A RID: 27258 RVA: 0x0042DDA4 File Offset: 0x0042BFA4
	public override int GetHashCode()
	{
		return ((((((((((this.IsDefaultState.GetHashCode() * 397 ^ (int)this.Name) * 397 ^ this.RotationSpeedClamp.GetHashCode()) * 397 ^ this.StateSensitivity.GetHashCode()) * 397 ^ this.CanInteract.GetHashCode()) * 397 ^ this.DisableRootMotion.GetHashCode()) * 397 ^ this.CreateUniqueMovementStateObject.GetHashCode()) * 397 ^ this.AnimationAuthority.GetHashCode()) * 397 ^ this.AuthoritySpeed.GetHashCode()) * 397 ^ ((this.StateFullName != null) ? this.StateFullName.GetHashCode() : 0)) * 397 ^ this.StateLength.GetHashCode()) * 397 ^ this.StateFullNameHash;
	}

	// Token: 0x06006A7B RID: 27259 RVA: 0x0042DE84 File Offset: 0x0042C084
	public bool method_0(GClass1331 other)
	{
		return this.IsDefaultState == other.IsDefaultState && this.Name == other.Name && this.RotationSpeedClamp.Equals(other.RotationSpeedClamp) && this.StateSensitivity.Equals(other.StateSensitivity) && this.CanInteract == other.CanInteract && this.DisableRootMotion == other.DisableRootMotion && this.CreateUniqueMovementStateObject == other.CreateUniqueMovementStateObject && this.AnimationAuthority.Equals(other.AnimationAuthority) && this.AuthoritySpeed.Equals(other.AuthoritySpeed) && this.StateFullName == other.StateFullName && this.StateLength.Equals(other.StateLength) && this.StateFullNameHash == other.StateFullNameHash;
	}

	// Token: 0x04005D80 RID: 23936
	public bool IsDefaultState;

	// Token: 0x04005D81 RID: 23937
	public EPlayerState Name;

	// Token: 0x04005D82 RID: 23938
	public EStateType Type;

	// Token: 0x04005D83 RID: 23939
	public float RotationSpeedClamp = 99f;

	// Token: 0x04005D84 RID: 23940
	public float StateSensitivity = 1f;

	// Token: 0x04005D85 RID: 23941
	public bool CanInteract;

	// Token: 0x04005D86 RID: 23942
	public bool DisableRootMotion;

	// Token: 0x04005D87 RID: 23943
	public bool CreateUniqueMovementStateObject;

	// Token: 0x04005D88 RID: 23944
	public float AnimationAuthority;

	// Token: 0x04005D89 RID: 23945
	public float AuthoritySpeed = 4f;

	// Token: 0x04005D8A RID: 23946
	public string StateFullName;

	// Token: 0x04005D8B RID: 23947
	public float StateLength;

	// Token: 0x04005D8C RID: 23948
	public int StateFullNameHash;

	// Token: 0x04005D8D RID: 23949
	[CompilerGenerated]
	[NonSerialized]
	public BaseMovementState BaseMovementState_0;
}
