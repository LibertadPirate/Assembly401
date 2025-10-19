using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.WeaponMounting;

// Token: 0x020015E6 RID: 5606
public class GClass2669
{
	// Token: 0x0600B1B0 RID: 45488 RVA: 0x001EDFFE File Offset: 0x001EC1FE
	public GClass2669(Player player)
	{
		this.Player_0 = player;
		this.IweaponMountingComponent_0 = player.WeaponMountingComponent;
		this.method_0();
		this.Ginterface281_3 = this.StartPage;
	}

	// Token: 0x17001B75 RID: 7029
	// (get) Token: 0x0600B1B1 RID: 45489 RVA: 0x001EE02B File Offset: 0x001EC22B
	// (set) Token: 0x0600B1B2 RID: 45490 RVA: 0x001EE033 File Offset: 0x001EC233
	public GInterface281 StartPage { get; set; }

	// Token: 0x17001B76 RID: 7030
	// (get) Token: 0x0600B1B3 RID: 45491 RVA: 0x001EE03C File Offset: 0x001EC23C
	// (set) Token: 0x0600B1B4 RID: 45492 RVA: 0x001EE044 File Offset: 0x001EC244
	public GInterface281 GridOptionsPage { get; set; }

	// Token: 0x17001B77 RID: 7031
	// (get) Token: 0x0600B1B5 RID: 45493 RVA: 0x001EE04D File Offset: 0x001EC24D
	// (set) Token: 0x0600B1B6 RID: 45494 RVA: 0x001EE055 File Offset: 0x001EC255
	public GInterface281 RecoilAndStaminaPage { get; set; }

	// Token: 0x0600B1B7 RID: 45495 RVA: 0x001EE05E File Offset: 0x001EC25E
	public void Update()
	{
		this.Ginterface281_3.Update();
	}

	// Token: 0x0600B1B8 RID: 45496 RVA: 0x001EE06B File Offset: 0x001EC26B
	public void method_0()
	{
		this.StartPage = new GClass2671(this);
		this.GridOptionsPage = new GClass2668(this, this.IweaponMountingComponent_0.MountingPointDetectionSettings);
		this.RecoilAndStaminaPage = new GClass2670(this, this.Player_0);
	}

	// Token: 0x0600B1B9 RID: 45497 RVA: 0x001EE0A2 File Offset: 0x001EC2A2
	public void SetAsCurrent(GInterface281 page)
	{
		this.Ginterface281_3 = page;
	}

	// Token: 0x04008FA3 RID: 36771
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04008FA4 RID: 36772
	[NonSerialized]
	public IWeaponMountingComponent IweaponMountingComponent_0;

	// Token: 0x04008FA5 RID: 36773
	[CompilerGenerated]
	[NonSerialized]
	public GInterface281 Ginterface281_0;

	// Token: 0x04008FA6 RID: 36774
	[CompilerGenerated]
	[NonSerialized]
	public GInterface281 Ginterface281_1;

	// Token: 0x04008FA7 RID: 36775
	[CompilerGenerated]
	[NonSerialized]
	public GInterface281 Ginterface281_2;

	// Token: 0x04008FA8 RID: 36776
	[NonSerialized]
	public GInterface281 Ginterface281_3;
}
