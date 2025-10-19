using System;

// Token: 0x02000D8C RID: 3468
public class GClass1335 : GClass1332<PlayerStateContainer, GClass1331>
{
	// Token: 0x06006A7D RID: 27261 RVA: 0x0042DF68 File Offset: 0x0042C168
	public override GClass1331 InternalCreate(PlayerStateContainer behaviour, GClass1312 state)
	{
		GClass1331 gclass = base.InternalCreate(behaviour, state);
		gclass.IsDefaultState = behaviour.IsDefaultState;
		gclass.Name = behaviour.Name;
		gclass.RotationSpeedClamp = behaviour.RotationSpeedClamp;
		gclass.StateSensitivity = behaviour.StateSensitivity;
		gclass.CanInteract = behaviour.CanInteract;
		gclass.DisableRootMotion = behaviour.DisableRootMotion;
		gclass.CreateUniqueMovementStateObject = behaviour.CreateUniqueMovementStateObject;
		gclass.AnimationAuthority = behaviour.AnimationAuthority;
		gclass.AuthoritySpeed = behaviour.AuthoritySpeed;
		gclass.StateFullName = behaviour.StateFullName;
		gclass.StateLength = behaviour.StateLength;
		gclass.Type = behaviour.Type;
		gclass.StateFullNameHash = behaviour.StateFullNameHash;
		return gclass;
	}
}
