using System;

// Token: 0x0200177C RID: 6012
public class GClass2904
{
	// Token: 0x0600BCFE RID: 48382 RVA: 0x0052F818 File Offset: 0x0052DA18
	public void Reset()
	{
		this.OnWeapIn = null;
		this.OnWeapOut = null;
		this.OnFiringBullet = null;
		this.OnFireEnd = null;
		this.OnModChanged = null;
		this.OnCook = null;
		this.OnFoldOff = null;
		this.OnFoldOn = null;
		this.OnMagIn = null;
		this.OnMagOut = null;
		this.OnMagHide = null;
		this.OnMagShow = null;
		this.MalfunctionOff = null;
		this.Disarm = null;
		this.AddAmmoInChamber = null;
		this.AddAmmoInMag = null;
		this.RemoveShell = null;
		this.RemoveAmmoFromChamber = null;
		this.ShellEject = null;
		this.LauncherAppeared = null;
		this.LauncherDissapeared = null;
		this.DryFireSound = null;
		this.ShowAmmo = null;
	}

	// Token: 0x040096C6 RID: 38598
	public Action OnWeapIn;

	// Token: 0x040096C7 RID: 38599
	public Action OnWeapOut;

	// Token: 0x040096C8 RID: 38600
	public Action OnFiringBullet;

	// Token: 0x040096C9 RID: 38601
	public Action OnFireEnd;

	// Token: 0x040096CA RID: 38602
	public Action OnModChanged;

	// Token: 0x040096CB RID: 38603
	public Action OnCook;

	// Token: 0x040096CC RID: 38604
	public Action OnFoldOff;

	// Token: 0x040096CD RID: 38605
	public Action OnFoldOn;

	// Token: 0x040096CE RID: 38606
	public Action OnMagIn;

	// Token: 0x040096CF RID: 38607
	public Action OnMagOut;

	// Token: 0x040096D0 RID: 38608
	public Action OnMagHide;

	// Token: 0x040096D1 RID: 38609
	public Action OnMagShow;

	// Token: 0x040096D2 RID: 38610
	public Action ShowAmmo;

	// Token: 0x040096D3 RID: 38611
	public Action MalfunctionOff;

	// Token: 0x040096D4 RID: 38612
	public Action Disarm;

	// Token: 0x040096D5 RID: 38613
	public Action AddAmmoInChamber;

	// Token: 0x040096D6 RID: 38614
	public Action AddAmmoInMag;

	// Token: 0x040096D7 RID: 38615
	public Action RemoveShell;

	// Token: 0x040096D8 RID: 38616
	public Action RemoveAmmoFromChamber;

	// Token: 0x040096D9 RID: 38617
	public Action ShellEject;

	// Token: 0x040096DA RID: 38618
	public Action LauncherAppeared;

	// Token: 0x040096DB RID: 38619
	public Action LauncherDissapeared;

	// Token: 0x040096DC RID: 38620
	public Action DryFireSound;
}
