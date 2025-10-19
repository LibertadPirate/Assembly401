using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02000246 RID: 582
public class AimingManager : GClass429
{
	// Token: 0x1700038C RID: 908
	// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0017F400 File Offset: 0x0017D600
	public IBotAiming CurrentAiming
	{
		get
		{
			return this.AimingTypes[this.Current];
		}
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x0017F413 File Offset: 0x0017D613
	public AimingManager(BotOwner owner) : base(owner)
	{
		this.AimingTypes.Add(EAimingType.CommonAiming, new BotAimingClass(owner));
		this.AimingTypes.Add(EAimingType.UnderbarrelLauncher, new GClass605(owner));
		this.SetAimingType(EAimingType.CommonAiming);
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x0017F452 File Offset: 0x0017D652
	public void SetAimingType(EAimingType newAimingType)
	{
		this.Current = newAimingType;
		this.CurrentAiming.Activate();
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x0017F466 File Offset: 0x0017D666
	public void SetWeapon(Weapon weapon)
	{
		this.CurrentAiming.SetWeapon(weapon);
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x0017F474 File Offset: 0x0017D674
	public void ManualUpdate()
	{
		this.CurrentAiming.ManualUpdate();
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x0017F481 File Offset: 0x0017D681
	public void NodeUpdate()
	{
		this.CurrentAiming.NodeUpdate();
	}

	// Token: 0x04000C46 RID: 3142
	[NonSerialized]
	public EAimingType Current;

	// Token: 0x04000C47 RID: 3143
	[NonSerialized]
	public Dictionary<EAimingType, IBotAiming> AimingTypes = new Dictionary<EAimingType, IBotAiming>();
}
